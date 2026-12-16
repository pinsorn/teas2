import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it } from 'vitest';
import en from '@/messages/en.json';
import th from '@/messages/th.json';
import type { Actor, DocLine } from '@/domain/types';
import type { RecordRow } from '@/domain/records';
import { handlers } from '@/mocks/handlers';
import { createDraft, issue } from '@/mocks/engine/commands';
import { ROLES, ROLE_FIT } from '@/mocks/engine/posting';
import { chartOfAccounts } from '@/mocks/fixtures/coa';
import { postingRulesFor } from '@/mocks/fixtures/posting-profiles';
import { CONTROL_ROLES as MOCK_CONTROL_ROLES } from '@/mocks/records/posting-rules';
import { controlExit } from '@/mocks/engine/reconcile';
import { createPostingRule, updatePostingRule } from '@/mocks/records/posting-rules';
import { setSettings } from '@/mocks/settings';
import { buildSeedState, resetState } from '@/mocks/store';
import { testServer } from '@/mocks/test-server';
import { ACCOUNTING_ROLES, CONTRACT_VERSION, CONTROL_ROLES, LEDGER_ERROR_CODES, ROUTES, type AccountRow } from './ledger';
import { ERROR_CODES, PERMISSION_CODES } from './platform';

// SP4.1 L0 (docs/specs/SP4.1-ledger.md section 13): the ledger contract and the mock agree, in both directions.
const ME: Actor = { kind: 'user', id: 'u-1', name: 'สมศรี บัญชีดี' };
const CO = 'co-vat';
const key = (method: string, path: string) => `${method.toUpperCase()} ${path.replace(/^.*\/bff\/v1/, '').replace(/[:{][^/}]+}?/g, '{}')}`;
/** The paths the ledger owns on the mock (a handler under one of these needs a ROUTES entry). */
const SCOPE = [/^\/records\/account(\/|$)/, /^\/accounting\/journal-accounts$/, /^\/finance\/postable-accounts$/, /^\/settings\/posting(\/|$)/, /^\/settings\/expense-categories(\/|$)/,
  /^\/settings\/dimensions(\/|$)/, /^\/periods(\/|$)/, /^\/reports\/(trial-balance|general-ledger|general-journal)(\/|$)/, /^\/companies$/];
const handlerKeys = handlers.flatMap((h) => { const i = (h as unknown as { info: { method: unknown; path: unknown } }).info; return typeof i.method === 'string' && typeof i.path === 'string' ? [{ method: i.method.toUpperCase(), path: String(i.path).replace(/^.*\/bff\/v1/, '') }] : []; });
/** Does a handler pattern (`:param` = one segment) answer this concrete path? A route's `{param}` is tried as a sample value. */
const answers = (pattern: string, path: string) => new RegExp(`^${pattern.replace(/:[^/]+/g, '[^/]+')}$`).test(path.replace(/\{[^}]+\}/g, 'x1'));

beforeAll(() => testServer.listen({ onUnhandledFrame: 'error' }));
afterEach(() => testServer.resetHandlers());
afterAll(() => testServer.close());

