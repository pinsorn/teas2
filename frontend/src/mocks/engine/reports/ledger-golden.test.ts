import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { describe, expect, it } from 'vitest';
import type { JournalEntryPreview, JournalLinePreview } from '@/domain/types';
import { DESCRIPTORS } from '@/descriptors';
import { buildSeedState } from '../../store';
import { generalJournal } from '../journal';
import { generalLedger } from './general-ledger';
import { trialBalance } from './trial-balance';

// SP4.1 L6: the golden models of the backend's trial balance / general ledger / general journal. A fixed set of entries is put into the mock's stores; the mock's own report engines
// compute the models; the file is the input of backend/tests/Teas.Integration.Tests/Ledger/ReportsTests.cs, which posts the same entries through the kernel and compares.
// A plain run COMPARES the file with what the mock computes and fails on a difference. To regenerate it: `UPDATE_GOLDEN=1 corepack pnpm vitest run src/mocks/engine/reports/ledger-golden.test.ts` (a diff in git is the review).

const OUT = join(process.cwd(), '..', 'backend', 'tests', 'Teas.Integration.Tests', 'Ledger', 'ledger-golden.json');
const CO = 'co-vat';
const ID = (n: number) => `00000000-0000-0000-0000-${String(n).padStart(12, '0')}`; // digits only, except the settlement S1: its hex letters prove the label upper-cases it as the mock does
const P1 = ID(101), P2 = ID(102); // P1 a vendor, P2 a customer
const D1 = ID(1), D2 = ID(2), D3 = ID(3), D4 = ID(4), D5 = ID(5), B1 = ID(11), S1 = 'abcdef01-0000-0000-0000-00000000ab21', Y1 = ID(31), D6 = ID(6), O1 = ID(41); // D6 a non-JV document (IV), O1 an opening (the mock's OB document)

type Spec = { source: { kind: 'Document' | 'Opening' | 'BankJournal' | 'Settlement' | 'YearClose'; id: string; docType?: string }; kind: 'original' | 'reversal' | 'correction'; date: string; placement: 'Strict' | 'Late' | 'AtDate' | 'YearClose'; revision?: number; reverses?: number;
  lines: { accountCode: string; debit: string; credit: string; rule: string; partyId?: string; openItemId?: string; dimensions?: Record<string, string> }[] };
const line = (accountCode: string, debit: string, credit: string, rule: string, o: { partyId?: string; openItemId?: string; dimensions?: Record<string, string> } = {}) => ({ accountCode, debit, credit, rule, ...o });
const mirror = (l: Spec['lines'][number]) => ({ ...l, debit: l.credit, credit: l.debit, rule: `${l.rule} (กลับรายการ)` });

