// SP4.1 ledger contract, CONTRACT_VERSION 1.0 (docs/specs/SP4.1-ledger.md section 5; master plan docs/plans/2026-10-27-sp2-contract-freeze.md section 2).
// FROZEN once Ham approves the spec: a change is an ADR + Ham's approval + a version bump (plan section 2.4). Hash-checked via FROZEN.json.
// A LEAF: type-only imports, no runtime import. The old paths (domain/types, domain/reports, records/*, lib/api/endpoints) re-export from here.
import type { DocType } from '@/domain/types';
import type { IsoDate, Money } from './scalars';
import type { RouteSpec } from './route-spec';

export const CONTRACT_VERSION = '1.0';

// ---- 5.1 types moved verbatim from the mock ----
export interface PostableAccount { code: string; nameTh: string; class: string }

export interface JournalLinePreview { accountCode: string; accountName: string; debit: Money; credit: Money;
  partyName?: string; /** RP1a: the party's id at posting (the name above is the snapshot the documents show); a line without it is never matched by id. */ partyId?: string;
  /** RP2a: the open item (TI / IV / PB / RC / PV id or OB item id) this control-account line raises or settles; set on AR / AP / CustomerDeposit / VendorPrepayment lines only. The aging sums it by date. */ openItemId?: string; dimensions?: Record<string, string>; rule: string }
export interface JournalEntryPreview { number?: string; date: IsoDate; kind: 'original' | 'reversal' | 'correction';
  /** When the entry was written (mock clock); set once, never changed - a reversal has its own. Closed-period invariant 7 judges with it. */ postedAt?: string;
  /** Posted into the first open period because the original sits in a closed one ("แก้ไขย้อนหลัง"). */ late?: boolean;
  /** RP2a: the document revision this entry posts (an original or a correction); absent on a reversal and on entries that are not a document's. */ revision?: number;
  lines: JournalLinePreview[] }
export interface JournalPreview { entries: JournalEntryPreview[] }

/** AC6 period close. A checklist item as the server states it (read-only); `note` marks a check that waits for a later group (filings: TX1). */
export interface ChecklistItem { code: 'drafts_in_month' | 'unreconciled_bank_lines' | 'depreciation_not_run' | 'schedules_not_run' | 'filings_not_finalized' | 'ob_difference_open'; severity: 'blocking' | 'warning'; count: number; labelTh: string; href: string; note?: string }
export interface PeriodMonth { month: string; status: 'open' | 'closed'; closedAt?: string; closedBy?: string; acknowledged: ChecklistItem[]; reopened: { at: string; reason: string; by: string }[]; /** the month belongs to a closed fiscal year */ inClosedYear: boolean }
export interface YearCloseView { id: string; year: number; date: IsoDate; closedAt: string; closedBy: string; net: Money; lines: JournalLinePreview[] }
export interface PeriodsView { year: number; years: number[]; months: PeriodMonth[]; yearClose?: YearCloseView; yearReopened: { at: string; reason: string; by: string }[];
  /** what the person may do next: the next month to close, the one that may reopen (the latest closed, not in a closed year), whether the year may close / reopen */
  next: { close?: string; reopen?: string; closeYear: boolean; reopenYear: boolean } }

/** SP0 §5.4: the 12 classes the financial statements are built from, each in one of the five statement groups (a header account's children may be any class of its group). */
export const ACCOUNT_CLASSES = ['current-asset', 'non-current-asset', 'current-liability', 'non-current-liability', 'equity', 'sales-revenue', 'other-income',
  'cost-of-sales', 'selling-admin-expense', 'other-expense', 'finance-cost', 'income-tax'] as const;
