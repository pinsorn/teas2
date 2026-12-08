#!/usr/bin/env node
// tools/golden-capture/run.mjs - capture TEAS 1 outputs for the golden fixtures.
//
//   node tools/golden-capture/run.mjs --base http://localhost:5080 [--only S-01,S-02] [--onboard] [--out <dir>]
//
//   --base <url>   TEAS 1 base URL (required).
//   --only <ids>   run exactly these scenarios plus any scenario they reference through "of": "S-NN".
//                  S-17 is only meaningful in a full run: its month returns take in every document of S-01..S-12.
//   --onboard      first boot of an empty TEAS 1: create the super-admin (BootstrapAdminEndpoints) and the instance
//                  keys (InstanceSetupEndpoints), then continue into the normal run in this same process. Credentials
//                  come from tools/golden-capture/.env.local (gitignored, never committed) or the shell env; the shell wins (both
//                  required, checked before any HTTP call). --onboard creates the super-admin with that pair, so every later
//                  run (Task 8 Step 5, Task 9) logs in with the same one. The AES instance key is generated in memory per call. Nothing is printed,
//                  logged or written.
//   --out <dir>    output folder (default fixtures/golden/teas1).
//
// Document-number placeholders ({TI}#1, ...) restart in each output file, so --only S-05 and a full run write the same S-05.
// Foreign vendor without Thai VAT-D: the PV step sends whtPayerMode null ON PURPOSE (scenarios.mjs payerModeFor), so TEAS 1
// derives GROSS_UP_FOREVER; it would accept an explicit DEDUCT (PaymentVoucherDtos.cs:136-139 rejects only self-withhold
// modes on a VI-linked PV), but S-11 runs in TEAS 1's in-full mode only for S-17's totals (capture plan 2026-12-09).
//
// Env (never printed): TEAS1_ADMIN_USER, TEAS1_ADMIN_PASSWORD.
// Status of every TEAS 1 route and body in this tool: unverified until Task 8 Step 5 / Task 9 run it live.
import { readFileSync, writeFileSync, mkdirSync, existsSync } from 'node:fs';
import { randomBytes } from 'node:crypto';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { normalize } from './normalize.mjs';
import { E, route } from './endpoints.mjs';
import { createClient, login } from './teas1-client.mjs';
import { ops, resolveRef, dayOfMonth, periodOf, idOf } from './scenarios.mjs';

export { resolveRef };

const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const TEAS1_COMMIT = '712db15';
const REF = /^S-\d+[a-z]?$/;

// ---- pure helpers (tested in run.test.mjs) ---------------------------------------------------------------------
const pad = (i) => `S-${String(i).padStart(2, '0')}`;
// S-01..S-18 except S-11, plus S-20 (capture plan 2026-12-09, fixtures/golden/README.md)
export const CAPTURE_SET = Object.freeze(
  Array.from({ length: 18 }, (_, i) => pad(i + 1)).filter((id) => id !== 'S-11').concat('S-20'),
);
// S-11 also runs (S-17's month totals need its documents) but gets no file.
export const RUN_SET = Object.freeze(new Set([...CAPTURE_SET, 'S-11']));

export function parseArgs(argv) {
  const out = { base: null, only: null, onboard: false, out: join(ROOT, 'fixtures', 'golden', 'teas1') };
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    const val = () => {
      const v = argv[++i];
      if (v === undefined || v.startsWith('--')) throw new Error(`${a} needs a value`);
      return v;
    };
    if (a === '--base') out.base = val();
    else if (a === '--only') out.only = val().split(',').map((s) => s.trim()).filter(Boolean);
    else if (a === '--out') out.out = resolve(val());
    else if (a === '--onboard') out.onboard = true;
    else throw new Error(`unknown argument ${a}`);
  }
  if (!out.base) throw new Error('--base <url> is required, e.g. --base http://localhost:5080');
  return out;
}