const base: Spec[] = [
  { source: { kind: 'Document', id: D1 }, kind: 'original', date: '2026-01-10', placement: 'Strict', lines: [
    line('1130', '10700.00', '0.00', 'ขาย: AR → 1130', { partyId: P2, openItemId: ID(901) }), line('4100', '0.00', '10000.00', 'ขาย: Revenue → 4100', { dimensions: { project: 'P-A' } }), line('2151', '0.00', '700.00', 'ขาย: OutputVat → 2151')] },
  { source: { kind: 'BankJournal', id: B1 }, kind: 'original', date: '2026-01-25', placement: 'Strict', lines: [
    line('1121', '10700.00', '0.00', 'รับชำระ: Cash → 1121'), line('1130', '0.00', '10700.00', 'รับชำระ: AR → 1130', { partyId: P2, openItemId: ID(901) })] },
  { source: { kind: 'Document', id: D2 }, kind: 'original', date: '2026-02-14', placement: 'Strict', lines: [
    line('5110', '5000.00', '0.00', 'ซื้อ: Expense → 5110', { partyId: P1, dimensions: { project: 'P-A', department: 'D-01' } }), line('1170', '350.00', '0.00', 'ซื้อ: InputVat → 1170'), line('1110', '0.00', '5350.00', 'ซื้อ: Cash → 1110')] },
  { source: { kind: 'Document', id: D2 }, kind: 'reversal', date: '2026-02-14', placement: 'Late', reverses: 2, lines: [] },
  { source: { kind: 'Document', id: D3 }, kind: 'original', date: '2026-03-05', placement: 'Strict', lines: [
    line('5120', '2000.00', '0.00', 'ซื้อ: Expense → 5120', { partyId: P1, dimensions: { project: 'P-B' } }), line('1110', '0.00', '2000.00', 'ซื้อ: Cash → 1110')] },
  { source: { kind: 'Document', id: D3 }, kind: 'correction', date: '2026-03-05', placement: 'Late', revision: 1, lines: [
    line('5120', '2500.00', '0.00', 'ซื้อ: Expense → 5120', { partyId: P1, dimensions: { project: 'P-B' } }), line('1110', '0.00', '2500.00', 'ซื้อ: Cash → 1110')] },
  { source: { kind: 'Settlement', id: S1 }, kind: 'original', date: '2026-04-02', placement: 'Strict', lines: [
    line('5200', '100.00', '0.00', 'ค่าธรรมเนียม: BankFee → 5200'), line('1121', '0.00', '100.00', 'ค่าธรรมเนียม: Cash → 1121')] },
  { source: { kind: 'Document', id: D4 }, kind: 'original', date: '2026-06-30', placement: 'Strict', lines: [
    line('1110', '21400.00', '0.00', 'ขาย: Cash → 1110'), line('4100', '0.00', '20000.00', 'ขาย: Revenue → 4100'), line('2151', '0.00', '1400.00', 'ขาย: OutputVat → 2151')] },
  { source: { kind: 'Document', id: D5 }, kind: 'original', date: '2026-12-31', placement: 'Strict', lines: [
    line('5400', '8000.00', '0.00', 'เงินเดือน: SalaryExpense → 5400'), line('1110', '0.00', '8000.00', 'เงินเดือน: Cash → 1110')] },
  { source: { kind: 'Document', id: D6, docType: 'IV' }, kind: 'original', date: '2026-05-20', placement: 'Strict', lines: [
    line('1130', '1070.00', '0.00', 'ขาย: AR → 1130', { partyId: P2, openItemId: ID(902) }), line('4100', '0.00', '1000.00', 'ขาย: Revenue → 4100'), line('2151', '0.00', '70.00', 'ขาย: OutputVat → 2151')] },
  { source: { kind: 'Opening', id: O1, docType: 'OB' }, kind: 'original', date: '2026-01-01', placement: 'AtDate', lines: [
    line('1110', '5000.00', '0.00', 'ยอดยกมา: 1110'), line('3100', '0.00', '5000.00', 'ยอดยกมา: 3100')] },
  { source: { kind: 'YearClose', id: Y1 }, kind: 'original', date: '2026-12-31', placement: 'YearClose', lines: [
    line('4100', '31000.00', '0.00', 'ปิดบัญชี'), line('5120', '0.00', '4500.00', 'ปิดบัญชี'), line('5200', '0.00', '100.00', 'ปิดบัญชี'), line('5400', '0.00', '8000.00', 'ปิดบัญชี'), line('3200', '0.00', '18400.00', 'ปิดบัญชี')] },
];
const specs: Spec[] = base.map((s) => (s.reverses === undefined ? s : { ...s, lines: base[s.reverses].lines.map(mirror), source: base[s.reverses].source, date: base[s.reverses].date } as Spec));

