import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, expectTypeOf, it } from 'vitest';
import en from '@/messages/en.json';
import th from '@/messages/th.json';
import { DESCRIPTORS } from '@/descriptors';
import * as docTypesOld from '@/domain/doc-types';
import type * as typesOld from '@/domain/types';
import type { RecordKind, RecordRow } from '@/domain/records';
import { endpoints } from '@/lib/api/endpoints';
import { handlers } from '@/mocks/handlers';
import { approvalsView, updateApprovalRule } from '@/mocks/engine/approval';
import { allocateNumber } from '@/mocks/engine/numbering';
import { onboard } from '@/mocks/engine/auth';
import { convert } from '@/mocks/engine/commands';
import { USER } from '@/mocks/fixtures/documents';
import { setSettings } from '@/mocks/settings';
import { buildSeedState, loadState, resetState } from '@/mocks/store';
import { testServer } from '@/mocks/test-server';
import { LEDGER_ERROR_CODES } from './ledger';
import { ERROR_CODES, PERMISSION_CODES } from './platform';
import * as documents from './documents';
import { CONTRACT_VERSION, DOCUMENTS_ERROR_CODES, DOC_TYPES, ROUTES, isTypeAvailable } from './documents';
import type { Attachment, BankAccountRow, CustomerRow, Doc, ExecuteCorrectionBody, IssueBody, ItemRow, VendorRow, WireRecordKind } from './documents';