export type AccountClass = (typeof ACCOUNT_CLASSES)[number];
export type AccountGroup = 'asset' | 'liability' | 'equity' | 'revenue' | 'expense';
export const GROUP_OF: Record<AccountClass, AccountGroup> = {
  'current-asset': 'asset', 'non-current-asset': 'asset', 'current-liability': 'liability', 'non-current-liability': 'liability', equity: 'equity',
  'sales-revenue': 'revenue', 'other-income': 'revenue', 'cost-of-sales': 'expense', 'selling-admin-expense': 'expense', 'other-expense': 'expense', 'finance-cost': 'expense', 'income-tax': 'expense',
};
/** The sub-classes (they decide what an account is for: cash / bank box, receivable, tax, payroll... see `controlExit`), each belonging to one group; `header` fits any. */
export const SUB_CLASS_GROUP: Record<string, AccountGroup | 'any'> = {
  header: 'any',
  cash: 'asset', bank: 'asset', receivable: 'asset', prepayment: 'asset', 'tax-asset': 'asset', 'current-asset': 'asset', 'fixed-asset': 'asset', 'accumulated-depreciation': 'asset',
  payable: 'liability', accrual: 'liability', 'tax-liability': 'liability', deposit: 'liability', 'payroll-liability': 'liability', 'current-liability': 'liability',
  capital: 'equity', retained: 'equity', 'current-year': 'equity', opening: 'equity',
  sales: 'revenue', 'contra-sales': 'revenue', 'other-income': 'revenue',
  expense: 'expense', 'payroll-expense': 'expense',
};
/**
 * Statutory lines as data (labels are messages `records.options.dbdLine.*` / `pnd50Box.*`). Source: docs/research/tax/dbd-fs-lines-and-pnd50.md (Ham's rulings 2026-10-17).
 * DBD: the balance-sheet lines of แบบ 2 (ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง รายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566) in print order, then the profit-and-loss lines of format 2.7
 * (by function, multi-step) in PRINT order (not number order: 1, 3, 2, 4...). Labels carry the official number and Thai wording; 5.1.1 registered capital is a disclosure, not a balance, so it is no line.
 * ภ.ง.ด.50 (ปี 2568): the closed form: รายการที่ 2.1, the sub-lines of 3-7 the note lists (3.1/3.8 and 4.1/4.5/4.7/4.16 are inventory balances, listed but never seeded), 8.1; labels carry the e-filing field in [..].
 * The English labels are plain translations, UNOFFICIAL (the DBD publishes none); keys are stable kebab-case from the meaning, never the number.
 */
export const DBD_LINES = [
  'bs-cash-and-equivalents', 'bs-short-term-investments', 'bs-trade-and-other-current-receivables', 'bs-contract-assets-current', 'bs-short-term-loans-given',
  'bs-inventories', 'bs-current-tax-asset', 'bs-biological-assets-current', 'bs-other-current-assets', 'bs-held-for-sale-current', 'bs-pledged-deposits', 'bs-investment-subsidiaries',
  'bs-investment-joint-ventures', 'bs-investment-associates', 'bs-other-long-term-investments', 'bs-trade-and-other-noncurrent-receivables', 'bs-long-term-loans-given',
  'bs-contract-assets-noncurrent', 'bs-investment-property', 'bs-ppe', 'bs-goodwill', 'bs-intangible-assets', 'bs-biological-assets-noncurrent', 'bs-deferred-tax-asset',
  'bs-other-noncurrent-assets', 'bs-held-for-sale-noncurrent', 'bs-overdrafts-and-bank-loans-short', 'bs-trade-and-other-current-payables', 'bs-billings-in-excess-current',
  'bs-long-term-debt-current-portion', 'bs-finance-lease-current-portion', 'bs-short-term-loans-received', 'bs-income-tax-payable', 'bs-employee-benefit-provision-current',
  'bs-other-short-term-provisions', 'bs-other-current-liabilities', 'bs-long-term-borrowings', 'bs-finance-lease-liabilities', 'bs-trade-and-other-noncurrent-payables',
  'bs-billings-in-excess-noncurrent', 'bs-deferred-tax-liability', 'bs-employee-benefit-provision-noncurrent', 'bs-other-long-term-provisions', 'bs-other-noncurrent-liabilities',
  'bs-paid-up-capital', 'bs-share-premium', 'bs-other-capital-surplus', 'bs-legal-reserve', 'bs-other-appropriated', 'bs-unappropriated', 'bs-other-equity-interest',
  'bs-other-equity-components', 'bs-non-controlling-interests',
  'pl-revenue-from-sales-or-services', 'pl-cost-of-sales-or-services', 'pl-other-income', 'pl-selling-expenses', 'pl-administrative-expenses', 'pl-other-expenses',
  'pl-equity-method-share', 'pl-finance-costs', 'pl-income-tax',
] as const;
export const PND50_BOXES = [
  'p50-revenue-direct', 'p50-cogs-opening-inventory', 'p50-cogs-purchases', 'p50-cogs-goodwill-rights', 'p50-cogs-purchase-expenses', 'p50-cogs-closing-inventory',
  'p50-prod-opening-materials', 'p50-prod-materials-purchases', 'p50-prod-materials-purchase-expenses', 'p50-prod-closing-materials', 'p50-prod-opening-wip',
  'p50-prod-wages', 'p50-prod-goodwill-rights', 'p50-prod-fuel-energy', 'p50-prod-packaging', 'p50-prod-depreciation', 'p50-prod-other', 'p50-prod-closing-wip',
  'p50-other-income-disposal-gain', 'p50-other-income-fx-gain', 'p50-other-income-interest', 'p50-other-income-dividend', 'p50-other-income-tax-refund', 'p50-other-income-misc',
  'p50-other-expense-disposal-loss', 'p50-other-expense-fx-loss', 'p50-other-expense-finance-cost', 'p50-other-expense-misc', 'p50-sga-employee', 'p50-sga-director-pay',
  'p50-sga-utilities', 'p50-sga-travel', 'p50-sga-freight', 'p50-sga-rent', 'p50-sga-repairs', 'p50-sga-entertainment', 'p50-sga-commission-advertising', 'p50-sga-specific-business-tax',
  'p50-sga-other-taxes', 'p50-sga-finance-cost', 'p50-sga-bookkeeping', 'p50-sga-audit', 'p50-sga-political-donation', 'p50-sga-charity', 'p50-sga-education-sport',
  'p50-sga-advisory-fees', 'p50-sga-other-fees', 'p50-sga-bad-debt', 'p50-sga-depreciation', 'p50-sga-other', 'p50-sga-double-deduction', 'p50-income-tax',
] as const;