export function scenariosToRun(catalogue, only) {
  const byId = new Map(catalogue.scenarios.map((s) => [s.id, s]));
  const want = new Set();
  const add = (id) => {
    if (want.has(id)) return;
    const s = byId.get(id);
    if (!s) throw new Error(`unknown scenario ${id}`);
    want.add(id);
    for (const st of s.steps) if (REF.test(st.of ?? '')) add(st.of);
  };
  if (only?.length) only.forEach(add);
  else catalogue.scenarios.filter((s) => RUN_SET.has(s.id)).forEach((s) => add(s.id));
  return catalogue.scenarios.filter((s) => want.has(s.id));
}

export function partiesFor(scenarioIds, catalogue) {
  const ids = new Set(scenarioIds);
  const used = new Set();
  for (const s of catalogue.scenarios) {
    if (!ids.has(s.id)) continue;
    for (const st of s.steps) {
      if (st.party) used.add(st.party);
      if (st.employee) used.add(st.employee);
      for (const e of st.employees ?? []) used.add(e);
    }
  }
  return Object.keys(catalogue.parties).filter((p) => used.has(p));
}

// The file written for a scenario: null for one outside CAPTURE_SET (S-11 runs but gets no file).
export function outputFor(scnId, { teas1, outputs }) {
  if (!CAPTURE_SET.includes(scnId)) return null;
  const file = { scenario: scnId, teas1, outputs };
  if (scnId === 'S-17') {
    file.notes = ["ภ.ง.ด.54 / ภ.พ.36 lines come from S-11 run in TEAS 1's forced in-full mode; Task 10 owns the deduct-mode delta"];
  }
  return file;
}

export const stableJson = (v) => `${JSON.stringify(sortKeys(v), null, 2)}\n`;
function sortKeys(v) {
  if (Array.isArray(v)) return v.map(sortKeys);
  if (v && typeof v === 'object') return Object.fromEntries(Object.keys(v).sort().map((k) => [k, sortKeys(v[k])]));
  return v;
}

// normalize() (the plan's code) only matches a WHOLE string. prepare() first turns ISO datetimes into their date and
// rewrites doc numbers embedded in longer strings (journal descriptions), then normalize() does the rest.
const DATETIME = /^(\d{4}-\d{2}-\d{2})T\d{2}:\d{2}[\d:.]*(?:Z|[+-]\d{2}:\d{2})?$/;
const EMBEDDED_DOCNO = /\b\d{2}-\d{4}-[A-Z]{2,5}(?:-[A-Z0-9]+)*-\d{4,6}\b/g;
// DateTimeOffset values come back UTC: take the Asia/Bangkok calendar date (UTC+7, no DST).
const bangkokDate = (v) => new Date(Date.parse(v) + 7 * 3600e3).toISOString().slice(0, 10);
export function prepare(value, ctx) {
  if (Array.isArray(value)) return value.map((x) => prepare(x, ctx));
  if (value && typeof value === 'object') return Object.fromEntries(Object.entries(value).map(([k, v]) => [k, prepare(v, ctx)]));
  if (typeof value !== 'string') return value;
  const dt = value.match(DATETIME);
  if (dt) return /(?:Z|[+-]\d{2}:\d{2})$/.test(value) ? bangkokDate(value) : dt[1];
  return value.replace(EMBEDDED_DOCNO, (m) => normalize(m, ctx));
}
const norm = (value, ctx) => normalize(prepare(value, ctx), ctx);

// ---- live run --------------------------------------------------------------------------------------------------
const bangkokToday = () => new Date().toLocaleDateString('en-CA', { timeZone: 'Asia/Bangkok' });
const need = (name) => {
  const v = process.env[name];
  if (!v) throw new Error(`environment variable ${name} is not set`);
  return v;
};
const list = (r) => (Array.isArray(r) ? r : (r?.items ?? []));
const call = (client, entry, params, body, query) => {
  const { method, path } = route(entry, params, query);
  return client.call(method, path, body);
};