describe('ROUTES (spec 5.3 rows 1-36; route 35 is three entries)', () => {
  it('is 1.0 with 38 distinct entries', () => {
    expect(CONTRACT_VERSION).toBe('1.0');
    expect(ROUTES).toHaveLength(38);
    expect(new Set(ROUTES.map((r) => key(r.method, r.path))).size).toBe(38);
  });
  it('uses only registered error codes and catalog permissions', () => {
    for (const r of ROUTES) {
      for (const e of r.errors) expect({ ...ERROR_CODES, ...LEDGER_ERROR_CODES }, `${r.method} ${r.path}: ${e}`).toHaveProperty([e]);
      for (const p of typeof r.permission === 'function' ? [r.permission({}), r.permission({ for: 'OB' })] : r.permission ? [r.permission] : []) expect(PERMISSION_CODES, r.path).toContain(p);
    }
  });
  it('registers exactly the 53 ledger-owned codes of spec 5.2 with the statuses it gives (the L-F7 split)', () => {
    expect(Object.keys(LEDGER_ERROR_CODES)).toHaveLength(53);
    expect(LEDGER_ERROR_CODES).toMatchObject({ 'period.year_closed': 422, 'period.year_already_closed': 409, 'ledger.invariant': 500, 'posting.control_in_use': 409, 'filing.locked': 409, 'ledger.account_not_found': 404 });
    for (const c of Object.keys(LEDGER_ERROR_CODES)) expect(ERROR_CODES, `${c} duplicates a platform code`).not.toHaveProperty([c]);
  });
  it('the mock throws every registered ledger code with the registered status (a drift in either fails here)', () => {
    const walk = (d: string): string[] => readdirSync(d, { withFileTypes: true }).flatMap((e) => (e.isDirectory() ? walk(join(d, e.name)) : /\.ts$/.test(e.name) && !/\.test\.ts$/.test(e.name) ? [join(d, e.name)] : []));
    const src = walk(join(process.cwd(), 'src', 'mocks')).map((f) => readFileSync(f, 'utf8')).join('\n');
    const seen: Record<string, Set<number>> = {};
    for (const m of src.matchAll(/(?:MockError|fail|problem)\((\d{3}),\s*'([a-z_]+\.[a-z_]+)'/g)) (seen[m[2]] ??= new Set()).add(Number(m[1]));
    for (const m of src.matchAll(/\bno\('([a-z_]+\.[a-z_]+)'/g)) (seen[m[1]] ??= new Set()).add(409); // accounts.ts `no(code, why)` is a 409
    const drift = Object.entries(LEDGER_ERROR_CODES).flatMap(([c, status]) => (seen[c] && ![...seen[c]].every((s) => s === status) ? [`${c}: registry ${status}, mock ${[...seen[c]].join('/')}`] : []));
    expect(drift).toEqual([]);
  });
  it('every ROUTES entry has an MSW handler', () => {
    for (const r of ROUTES) expect(handlerKeys.some((h) => h.method === r.method && answers(h.path, r.path)), `${r.method} ${r.path}`).toBe(true);
  });
  it('every non-generic MSW handler under the ledger paths has a ROUTES entry', () => {
    const routes = new Set(ROUTES.map((r) => key(r.method, r.path)));
    const inScope = handlerKeys.filter((h) => SCOPE.some((re) => re.test(h.path)) && !h.path.includes(':kind')); // /records/:kind and /reports/:kind are generic (other kinds stay mock, SP4.2 / SP4.9)
    expect(inScope.length).toBeGreaterThan(20);
    expect(inScope.filter((h) => !routes.has(key(h.method, h.path))).map((h) => `${h.method} ${h.path}`)).toEqual([]);
  });
});

describe('ROUTES against the spec 5.3 table (rows 1-36)', () => {
  const spec = readFileSync(join(process.cwd(), '..', 'docs', 'specs', 'SP4.1-ledger.md'), 'utf8');
  const section = spec.slice(spec.indexOf('### 5.3 Routes'), spec.indexOf('### 5.4 Permissions'));
  const cells = (line: string) => line.split(/(?<!\\)\|/).slice(1, -1).map((c) => c.trim());
  const rows = section.split('\n').filter((l) => /^\| \d+ \|/.test(l)).map(cells).filter((c) => Number(c[0]) <= 36);
  const tokens = (cell: string): string[] => {
    const out: string[] = [];
    for (const raw of cell.replace(/\([^)]*\)/g, '').split(',').map((t) => t.trim().replace(/`/g, '')).filter((t) => t && t !== '—')) {
      const parts = raw.split(' / ').map((t) => t.trim());
      out.push(parts[0], ...parts.slice(1).map((t) => `${parts[0].split('.')[0]}.${t}`));
    }
    return out;
  };
  const expected = rows.flatMap((c) => {
    const m = /^(GET|POST|PUT|DELETE) `([^`]+)`/.exec(c[1])!;
    const alt = /\{([a-z-]+(?:\\\|[a-z-]+)+)\}/.exec(m[2]);
    const paths = alt ? alt[1].split('\\|').map((a) => m[2].replace(alt[0], a)) : [m[2].split('?')[0]];
    return paths.map((path) => ({ n: Number(c[0]), method: m[1], path, perm: c[3], agent: c[4], ic: c[5], errs: c[7] }));
  });
  it('has one ROUTES entry per spec row, in the spec order', () => {
    expect(expected).toHaveLength(38);
    expect(ROUTES.map((r) => `${r.method} ${r.path}`)).toEqual(expected.map((e) => `${e.method} ${e.path}`));
  });
  it.each(expected.map((e, i) => [`${e.n} ${e.method} ${e.path}`, e, i] as const))('row %s: permission, agent, idempotency, concurrency, errors', (_n, e, i) => {
    const r = ROUTES[i];
    const codes = [...e.perm.matchAll(/`([a-zA-Z.]+)`/g)].map((m) => m[1]);
    if (e.perm.startsWith('as ')) { // an export row: the permission of the report it exports
      const base = ROUTES.find((x) => x.path === e.path.replace(/\/export$/, ''))!;
      expect(r.permission).toBe(base.permission);
    } else if (codes.length) {
      expect(typeof r.permission === 'function' ? r.permission({}) : r.permission).toBe(codes[0]);
      if (codes.length > 1) expect(typeof r.permission === 'function' ? r.permission({ for: 'OB' }) : undefined).toBe(codes[1]);
    } else { expect(r.permission).toBeUndefined(); const rule = e.perm.includes('signed-in user') ? 'signed-in user' : 'any member'; expect(e.perm).toContain(rule); expect(r.rule).toBe(rule); }
    expect(r.auth).toBe('session');
    expect(r.agent).toBe(e.agent === 'yes');
    const [idem, conc] = e.ic.split(' / ').map((x) => x.trim().split(' ')[0]);
    expect(r.idempotency).toBe(idem === 'required' ? 'required' : 'none');
    expect(r.concurrency).toBe(conc === 'version-body' || conc === 'version-query' ? conc : 'none');
    if (e.errs.startsWith('as ')) return;
    const want = tokens(e.errs);
    for (const err of r.errors) expect(want.some((t) => t === err || err.endsWith(`.${t}`) || (t === 'posting.*' && err.startsWith('posting.'))), `${err} is not in the spec row`).toBe(true);
    for (const t of want) expect(r.errors.some((err) => t === err || err.endsWith(`.${t}`) || (t === 'posting.*' && err.startsWith('posting.'))), `${t} is missing from the route`).toBe(true);
  });
});

describe('D-L1 ก: the CIT accounts and roles', () => {
  const st = () => buildSeedState('accountant');
  const code = (f: () => unknown) => { try { f(); } catch (e) { return (e as { message: string }).message.split(':')[0]; } return undefined; };
  it('a bank-line (inline) line on 1181 or 2155 is refused; 5600 is open in both scopes', () => {
    const s = st();
    for (const c of ['1181', '2155']) { expect(controlExit(s, CO, c, 'inline'), c).toBeTruthy(); expect(controlExit(s, CO, c, 'jv'), c).toBeTruthy(); }
    expect(controlExit(s, CO, '5600', 'jv')).toBeUndefined();
  });
  it.each([['PrepaidCit', '1181'], ['CitPayable', '2155'], ['CitExpense', '5600']])('%s at a non-default level is refused (posting.control_level)', (role, account) => {
    expect(code(() => createPostingRule(st(), ME, CO, { level: 'docType', key: 'TI', role, accountCode: account }))).toBe('posting.control_level');
  });
  it('another role pointed at 1181 or 2155 is refused (posting.control_account)', () => {
    const s = st();
    expect(code(() => createPostingRule(s, ME, CO, { level: 'default', role: 'VatCarryForward', accountCode: '1181' }))).toBe('posting.control_account');
    expect(code(() => createPostingRule(s, ME, CO, { level: 'default', role: 'VatPayable', accountCode: '2155' }))).toBe('posting.control_account');
  });
  it('PrepaidCit / CitPayable cannot be re-pointed to a non-tax account (the JV lock would be bypassed)', () => {
    const s = st();
    const add = (c: string, cls: 'current-asset' | 'current-liability', sub: string, parent: string) => s.accounts.push({ companyId: CO, code: c, nameTh: c, class: cls, subClass: sub, parent, postable: true });
    add('1190', 'current-asset', 'current-asset', '1100'); add('2195', 'current-liability', 'current-liability', '2100');
    expect(code(() => updatePostingRule(s, ME, CO, 'default||PrepaidCit', { accountCode: '1190', version: 1 }))).toBe('posting.class_mismatch');
    expect(code(() => updatePostingRule(s, ME, CO, 'default||CitPayable', { accountCode: '2195', version: 1 }))).toBe('posting.class_mismatch');
    expect(code(() => updatePostingRule(s, ME, CO, 'default||PrepaidCit', { accountCode: '1180', version: 1 }))).toBe('posting.control_account'); // a tax-asset, but 1180 belongs to WhtReceivable
  });
});

describe('roles and the chart (R1, R2)', () => {
  it('ACCOUNTING_ROLES has 39 roles, CONTROL_ROLES 23 of them; the mock imports the same lists', () => {
    expect(ACCOUNTING_ROLES).toHaveLength(39);
    expect(new Set(ACCOUNTING_ROLES).size).toBe(39);
    expect(CONTROL_ROLES).toHaveLength(23);
    for (const r of CONTROL_ROLES) expect(ACCOUNTING_ROLES).toContain(r);
    expect([...CONTROL_ROLES].sort()).toEqual([...MOCK_CONTROL_ROLES].sort());
    expect([...ROLES]).toEqual([...ACCOUNTING_ROLES]); // ROLES drives the role select of the posting page: the order is behaviour
    expect(Object.keys(ROLE_FIT).sort()).toEqual([...ACCOUNTING_ROLES].sort()); // the Record type enforces it; this is the runtime twin
    expect(ACCOUNTING_ROLES.slice(0, 34).join(',')).toBe('AR,AP,Revenue,SalesDiscount,SalesReturn,OutputVat,InputVat,InputVatUnclaimed,WhtReceivable,WhtPayable,WhtExpense,Pnd36VatPayable,Cash,CustomerDeposit,VendorPrepayment,Expense,FixedAsset,AccumulatedDepreciation,DepreciationExpense,DisposalGainLoss,SalaryExpense,SsoExpense,PitPayable,SsoPayable,SalaryPayable,EmployeePayable,PayrollDeductionPayable,BankFee,RoundingDifference,SmallWriteOff,RetainedEarnings,OpeningBalanceEquity,VatPayable,VatCarryForward');
    expect(ACCOUNTING_ROLES.slice(34)).toEqual(['PrepaidCit', 'CitPayable', 'CitExpense', 'VatPaymentRounding', 'BonusExpense']);
    for (const r of ['PrepaidCit', 'CitPayable', 'CitExpense']) expect(CONTROL_ROLES).toContain(r);
    for (const r of ['VatPaymentRounding', 'BonusExpense']) expect(CONTROL_ROLES).not.toContain(r);
  });
  it('chartOfAccounts() has 69 rows (8 headers + 61 postable) and postingRulesFor(c, {}) 54 rules (37 keyless defaults)', () => {
    expect(chartOfAccounts()).toHaveLength(69);
    const rules = postingRulesFor('c', {});
    expect(rules).toHaveLength(54);
    expect(rules.filter((r) => r.level === 'default' && r.key === undefined)).toHaveLength(37);
  });
  it('the new accounts and the five keyless defaults are as spec 4.4a says; 5600 is unchanged', () => {
    const by = (c: string) => chartOfAccounts().find((a) => a.code === c)!;
    expect(by('1181')).toMatchObject({ subClass: 'tax-asset', parent: '1100', class: 'current-asset', controlRole: 'PrepaidCit', dbdLine: 'bs-current-tax-asset', postable: true });
    expect(by('2155')).toMatchObject({ subClass: 'tax-liability', parent: '2100', class: 'current-liability', controlRole: 'CitPayable', dbdLine: 'bs-income-tax-payable', postable: true });
    expect(by('5420')).toMatchObject({ subClass: 'payroll-expense', parent: '5000', dbdLine: by('5400').dbdLine, pnd50Box: by('5400').pnd50Box });
    expect(by('1181').pnd50Box).toBeUndefined();
    expect(by('2155').pnd50Box).toBeUndefined();
    expect(by('5600').controlRole).toBeUndefined();
    expect(by('5600')).toMatchObject({ class: 'income-tax', subClass: 'expense' });
    const dflt = (role: string) => postingRulesFor('c', {}).find((r) => r.level === 'default' && r.key === undefined && r.role === role)?.accountCode;
    expect(['PrepaidCit', 'CitPayable', 'CitExpense', 'VatPaymentRounding', 'BonusExpense'].map(dflt)).toEqual(['1181', '2155', '5600', '4200', '5420']);
  });
  it('every seeded rule passes the role table, including the five new roles', () => {
    const st = buildSeedState('accountant');
    expect(st.accounts.filter((a) => a.companyId === CO)).toHaveLength(69);
    for (const r of st.postingRules.filter((x) => x.companyId === CO)) expect(ROLE_FIT[r.role].ok(st.accounts.find((a) => a.companyId === CO && a.code === r.accountCode)!), `${r.role} -> ${r.accountCode}`).toBe(true);
  });
});

describe('a JV and the CIT accounts (D-L1 ก: the system posts 1181 / 2155; 5600 stays the approved JV path until SP4.8)', () => {
  const L = (code: string, debit: string, credit: string, n: number): DocLine => ({ id: `l-${n}`, description: code, qty: '1', unit: '', unitPrice: '0.00', taxCode: 'EX', accountCode: code, debit, credit });
  const post = (st: ReturnType<typeof buildSeedState>, code: string, n: number) => {
    const d = createDraft(st, CO, 'JV', { header: { documentDate: '2026-10-10' }, lines: [L(code, '10.00', '0.00', n), L('2120', '0.00', '10.00', n + 1)] }, ME, `ledger-l0-${n}`);
    return issue(st, d.id, d.version, ME);
  };
  it.each([['1181', 1], ['2155', 3]])('a JV line on %s is refused with the owner text', (code, n) => {
    const st = buildSeedState('accountant');
    expect(() => post(st, code, n)).toThrowError(/ledger\.control_account.*บัญชีควบคุมภาษี/);
  });
  it('a JV line on 5600 still posts', () => {
    const st = buildSeedState('accountant');
    expect(post(st, '5600', 5)).toBeTruthy();
  });
});

describe('posting.control_in_use (spec 7)', () => {
  it('the exit says the binding is permanent and names what stays free; it no longer sends the user to a JV', () => {
    const st = buildSeedState('accountant');
    const rule = st.postingRules.find((r) => r.companyId === CO && r.level === 'default' && r.key === undefined && r.role === 'AR')!;
    let title = '';
    try { updatePostingRule(st, ME, CO, `default||AR`, { accountCode: '1110', version: rule.version ?? 1 }); } catch (e) { title = (e as { message: string }).message; }
    expect(title).toMatch(/^posting\.control_in_use/);
    expect(title).not.toContain('ใบสำคัญทั่วไป');
    expect(title).toContain('ถาวร');
    expect(title).toContain('เปลี่ยนชื่อบัญชี');
  });
});

describe('route 36 on the mock (POST /companies)', () => {
  const body = { legalNameTh: 'บริษัท ทดสอบ จำกัด', taxId: '0105569056784', branchCode: '00000', address: '1 ถ.สุขุมวิท กรุงเทพฯ', vatRegistered: true, fiscalYearStartMonth: 1, template: 'thai-sme' };
  const K1 = '11111111-1111-4111-8111-111111111111', K2 = '22222222-2222-4222-8222-222222222222', K3 = '33333333-3333-4333-8333-333333333333', K4 = '44444444-4444-4444-8444-444444444444';
  const post = (b: unknown, key?: string) => fetch('http://localhost/bff/v1/companies', { method: 'POST', headers: { 'content-type': 'application/json', ...(key ? { 'idempotency-key': key } : {}) }, body: JSON.stringify(b) });
  beforeEach(() => { localStorage.clear(); setSettings({ companyKey: 'vat', role: 'admin', screenState: 'normal' }); resetState(); });
  it('201 {companyId}; the same key and body replays the first body; another body under the key is 422 key_reused', async () => {
    const first = await post(body, K1);
    expect(first.status).toBe(201);
    const made = (await first.json()) as { companyId: string };
    expect(made.companyId).toBeTruthy();
    const again = await post(body, K1);
    expect(again.status).toBe(201);
    expect(await again.json()).toEqual(made);
    const other = await post({ ...body, legalNameTh: 'อื่น' }, K1);
    expect(other.status).toBe(422);
    expect(((await other.json()) as { code: string }).code).toBe('idempotency.key_reused');
  });
  it('refuses a missing key (400), an agent (403), fiscalYearStartMonth 4 (422) and a bad template (422)', async () => {
    expect((await post(body)).status).toBe(400);
    expect((await fetch('http://localhost/bff/v1/companies', { method: 'POST', headers: { 'content-type': 'application/json', 'idempotency-key': K2, 'x-teas-actor': 'agent' }, body: JSON.stringify(body) })).status).toBe(403);
    const fy = await post({ ...body, fiscalYearStartMonth: 4 }, K3);
    expect(fy.status).toBe(422);
    expect(((await fy.json()) as { code: string }).code).toBe('company.fiscal_year_unsupported');
    const bt = await post({ ...body, template: 'sme-th' }, K4);
    expect(bt.status).toBe(422);
    const btj = (await bt.json()) as { code: string; fieldErrors: Record<string, string[]> };
    expect(btj.code).toBe('record.invalid');
    expect(btj.fieldErrors).toHaveProperty('template');
    expect((await post(body, 'not-a-uuid')).status).toBe(400);
  });
  it('the session is unchanged after 201 and the caller becomes the new company\'s admin', async () => {
    const me0 = (await (await fetch('http://localhost/bff/v1/me')).json()) as { activeCompanyId: string };
    const { companyId } = (await (await post(body, K1)).json()) as { companyId: string };
    const me = (await (await fetch('http://localhost/bff/v1/me')).json()) as { activeCompanyId: string; memberships: { companyId: string; roleId: string }[] };
    expect(me.activeCompanyId).toBe(me0.activeCompanyId);
    expect(me.memberships.find((m) => m.companyId === companyId)?.roleId).toBe('admin');
  });
});

describe('messages and types', () => {
  it('every role has a roleNames entry in both languages', () => {
    for (const m of [th, en]) for (const r of ACCOUNTING_ROLES) expect((m.settings.posting.roleNames as Record<string, string>)[r], r).toBeTruthy();
  });
  it('AccountRow is assignable to the kit RecordRow (a type alias, not an interface)', () => {
    const row: AccountRow = { id: 'x', version: 1, active: true, inUse: false, code: '1110', name: 'เงินสด', nameTh: 'เงินสด', postable: true, class: 'current-asset', subClass: 'cash' };
    const asRecord: RecordRow = row;
    expect(asRecord.id).toBe('x');
  });
});