const CASES: [string, string, 'trial-balance' | 'general-ledger' | 'general-journal', Record<string, string>][] = [
  ['tb year end', '/reports/trial-balance?asOf=2026-12-31', 'trial-balance', { asOf: '2026-12-31' }],
  ['tb mid year', '/reports/trial-balance?asOf=2026-03-31', 'trial-balance', { asOf: '2026-03-31' }],
  ['tb include zero', '/reports/trial-balance?asOf=2026-01-31&includeZero=true', 'trial-balance', { asOf: '2026-01-31', includeZero: 'true' }],
  ['tb dimension', '/reports/trial-balance?asOf=2026-12-31&dimension=project:P-A', 'trial-balance', { asOf: '2026-12-31', dimension: 'project:P-A' }],
  ['tb group by project', '/reports/trial-balance?asOf=2026-12-31&groupBy=project', 'trial-balance', { asOf: '2026-12-31', groupBy: 'project' }],
  ['tb before every entry', '/reports/trial-balance?asOf=2025-12-31', 'trial-balance', { asOf: '2025-12-31' }],
  ['gl cash unfiltered', '/reports/general-ledger?account=1110', 'general-ledger', { account: '1110' }],
  ['gl cash range', '/reports/general-ledger?account=1110&from=2026-03-01&to=2026-12-30', 'general-ledger', { account: '1110', from: '2026-03-01', to: '2026-12-30' }],
  ['gl revenue', '/reports/general-ledger?account=4100', 'general-ledger', { account: '4100' }],
  ['gl expense by party', `/reports/general-ledger?account=5120&party=${P1}`, 'general-ledger', { account: '5120', party: P1 }],
  ['gl expense by dimension', '/reports/general-ledger?account=5110&dimension=project:P-A', 'general-ledger', { account: '5110', dimension: 'project:P-A' }],
  ['gl receivable by customer', `/reports/general-ledger?account=1130&party=${P2}&from=2026-01-20`, 'general-ledger', { account: '1130', party: P2, from: '2026-01-20' }],
  ['gl cash from exactly an entry date', '/reports/general-ledger?account=1110&from=2026-02-14', 'general-ledger', { account: '1110', from: '2026-02-14' }],
  ['gl equity after the year close', '/reports/general-ledger?account=3200&from=2027-01-01', 'general-ledger', { account: '3200', from: '2027-01-01' }],
  ['gl cash after an opening', '/reports/general-ledger?account=1110&from=2026-01-02&to=2026-01-31', 'general-ledger', { account: '1110', from: '2026-01-02', to: '2026-01-31' }],
  ['gl no lines', '/reports/general-ledger?account=5300', 'general-ledger', { account: '5300' }],
  ['gj all', '/reports/general-journal', 'general-journal', {}],
  ['gj range', '/reports/general-journal?from=2026-02-01&to=2026-03-31', 'general-journal', { from: '2026-02-01', to: '2026-03-31' }],
  ['gj account prefix', '/reports/general-journal?account=51', 'general-journal', { account: '51' }],
  ['gj source bank', '/reports/general-journal?source=BANK', 'general-journal', { source: 'BANK' }],
  ['gj source year close', '/reports/general-journal?source=YC', 'general-journal', { source: 'YC' }],
  ['gj source settlement', '/reports/general-journal?source=STL', 'general-journal', { source: 'STL' }],
  ['gj source opening', '/reports/general-journal?source=OB', 'general-journal', { source: 'OB' }],
  ['gj source document type', '/reports/general-journal?source=JV', 'general-journal', { source: 'JV' }],
  ['gj source non-JV document type', '/reports/general-journal?source=IV', 'general-journal', { source: 'IV' }],
];

function state() {
  const st = buildSeedState();
  const nameOf = (code: string) => st.accounts.find((a) => a.companyId === CO && a.code === code)!.nameTh;
  const partyName = (id: string) => (id === P1 ? 'ผู้ขาย ก' : 'ลูกค้า ข');
  st.parties.push({ id: P1, companyId: CO, name: partyName(P1) } as never, { id: P2, companyId: CO, name: partyName(P2) } as never);
  st.docs = st.docs.filter((d) => d.companyId !== CO);
  st.journals = st.journals.filter((j) => !st.docs.some((d) => d.id === j.docId && d.companyId === CO));
  st.bankJournals = st.bankJournals.filter((j) => j.companyId !== CO); st.settlements = st.settlements.filter((x) => x.companyId !== CO);
  st.yearCloses = st.yearCloses.filter((y) => y.companyId !== CO); st.filings = st.filings.filter((f) => f.companyId !== CO);
  const entryOf = (s: Spec, i: number): JournalEntryPreview => ({ date: s.date, kind: s.kind, postedAt: `2026-12-10T03:${String(Math.floor(i / 60)).padStart(2, '0')}:${String(i % 60).padStart(2, '0')}.000Z`,
    ...(s.revision !== undefined ? { revision: s.revision } : {}),
    lines: s.lines.map((l): JournalLinePreview => ({ accountCode: l.accountCode, accountName: nameOf(l.accountCode), debit: l.debit, credit: l.credit, rule: l.rule,
      ...(l.partyId ? { partyId: l.partyId, partyName: partyName(l.partyId) } : {}), ...(l.openItemId ? { openItemId: l.openItemId } : {}), ...(l.dimensions ? { dimensions: l.dimensions } : {}) })) });
  const docTypes = new Map(specs.filter((s) => s.source.docType).map((s) => [s.source.id, s.source.docType!]));
  const by = new Map<string, JournalEntryPreview[]>();
  specs.forEach((s, i) => by.set(`${s.source.kind}:${s.source.id}`, [...(by.get(`${s.source.kind}:${s.source.id}`) ?? []), entryOf(s, i)]));
  for (const [k, entries] of by) {
    const [kind, id] = k.split(':');
    if (kind === 'Document' || kind === 'Opening') { st.docs.push({ id, companyId: CO, type: docTypes.get(id) ?? 'JV', number: id } as never); st.journals.push({ docId: id, preview: { entries } }); }
    else if (kind === 'BankJournal') st.bankJournals.push({ id, companyId: CO, accountId: 'acc', kind: 'inline', label: 'รายการเดินบัญชี', entries } as never);
    else if (kind === 'Settlement') st.settlements.push({ id, companyId: CO, journal: entries } as never);
    else st.yearCloses.push({ id, companyId: CO, year: 2026, journal: entries } as never);
  }
  return st;
}