async function onboard(base) {
  const user = need('TEAS1_ADMIN_USER');
  const password = need('TEAS1_ADMIN_PASSWORD');
  const probe = createClient(base);
  const status = await call(probe, E.setupStatus);
  if (!status?.needs_setup) throw new Error('--onboard: this TEAS 1 already has users (needs_setup is false); use a fresh database');
  await call(probe, E.bootstrapAdmin, {}, {
    username: user, password,
    email: null, fullName: 'Golden capture admin',
  });
  const token = await login(base, user, password);
  const admin = createClient(base, token);
  await call(admin, E.instanceKeys, {}, { mfaAesKeyBase64: randomBytes(32).toString('base64'), jwtAccessTokenMinutes: 60 });
}

// address -> Province / PostalCode (the company validator needs both). unverified against a live validator.
function addressParts(address) {
  const postal = address.match(/(\d{5})\s*$/)?.[1] ?? null;
  const province = /กรุงเทพ/.test(address) ? 'กรุงเทพมหานคร' : (address.match(/จังหวัด\s*(\S+)/)?.[1] ?? null);
  return { province, postal };
}

async function createCompany(client, c, runDate) {
  const { province, postal } = addressParts(c.address ?? '');
  const res = await call(client, E.companyCreate, {}, {
    taxId: c.taxId, nameTh: c.legalNameTh, nameEn: c.legalNameEn ?? null, legalEntityType: 'LimitedCompany',
    registrationDate: null, vatRegistered: c.vatRegistered,
    vatRegisterDate: c.vatRegistered ? `${runDate.slice(0, 4)}-01-01` : null,
    fiscalYearStartMonth: c.fiscalYearStartMonth ?? 1, addressTh: c.address ?? null, subDistrict: null, district: null,
    province, postalCode: postal, phone: c.phone ?? null, email: c.email ?? null,
    paidUpCapital: c.paidUpCapital ? Number(c.paidUpCapital) : null, vatRate: 0.07, pnd30SubmissionMode: 'manual',
  });
  return idOf(res, 'id') /* MasterEndpoints.cs:125: no body, id from Location */;
}

const TITLES = ['นางสาว', 'นาง', 'นาย'];
async function createParty(client, pid, def, runDate) {
  const taxId = def.taxId ?? null;
  const type = def.type === 'individual' ? 'Individual' : 'Corporate';
  if (def.kind === 'employee') {
    const title = TITLES.find((t) => def.name.startsWith(t)) ?? null;
    const [first, ...rest] = (title ? def.name.slice(title.length) : def.name).trim().split(/\s+/);
    const res = await call(client, E.employeeCreate, {}, {
      employeeCode: pid, titleTh: title, firstNameTh: first, lastNameTh: rest.join(' ') || first,
      titleEn: null, firstNameEn: null, lastNameEn: null, nationalId: taxId, taxId, address: null,
      hireDate: dayOfMonth(runDate, def.hiredDay ?? 1), terminationDate: null, baseSalary: Number(def.monthlySalary),
      bankName: null, bankAccountNo: null, bankAccountName: null, ssoApplicable: true, ssoNumber: null,
      maritalStatus: def.maritalStatus ?? 'SINGLE', spouseHasIncome: false, childrenCount: def.childrenCount ?? 0,
    });
    return { ...def, id: idOf(res, 'id') /* EmployeeEndpoints.cs:36: no body, id from Location */ };
  }
  const common = {
    nameTh: def.name, nameEn: null, taxId, branchCode: taxId && !def.foreign && type === 'Corporate' ? '00000' : null,
    branchName: null, contactPerson: null, phone: null, email: null, paymentTermDays: 30, defaultCurrency: 'THB',
  };
  if (def.kind === 'vendor' || def.kind === 'customer-vendor') {
    const res = await call(client, E.vendorCreate, {}, {
      ...common, vendorCode: pid, vendorType: type, vatRegistered: def.foreign ? true : Boolean(def.vatRegistered),
      address: null, defaultWhtTypeCode: null, isForeign: Boolean(def.foreign), hasThaiVatDReg: false,
      countryCode: def.foreign ? (def.country ?? null) : null,
    });
    return { ...def, id: idOf(res, 'id') /* MasterEndpoints.cs:66: no body, id from Location */ };
  }
  const res = await call(client, E.customerCreate, {}, {
    ...common, customerCode: pid, customerType: type, vatRegistered: Boolean(def.vatRegistered),
    billingAddress: null, creditLimit: 0,
  });
  return { ...def, id: idOf(res, 'customer_id') /* CustomerEndpoints.cs:30 */ };
}