// SP4.2 D0 (docs/specs/SP4.2-masters-documents.md section 5 and task D0): the documents contract and the mock agree, in both directions.
const key = (method: string, path: string) => `${method.toUpperCase()} ${path.replace(/^.*\/bff\/v1/, '').replace(/[:{][^/}]+}?/g, '{}')}`;
/** The paths the documents module owns on the mock (a handler under one of these needs a ROUTES entry). */
const SCOPE = [/^\/records\//, /^\/parties$/, /^\/items$/, /^\/search$/, /^\/finance\/bank-gl-accounts$/, /^\/docs(\/|$)/, /^\/corrections$/, /^\/settings\/(numbering|approvals|templates)(\/|$)/, /^\/public\//];
/** Mock surface that is not documents' (it keeps its own module's freeze): a literal document type (FA / DP / PR commands), SP4.10's review, a record kind with no route yet. */
const NOT_DOCUMENTS = [/^\/docs\/[A-Z]+\//, /\/agent-review$/, /^\/records\/(employee|schedule|settlement)\b/];
const handlerKeys = handlers.flatMap((h) => { const i = (h as unknown as { info: { method: unknown; path: unknown } }).info; return typeof i.method === 'string' && typeof i.path === 'string' ? [{ method: i.method.toUpperCase(), path: String(i.path).replace(/^.*\/bff\/v1/, '') }] : []; });
const answers = (pattern: string, path: string) => new RegExp(`^${pattern.replace(/:[^/]+/g, '[^/]+')}$`).test(path.replace(/\{[^}]+\}/g, 'x1'));

beforeAll(() => testServer.listen({ onUnhandledFrame: 'error' }));
afterEach(() => testServer.resetHandlers());
afterAll(() => testServer.close());
beforeEach(() => { localStorage.clear(); resetState(); setSettings({ companyKey: 'vat', role: 'accountant', screenState: 'normal' }); });
const call = async (method: string, path: string, body?: unknown, headers: Record<string, string> = {}) => {
  const r = await fetch(`http://localhost/bff/v1${path}`, { method, headers: { 'content-type': 'application/json', ...headers }, body: body === undefined ? undefined : JSON.stringify(body) });
  return { status: r.status, res: r, json: (await r.clone().json().catch(() => undefined)) as any }; // eslint-disable-line @typescript-eslint/no-explicit-any
};

describe('ROUTES (spec 5.3 rows 1-54)', () => {
  it('is 1.0 with 54 distinct entries', () => {
    expect(CONTRACT_VERSION).toBe('1.0');
    expect(ROUTES).toHaveLength(54);
    expect(new Set(ROUTES.map((r) => key(r.method, r.path))).size).toBe(54);
  });
  it('uses only registered error codes and catalog permissions', () => {
    const known = { ...ERROR_CODES, ...LEDGER_ERROR_CODES, ...DOCUMENTS_ERROR_CODES };
    for (const r of ROUTES) {
      for (const e of r.errors) {
        if (e.endsWith('.*')) expect(Object.keys(known).some((k) => k.startsWith(e.slice(0, -1))), `${r.method} ${r.path}: ${e}`).toBe(true);
        else expect(known, `${r.method} ${r.path}: ${e}`).toHaveProperty([e]);
      }
      const perms = typeof r.permission === 'function' ? [r.permission({ type: 'JV', kind: 'customer' }), r.permission({ type: 'JV', kind: 'item' }), r.permission({ type: 'JV', kind: 'bank-account' })] : r.permission ? [r.permission] : [];
      for (const p of perms) expect(PERMISSION_CODES, `${r.path}: ${p}`).toContain(p);
    }
  });
  it('every ROUTES entry has an MSW handler', () => {
    for (const r of ROUTES) expect(handlerKeys.some((h) => h.method === r.method && answers(h.path, r.path)), `${r.method} ${r.path}`).toBe(true);
  });
  it('every MSW handler under the documents paths has a ROUTES entry (generic {type} / {kind} handlers count once)', () => {
    const routes = new Set(ROUTES.map((r) => key(r.method, r.path)));
    const inScope = handlerKeys.filter((h) => SCOPE.some((re) => re.test(h.path)) && !NOT_DOCUMENTS.some((re) => re.test(h.path)));
    expect(inScope.length).toBeGreaterThan(40);
    expect(inScope.filter((h) => !routes.has(key(h.method, h.path))).map((h) => `${h.method} ${h.path}`)).toEqual([]);
  });
});

describe('ROUTES against the spec 5.3 table (rows 1-54)', () => {
  const spec = readFileSync(join(process.cwd(), '..', 'docs', 'specs', 'SP4.2-masters-documents.md'), 'utf8');
  const section = spec.slice(spec.indexOf('### 5.3 Routes'), spec.indexOf('### 5.4 Error codes'));
  const cells = (line: string) => line.split(/(?<!\\)\|/).slice(1, -1).map((c) => c.trim());
  const rows = section.split('\n').filter((l) => /^\| \d+ \|/.test(l)).map(cells);
  const expected = rows.map((c) => { const m = /^(GET|POST|PUT|DELETE) `([^`]+)`/.exec(c[1])!; return { n: Number(c[0]), method: m[1], path: m[2].split('?')[0], perm: c[3], agent: c[4], ic: c[5], errs: c[7] }; });
  const tokens = (cell: string): string[] => cell.replace(/\([^)]*\)/g, '').split(',').map((t) => t.trim().replace(/`/g, '')).filter((t) => t && t !== '—');
  const has = (err: string, t: string) => (t.endsWith('*') ? err.includes(t.slice(0, -1)) : t === err || err.endsWith(`.${t}`));
  it('has one ROUTES entry per spec row, in the spec order', () => {
    expect(expected).toHaveLength(54);
    expect(ROUTES.map((r) => `${r.method} ${r.path}`)).toEqual(expected.map((e) => `${e.method} ${e.path}`));
  });
  it.each(expected.map((e, i) => [`${e.n} ${e.method} ${e.path}`, e, i] as const))('row %s: permission, agent, idempotency, concurrency, errors', (_n, e, i) => {
    const r = ROUTES[i];
    const p = r.permission;
    const P = /^P\((\w+)\)/.exec(e.perm), K = /^kind (read|manage)/.exec(e.perm), C = /^`([a-z.]+)`$/.exec(e.perm);
    if (P) expect(typeof p === 'function' ? p({ type: 'JV' }) : p).toBe(`doc.JV.${P[1]}`);
    else if (K) expect(typeof p === 'function' ? ['customer', 'vendor', 'item', 'bank-account'].map((kind) => p({ kind })) : p).toEqual([`party.${K[1]}`, `party.${K[1]}`, `item.${K[1]}`, `bank.${K[1]}`]);
    else if (C) expect(p).toBe(C[1]);
    else { expect(p, 'no single catalog permission: a rule in words').toBeUndefined(); expect(r.rule).toBeTruthy(); }
    expect(r.auth).toBe(e.n === 52 ? 'public' : 'session');
    expect(r.agent).toBe(e.agent.startsWith('yes'));
    const [idem, conc] = e.ic.split(' / ').map((x) => x.trim().split(' ')[0]);
    expect(r.idempotency).toBe(idem === 'required' ? 'required' : 'none');
    expect(r.concurrency).toBe(conc === 'version-body' || conc === 'version-query' ? conc : 'none');
    const want = tokens(e.errs);
    for (const t of want.filter((x) => !/ /.test(x) && !x.startsWith('+'))) expect(r.errors.some((err) => has(err, t)), `${t} is missing from the route`).toBe(true);
    if (!/codes|hooks|refusals|route \d+/.test(e.errs)) for (const err of r.errors) expect(want.some((t) => has(err, t)), `${err} is not in the spec row`).toBe(true);
  });
});