export const POSTING_LEVELS = ['item', 'category', 'partyGroup', 'docType', 'default'] as const;
export type PostingLevel = (typeof POSTING_LEVELS)[number];
export interface PostingRuleRow {
  id: string; level: PostingLevel; key?: string; role: string; accountCode: string; accountName: string; version: number;
  /** The default rule of a role cannot be deleted (every role keeps one). */ required: boolean;
}
/** `GET /settings/posting/rules`: the rules plus what the form needs - every role with the accounts it accepts (from the ONE class table the server saves by) and the account names. */
export interface PostingRulesView { items: PostingRuleRow[]; roles: { role: AccountingRole; accepts: string; accountCodes: string[] }[]; accounts: { code: string; nameTh: string }[] }
export interface PostingPreviewRequest { docType: DocType; itemId?: string; expenseCategory?: string; partyId?: string }
export interface PostingPreviewResult { winners: { role: string; accountCode: string; accountName: string; rule: string; level: PostingLevel; key?: string }[]; journal: JournalPreview; missing: string[] }


export type DimensionRule = 'required' | 'optional' | 'forbidden';
export interface DimensionValueRow { code: string; nameTh: string; active: boolean; version: number; inUse: boolean }
export interface DimensionTypeRow { key: string; nameTh: string; version: number; inUse: boolean; values: DimensionValueRow[] }
/** `GET /settings/dimensions` (any signed-in user: the document editor offers these). */
export interface DimensionsView { maxTypes: number; types: DimensionTypeRow[] }
/** One postable account and what it demands of each dimension type (absent = optional). */
export interface AccountRuleRow { code: string; nameTh: string; version: number; rules: Record<string, DimensionRule> }


export interface ExpenseCategoryItem {
  code: string; nameTh: string; accountCode?: string; recoverableVat: boolean; capex: boolean; assetClass?: string; defaultWhtType?: string; parent?: string; active: boolean; version: number; inUse: boolean;
}

export interface ExpenseCategoriesView { items: ExpenseCategoryItem[]; /** the asset classes a capex category can capitalise to */ assetClasses: string[] }

const ARAP_KINDS = ['ar-aging', 'ap-aging', 'customer-statement', 'vendor-ledger', 'sales-summary', 'purchase-summary', 'outstanding-po'];
/** The permission a report needs. RP2: receivables / payables and the sales / purchase summaries are the accountant's and the admin's (`report.arap.read`); the operator has neither. RP3: the number audit, the audit log and the reopen history are `audit.read` (accountant, admin). The asset register stays `report.read`; the general journal is the ledger itself; the VAT registers and the withholding lists are the tax area's. */
export const reportPermission = (kind: string): string =>
  kind === 'number-gaps' || kind === 'audit-log' || kind === 'reopen-history' ? 'audit.read' : kind === 'general-journal' ? 'ledger.read' : kind.startsWith('vat-') || kind === 'tax-summary' || kind === 'wht-receivable' || kind === 'missing-wht-cert' ? 'tax.read' : ARAP_KINDS.includes(kind) ? 'report.arap.read' : 'report.read';