const DOC_GET = {
  'tax-invoice': E.tiGet, 'credit-note': E.cnGet, receipt: E.rcGet, 'billing-note': E.bnGet,
  'vendor-invoice': E.viGet, 'payment-voucher': E.pvGet,
};
const FILING = new Set(['pnd30', 'pnd3', 'pnd53', 'pnd54', 'pp36']);

// Collects one `capture` item of a scenario. Returns { value, pdfs: { <form>: Buffer } }. unverified: every response shape.
async function capture(item, scn, results, client, ctx) {
  const docIds = results.flatMap((r) => r.docIds ?? []);
  const period = periodOf(ctx.runDate);
  const get = (entry, params, query) => call(client, entry, params, undefined, query);
  if (item === 'journal') {
    const ids = new Set(docIds.filter((d) => d.journalId).map((d) => d.journalId));
    for (const d of docIds.filter((x) => x.docNo)) {
      const found = await get(E.journalList, {}, { search: d.docNo, pageSize: 200 });
      for (const j of list(found)) {
        const id = j.journalEntryId ?? j.journalId ?? j.id;
        if (id != null && JSON.stringify(j).includes(d.docNo)) ids.add(id);
      }
    }
    const out = [];
    for (const id of ids) out.push(await get(E.journalGet, { id }));
    return { value: out };
  }
  if (item === 'output-vat-register') return { value: await get(E.outputVatRegister, {}, { period }) };
  if (item === 'input-vat-register') return { value: await get(E.inputVatRegister, {}, { period }) };
  if (item === 'wht-receivable-register') {
    return { value: await get(E.whtReceivableRegister, {}, { fromDate: dayOfMonth(ctx.runDate, 1), toDate: ctx.runDate }) };
  }
  if (item === 'document-totals') {
    const out = [];
    for (const d of docIds.filter((x) => DOC_GET[x.kind])) out.push({ kind: d.kind, ...(await get(DOC_GET[d.kind], { id: d.id })) });
    return { value: out };
  }
  if (item === 'wht-certificate') {
    const out = [];
    const pdfs = {};
    for (const d of docIds.filter((x) => x.whtCertificateId)) {
      out.push(await get(E.whtCertGet, { id: d.whtCertificateId }));
      pdfs[`wht-certificate${out.length > 1 ? `-${out.length}` : ''}`] = await client.getBytes(route(E.whtCertPdf, { id: d.whtCertificateId }).path);
    }
    return { value: out, pdfs }; // an empty array records "no certificate issued"
  }
  if (FILING.has(item)) {
    const step = results.find((r) => r.previews?.[item]);
    const r = step ?? await ops['preview-filings'](client, { forms: [item] }, ctx);
    return { value: r.previews[item], pdfs: { [item]: r.pdfs[item] } };
  }
  if (item === 'pnd1' || item === 'sso') {
    const run = docIds.find((d) => d.kind === 'payroll-run');
    if (!run) throw new Error(`${scn.id}: capture "${item}" needs a payroll run`);
    if (item === 'sso') return { value: await get(E.ssoSchedule, { id: run.id }) };
    // no JSON ภ.ง.ด.1 preview in TEAS 1: the run detail carries each payslip's PIT (endpoints.mjs pnd1Preview)
    const pdfs = { pnd1: await client.getBytes(route(E.pnd1Pdf, { id: run.id }).path) };
    for (const [pid, p] of Object.entries(ctx.partiesByCompany[scn.company])) {
      if (p.kind === 'employee') pdfs[`payslip-${pid}`] = await client.getBytes(route(E.payslipPdf, { id: run.id, employeeId: p.id }).path);
    }
    return { value: await get(E.payrollGet, { id: run.id }), pdfs };
  }
  throw new Error(`${scn.id}: capture "${item}" is not supported by this tool`);
}