describe('the registry of documents error codes (spec 5.4)', () => {
  it('registers the 81 documents-owned codes with the statuses it gives, none twice', () => {
    expect(Object.keys(DOCUMENTS_ERROR_CODES)).toHaveLength(81);
    expect(DOCUMENTS_ERROR_CODES).toMatchObject({ 'doc.confirmation_required': 422, 'doc.version_conflict': 409, 'approval.self_not_allowed': 403, 'numbering.allocation_ambiguous': 409, 'numbering.allocation_collision': 409, 'record.in_use': 409, 'attachment.too_large': 422 });
    for (const c of Object.keys(DOCUMENTS_ERROR_CODES)) { expect(ERROR_CODES, c).not.toHaveProperty([c]); expect(LEDGER_ERROR_CODES, c).not.toHaveProperty([c]); }
    expect(DOCUMENTS_ERROR_CODES).not.toHaveProperty(['attachment.storage_full']); // retired with the mock (-> storage.full)
    expect(DOCUMENTS_ERROR_CODES).not.toHaveProperty(['doc.id_exists']);
  });
  it('the mock throws every registered code with the registered status (a drift in either fails here)', () => {
    const walk = (d: string): string[] => readdirSync(d, { withFileTypes: true }).flatMap((e) => (e.isDirectory() ? walk(join(d, e.name)) : /\.ts$/.test(e.name) && !/\.test\.ts$/.test(e.name) ? [join(d, e.name)] : []));
    const src = walk(join(process.cwd(), 'src', 'mocks')).map((f) => readFileSync(f, 'utf8')).join('\n');
    const seen: Record<string, Set<number>> = {};
    for (const m of src.matchAll(/(?:MockError|fail|problem)\((\d{3}),\s*'([a-z_]+\.[a-z_]+)'/g)) (seen[m[2]] ??= new Set()).add(Number(m[1]));
    const drift = Object.entries(DOCUMENTS_ERROR_CODES).flatMap(([c, status]) => (seen[c] && ![...seen[c]].every((s) => s === status) ? [`${c}: registry ${status}, mock ${[...seen[c]].join('/')}`] : []));
    expect(drift).toEqual([]);
  });
  it('doc.confirmation_required has a Thai and an English title', () => {
    expect((th.errorCodes as Record<string, string>).doc_confirmation_required).toBeTruthy();
    expect((en.errorCodes as Record<string, string>).doc_confirmation_required).toBeTruthy();
  });
});

describe('moved verbatim: the old import paths keep working', () => {
  it('doc-types and descriptors re-export the contract values (same objects)', () => {
    for (const k of ['LIVE', 'DOC_TYPES', 'carriesBalance', 'CLASS', 'isTypeAvailable', 'CONVERSIONS', 'SETTLES', 'GROUPS', 'MARKS', 'convertTargets', 'CLOSEABLE', 'ADJUSTS', 'CREDIT_NOTES'] as const) {
      expect((documents as Record<string, unknown>)[k], k).toBeDefined();
      expect(docTypesOld[k], k).toBe((documents as Record<string, unknown>)[k]);
    }
    expect(docTypesOld.REASON_CODES).toBeDefined(); // stays in domain/doc-types (carried item 30)
    expect((documents as Record<string, unknown>).REASON_CODES).toBeUndefined();
  });
  it('descriptors and DOC_TYPES agree; IV stays non-vat-only (D-F23)', () => {
    expect(DOC_TYPES.IV.vat).toBe('non-vat-only');
    expect(isTypeAvailable('IV', true)).toBe(false);
    for (const d of Object.values(DESCRIPTORS)) { expect(d.correctionClass, d.type).toBe(DOC_TYPES[d.type].class); expect(d.vat, d.type).toBe(DOC_TYPES[d.type].vat); }
  });
  it('the old type modules name the same types', () => {
    expectTypeOf<typesOld.Doc>().toEqualTypeOf<Doc>();
    expectTypeOf<typesOld.Attachment>().toEqualTypeOf<Attachment>();
    expectTypeOf<Attachment>().not.toHaveProperty('dataUrl');
    expectTypeOf<Attachment['contentUrl']>().toEqualTypeOf<string>();
  });
  it('the delta types exist (re-sync 2026-12-11)', () => {
    const issue: IssueBody = { version: 1, confirm: [{ code: 'late', reason: 'x' }] };
    const exec: ExecuteCorrectionBody = { planId: 'p', planHash: 'h', confirm: [{ step: 1, code: 'late' }] };
    expectTypeOf<Doc['confirmations']>().toEqualTypeOf<{ code: string; reason?: string; by: typesOld.Actor; at: string; revision: number }[] | undefined>();
    expectTypeOf<Doc['totals']['byTaxCode']>().toEqualTypeOf<{ taxCode: typesOld.TaxCode; rateBp: number; base: string; vat: string }[] | undefined>();
    expect([issue.version, exec.planId]).toEqual([1, 'p']);
  });
  it('typed rows: the record kinds the contract routes are WireRecordKind, RecordKind is not narrowed', () => {
    expectTypeOf<WireRecordKind>().toEqualTypeOf<'customer' | 'vendor' | 'item' | 'bank-account' | 'account'>();
    expectTypeOf<WireRecordKind>().toExtend<RecordKind>();
    expectTypeOf<'employee'>().toExtend<RecordKind>();
    expectTypeOf<CustomerRow>().toExtend<RecordRow>(); // a type alias: assignable to the kit's index signature
    expectTypeOf<VendorRow>().toExtend<CustomerRow>();
    expectTypeOf<ItemRow>().toExtend<RecordRow>();
    expectTypeOf<BankAccountRow>().toExtend<RecordRow>();
    expectTypeOf(endpoints.createRecord<'customer'>).returns.resolves.toEqualTypeOf<CustomerRow>();
    expectTypeOf(endpoints.createRecord<'vendor'>).returns.resolves.toEqualTypeOf<VendorRow>();
    expectTypeOf(endpoints.createRecord<'item'>).returns.resolves.toEqualTypeOf<ItemRow>();
    expectTypeOf(endpoints.createRecord<'bank-account'>).returns.resolves.toEqualTypeOf<BankAccountRow>();
  });
  it('the mock record rows have the typed shape', async () => {
    const c = (await call('GET', '/records/customer?limit=1')).json.items[0] as CustomerRow;
    expect(c).toMatchObject({ id: expect.any(String), version: expect.any(Number), active: expect.any(Boolean), inUse: expect.any(Boolean), code: expect.any(String), paymentTermDays: expect.any(Number) });
    expect(['yes', 'no', 'unknown']).toContain(c.vatStatus);
    const v = (await call('GET', '/records/vendor?limit=1')).json.items[0] as VendorRow;
    expect(v.usualItemIds).toBeInstanceOf(Array);
    expect(typeof v.vatDRegistered).toBe('boolean');
    const i = (await call('GET', '/records/item?limit=1')).json.items[0] as ItemRow;
    expect(['both', 'sales', 'purchase']).toContain(i.usage);
    const b = (await call('GET', '/records/bank-account?limit=1')).json.items[0] as BankAccountRow;
    expect(['bank', 'cash']).toContain(b.kind);
    expect(typeof b.default).toBe('boolean');
  });
});

const partyId = () => loadState().parties.find((p) => p.companyId === 'co-vat' && p.kind === 'customer' && p.vatStatus === 'yes' && p.taxId)!.id;
const tiBody = () => ({ header: { partyId: partyId(), documentDate: '2026-10-14' }, lines: [{ id: 'l1', description: 'ออกแบบ', qty: '1', unit: 'งาน', unitPrice: '1000.00', taxCode: 'S7' }] });
const draft = async () => (await call('POST', '/docs/TI', tiBody())).json as { id: string; version: number };
const issued = async () => { const d = await draft(); return (await call('POST', `/docs/TI/${d.id}/issue`, { version: d.version })).json as { id: string; version: number; header: Record<string, unknown> };  };
const dataUrl = (mime: string, bytes: number) => `data:${mime};base64,${btoa('x'.repeat(bytes))}`;
const att = (over: Record<string, unknown> = {}) => ({ category: 'customer_po', name: 'po.pdf', mime: 'application/pdf', dataUrl: dataUrl('application/pdf', 100), ...over });

describe('attachments (Q-D1): a download link, never the bytes in a list', () => {
  it('a list item has contentUrl and no dataUrl; the add answer has none either', async () => {
    const d = await draft();
    const added = await call('POST', `/docs/TI/${d.id}/attachments`, att());
    expect(added.status).toBe(201);
    expect(added.json).not.toHaveProperty('dataUrl');
    const list = (await call('GET', `/docs/TI/${d.id}/attachments`)).json as Attachment[];
    expect(list).toHaveLength(1);
    expect(list[0]).not.toHaveProperty('dataUrl');
    expect(list[0].contentUrl).toBe(`/docs/TI/${d.id}/attachments/${list[0].id}/content`);
  });
  it('the content route returns the uploaded bytes with the stored MIME', async () => {
    const d = await draft();
    const a = (await call('POST', `/docs/TI/${d.id}/attachments`, att())).json as Attachment;
    const r = await call('GET', `/docs/TI/${d.id}/attachments/${a.id}/content`);
    expect(r.status).toBe(200);
    expect(r.res.headers.get('content-type')).toBe('application/pdf');
    expect(await r.res.text()).toBe('x'.repeat(100));
  });
  it('the content route is the document\'s read right, 404 attachment.not_found for another document\'s file', async () => {
    const d = await draft(), e = await draft();
    const a = (await call('POST', `/docs/TI/${d.id}/attachments`, att())).json as Attachment;
    expect((await call('GET', `/docs/TI/${e.id}/attachments/${a.id}/content`)).json.code).toBe('attachment.not_found');
    setSettings({ role: 'admin' }); // no document permissions at all
    expect((await call('GET', `/docs/TI/${d.id}/attachments/${a.id}/content`)).status).toBe(403);
  });
  it('removing from an issued document keeps it out of the list while its content route still answers (D-04-1)', async () => {
    const i = await issued();
    const a = (await call('POST', `/docs/TI/${i.id}/attachments`, att({ name: 'สลิป.pdf', category: 'transfer_slip' }))).json as Attachment;
    expect((await call('DELETE', `/docs/TI/${i.id}/attachments/${a.id}`)).status).toBe(204);
    expect((await call('GET', `/docs/TI/${i.id}/attachments`)).json).toEqual([]);
    const kept = loadState().attachments.find((x) => x.id === a.id);
    expect(kept?.removedAt).toBeTruthy(); // the record stays with removedAt
    const r = await call('GET', `/docs/TI/${i.id}/attachments/${a.id}/content`);
    expect([r.status, await r.res.text()]).toEqual([200, 'x'.repeat(100)]);
    expect((await call('DELETE', `/docs/TI/${i.id}/attachments/${a.id}`)).json.code).toBe('attachment.not_found'); // already removed
  });
  it('a draft\'s file is really deleted, the content route then 404s', async () => {
    const d = await draft();
    const a = (await call('POST', `/docs/TI/${d.id}/attachments`, att())).json as Attachment;
    expect((await call('DELETE', `/docs/TI/${d.id}/attachments/${a.id}`)).status).toBe(204);
    expect(loadState().attachments.some((x) => x.id === a.id)).toBe(false);
    expect((await call('GET', `/docs/TI/${d.id}/attachments/${a.id}/content`)).status).toBe(404);
  });
});

describe('numbering: the allocate-time refusals carry their own codes (D-F12)', () => {
  const CO = 'co-vat';
  /** A world where QT has no numbers at all (its documents, links and series removed). */
  const cleared = () => {
    const st = buildSeedState();
    const ids = new Set(st.docs.filter((d) => d.companyId === CO && d.type === 'QT').map((d) => d.id));
    st.docs = st.docs.filter((d) => !ids.has(d.id)); st.links = st.links.filter((l) => !ids.has(l.from) && !ids.has(l.to));
    st.activity = st.activity.filter((a) => !ids.has(a.docId)); st.revisions = st.revisions.filter((r) => !ids.has(r.docId)); st.journals = st.journals.filter((j) => !ids.has(j.docId));
    for (const k of Object.keys(st.series)) if (k.startsWith(`${CO}|QT|`)) delete st.series[k];
    for (const k of Object.keys(st.seriesFormats ?? {})) if (k.startsWith(`${CO}|QT|`)) delete st.seriesFormats![k];
    return st;
  };
  const refusal = (f: () => unknown) => { try { f(); } catch (e) { return e as { status: number; code: string }; } return undefined; };
  it('a number that would not parse back to its own key is 409 numbering.allocation_ambiguous, nothing written', () => {
    const st = cleared();
    st.seriesFormats = { 'co-vat|QT|2026': 'QT{YYYY}{####}', 'co-vat|QT|2026-10': 'QT{YYYY}{MM}{####}' };
    st.series['co-vat|QT|2026'] = 100000; // the yearly counter's next number QT2026100001 is also the first of the monthly key 2026-10
    const before = JSON.stringify([st.series, st.seriesFormats]);
    expect(refusal(() => allocateNumber(st, CO, 'QT', '2026-09-12'))).toMatchObject({ status: 409, code: 'numbering.allocation_ambiguous' });
    expect(JSON.stringify([st.series, st.seriesFormats])).toBe(before);
  });
  it('a number another document of the type holds is 409 numbering.allocation_collision, nothing written', () => {
    const st = cleared();
    const first = allocateNumber(st, CO, 'QT', '2026-10-14');
    st.docs.push({ ...st.docs[0], id: 'held', companyId: CO, type: 'QT', number: first } as never); // a document holds the number the counter will give next
    st.series['co-vat|QT|2026-10'] = 0;
    const before = JSON.stringify(st.series);
    expect(refusal(() => allocateNumber(st, CO, 'QT', '2026-10-14'))).toMatchObject({ status: 409, code: 'numbering.allocation_collision' });
    expect(JSON.stringify(st.series)).toBe(before);
  });
  it('the save-time refusals keep their codes (422 numbering.ambiguous / numbering.collision)', () => {
    const src = readFileSync(join(process.cwd(), 'src', 'mocks', 'engine', 'numbering.ts'), 'utf8');
    expect(src).toMatch(/MockError\(422, 'numbering\.ambiguous'/);
    expect(src).toMatch(/MockError\(422, 'numbering\.collision'/);
  });
});

describe('IssueBody and the correction body accept confirm; the mock ignores it (no mock type warns yet)', () => {
  it('issue works with and without confirm', async () => {
    const a = await draft(), b = await draft();
    const r1 = await call('POST', `/docs/TI/${a.id}/issue`, { version: a.version });
    const r2 = await call('POST', `/docs/TI/${b.id}/issue`, { version: b.version, confirm: [{ code: 'doc.late_cn', reason: 'เหตุจำเป็น' }] });
    expect([r1.status, r1.json.status, r2.status, r2.json.status]).toEqual([200, 'issued', 200, 'issued']);
    expect(r2.json.confirmations).toBeUndefined(); // ignored: nothing stored
  });
  it('approve-and-issue accepts IssueBody with and without confirm', async () => {
    const claim = { header: { partyId: 'emp-02', documentDate: '2026-10-14' }, lines: [{ id: 'l1', description: 'ค่าแท็กซี่', qty: '1', unit: 'เที่ยว', unitPrice: '180.00', taxCode: 'EX', expenseCategory: 'transport' }] };
    const out: number[] = [];
    for (const confirm of [undefined, [{ code: 'x' }]]) {
      const d = (await call('POST', '/docs/EX', claim)).json as { id: string; version: number };
      const r = await call('POST', `/docs/EX/${d.id}/approve-and-issue`, { version: d.version, ...(confirm ? { confirm } : {}) });
      out.push(r.status);
      expect(r.json.status).toBe('issued');
    }
    expect(out).toEqual([200, 200]);
  });
  it('POST /corrections accepts confirm keyed by step', async () => {
    const i = await issued();
    const plan = (await call('POST', `/docs/TI/${i.id}/correction-plan`, { header: { ...i.header, notes: 'แก้หมายเหตุ' }, lines: (await call('GET', `/docs/TI/${i.id}`)).json.lines })).json as { planId: string; planHash: string; steps: unknown[] };
    expect(plan.steps.length).toBeGreaterThan(0);
    const r = await call('POST', '/corrections', { planId: plan.planId, planHash: plan.planHash, confirm: [{ step: 1, code: 'late', reason: 'x' }] });
    expect(r.status).toBe(200);
    expect(r.json.affected).toHaveLength(1);
  });
});

describe('Q-D2: approval rows for every approvable type the company can use, all off', () => {
  const approvable = [...new Set(PERMISSION_CODES.flatMap((c) => /^doc\.([A-Z]+)\.approve$/.exec(c)?.[1] ?? []))];
  it('the catalog has 16 approvable types', () => { expect(approvable).toHaveLength(16); });
  it.each([['co-vat', true], ['co-nonvat', false]])('%s lists one row per approvable type it can use; new rows are off, the demo EX / PV rules are unchanged', (co, vat) => {
    const st = buildSeedState('accountant');
    const items = approvalsView(st, co).items;
    expect(items.map((r) => r.docType).sort()).toEqual(approvable.filter((t) => isTypeAvailable(t as typesOld.DocType, vat)).sort());
    for (const r of items.filter((x) => !['EX', 'PV'].includes(x.docType))) expect(r, r.docType).toEqual({ docType: r.docType, enabled: false, version: 1 });
    expect(items.find((r) => r.docType === 'EX')!.enabled).toBe(vat);
    expect(items.find((r) => r.docType === 'PV')!.enabled).toBe(vat);
    expect(items.some((r) => r.docType === 'JV')).toBe(true);
  });
  it('a JV rule can be switched on, and the JV then needs approval before issue', async () => {
    setSettings({ role: 'admin' });
    const v = (await call('GET', '/settings/approvals')).json;
    const jv = v.items.find((r: { docType: string }) => r.docType === 'JV');
    expect(jv).toMatchObject({ enabled: false });
    expect((await call('PUT', '/settings/approvals/JV', { enabled: true, version: jv.version })).status).toBe(200);
    setSettings({ role: 'accountant' });
    const accounts = (await call('GET', '/accounting/journal-accounts')).json as { code: string }[];
    const jvBody = { header: { documentDate: '2026-10-14' }, lines: [{ id: 'a', description: 'Dr', qty: '1', unit: 'x', unitPrice: '0.00', taxCode: 'EX', accountCode: accounts[0].code, debit: '100.00', credit: '0.00' }, { id: 'b', description: 'Cr', qty: '1', unit: 'x', unitPrice: '0.00', taxCode: 'EX', accountCode: accounts[1].code, debit: '0.00', credit: '100.00' }] };
    const d = (await call('POST', '/docs/JV', jvBody)).json as { id: string; version: number };
    expect((await call('POST', `/docs/JV/${d.id}/issue`, { version: d.version })).json.code).toBe('approval.required');
  });
  it('a company created from the mock onboarding gets its rows too (all off)', () => {
    const st = buildSeedState('admin');
    onboard(st, USER, { legalNameTh: 'บริษัท ตัวอย่างใหม่ จำกัด', taxId: '0105569056784', branchCode: '00000', address: '1 ถนนทดสอบ กรุงเทพมหานคร 10110', vatRegistered: true, fiscalYearStartMonth: 1, template: 'sme-th', bank: { kind: 'bank', accountName: 'กสิกรไทย กระแสรายวัน', bankName: 'kbank', accountNo: '999-9-99999-9' }, cutoff: '2026-09-30' });
    const items = approvalsView(st, 'co-new').items;
    expect(items.map((r) => r.docType).sort()).toEqual(approvable.filter((t) => isTypeAvailable(t as typesOld.DocType, true)).sort());
    expect(items.every((r) => !r.enabled)).toBe(true);
    expect(updateApprovalRule(st, USER, 'co-new', 'JV', { enabled: true, version: 1 })).toMatchObject({ docType: 'JV', enabled: true });
  });
});

describe('an unavailable type named in a body is 422 with its own code; `doc.type_not_available` is the path {type} only (ruling 2026-12-17)', () => {
  it('converting to a type the company cannot use is 422 doc.conversion_not_allowed', () => {
    const st = buildSeedState('accountant');
    const qt = st.docs.find((d) => d.companyId === 'co-vat' && d.type === 'QT' && d.status === 'issued')!;
    const e = (() => { try { convert(st, qt.id, 'IV', qt.lines.map((l) => ({ sourceLineId: l.id, qty: l.qty })), USER); } catch (x) { return x as { status: number; code: string }; } })(); // IV is non-VAT only
    expect(e).toMatchObject({ status: 422, code: 'doc.conversion_not_allowed' });
  });
  it('every old module re-exports the contract (no duplicate declaration)', () => {
    expectTypeOf<import('@/records/tax-numbering-approvals').NumberingRow>().toEqualTypeOf<documents.NumberingRow>();
    expectTypeOf<import('@/records/tax-numbering-approvals').ApprovalsView>().toEqualTypeOf<documents.ApprovalsView>();
    expectTypeOf<Awaited<ReturnType<typeof import('@/records/auth').authApi.publicPaper>>>().toEqualTypeOf<documents.PublicPaper>();
    expectTypeOf<import('@/domain/records').WireRecordKind>().toEqualTypeOf<WireRecordKind>();
    for (const f of ['records/tax-numbering-approvals.ts', 'records/auth.ts', 'domain/records.ts', 'app/(app)/settings/templates/page.tsx']) {
      expect(readFileSync(join(process.cwd(), 'src', f), 'utf8'), f).not.toMatch(/^(export )?(interface|type) (NumberingScope|NumberingRow|NumberingBody|NumberingPreview|ApprovalRuleRow|ApprovalsView|TemplateRow|TemplatesView|WireRecordKind)\b/m);
    }
  });
});