/** A report is a server-computed model (D-28): the frontend lays it out and never sums. */
export type ReportKind = 'trial-balance' | 'profit-loss' | 'balance-sheet' | 'general-ledger' | 'ar-aging' | 'ap-aging'
  | 'customer-statement' | 'vendor-ledger' | 'sales-summary' | 'purchase-summary' | 'outstanding-po' | 'vat-output-register'
  | 'vat-input-register' | 'wht-receivable' | 'missing-wht-cert' | 'number-gaps' | 'audit-log' | 'asset-register'
  | 'bank-reconciliation' | 'tax-summary' | 'general-journal' | 'reopen-history';
export interface ReportParamSpec { key: string; kind: 'date' | 'month' | 'year' | 'range' | 'party' | 'account' | 'dimension' | 'select' | 'bool' | 'text';
  labelKey: string; options?: { value: string; labelKey: string }[]; required?: boolean; /** RP2: a `party` parameter is a picker of the company's parties (its value is the party ID); narrowed to customers or vendors when set. */ partyKind?: 'customer' | 'vendor'; /** Carried in the query but not shown (the report is scoped by the page that hosts it). */ hidden?: boolean }
export interface ReportColumn { key: string; labelKey: string; /** A header that is data, not a message (a dimension value): shown instead of the translated key. */ label?: string; align?: 'start' | 'end'; kind?: 'money' | 'date' | 'text' | 'qty' | 'status' }
/** TX3b: one return of a month in the tax summary's status column; `form` is the printed name ('' for na), `href` opens the return. */
export interface ReportChip { form: string; state: 'finalized' | 'paid' | 'draft' | 'owed' | 'na'; href?: string }
export interface ReportRow { level: 0 | 1 | 2; kind: 'group' | 'row' | 'subtotal' | 'total'; cells: Record<string, string>; href?: string; /** A link on one cell (by column key); the first cell takes `href` when it has no entry here. */ links?: Record<string, string>; chips?: ReportChip[] }
/** diff = left - right + Σ reconciling (computed by the server). A reconciling line is a NAMED amount one side holds on purpose and the other does not yet (TX2: a ภ.พ.36 booked this month, claimed in next month's ภ.พ.30); positive = the ledger side holds it. */
export interface TieOut { labelKey: string; left: Money; right: Money; diff: Money; reconciling?: { labelTh: string; amount: Money }[] }
export interface ReportModel { kind: ReportKind; titleKey: string; params: Record<string, string>; asOf?: IsoDate;
  columns: ReportColumn[]; rows: ReportRow[]; tieOuts?: TieOut[]; notes?: string[] }


// ---- 5.1 deltas from the mock (L0 makes the mock conform) ----
export type AccountingRole = 'AR' | 'AP' | 'Revenue' | 'SalesDiscount' | 'SalesReturn' | 'OutputVat' | 'InputVat'
  | 'InputVatUnclaimed' | 'WhtReceivable' | 'WhtPayable' | 'WhtExpense' | 'Pnd36VatPayable' | 'Cash' | 'CustomerDeposit'
  | 'VendorPrepayment' | 'Expense' | 'FixedAsset' | 'AccumulatedDepreciation' | 'DepreciationExpense' | 'DisposalGainLoss'
  | 'SalaryExpense' | 'PitPayable' | 'SsoPayable' | 'SsoExpense' | 'SalaryPayable' | 'EmployeePayable' | 'PayrollDeductionPayable'
  | 'BankFee' | 'RoundingDifference' | 'SmallWriteOff' | 'RetainedEarnings' | 'OpeningBalanceEquity' | 'VatPayable' | 'VatCarryForward'
  | 'PrepaidCit' | 'CitPayable' | 'CitExpense' | 'VatPaymentRounding' | 'BonusExpense'; // R1, spec 4.4a