export async function main(argv) {
  const args = parseArgs(argv);
  // loadEnvFile never overrides a variable already set in the shell (checked on Node 24); keys and values are never logged.
  const envFile = join(dirname(fileURLToPath(import.meta.url)), '.env.local');
  if (existsSync(envFile)) process.loadEnvFile(envFile);
  const user = need('TEAS1_ADMIN_USER'); // fail before any HTTP call
  const password = need('TEAS1_ADMIN_PASSWORD');
  if (args.onboard) await onboard(args.base);
  const catalogue = JSON.parse(readFileSync(join(ROOT, 'fixtures', 'golden', 'scenarios.json'), 'utf8'));
  const companies = JSON.parse(readFileSync(join(ROOT, catalogue.companies), 'utf8')).companies;
  const todo = scenariosToRun(catalogue, args.only);

  const adminToken = await login(args.base, user, password);
  const client = createClient(args.base, adminToken);
  const info = await call(client, E.systemInfo);
  const teas1 = { version: info?.version ?? null, commit: TEAS1_COMMIT };
  const runDate = bangkokToday();

  // companies the scenarios use, then a company-scoped token each
  const tokens = {};
  const partiesByCompany = {};
  for (const key of [...new Set(todo.map((s) => s.company))]) {
    const def = companies.find((c) => c.key === key);
    if (!def) throw new Error(`companies file has no company "${key}"`);
    client.setToken(adminToken);
    const companyId = await createCompany(client, def, runDate);
    const sw = await call(client, E.switchCompany, { companyId });
    tokens[key] = sw?.access_token;
    if (!tokens[key]) throw new Error(`switch-company returned no access_token for ${key}`);
    client.setToken(tokens[key]);
    partiesByCompany[key] = {};
    for (const pid of partiesFor(todo.filter((s) => s.company === key).map((s) => s.id), catalogue)) {
      partiesByCompany[key][pid] = await createParty(client, pid, catalogue.parties[pid], runDate);
    }
  }

  const ctx = { runDate, partiesByCompany, results: {}, current: null, cache: {} };
  const written = [];
  for (const scn of todo) {
    client.setToken(tokens[scn.company]);
    ctx.current = { scenarioId: scn.id, company: scn.company, stepResults: [] };
    for (const step of scn.steps) {
      if (!ops[step.op]) throw new Error(`${scn.id}: op "${step.op}" is not implemented`);
      ctx.current.stepResults.push(await ops[step.op](client, step, ctx));
    }
    ctx.results[scn.id] = ctx.current.stepResults;
    if (!CAPTURE_SET.includes(scn.id)) continue; // S-11 runs for S-17's totals and gets no file
    const outputs = {};
    const pdfs = {};
    const nctx = { runDate, series: new Map() }; // placeholders restart in each file
    for (const item of scn.capture ?? []) {
      const c = await capture(item, scn, ctx.current.stepResults, client, ctx);
      outputs[item] = norm(c.value, nctx);
      Object.assign(pdfs, c.pdfs ?? {});
    }
    const file = outputFor(scn.id, { teas1, outputs });
    mkdirSync(join(args.out, 'pdf'), { recursive: true });
    writeFileSync(join(args.out, `${scn.id}.json`), stableJson(file));
    for (const [form, buf] of Object.entries(pdfs)) writeFileSync(join(args.out, 'pdf', `${scn.id}-${form}.pdf`), buf);
    written.push(scn.id);
  }
  console.log(`captured ${written.length} scenario(s): ${written.join(', ') || '(none)'}`);
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  main(process.argv.slice(2)).catch((e) => {
    console.error(`golden-capture: ${e.message}`);
    process.exit(1);
  });
}