// Where the backend's answer is DEFINED to differ from the mock until the document / bank / settlement / filing tables exist (SP4.2 / SP4.5 / SP4.8; spec L6 "Source labels"). The backend test applies every
// entry here to the mock's model before comparing, so a difference that is not listed fails. Nothing else is normalised.
const DIVERGENCES = {
  // a source is labelled `{source id} · เอกสาร` (settlement id upper-cased, as the mock); the mock names the document title / bank label / settlement text after the id
  labelSuffixes: [
    { mock: ` · ${DESCRIPTORS.JV!.titleTh}`, ours: ' · เอกสาร', why: 'a document title needs the document table (SP4.2)' },
    { mock: ` · ${DESCRIPTORS.IV!.titleTh}`, ours: ' · เอกสาร', why: 'a document title needs the document table (SP4.2)' },
    { mock: ` · ${DESCRIPTORS.OB!.titleTh}`, ours: ' · เอกสาร', why: 'an opening is a document of the SP4.2 table' },
    { mock: ' · รายการเดินบัญชี', ours: ' · เอกสาร', why: 'a bank journal label needs the bank tables' },
    { mock: ' · หักกลบ/ปรับปรุงการชำระ', ours: ' · เอกสาร', why: 'a settlement text needs the settlement table' },
  ],
  // where a source opens: the same tables
  ignoreKeys: { kinds: ['general-ledger', 'general-journal'], keys: ['href', 'links'], why: 'a source href needs the source directory (SP4.2 / SP4.5 / SP4.8)' },
  // the GJ source filter by a document type or a filing form returns nothing until the source directory exists; the mock filters by its documents' types
  emptyCases: { 'gj source document type': 'JV filter: SP4.2', 'gj source non-JV document type': 'IV filter: SP4.2' } as Record<string, string>,
};

describe('ledger golden models (written for the backend)', () => {
  const st = state();
  const models = CASES.map(([name, url, kind, p]) => ({ name, url, kind, model: kind === 'trial-balance' ? trialBalance(st, CO, p as never) : kind === 'general-ledger' ? generalLedger(st, CO, p) : generalJournal(st, CO, p) }));
  it('every unfiltered report ties out', () => {
    for (const m of models.filter((x) => !x.url.includes('dimension='))) for (const t of m.model.tieOuts ?? []) expect(t.diff, `${m.name}: ${t.labelKey}`).toBe('0.00');
  });
  it('the golden file is what the mock computes', () => {
    const parties = [{ id: P1, kind: 'vendor', code: 'V-001', name: 'ผู้ขาย ก' }, { id: P2, kind: 'customer', code: 'C-001', name: 'ลูกค้า ข' }];
    const text = `${JSON.stringify({ divergences: DIVERGENCES, parties, entries: specs.map(({ source, kind, date, placement, revision, lines }, i) => ({ source, kind, date, placement, ...(revision !== undefined ? { revision } : {}), ...(base[i].reverses !== undefined ? { reverses: base[i].reverses } : {}), lines })), cases: models }, null, 1)}\n`;
    expect(models.length).toBe(CASES.length);
    if (process.env.UPDATE_GOLDEN === '1') { mkdirSync(dirname(OUT), { recursive: true }); writeFileSync(OUT, text); return; }
    expect(existsSync(OUT) && readFileSync(OUT, 'utf8') === text, 'ledger-golden.json is stale: rerun with UPDATE_GOLDEN=1').toBe(true);
  });
});