/** The 34 roles of the mock in the mock's order (the posting page's role select follows it), then the five of R1. */
export const ACCOUNTING_ROLES: readonly AccountingRole[] = [
  'AR', 'AP', 'Revenue', 'SalesDiscount', 'SalesReturn', 'OutputVat', 'InputVat', 'InputVatUnclaimed', 'WhtReceivable', 'WhtPayable', 'WhtExpense', 'Pnd36VatPayable',
  'Cash', 'CustomerDeposit', 'VendorPrepayment', 'Expense', 'FixedAsset', 'AccumulatedDepreciation', 'DepreciationExpense', 'DisposalGainLoss', 'SalaryExpense', 'SsoExpense',
  'PitPayable', 'SsoPayable', 'SalaryPayable', 'EmployeePayable', 'PayrollDeductionPayable', 'BankFee', 'RoundingDifference', 'SmallWriteOff', 'RetainedEarnings',
  'OpeningBalanceEquity', 'VatPayable', 'VatCarryForward', 'PrepaidCit', 'CitPayable', 'CitExpense', 'VatPaymentRounding', 'BonusExpense',
];
/** ST2b ruling 1: the roles some reader resolves from the rules in force now. Set at the company default only; the D-L1 flip list (spec 4.4a) drops the last three. */
export const CONTROL_ROLES: readonly AccountingRole[] = [
  'AR', 'AP', 'CustomerDeposit', 'VendorPrepayment', 'EmployeePayable', 'OutputVat', 'InputVat', 'InputVatUnclaimed', 'WhtReceivable', 'WhtPayable', 'Pnd36VatPayable',
  'VatPayable', 'VatCarryForward', 'PitPayable', 'SsoPayable', 'SalaryPayable', 'PayrollDeductionPayable', 'Cash', 'OpeningBalanceEquity', 'RetainedEarnings',
  'PrepaidCit', 'CitPayable', 'CitExpense',
];
export interface CreateCompanyBody { legalNameTh: string; taxId: string; branchCode: string; address: string;
  vatRegistered: boolean; fiscalYearStartMonth: number; template: 'thai-sme' } // route 36, spec 4.10a (L8)
export interface CreatedCompany { companyId: string }
export type ChecklistCode = ChecklistItem['code'];
// RecordRow typed for kind 'account' (master plan 2.7). A TYPE ALIAS, not an interface: it must stay assignable to the kit's `RecordRow` index signature.
export type AccountRow = { id: string; version: number; active: boolean; inUse: boolean; code: string; name: string; nameTh: string;
  nameEn?: string; parent?: string; postable: boolean; class: AccountClass; subClass: string;
  dbdLine?: (typeof DBD_LINES)[number]; pnd50Box?: (typeof PND50_BOXES)[number];
  /** server-built display text ("แผนก: บังคับ, ..."); the structured rules are `AccountRuleRow` */ dimensionRules?: string };
export interface AccountBody { code: string; nameTh: string; nameEn?: string; parent?: string; postable?: boolean; class: AccountClass;
  subClass: string; dbdLine?: string; pnd50Box?: string }
export type UpdateAccountBody = AccountBody & { version: number };
export interface RecordActiveBody { active: boolean; version: number } // shared with documents.ts record routes
export interface PostingRuleBody { level: PostingLevel; key?: string; role: AccountingRole; accountCode: string }
export interface UpdatePostingRuleBody { accountCode: string; version: number }
export interface ExpenseCategoryBody { code: string; nameTh: string; accountCode?: string; recoverableVat: boolean; capex?: boolean;
  assetClass?: string; defaultWhtType?: string; parent?: string; active?: boolean }
export type UpdateExpenseCategoryBody = Omit<ExpenseCategoryBody, 'code'> & { version: number };
export interface DimensionTypeBody { key: string; nameTh: string }
export interface UpdateDimensionTypeBody { nameTh: string; version: number }
export interface DimensionValueBody { code: string; nameTh: string }
export interface UpdateDimensionValueBody { nameTh?: string; active?: boolean; version: number }
export interface AccountRulesBody { rules: Record<string, DimensionRule>; version: number }
export interface ClosePeriodBody { acknowledge: { code: ChecklistCode; count: number }[] }
export interface ReasonBody { reason: string }
export interface TbQuery { asOf?: IsoDate; dimension?: string /* type:value */; includeZero?: 'true'; groupBy?: string }
export interface GlQuery { account: string; from?: IsoDate; to?: IsoDate; party?: string /* party id */; dimension?: string }
export interface GjQuery { from?: IsoDate; to?: IsoDate; account?: string /* code prefix */; source?: string /* doc type | BANK | STL | YC | form */ }

// ---- 5.2 error codes: the ledger-owned codes -> HTTP status (the SP3 codes the routes reuse stay in platform.ts ERROR_CODES) ----
export const LEDGER_ERROR_CODES = {
  'ledger.account_invalid': 422, 'ledger.control_account': 422, 'ledger.party_invalid': 422, 'ledger.invariant': 500, 'ledger.account_not_found': 404,
  'posting.account_invalid': 422, 'posting.class_mismatch': 422, 'posting.control_account': 422, 'posting.control_level': 422, 'posting.control_in_use': 409,
  'posting.key_invalid': 422, 'posting.duplicate': 422, 'posting.default_required': 409, 'posting.category_rule': 409, 'posting.rule_not_found': 404,
  'posting.preview_type': 422, 'posting.unresolved': 422, 'posting.invalid_rule': 422,
  'account.in_use': 422, 'account.controlled': 422, 'account.mapped': 409, 'account.bank_bound': 409, 'account.scheduled': 409, 'account.has_children': 409, 'account.has_balance': 409,
  'category.not_found': 404, 'category.in_use': 409, 'category.cycle': 422,
  'dimension.not_found': 404, 'dimension.duplicate': 422, 'dimension.max_types': 422, 'dimension.in_use': 409, 'dimension.rule_invalid': 422,
  'period.not_found': 404, 'period.invalid': 422, 'period.already_closed': 409, 'period.order': 422, 'period.blocked': 422, 'period.warnings': 422, 'period.not_closed': 409,
  'period.reason_required': 422, 'period.reopen_order': 422, 'period.closed': 422, 'period.year_closed': 422, 'period.year_already_closed': 409, // L-F7: the 409 of closing a closed year
  'period.year_months_open': 422, 'period.year_not_ended': 422, 'period.year_order': 422, 'period.year_not_closed': 409,
  'filing.locked': 409, 'report.not_built': 404, 'report.bad_param': 422, 'party.not_found': 404,
} as const satisfies Record<string, number>;
export type LedgerErrorCode = keyof typeof LEDGER_ERROR_CODES;

// ---- 5.3 routes: rows 1-36 of the spec table, in order (row 35 is three entries) ----
const none = { idempotency: 'none', concurrency: 'none' } as const;
const body = { idempotency: 'none', concurrency: 'version-body' } as const;
const query = { idempotency: 'none', concurrency: 'version-query' } as const;
const NF = 'record.not_found', VC = 'record.version_conflict', INV = 'record.invalid';
export const ROUTES: RouteSpec[] = [
  { method: 'GET', path: '/records/account', auth: 'session', permission: 'ledger.read', agent: true, ...none, response: 'Page<AccountRow>', errors: [] },
  { method: 'GET', path: '/records/account/{id}', auth: 'session', permission: 'ledger.read', agent: true, ...none, response: 'AccountRow', errors: [NF] },
  { method: 'POST', path: '/records/account', auth: 'session', permission: 'ledger.coa.manage', agent: false, idempotency: 'required', concurrency: 'none', request: 'AccountBody', response: 'AccountRow (201)', errors: [INV], audit: 'record.account.create' },
  { method: 'PUT', path: '/records/account/{id}', auth: 'session', permission: 'ledger.coa.manage', agent: false, ...body, request: 'UpdateAccountBody', response: 'AccountRow', errors: [NF, VC, INV, 'account.in_use', 'account.controlled'], audit: 'record.account.update' },
  { method: 'POST', path: '/records/account/{id}/active', auth: 'session', permission: 'ledger.coa.manage', agent: false, ...body, request: 'RecordActiveBody', response: 'AccountRow (already there: no write, no audit)',
    errors: [NF, VC, 'account.mapped', 'account.bank_bound', 'account.scheduled', 'account.has_children', 'account.has_balance'], audit: 'record.account.activate | record.account.deactivate' },
  { method: 'GET', path: '/accounting/journal-accounts', auth: 'session', permission: (p) => (p.for === 'OB' ? 'doc.OB.create' : 'doc.JV.create'), rule: '?for=OB: doc.OB.create', agent: true, ...none, response: 'PostableAccount[]', errors: [] },
  { method: 'GET', path: '/finance/postable-accounts', auth: 'session', permission: 'bank.reconcile', agent: true, ...none, response: 'PostableAccount[]', errors: [] },
  { method: 'GET', path: '/settings/posting/rules', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...none, response: 'PostingRulesView', errors: [] },
  { method: 'POST', path: '/settings/posting/rules', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...none, request: 'PostingRuleBody', response: 'PostingRuleRow (201)',
    errors: [INV, 'posting.key_invalid', 'posting.account_invalid', 'posting.class_mismatch', 'posting.control_account', 'posting.control_level', 'posting.control_in_use', 'posting.duplicate'], audit: 'posting.rule.create' },
  { method: 'PUT', path: '/settings/posting/rules/{id}', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...body, request: 'UpdatePostingRuleBody', response: 'PostingRuleRow (same account: no write)',
    errors: ['posting.rule_not_found', VC, 'posting.account_invalid', 'posting.class_mismatch', 'posting.control_account', 'posting.control_in_use'], audit: 'posting.rule.update' },
  { method: 'DELETE', path: '/settings/posting/rules/{id}', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...query, response: '{ok:true}',
    errors: ['posting.rule_not_found', VC, 'posting.default_required', 'posting.control_in_use', 'posting.category_rule'], audit: 'posting.rule.delete' },
  { method: 'POST', path: '/settings/posting/preview', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...none, request: 'PostingPreviewRequest', response: 'PostingPreviewResult (read-only POST: writes nothing)', errors: ['posting.preview_type'] },
  { method: 'GET', path: '/settings/expense-categories', auth: 'session', rule: 'any member', agent: true, ...none, response: 'ExpenseCategoriesView', errors: [] },
  { method: 'POST', path: '/settings/expense-categories', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...none, request: 'ExpenseCategoryBody', response: 'ExpenseCategoryItem (201)',
    errors: [INV, 'posting.account_invalid', 'posting.class_mismatch', 'posting.control_account', 'category.cycle'], audit: 'category.create' },
  { method: 'PUT', path: '/settings/expense-categories/{code}', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...body, request: 'UpdateExpenseCategoryBody', response: 'ExpenseCategoryItem',
    errors: ['category.not_found', VC, INV, 'posting.account_invalid', 'posting.class_mismatch', 'posting.control_account', 'category.cycle'], audit: 'category.update' },
  { method: 'DELETE', path: '/settings/expense-categories/{code}', auth: 'session', permission: 'ledger.posting.manage', agent: false, ...query, response: '{ok:true}', errors: ['category.not_found', VC, 'category.in_use'], audit: 'category.delete' },
  { method: 'GET', path: '/settings/dimensions', auth: 'session', rule: 'any member', agent: true, ...none, response: 'DimensionsView', errors: [] },
  { method: 'POST', path: '/settings/dimensions', auth: 'session', permission: 'settings.manage', agent: false, ...none, request: 'DimensionTypeBody', response: 'DimensionTypeRow (201)', errors: [INV, 'dimension.duplicate', 'dimension.max_types'], audit: 'dimension.type.create' },
  { method: 'PUT', path: '/settings/dimensions/{key}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'UpdateDimensionTypeBody', response: 'DimensionTypeRow', errors: ['dimension.not_found', VC, INV, 'dimension.duplicate'], audit: 'dimension.type.update' },
  { method: 'DELETE', path: '/settings/dimensions/{key}', auth: 'session', permission: 'settings.manage', agent: false, ...query, response: '{ok:true} (its account rules go with it, kept in the audit `before`)', errors: ['dimension.not_found', VC, 'dimension.in_use'], audit: 'dimension.type.delete' },
  { method: 'POST', path: '/settings/dimensions/{key}/values', auth: 'session', permission: 'settings.manage', agent: false, ...none, request: 'DimensionValueBody', response: 'DimensionValueRow (201)', errors: ['dimension.not_found', INV], audit: 'dimension.value.create' },
  { method: 'PUT', path: '/settings/dimensions/{key}/values/{code}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'UpdateDimensionValueBody', response: 'DimensionValueRow', errors: ['dimension.not_found', VC, INV], audit: 'dimension.value.update' },
  { method: 'DELETE', path: '/settings/dimensions/{key}/values/{code}', auth: 'session', permission: 'settings.manage', agent: false, ...query, response: '{ok:true}', errors: ['dimension.not_found', VC, 'dimension.in_use'], audit: 'dimension.value.delete' },
  { method: 'GET', path: '/settings/dimensions/account-rules', auth: 'session', permission: 'settings.manage', agent: false, ...none, response: '{items: AccountRuleRow[]}', errors: [] },
  { method: 'PUT', path: '/settings/dimensions/account-rules/{code}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'AccountRulesBody', response: 'AccountRuleRow (version = the account\'s)', errors: ['dimension.rule_invalid', VC], audit: 'dimension.rules.update' },
  { method: 'GET', path: '/periods', auth: 'session', permission: 'ledger.read', agent: true, ...none, response: 'PeriodsView', errors: [] },
  { method: 'GET', path: '/periods/checklist', auth: 'session', permission: 'ledger.read', agent: true, ...none, response: '{items: ChecklistItem[]}', errors: ['period.invalid'] },
  { method: 'POST', path: '/periods/{month}/close', auth: 'session', permission: 'ledger.period.close', agent: false, ...none, request: 'ClosePeriodBody', response: 'PeriodsView (no version: state-guarded under the row lock)',
    errors: ['period.not_found', 'period.already_closed', 'period.order', 'period.blocked', 'period.warnings'], audit: 'period.close' },
  { method: 'POST', path: '/periods/{month}/reopen', auth: 'session', permission: 'ledger.period.reopen', agent: false, ...none, request: 'ReasonBody', response: 'PeriodsView',
    errors: ['period.not_found', 'period.not_closed', 'period.reason_required', 'period.year_closed', 'period.reopen_order'], audit: 'period.reopen' },
  { method: 'POST', path: '/periods/year/{year}/close', auth: 'session', permission: 'ledger.period.close', agent: false, ...none, request: '{}', response: 'PeriodsView',
    errors: ['period.not_found', 'period.year_already_closed', 'period.year_months_open', 'period.year_not_ended', 'period.year_order', 'period.blocked'], audit: 'period.year_close' },
  { method: 'POST', path: '/periods/year/{year}/reopen', auth: 'session', permission: 'ledger.period.reopen', agent: false, ...none, request: 'ReasonBody', response: 'PeriodsView',
    errors: ['period.year_not_closed', 'filing.locked', 'period.reason_required', 'period.year_order'], audit: 'period.year_reopen' },
  { method: 'GET', path: '/reports/trial-balance', auth: 'session', permission: 'report.read', agent: true, ...none, request: 'TbQuery', response: 'ReportModel', errors: ['report.bad_param'] },
  { method: 'GET', path: '/reports/general-ledger', auth: 'session', permission: 'report.read', agent: true, ...none, request: 'GlQuery', response: 'ReportModel', errors: ['report.bad_param', 'ledger.account_not_found', 'party.not_found'] },
  { method: 'GET', path: '/reports/general-journal', auth: 'session', permission: 'ledger.read', agent: true, ...none, request: 'GjQuery', response: 'ReportModel', errors: ['report.bad_param'] },
  { method: 'GET', path: '/reports/trial-balance/export', auth: 'session', permission: 'report.read', agent: true, ...none, request: 'TbQuery', response: 'text/csv; charset=utf-8 (BOM, CRLF, headers in the locale cookie\'s language, formula cells prefixed \', plain negative money kept)', errors: ['report.bad_param'] },
  { method: 'GET', path: '/reports/general-ledger/export', auth: 'session', permission: 'report.read', agent: true, ...none, request: 'GlQuery', response: 'text/csv; charset=utf-8', errors: ['report.bad_param', 'ledger.account_not_found', 'party.not_found'] },
  { method: 'GET', path: '/reports/general-journal/export', auth: 'session', permission: 'ledger.read', agent: true, ...none, request: 'GjQuery', response: 'text/csv; charset=utf-8', errors: ['report.bad_param'] },
  { method: 'POST', path: '/companies', auth: 'session', rule: 'signed-in user', agent: false, idempotency: 'required', concurrency: 'none', request: 'CreateCompanyBody', response: 'CreatedCompany (201; a replay returns the first body)',
    errors: [INV, 'company.fiscal_year_unsupported', 'idempotency.key_required', 'idempotency.key_reused'], audit: 'company.create' },
];
