// SP4.2 documents contract, CONTRACT_VERSION 1.0 (docs/specs/SP4.2-masters-documents.md section 5; master plan docs/plans/2026-10-27-sp2-contract-freeze.md section 2).
// FROZEN once Ham approves the spec: a change is an ADR + Ham's approval + a version bump (plan section 2.4). Hash-checked via FROZEN.json.
// A LEAF: type-only imports, no runtime import (the constants below are plain data). The old paths (domain/types, domain/doc-types, domain/descriptors,
// lib/api/endpoints, records/tax-numbering-approvals, records/auth) re-export from here. `DocType` stays in domain/types.ts: it is the one declaration
// the platform and ledger freezes already hash ("../domain/types.ts#DocType"), so moving it would change those two hashes.
// Type-specific extension fields (allocations, whtFrozen, asset, dp, payroll, opening ...) are frozen WITH the module that owns the type (spec 5.2); they stay in the types below, optional.
import type { DocType } from '@/domain/types';
import type { Actor } from './platform';
import type { JournalPreview } from './ledger';
import type { IsoDate, Money } from './scalars';
import type { RouteSpec } from './route-spec';

export const CONTRACT_VERSION = '1.0';

// ---- 5.1 types moved verbatim from the mock (with the deltas of the 2026-12-11 re-sync) ----
export type Qty = string;     // decimal string, up to 4 dp
export type CorrectionClass = 'N' | 'L' | 'T';
export type DocStatus = 'draft' | 'pending' | 'approved' | 'issued' | 'partly_settled' | 'settled' | 'cancelled' | 'replaced';
export type TaxCode = 'S7' | 'Z0' | 'EX'; // standard 7 %, zero-rated, exempt
/** S-02-2: a party's VAT registration is one of three; `unknown` is never silently turned into a default. */
export type VatStatus = 'yes' | 'no' | 'unknown';
export interface PartySummary { id: string; kind: 'customer' | 'vendor' | 'employee'; code: string; name: string; taxId?: string;
  branchCode?: string; vatStatus: VatStatus; address?: string; paymentTermDays: number; defaultWhtTypeCode?: string;
  usualItemIds?: string[]; entityKind: 'individual' | 'juristic' | 'foreign';
  nameEn?: string; notes?: string; partyGroup?: string; contact?: { phone?: string; email?: string };
  /** Vendor remittance details. */ bankAccount?: { bankName?: string; accountNo?: string; accountName?: string };
  /** Foreign vendor registered under VAT-D (PP.36 not filed). */ vatDRegistered?: boolean;
  /** FN3: the other side of a customer that is also a vendor (and back): netting (หักกลบ) is offered between the two. */ linkedPartyId?: string;
  /** Employee parties (PY1): the payroll master. The national ID is `taxId`, the bank details `bankAccount`; `name` is title + first + last name. */
  payroll?: { titleName?: string; firstName: string; lastName: string; startDate: IsoDate; endDate?: IsoDate; salary: Money; ssoRegistered: boolean;
    maritalStatus: 'single' | 'married'; spouseHasIncome: boolean; children: number; otherAllowances: Money } }
export interface ItemSummary { id: string; code: string; name: string; kind: 'good' | 'service'; unit: string;
  unitPrice: Money; taxCode: TaxCode; whtTypeCode?: string;
  /** Where the item is offered: sales documents, purchase documents, or both. */ usage: { sales: boolean; purchase: boolean };
  /** Purchase items: the expense category (fixture `expense-categories`) that picks the account. */ expenseCategory?: string;
  /** Default true; an inactive item is not offered in type-ahead (documents keep their line). */ active?: boolean }
export interface DocLine { id: string; itemId?: string; description: string; qty: Qty; unit: string; unitPrice: Money;
  discountPct?: string; taxCode: TaxCode; dimensions?: Record<string, string>; sourceLineId?: string;
  /** Engine-set only (CN / DN from a correction): this signed amount IS the line's VAT instead of rate x net. Stripped from API input. */
  vatOverride?: Money;
  /** PV lines: the WHT type of this line's income (fixture `[SP-R]`); `expenseCategory` picks the expense account (SP0 5.5). */
  whtTypeCode?: string; expenseCategory?: string;
  /** ST2c: the account this purchase line's Expense / FixedAsset role resolved to when its journal was last written (issue / revise / reissue), frozen like the category (C1): no reader re-derives it from today's rules. */ postedAccount?: string;
  /** PV service line paid to a foreign payee: the service is used in Thailand, so PP.36 reverse-charge VAT applies (feeds TX2). Engine-defaulted for a foreign payee. */ pnd36?: boolean;
  /** EX line with VAT: the vendor's tax invoice behind it (ม.82/3, ม.86/4). Without all four details the line's VAT is cost (InputVatUnclaimed), never input VAT; with them the claim window of the invoice date applies, per line. */
  vendorInvoice?: VendorInvoice;
  /** JV line (AC1): the account, and ONE of debit / credit (the other '0.00'). The journal posts these verbatim. `partyId` only for an account that needs one (none today). */
  accountCode?: string; debit?: Money; credit?: Money; partyId?: string;
  /** PR line (PY1): the employee (a party of kind 'employee') and what is paid / withheld this run. Pay, PIT, SSO, net, YTD are the server's (`compute.payroll`), never typed. */
  employeeId?: string; pay?: PayItems }
/** What a payroll run pays one employee, typed by the accountant. `salary` is the full monthly salary (the server prorates a joiner / leaver); blank money = 0.00. */
export interface PayItems { salary: Money; overtime?: Money; allowance?: Money; bonus?: Money; otherIncome?: Money; otherDeduction?: Money }
/** One employee's payslip figures as the server computed them. */
export interface PayslipLine { employeeId: string; name: string; gross: Money; pit: Money; sso: Money; ssoEmployer: Money;
  otherDeduction: Money; net: Money; proratedDays?: number; ytdIncome: Money; ytdPit: Money }
export interface PayrollTotals { gross: Money; pit: Money; sso: Money; ssoEmployer: Money; net: Money }
/** [SP-R] the tax and social-security tables a slip was computed with (A.7). Frozen on every slip, so a later table change never touches an issued slip. */
export interface PayrollTables { version: string; expenseRateBp: number; expenseCap: Money; personal: Money; spouse: Money; child: Money; ssoAllowanceCap: Money;
  bands: { upTo?: Money; rateBp: number }[]; ssoRateBp: number; ssoFloor: Money; ssoCeiling: Money }
/** The employee as the slip saw them (frozen at issue). */
export interface EmployeeSnapshot { name: string; nationalId?: string; maritalStatus: 'single' | 'married'; spouseHasIncome: boolean; children: number; otherAllowances: Money;
  ssoRegistered: boolean; salary: Money; startDate: IsoDate; endDate?: IsoDate }
/** A frozen slip (CLAUDE.md freeze rule): everything it was computed from (`items`, `employee`, `tables`, the year-to-date `prior` it took, the SSO already withheld in the month, whether an earlier run of the month exists) and what came out. */
export interface PayrollSlip extends PayslipLine { items: PayItems; employee: EmployeeSnapshot; tables: PayrollTables; month: string;
  prior: { income: Money; pit: Money; sso: Money }; monthSso: Money; sameMonthPrior: boolean; salaryPaid: Money; daysInMonth: number; ytdSso: Money }
/** PR, server-owned (never accepted from a caller): the run's frozen slips. */
export interface PayrollData { month: string; slips: PayrollSlip[] }
/** The vendor's tax invoice an expense-claim line carries: who issued it (name, TIN), its number and its date. */
export interface VendorInvoice { vendorName: string; vendorTin: string; number: string; date: IsoDate;
  /** The employee confirms it is a FULL tax invoice made out to the company (ม.86/4): only then is its VAT claimable; false or absent = cost. */ fullTaxInvoice?: boolean }
export type WhtMode = 'deduct' | 'grossup_once' | 'grossup_always';
/** One settled open item of an RC / PV: `amount` clears the target, `wht` is what the customer withheld (RC) on that part. */
export interface Allocation { targetId: string; targetType: DocType; targetNumber?: string; amount: Money; wht?: Money;
  whtTypeCode?: string; certNumber?: string;
  /** Engine-set: the party of the target document, i.e. the party who withheld (the 50 tawi belongs to them) and whose AR this clears. */ partyId?: string }
export interface DocHeader { partyId?: string; documentDate: IsoDate; dueDate?: IsoDate; reference?: string;
  notes?: string; dimensions?: Record<string, string>; priceIncludesVat?: boolean;
  whtMode?: WhtMode; bankAccountId?: string; paymentMethod?: 'transfer' | 'cash' | 'cheque';
  /** RC / PV: the account the money moved through, as it was when the document was issued / last revised (frozen at issue: a later rename or re-number of the account never changes a reprint). Server-owned; a draft has none and prints the live account. */
  bankSnapshot?: { kind: 'bank' | 'cash'; bankName?: string; accountNo?: string; accountName: string };
  cheque?: { number: string; date: IsoDate; bank: string };
  /** RC: the unallocated remainder kept as a customer deposit (Cr CustomerDeposit); S4 owns the editor field. PV (FN3): the part paid in advance to the vendor, kept as a prepayment (Dr VendorPrepayment). */ depositAmount?: Money;
  /** CN / DN: the tax invoice this note adjusts. Server-owned: the note's customer and reference follow it. */ refDocId?: string;
  /** CN / DN: a code from REASON_CODES (reference data [SP-R]); OTHER needs reasonText. The paper prints the Thai wording, never the code. */ reasonCode?: string; reasonText?: string;
  /** PB / PCN / PDN: the number and date printed on the VENDOR's document (we record it, the vendor issued it). On a PB / PDN the date is the vendor's TAX INVOICE date (ม.82/3): the claim window starts at its month; absent = the document date, never after it. */ vendorDocNumber?: string; vendorDocDate?: IsoDate;
  /** PB / PCN / PDN (VAT company): the month 'YYYY-MM' the input VAT is claimed in, the month of the vendor's tax invoice .. +6 (I6, ม.82/3); the server fills that month at issue. A PCN has none: it is filed in the month of its document date. */ claimPeriod?: string;
  /** PB / PDN of a VAT company: the claim window of the vendor's tax invoice had closed when the document was recorded (ม.82/3), so its VAT is cost; a PCN follows its bill. Server-derived at issue and revise. */ inputVatForfeited?: boolean;
  /** PB / PCN / PDN: the vendor's VAT status when the document was ISSUED (M2; a PCN inherits its bill's). Server-owned: the ม.82/5 check judges against it, not the live party master. */ vendorVatRegistered?: boolean;
  /** WT (50 ทวิ, server-written when its PV is issued): the return the tax falls on, the WHT type, its income type and the tax withheld. */ whtForm?: 'PND2' | 'PND3' | 'PND53' | 'PND54'; whtTypeCode?: string; whtIncomeType?: string; whtTax?: Money;
  /** PB: the vendor paperwork is complete (เอกสารครบ). Absent = complete; `false` still issues but the Home inbox counts it (HC1). */ complete?: boolean;
  /** OB, server-owned (never accepted from a caller): a frozen open item (`obSide`) or in-transit bank item (`obKind`) of the opening-balance batch `obBatchId`. */ obBatchId?: string; obSide?: ObSide; obKind?: 'DIT' | 'OP';
  /** JV (accrual): on issue the system posts the reversing entry on day 1 of the next month. */ autoReverse?: boolean;
  /** JV, server-owned (never accepted from a caller): the JV this one reverses; `autoReversal` = the system's own reversal of an `autoReverse` accrual. */ reversalOf?: string; autoReversal?: true;
  /** JV, server-owned (AC4): this JV is the run of an amortisation schedule for the plan month `scheduleMonth`. */ scheduleId?: string; scheduleMonth?: string;
  /** TI / IV, server-owned (AC5): this invoice IS the sale of a fixed asset; its journal is the frozen disposal entry, not revenue. Never accepted from a caller. */ disposal?: Disposal & { faId: string; faNumber?: string } }
/** AC5 fixed assets. Everything here is FROZEN when the asset is registered / disposed (CLAUDE.md freeze rule): cost, salvage, life, start, class, opening accumulated and the account codes. `accumulated` / `nbv` are the server's running figures (opening + live depreciation rows + disposal partial). */
export type FaSource = { kind: 'bill'; docId: string; lineId: string } | { kind: 'ob'; docId: string; rowId: string };
export interface FaCodes { cost: string; accumulated: string; expense: string; gain: string; loss: string }
/** The disposal entry's figures, frozen: `accumulated` includes the disposal-month `partial`; `gainLoss` is absolute (`outcome` says which side). `codes.ar` / `codes.vat` only for a sale. */
export interface Disposal { date: IsoDate; kind: 'sale' | 'write_off'; name: string; cost: Money; accumulated: Money; partial: Money; nbv: Money; proceeds?: Money; vat?: Money;
  outcome: 'gain' | 'loss' | 'none'; gainLoss: Money; codes: FaCodes & { ar?: string; vat?: string }; tiId?: string; buyerId?: string }
export interface AssetData { name: string; assetClass: string; cost: Money; salvage: Money; lifeMonths: number; method: 'straight_line'; startDate: IsoDate; /** the first month a depreciation run may cover (start month; an opening-balance asset: the month after the cut-off) */ depFrom: string;
  /** AC7a: set only when the asset was registered after a run already covered its natural first month: that month (depFrom is then the month after the latest run). The first run's row catches the months up. */ catchUpFrom?: string;
  opening: Money; source: FaSource; codes: FaCodes; accumulated: Money; nbv: Money; disposed?: Disposal }
export interface DpRow { assetId: string; assetNumber?: string; name: string; assetClass: string; amount: Money; expenseCode: string; accumulatedCode: string; /** AC7a: on the asset's first row only - the months (from `from`, `months` of them, counting the run month) the amount adds up */ catchUp?: { from: string; months: number } }
export interface DpData { month: string; rows: DpRow[] }
/** AC3 opening balances. `side`: AR / AP = customer / vendor invoices, EMP = owed to an employee (2180), DEP = customer deposit (2140), PRE = vendor prepayment (1140). */
export type ObSide = 'AR' | 'AP' | 'EMP' | 'DEP' | 'PRE';
/** `id` and `partyName` are server-owned (set at issue / revise: the id survives a revise that echoes it, the name is the party's AS OF that write and never re-read). */
export interface ObOpenItem { id?: string; partyName?: string; side: ObSide; partyId: string; docNumber: string; docDate: IsoDate; dueDate?: IsoDate; amount: Money }
export interface ObAsset { /** server-owned (AC5): survives a revise that echoes it; the fixed asset registered from this row points at it */ id?: string; name: string; assetClass: string; cost: Money; accumulated: Money; acquired: IsoDate; lifeMonths: number }
export interface ObPayrollYtd { employeeId: string; income: Money; pit: Money; sso: Money }
/** One bank / cash account: the statement balance at the cut-off (signed) and its in-transit items (deposits in transit / outstanding payments). GL line = statement + deposits - payments. */
export interface ObBank { accountId: string; statement: Money; inTransit: { id?: string; kind: 'deposit' | 'payment'; date: IsoDate; description: string; amount: Money }[] }
/** `codes` is server-owned: the account each role / asset class / bank account resolved to AS OF the issue or revise that wrote it (the journal reads these, never the live posting rules). */
export interface DocOpening { openItems: ObOpenItem[]; assets: ObAsset[]; payrollYtd: ObPayrollYtd[]; bank: ObBank[]; codes?: Record<string, string> }
/** What the opening-balance check says (compute): each controlled account against its step (`tb` = the trial-balance line, `sub` = the step total, both debit-normal), and the 3900 plug. */
export interface ObCheck { debit: Money; credit: Money; plug: Money; plugSide: 'Dr' | 'Cr' | null; ties: { key: string; label: string; code: string; tb: Money; sub: Money; ok: boolean }[] }
/** ADR-0014 / SP0 I2: VAT is computed ONCE per document per rate; `vat` here is the stored VAT_r (SP4.3 computes it; the mock does not fill it yet). */
export interface TaxCodeTotal { taxCode: TaxCode; rateBp: number /** basis points, 700 = 7 %; the rate USED, @frozen issue */; base: Money; vat: Money }
/** One line's stored amounts; `vat` is the line's share of its code's VAT_r (display allocation, not a second source). */
export interface LineAmount { id: string; net: Money; vat: Money; total: Money }
/** DELTA (§4.3.2): a warning of the type that needs an acknowledgement before issue, and the person's answer to it. */
export interface DocWarning { code: string; message: string; needsReason: boolean }
export interface Confirmation { code: string; reason?: string }
export interface StoredConfirmation extends Confirmation { by: Actor; at: string; revision: number }
/** `cash` = money that moves: received (RC) / paid (PV). `wht` = withholding tax of the document. */
export interface DocTotals { gross: Money; discount: Money; net: Money; vat: Money; total: Money; wht?: Money; cash?: Money;
  amountInWords: string;
  /** DELTA, @frozen issue: present on every type with tax-coded lines */ byTaxCode?: TaxCodeTotal[]; lineAmounts?: LineAmount[] }
/** `href`: where an exit button goes when the exit is a page elsewhere (the reconciliation lock: the bank line). */
export interface Lock { kind: 'period' | 'filing' | 'settlement' | 'reconciliation' | 'reversal' | 'schedule' | 'asset' | 'payroll'; reason: string; exits: string[]; href?: string }
/** Document marks: facts about the document that are not status (customer accepted / rejected a QT, DO delivered, PO sent, SO closed). Never a revision. */
export type MarkKey = 'accepted' | 'rejected' | 'delivered' | 'sent';
export interface DocMarks { accepted?: { at: string; by: string }; rejected?: { at: string; by: string; reason: string };
  delivered?: { at: string; by: string }; sent?: { at: string; by: string }; closed?: { at: string; by: string; reason: string } }
/** One source line of a convertible document: what was ordered, taken by active conversions (drafts included) and left. */
export interface RemainingLine { lineId: string; description: string; unit: string; ordered: Qty; converted: Qty; remaining: Qty; closed: boolean }
/** PV: the withholding as it was when the voucher was issued / last changed by its own save (C1) - the ledger, the certificates, the paper and the invariants read this, never today's bills.
 *  `bases`: per settled bill and WHT type the base this voucher took (I1: cumulative per bill; `full` = the bill was paid up by this voucher, `billBase` = the bill's base of this type at that moment (B_paidUp, only with `full`), `clamped` = a later credit would have made it negative, so 0). `expense` / `cashDelta` are the gross-up figures (signed). */
export interface WhtFrozen { bases: { targetId: string; whtTypeCode: string; base: Money; clamped?: true; full?: true; billBase?: Money }[]; lines: WhtLine[]; expense: Money; cashDelta: Money }
export interface Doc { id: string; type: DocType; /** ST1 (I3): the seller as printed, frozen when the company's legal identity is edited so an issued document keeps the name it was issued under. */ sellerSnapshot?: PaperParty; /** ST4 (I3): the logo, stamp and the issuer's signature as they were at issue (and at every revise): references into `MockState.images`, never the pictures. */ issueLook?: IssueLook; number?: string; status: DocStatus; correctionClass: CorrectionClass;
  revision: number; version: number; header: DocHeader; party?: PartySummary; lines: DocLine[]; totals: DocTotals;
  outstanding?: Money; locks: Lock[]; createdBy: Actor; issuedAt?: string; allocations?: Allocation[]; whtFrozen?: WhtFrozen; /** OB batch (AC3): the steps behind the trial balance. */ opening?: DocOpening; /** FA (AC5): the registered asset. */ asset?: AssetData; /** DP (AC5): the depreciation run's frozen rows. */ dp?: DpData; /** PR (PY1): the payroll run's frozen slips. */ payroll?: PayrollData;
  /** CN / DN (ม.86/10): the invoice's net, the correct value after this note, the difference and its VAT, taken when the note is issued; the paper prints these. Server-written. */
  adjustSnapshot?: { originalNet: Money; correctNet: Money; diffNet: Money; vat: Money };
  cancel?: { reasonCode: string; reasonText: string; at: string }; replacedById?: string; replacesId?: string; marks?: DocMarks;
  /** SO / DO / PO / QT: conversion progress text, derived on every read from the active links (never stored). */ progress?: string;
  /** How many times the print action was used on this issued document (derived from the print log on every read, never stored); 0 / absent = not printed yet, so the next print is the ต้นฉบับ. */ printCount?: number;
  /** An agent-created document: the id of the agent's check report ("ดูรายงานการตรวจ"). */ agentReportId?: string;
  /** Approval trail (§7.6), server-written: who sent the document for approval and who approved it. Gone when the document goes back to draft. */
  approval?: { submittedBy: Actor; submittedAt: string; approvedBy?: Actor; approvedAt?: string; /** The total the approver approved (server-written): a later revise above it needs approval again (C1). */ amount?: Money };
  /** Who last changed the money of this document (a draft save, a revise; server-written): with self-approval off this person cannot approve it either (I2). Absent = the creator. */
  moneyBy?: Actor;
  /** A DRAFT the approval policy wants approved before it can be issued (derived on every read from the policy and the total, never stored): the screen offers submit / approve-and-issue. */
  approvalRequired?: boolean;
  /** DELTA, server-owned, @frozen issue (an N / L revise step appends new codes, §4.3.2) */ confirmations?: StoredConfirmation[] }
/** One approval rule of a company (ST3 edits them): `minAmount` = approval is needed only ABOVE this total; `selfApproval` = the creator may approve their own document. */
export interface ApprovalPolicy { companyId: string; docType: DocType; enabled: boolean; minAmount?: Money; selfApproval: boolean }
/** D-30: what an attached file is evidence of. Labels live in messages (`attachments.category.*`). */
export type AttachmentCategory = 'customer_po' | 'purchase_order' | 'delivery' | 'vendor_tax_invoice' | 'receipt' | 'transfer_slip'
  | 'contract' | 'photo' | 'wht_certificate' | 'government' | 'other';
/** DELTA (master plan §2.7): no bytes in responses; `contentUrl` streams the file. Format (ruling 2026-12-17): the
 *  content route's path relative to the API version root, `/docs/{type}/{id}/attachments/{attId}/content` — no host,
 *  no version prefix; a client prefixes its own base (the browser `/bff/v1`) and opens it with its session. */
export interface Attachment { id: string; docId: string; category: AttachmentCategory; name: string; size: number; mime: string; contentUrl: string; at: string; by: string }
export interface DocSummary { id: string; type: DocType; number?: string; status: DocStatus; documentDate: IsoDate;
  partyName: string; total: Money; outstanding?: Money; dueDate?: IsoDate; reference?: string; createdByAgent: boolean; marks?: DocMarks; progress?: string;
  /** WT: the return the tax falls on, the income type, the income and the tax withheld (list columns) */ wht?: { form: string; incomeType: string; income: Money; tax: Money } }
export type LinkKind = 'converted_from' | 'settles' | 'adjusts' | 'groups' | 'replaces' | 'issues';
/** `type` 'PRP' = the payment of a payroll run (PY3 m3); 'STL' = a settlement record (FN3), not a document: `number` is its id, `status` follows it (posted = issued, reversed = cancelled). */
export interface ChainNode { id: string; type: DocType | 'STL' | 'PRP'; number?: string; status: DocStatus; total: Money; progress?: string }
/** `from` = the document whose command created the link (DO→SO converted_from, RC→TI settles, CN→TI adjusts,
 *  BL→TI groups, new TI→old TI replaces, PV→WT issues); `to` = the document it refers to. */
export interface ChainEdge { from: string; to: string; kind: LinkKind; amount?: Money; qty?: Qty; active: boolean; wht?: Money }
export interface ChainGraph { rootId: string; nodes: ChainNode[]; edges: ChainEdge[] }
export interface ActivityEntry{ id: string; at: string; actor: Actor; action: string; detail?: string; reportId?: string }
export interface FieldChange { path: string; before: string | null; after: string | null }
export interface Revision { revision: number; at: string; actor: Actor; reason?: string; snapshot: Doc; diff: FieldChange[] }
export interface MissingItem { field: string; message: string; /** Set when the editor offers a specific exit for the refusal (`pv.input_vat_needs_bill` → the quick-bill dialog). */ code?: string }
export interface WhtLine { code: string; nameTh: string; form: 'PND2' | 'PND3' | 'PND53' | 'PND54'; base: Money; rate: string; tax: Money; income: Money; /** What the payee actually receives for this type: income - tax. */ net: Money }
export interface OpenItem { id: string; type: DocType; number: string; documentDate: IsoDate; dueDate?: IsoDate; total: Money; outstanding: Money }
export interface ComputeResult { lines: LineAmount[] /** = totals.lineAmounts when present */; totals: DocTotals;
  missing: MissingItem[]; /** Omitted without ledger.read (D-09). */ journal?: JournalPreview; whtLines?: WhtLine[]; /** DELTA, §4.3.2 */ warnings?: DocWarning[];
  /** JV: the server's Σ debit, Σ credit and their difference (the grid shows these, it never sums). */ balance?: { debit: Money; credit: Money; diff: Money }; /** OB: the sub-ledger ties and the 3900 plug. */ opening?: ObCheck;
  /** The approval policy needs this document approved before it can be issued (server-decided on the computed total, §7.6). */ approvalRequired?: boolean;
  allocation?: { allocated: Money; unallocated: Money; suggestedWht: { targetId: string; wht: Money; whtTypeCode?: string }[] };
  /** PR: one slip per employee row and the run totals, as the server computed them (the grid shows these, it never computes). */ payroll?: { slips: PayslipLine[]; totals: PayrollTotals } }
export interface CorrectionNote { type: 'CN' | 'DN'; fullCredit: boolean; priceIncludesVat: boolean;
  lines: DocLine[]; total: Money;
  taxLines: { taxCode: TaxCode; net: Money; vat: Money; total: Money }[] }
export interface CorrectionStep { order: number; action: 'revise' | 'cancel' | 'reissue' | 'issue_cn' | 'issue_dn';
  docId: string; docType: DocType; number?: string; summary: string; permission: string; note?: CorrectionNote; /** DELTA, §4.3.2 */ warnings?: DocWarning[] }
export interface CorrectionPlan { planId: string; planHash: string; steps: CorrectionStep[]; missingPermissions: string[];
  explanation: string }
export interface CorrectionResult { affected: { docId: string; type: DocType; number?: string; status: DocStatus }[] }
export interface SearchHit { kind: 'doc' | 'party' | 'page'; id: string; label: string; href?: string } // no href: the type's screens are not built yet (shown as text)
/** One payslip as printed (PY2): income items, deductions, net and its words, year to date - ready-made by the server from the frozen slip. `nationalId` is masked (last four digits only). */
export interface PayslipPaperModel { employeeId: string; name: string; nationalId?: string; period: string; payDate: IsoDate; proratedDays?: number; daysInMonth: number;
  income: { label: string; amount: Money }[]; deductions: { label: string; amount: Money }[]; gross: Money; totalDeductions: Money; net: Money; netInWords: string; ssoEmployer: Money;
  ytd: { income: Money; pit: Money; sso: Money }; note: string }
/** ST4 (I3), DELTA: `logo` / `stamp` / `signature` are opaque SP3 file ids (the mock keeps its image hashes); the issuer's name and position are copied. */
export interface IssueLook { logo?: string; stamp?: string; signature?: string; issuerName?: string; issuerPosition?: string }
/** ST4: the print options of one document type (a display option read at print time; it never changes a frozen figure). */
export interface PrintTemplate { companyId: string; type: DocType; showLogo: boolean; showStamp: boolean; showSignature: boolean; /** absent = the type's own labels */ signatureLabels?: string[]; version: number }
/** Printed party block. phone / nameEn are optional extras for the seller header. */
export interface PaperParty { name: string; nameEn?: string; address: string; phone?: string; taxId?: string; branchLabel?: string }
/** Everything the printed document shows, ready-made by the server: the paper never computes tax or totals. */
export interface PaperModel {
  titleTh: string; titleEn: string;            // 'ใบกำกับภาษี' / 'TAX INVOICE'
  copyLabel: 'ต้นฉบับ' | 'สำเนา';
  number: string; documentDate: IsoDate; dueDate?: IsoDate; reference?: string;
  /** Label of the due date on this paper (QT: 'ยืนราคาถึง'); default 'ครบกำหนดชำระ'. */ dueLabel?: string;
  /** N-class revision of a quotation / order: 'ฉบับแก้ไขครั้งที่ n', printed on every page. */ revisionLabel?: string;
  seller: PaperParty; buyer: PaperParty;
  lines: { no: number; description: string; qty: Qty; unit: string; unitPrice: Money; amount: Money; taxCode: TaxCode; discountPct?: string;
    /** Receipt only: the tax the customer withheld on this settled document. */ wht?: Money }[];
  totals: DocTotals; notes?: string;
  /** VAT presentation supplied by the server, printed in order after the net row: zero-rated / exempt sales bases, then the VAT line. */
  vatLines?: { label: string; amount: Money }[]; // omitted for a non-VAT company: no VAT row, no net-before-tax row
  /** Receipt only: how the money came in (method, bank account or cheque), one line printed by the server. */ payment?: string;
  /** CN / DN (ม.86/10): the tax invoice adjusted, its value, the correct value and the difference (this note's net; its VAT is totals.vat), all server-computed. */
  adjusts?: { number: string; date: IsoDate; originalNet: Money; correctNet: Money; diffNet: Money; reason: string };
  /** PV: the tax withheld per WHT type (income type + rate, the base and the tax), as the server computed it. */ whtLines?: { label: string; base: Money; tax: Money }[];
  /** Label of the party block when it is not the customer (PV: 'ผู้รับเงิน'). */ partyLabel?: string;
  /** WT (50 ทวิ, D-21): everything the certificate prints, server-built and frozen at the first print (I7). */
  certificate?: { form: 'PND1A' | 'PND2' | 'PND3' | 'PND53' | 'PND54'; /** PND1A (50 ทวิ for an employee, PY3): the SSO the employee paid in the year, printed in the funds field */ ssoPaid?: Money; sequence?: string; incomeType: string; incomeLabel: string; paidOn: IsoDate; income: Money; tax: Money; taxInWords: string;
    condition: 'withhold' | 'forever' | 'once'; voucher?: string };
  /** JV (ใบสำคัญทั่วไป): the account lines as posted, with the server's totals. */
  journal?: { lines: { no: number; accountCode: string; accountName: string; description: string; debit: Money; credit: Money }[]; debit: Money; credit: Money };
  replacementNote?: string;                    // 'ยกเลิกและออกแทนฉบับเดิม เลขที่ … ลงวันที่ …' (on the NEW document)
  /** PR (PY2): one payslip per employee, all read from the run's frozen slips (the paper computes nothing). */ payslips?: PayslipPaperModel[];
  voidMark?: { label: string; note?: string }; // cancelled / replaced originals: diagonal stamp on every page
  signatures: string[];                        // ['ผู้รับสินค้า/บริการ', 'ผู้รับเงิน', 'ผู้มีอำนาจลงนาม']
  /** ST4: the pictures (data URLs; a stored model keeps hashes until the template is applied) and who signed, on which line. An image is absent when the template hides it, the company has none or the document is a draft. */
  images?: { logo?: string; stamp?: string; signature?: string }; issuer?: { name?: string; position?: string; signatureAt?: string; stampAt?: string }
}

// ---- moved verbatim from domain/doc-types.ts (REASON_CODES stays there: carried item 30) ----
/** Statuses of a document that is in force (the one definition: engine, locks, invariants, action bar). */
export const LIVE: DocStatus[] = ['issued', 'partly_settled', 'settled'];
export type VatScope = 'vat-only' | 'non-vat-only' | 'both';
export interface DocTypeInfo { class: CorrectionClass; vat: VatScope; ledger: boolean; outstanding: boolean; printable: boolean }
export const DOC_TYPES: Record<DocType, DocTypeInfo> = {
  QT: { class: 'N', vat: 'both', ledger: false, outstanding: false, printable: true },
  SO: { class: 'N', vat: 'both', ledger: false, outstanding: false, printable: true },
  DO: { class: 'N', vat: 'both', ledger: false, outstanding: false, printable: true },
  BL: { class: 'N', vat: 'both', ledger: false, outstanding: false, printable: true },
  IV: { class: 'L', vat: 'non-vat-only', ledger: true, outstanding: true, printable: true },
  TI: { class: 'T', vat: 'vat-only', ledger: true, outstanding: true, printable: true },
  RC: { class: 'T', vat: 'both', ledger: true, outstanding: false, printable: true },
  CN: { class: 'T', vat: 'vat-only', ledger: true, outstanding: false, printable: true },
  DN: { class: 'T', vat: 'vat-only', ledger: true, outstanding: false, printable: true },
  PO: { class: 'N', vat: 'both', ledger: false, outstanding: false, printable: true },
  PB: { class: 'L', vat: 'both', ledger: true, outstanding: true, printable: false },
  PCN: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: false },
  PDN: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: false },
  PV: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: true },
  WT: { class: 'T', vat: 'both', ledger: false, outstanding: false, printable: true },
  EX: { class: 'L', vat: 'both', ledger: true, outstanding: true, printable: true },
  JV: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: true },
  FA: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: false },
  DP: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: false },
  PR: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: true },
  OB: { class: 'L', vat: 'both', ledger: true, outstanding: false, printable: false },
};
/** A document that carries an outstanding balance: the types flagged above, and the frozen open items of an opening-balance batch (type OB with `obSide`; the batch itself carries none). */
export const carriesBalance = (d: { type: DocType; header: { obSide?: string } }): boolean => DOC_TYPES[d.type].outstanding || (d.type === 'OB' && !!d.header.obSide);
export const CLASS = Object.fromEntries(Object.entries(DOC_TYPES).map(([t, i]) => [t, i.class])) as Record<DocType, CorrectionClass>;
export const isTypeAvailable = (t: DocType, vatRegistered: boolean) =>
  DOC_TYPES[t].vat === 'both' || (DOC_TYPES[t].vat === 'vat-only') === vatRegistered;
/** SP0 §7.7 (no RC: receipts are built from open items - settlement allocations - never by conversion). The engine refuses any pair not listed; a type's task enables its row's UI. */
export const CONVERSIONS: Partial<Record<DocType, DocType[]>> = {
  QT: ['SO', 'TI', 'IV'], SO: ['DO', 'TI', 'IV'], DO: ['TI', 'IV'], TI: ['BL', 'CN', 'DN'], IV: ['BL'],
  PO: ['PB', 'PV'], PB: ['PV'], EX: ['PV'],
};

/** D-12 / D-17: the open-item types a document allocates to (RC settles TI / IV; PV settles PB and EX only). The engine refuses any other target. */
export const SETTLES: Partial<Record<DocType, DocType[]>> = { RC: ['TI', 'IV', 'OB'], PV: ['PB', 'EX', 'OB'] };

/** SP0 7.8 Groups: the open-item types a billing statement lists (BL groups TI / IV). No ledger, no balance effect; the amounts are informational. */
export const GROUPS: Partial<Record<DocType, DocType[]>> = { BL: ['TI', 'IV'] };

/** Marks a document type can carry (SP1c S1). Only on a live document; a QT's rejection needs a reason. */
export const MARKS: Partial<Record<DocType, MarkKey[]>> = { QT: ['accepted', 'rejected'], DO: ['delivered'], PO: ['sent'] };

/** The conversion targets a user may actually use: offered by the type, available to the company, and creatable by the role (one filter for the action bar and the dialog). */
export const convertTargets = (offered: DocType[] | undefined, vatRegistered: boolean, permissions: string[]): DocType[] =>
  (offered ?? []).filter((x) => isTypeAvailable(x, vatRegistered) && permissions.includes(`doc.${x}.create`));

/** Types whose unconverted remainder can be closed (a mark, SP1c S2): the N-class documents that are converted onward line by line. */
export const CLOSEABLE: DocType[] = ['SO', 'DO', 'PO'];

/** Adjustment notes and the document each one adjusts (ADR-0002 analogue for purchases): CN / DN -> the tax invoice we issued, PCN / PDN -> the purchase bill we recorded. */
export const ADJUSTS: Partial<Record<DocType, DocType>> = { CN: 'TI', DN: 'TI', PCN: 'PB', PDN: 'PB' };
/** The decreasing note of each side (the credit): CN lowers a receivable, PCN lowers a payable. */
export const CREDIT_NOTES: DocType[] = ['CN', 'PCN'];


// ---- moved verbatim from domain/descriptors.ts ----
export type LineEditorKind = 'item' | 'amount' | 'account' | 'payroll' | 'none';
export type ListColumnKey = 'number' | 'date' | 'party' | 'total' | 'outstanding' | 'status' | 'dueDate' | 'reference' | 'progress' | 'marks' | 'whtForm' | 'whtIncome' | 'whtTax';
export type SavedViewKey = 'draft' | 'pending' | 'outstanding' | 'overdue' | 'cancelled' | 'agent' | 'pnd3' | 'pnd53' | 'pnd2' | 'pnd54';
export type HeaderFieldKey = 'documentDate' | 'dueDate' | 'reference' | 'notes' | 'bankAccount' | 'paymentMethod'
  | 'cheque' | 'whtMode' | 'claimPeriod' | 'vendorDocNumber' | 'vendorDocDate' | 'reason' | 'refDoc' | 'autoReverse' | 'complete';
export interface DocDescriptor {
  type: DocType;
  correctionClass: CorrectionClass;           // must equal DOC_TYPES[type].class (contract test)
  vat: VatScope;                              // must equal DOC_TYPES[type].vat (contract test)
  titleTh: string; titleEn: string;
  partyKind: 'customer' | 'vendor' | 'employee' | null;
  lineEditor: LineEditorKind;
  linesWhen?: 'non-vat';                      // RC: line grid only for a non-VAT company (D-12)
  basePath: string;                           // two segments: '/<group>/<slug>'
  permissions: { read: string; create: string; issue: string; cancel: string; correct: string };
  convertsTo?: DocType[];                     // subset of CONVERSIONS[type]
  settles?: DocType[];                        // F5: open-item types this document allocates to
  groups?: DocType[];                         // BL: types it groups
  adjusts?: DocType;                          // CN/DN → TI, PCN/PDN → PB
  listColumns: ListColumnKey[];
  savedViews: SavedViewKey[];
  headerFields: HeaderFieldKey[];
}
export const routesOf = (d: DocDescriptor) => ({
  list: d.basePath,
  create: `${d.basePath}/new`,
  view: (id: string) => `${d.basePath}/${id}`,
  edit: (id: string) => `${d.basePath}/${id}/edit`,
  print: (id: string) => `/print/${d.type}/${id}`,
});


// ---- 5.1 moved from lib/api/endpoints.ts and records/tax-numbering-approvals.ts (verbatim) ----
export type DocInput = { header: DocHeader; lines: DocLine[]; allocations?: Allocation[]; /** OB (AC3): the steps behind the trial balance */ opening?: DocOpening };
/** A postable current-asset account a bank / cash account can be bound to; `taken` = another bank account of the company already owns it. */
export interface BankGlAccount { code: string; nameTh: string; subClass: 'cash' | 'bank'; taken: boolean }
export interface ListDocsParams { status?: string; from?: string; to?: string; q?: string; outstanding?: 'positive'; overdue?: '1'; agent?: '1'; /** WT: the return (`PND3` ...) */ form?: string; limit?: number; cursor?: string }
export type NumberingScope = 'monthly' | 'yearly';
export interface NumberingRow { docType: string; prefix: string; scope: NumberingScope; branch?: string; format: string; version: number; /** the number the next document dated today gets, formatted by the server */ next: string; /** set on a save: the config applies from a later period */ notice?: { code: string; title: string } }
export interface NumberingBody { prefix: string; scope: NumberingScope; branch?: string; format: string }
export interface NumberingPreview { next: string; period: string; inUse: boolean }
export interface ApprovalRuleRow { docType: string; enabled: boolean; minAmount?: string; version: number }
export interface ApprovalsView { items: ApprovalRuleRow[]; selfApproval: boolean; selfApprovalVersion: number; tolerance: { rounding: string; smallWriteOff: string; version: number } }

// ---- 5.1 typed records and bodies (master plan 2.7) ----
// RecordRow typed per kind. TYPE ALIASES (assignable to the kit's RecordRow index signature).
export type CustomerRow = { id: string; version: number; active: boolean; inUse: boolean; entityKind: 'individual' | 'juristic' | 'foreign';
  code: string; name: string; nameEn?: string; taxId?: string; branchCode?: string; vatStatus: VatStatus; address?: string; phone?: string;
  email?: string; paymentTermDays: number; partyGroup?: string; defaultWhtTypeCode?: string; notes?: string };
export type VendorRow = CustomerRow & { vatDRegistered: boolean; bankName?: string; bankAccountNo?: string; bankAccountName?: string; usualItemIds: string[] };
export type ItemRow = { id: string; version: number; active: boolean; inUse: boolean; kind: 'good' | 'service'; code: string; name: string; unit: string;
  unitPrice: Money; taxCode: TaxCode; whtTypeCode?: string; usage: 'sales' | 'purchase' | 'both'; usageSales: boolean; usagePurchase: boolean; expenseCategory?: string };
export type BankAccountRow = { id: string; version: number; active: boolean; inUse: boolean; code: string; name: string; kind: 'bank' | 'cash';
  accountName: string; accountCode: string; default: boolean; bankName?: string; accountNo?: string };
export interface CustomerBody { entityKind: CustomerRow['entityKind']; code: string; name: string; nameEn?: string; taxId?: string; branchCode?: string;
  vatStatus: VatStatus; address?: string; phone?: string; email?: string; paymentTermDays?: number; partyGroup?: string; defaultWhtTypeCode?: string; notes?: string }
export interface VendorBody extends CustomerBody { vatDRegistered?: boolean; bankName?: string; bankAccountNo?: string; bankAccountName?: string; usualItemIds?: string[] }
export interface ItemBody { kind: ItemRow['kind']; code: string; name: string; unit: string; unitPrice?: Money; taxCode?: TaxCode; whtTypeCode?: string;
  usageSales?: boolean; usagePurchase?: boolean; expenseCategory?: string }
export interface BankAccountBody { kind: 'bank' | 'cash'; bankName?: string; accountNo?: string; accountName: string; accountCode: string }
export type Versioned<T> = T & { version: number };
/** The record kinds `ROUTES` and the typed `endpoints` overloads carry. `RecordKind` (domain/records.ts) is NOT narrowed: it also keys RECORDS / RECORD_IMPLS and the kinds without routes yet. */
export type WireRecordKind = 'customer' | 'vendor' | 'item' | 'bank-account' | 'account';
export interface AttachmentBody { category: AttachmentCategory; name: string; mime: string; dataUrl: string }   // ≤ 1 MB decoded
export interface ApprovalRuleBody { enabled: boolean; minAmount?: Money; version: number }
export interface SelfApprovalBody { selfApproval: boolean; version: number }
export interface ToleranceBody { rounding: Money; smallWriteOff: Money; version: number }
export interface TemplateRow { type: DocType; showLogo: boolean; showStamp: boolean; showSignature: boolean; signatureLabels: string[]; issuerLine?: string; version: number }
export interface TemplatesView { items: TemplateRow[]; labels: string[] }
export interface TemplateBody { showLogo: boolean; showStamp: boolean; showSignature: boolean; signatureLabels?: string[]; version: number }
export interface CancelBody { version: number; reasonCode: string; reasonText: string }
export interface VersionBody { version: number }
/** DELTA (§4.3.2): routes 27 and 30 */
export interface IssueBody { version: number; confirm?: Confirmation[] }
export interface SendBackBody { version: number; reason: string }
export interface ConvertBody { targetType: DocType; lines: { sourceLineId: string; qty: Qty }[] }
export interface MarkBody { mark: MarkKey; version: number; reason?: string }
export interface CloseRemainderBody { version: number; reason: string }
export interface ExecuteCorrectionBody { planId: string; planHash: string; /** DELTA, §4.3.2 */ confirm?: (Confirmation & { step: number })[] }
export interface ReverseBody { date?: IsoDate; reason?: string }
export interface PrintedBody { copy: boolean; employee?: string }
/** The wire shapes of the public-link routes 49-52 (records/auth.ts uses them). */
export interface PublicLinks { active: number }
export interface PublicLinkCreated { token: string }
export interface PublicLinksRevoked { revoked: number }
export interface PublicPaper { type: DocType; paper: PaperModel }

// ---- 5.4 error codes: the documents-owned codes -> HTTP status (the SP3 / SP4.1 codes the routes reuse stay in platform.ts ERROR_CODES / ledger.ts LEDGER_ERROR_CODES) ----
// Retired with the mock: attachment.storage_full (-> storage.full 507), doc.id_exists (seed only). numbering.in_use is a notice code, never an error.
export const DOCUMENTS_ERROR_CODES = {
  'doc.not_found': 404, 'doc.type_not_available': 404, 'doc.version_conflict': 409, 'doc.version_required': 422, 'doc.not_draft': 409, 'doc.incomplete': 422,
  'doc.confirmation_required': 422, 'doc.future_date': 422, 'doc.invalid_line': 422, 'doc.not_cancellable': 409, 'doc.locked': 409, 'doc.has_dependents': 409,
  'doc.not_revisable': 409, 'doc.revise_not_allowed': 422, 'doc.not_correctable': 409, 'doc.reissue_total_changed': 422, 'doc.conversion_not_allowed': 422,
  'doc.over_conversion': 422, 'doc.below_converted': 422, 'doc.line_not_found': 422, 'doc.invalid_qty': 422, 'doc.not_convertible': 409, 'doc.closed': 409,
  'doc.already_closed': 409, 'doc.nothing_remaining': 409, 'doc.not_live': 409, 'doc.party_locked': 422, 'doc.total_not_positive': 422, 'doc.paper_not_available': 404,
  'doc.not_printable': 409, 'doc.not_reversible': 409, 'doc.open_items_query': 422,
  'approval.pending': 409, 'approval.required': 422, 'approval.required_on_revise': 422, 'approval.not_required': 422, 'approval.not_pending': 409,
  'approval.not_approvable': 409, 'approval.not_sendable': 409, 'approval.reason_required': 422, 'approval.self_not_allowed': 403, 'approval.invalid_amount': 422, 'approval.not_found': 404,
  'correction.plan_not_found': 404, 'correction.plan_stale': 409, 'correction.empty_plan': 422, 'mark.not_allowed': 422, 'mark.reason_required': 422, 'mark.already_set': 409, 'qt.rejected': 409,
  'numbering.not_found': 404, 'numbering.bad_prefix': 422, 'numbering.bad_scope': 422, 'numbering.bad_branch': 422, 'numbering.bad_token': 422, 'numbering.missing_token': 422,
  'numbering.ambiguous': 422, 'numbering.collision': 422, 'numbering.allocation_ambiguous': 409, 'numbering.allocation_collision': 409, // D-F12: the allocate-time pair is new
  'template.unknown_type': 404, 'template.bad_label': 422, 'attachment.category_invalid': 422, 'attachment.name_required': 422, 'attachment.type_not_allowed': 422,
  'attachment.too_large': 422, 'attachment.not_found': 404, 'public.not_shareable': 422, 'public.not_issued': 409, 'public.link_invalid': 404,
  'record.kind_unknown': 404, 'record.not_available': 404, 'record.in_use': 409, 'items.invalid_usage': 422, 'ledger.reverse_document': 422, 'ledger.reverse_date': 422,
  'ledger.already_reversed': 409, 'ledger.reversed_final': 409, 'ledger.reversal_final': 409, 'ledger.auto_reverse_closed': 422, 'agent.review_required': 409,
} as const satisfies Record<string, number>;
export type DocumentsErrorCode = keyof typeof DOCUMENTS_ERROR_CODES;

// ---- 5.3 routes: rows 1-54 of the spec table, in order ----
const none = { idempotency: 'none', concurrency: 'none' } as const;
const create = { idempotency: 'required', concurrency: 'none' } as const;
const body = { idempotency: 'none', concurrency: 'version-body' } as const;
const query = { idempotency: 'none', concurrency: 'version-query' } as const;
const NF = 'record.not_found', VC = 'record.version_conflict', INV = 'record.invalid';
const DNF = 'doc.not_found', DVC = 'doc.version_conflict';
/** `P(verb)` = `doc.<type>.<verb>`; a record kind's read / manage right. */
const P = (verb: string) => (p: Record<string, string>) => `doc.${p.type}.${verb}`;
const KIND_RIGHT: Record<string, string> = { customer: 'party', vendor: 'party', item: 'item', 'bank-account': 'bank' }; // `account` is the ledger's (ledger.ts), not a route here
const K = (verb: 'read' | 'manage') => (p: Record<string, string>) => { const r = KIND_RIGHT[p.kind]; if (!r) throw new Error(`no ${verb} right for record kind ${p.kind}`); return `${r}.${verb}`; };
const NUM = ['numbering.bad_prefix', 'numbering.bad_scope', 'numbering.bad_branch', 'numbering.bad_token', 'numbering.missing_token', 'numbering.ambiguous'];
const ISSUE = ['doc.not_draft', DVC, 'approval.pending', 'approval.required', 'doc.incomplete', 'doc.confirmation_required', 'doc.future_date', 'period.closed', 'period.year_closed',
  'numbering.allocation_ambiguous', 'numbering.allocation_collision', 'agent.review_required'];
export const ROUTES: RouteSpec[] = [
  { method: 'GET', path: '/records/{kind}', auth: 'session', permission: K('read'), agent: true, ...none, response: 'Page<CustomerRow | VendorRow | ItemRow | BankAccountRow>', errors: ['record.kind_unknown', 'record.not_available'] },
  { method: 'GET', path: '/records/{kind}/{id}', auth: 'session', permission: K('read'), agent: true, ...none, response: 'CustomerRow | VendorRow | ItemRow | BankAccountRow', errors: [NF] },
  { method: 'POST', path: '/records/{kind}', auth: 'session', permission: K('manage'), agent: false, ...create, request: 'CustomerBody | VendorBody | ItemBody | BankAccountBody', response: 'row (201)', errors: [INV, 'posting.*'], audit: 'record.<kind>.create' },
  { method: 'PUT', path: '/records/{kind}/{id}', auth: 'session', permission: K('manage'), agent: false, ...body, request: 'Versioned<body>', response: 'row', errors: [NF, VC, INV], audit: 'record.<kind>.update' },
  { method: 'POST', path: '/records/{kind}/{id}/active', auth: 'session', permission: K('manage'), agent: false, ...body, request: 'RecordActiveBody', response: 'row', errors: [NF, VC, 'record.in_use'], audit: 'record.<kind>.activate | record.<kind>.deactivate' },
  { method: 'GET', path: '/parties', auth: 'session', permission: 'party.read', agent: true, ...none, response: 'Page<PartySummary> (active only)', errors: [] },
  { method: 'GET', path: '/items', auth: 'session', permission: 'item.read', agent: true, ...none, response: 'Page<ItemSummary> (active only)', errors: ['items.invalid_usage'] },
  { method: 'GET', path: '/search', auth: 'session', rule: 'any member', agent: true, ...none, response: '{items: SearchHit[]}', errors: [] },
  { method: 'GET', path: '/finance/bank-gl-accounts', auth: 'session', permission: 'bank.read', agent: true, ...none, response: 'BankGlAccount[] (`taken` = bound or claimed)', errors: [] },
  { method: 'GET', path: '/docs/by-party/{partyId}', auth: 'session', rule: 'any member (rows filtered by doc.<T>.read)', agent: true, ...none, response: 'Page<DocSummary>', errors: [NF] },
  { method: 'GET', path: '/settings/numbering', auth: 'session', permission: 'settings.manage', agent: false, ...none, response: '{items: NumberingRow[]}', errors: [] },
  { method: 'POST', path: '/settings/numbering/preview', auth: 'session', permission: 'settings.manage', agent: false, ...none, request: 'NumberingBody & {docType}', response: 'NumberingPreview (read-only POST: writes nothing)', errors: ['numbering.not_found', ...NUM] },
  { method: 'PUT', path: '/settings/numbering/{type}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'Versioned<NumberingBody>', response: 'NumberingRow & {notice?}', errors: ['numbering.not_found', VC, ...NUM, 'numbering.collision'], audit: 'numbering.update' },
  { method: 'GET', path: '/settings/approvals', auth: 'session', permission: 'settings.manage', agent: false, ...none, response: 'ApprovalsView', errors: [] },
  { method: 'PUT', path: '/settings/approvals/self-approval', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'SelfApprovalBody', response: 'ApprovalsView', errors: [VC, INV], audit: 'approval.self.update' },
  { method: 'PUT', path: '/settings/approvals/tolerance', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'ToleranceBody', response: "ApprovalsView['tolerance']", errors: [VC, 'approval.invalid_amount'], audit: 'settlement.tolerance.update' },
  { method: 'PUT', path: '/settings/approvals/{type}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'ApprovalRuleBody', response: 'ApprovalRuleRow', errors: ['approval.not_found', VC, INV, 'approval.invalid_amount'], audit: 'approval.rule.update' },
  { method: 'GET', path: '/settings/templates', auth: 'session', permission: 'settings.manage', agent: false, ...none, response: 'TemplatesView', errors: [] },
  { method: 'GET', path: '/settings/templates/{type}/preview', auth: 'session', permission: 'settings.manage', agent: false, ...none, response: 'PaperModel (sample, writes nothing)', errors: ['template.unknown_type'] },
  { method: 'PUT', path: '/settings/templates/{type}', auth: 'session', permission: 'settings.manage', agent: false, ...body, request: 'TemplateBody (labels absent = keep; null -> 422)', response: 'TemplatesView', errors: ['template.unknown_type', VC, INV, 'template.bad_label'], audit: 'template.update' },
  { method: 'GET', path: '/docs/{type}', auth: 'session', permission: P('read'), agent: true, ...none, request: 'ListDocsParams', response: 'Page<DocSummary> (filters server-side before paging; newest first)', errors: ['doc.type_not_available'] },
  { method: 'GET', path: '/docs/{type}/{id}', auth: 'session', permission: P('read'), agent: true, ...none, response: 'Doc (locks derived, printCount, progress, approvalRequired)', errors: ['doc.type_not_available', DNF] },
  { method: 'POST', path: '/docs/{type}/compute', auth: 'session', permission: P('read'), agent: true, ...none, request: 'DocInput', response: 'ComputeResult (read-only POST: writes nothing)', errors: ['doc.type_not_available', DNF] },
  { method: 'POST', path: '/docs/{type}', auth: 'session', permission: P('create'), agent: true, ...create, request: 'DocInput', response: 'Doc (201)', errors: ['doc.type_not_available', 'doc.invalid_line', 'agent.forbidden_action'], audit: 'doc.create' },
  { method: 'PUT', path: '/docs/{type}/{id}', auth: 'session', permission: P('create'), agent: true, ...body, request: 'DocInput & {version}', response: 'Doc', errors: [DNF, DVC, 'doc.not_draft', 'approval.pending', 'agent.forbidden_action'], audit: 'doc.update' },
  { method: 'DELETE', path: '/docs/{type}/{id}', auth: 'session', permission: P('create'), agent: true, ...query, response: '204', errors: [DNF, DVC, 'doc.not_draft', 'agent.forbidden_action'], audit: 'doc.delete' },
  { method: 'POST', path: '/docs/{type}/{id}/issue', auth: 'session', permission: P('issue'), agent: true, ...body, request: 'IssueBody', response: 'Doc', errors: ISSUE, audit: 'doc.issue' },
  { method: 'POST', path: '/docs/{type}/{id}/submit', auth: 'session', permission: P('create'), agent: false, ...body, request: 'VersionBody', response: 'Doc', errors: ['doc.not_draft', DVC, 'doc.incomplete', 'approval.not_required'], audit: 'doc.submit' },
  { method: 'POST', path: '/docs/{type}/{id}/approve', auth: 'session', permission: P('approve'), agent: false, ...body, request: 'VersionBody', response: 'Doc', errors: ['approval.not_pending', DVC, 'approval.self_not_allowed'], audit: 'doc.approve' },
  { method: 'POST', path: '/docs/{type}/{id}/approve-and-issue', auth: 'session', permission: P('approve'), rule: 'and doc.<T>.issue (both rights)', agent: false, ...body, request: 'IssueBody', response: 'Doc', errors: ['approval.not_approvable', 'approval.self_not_allowed', ...ISSUE], audit: 'doc.approve + doc.issue' },
  { method: 'POST', path: '/docs/{type}/{id}/send-back', auth: 'session', permission: P('approve'), agent: false, ...body, request: 'SendBackBody', response: 'Doc', errors: ['approval.not_sendable', DVC, 'approval.reason_required'], audit: 'doc.send_back' },
  { method: 'POST', path: '/docs/{type}/{id}/cancel', auth: 'session', permission: P('cancel'), agent: false, ...body, request: 'CancelBody', response: 'Doc', errors: ['doc.not_cancellable', DVC, 'doc.locked', 'doc.has_dependents', 'period.year_closed'], audit: 'doc.cancel' },
  { method: 'POST', path: '/docs/{type}/{id}/correction-plan', auth: 'session', permission: P('create'), agent: false, ...none, request: 'DocInput', response: 'CorrectionPlan', errors: ['doc.not_correctable', 'approval.required_on_revise', 'doc.not_revisable', 'period.year_closed', 'doc.revise_not_allowed', 'doc.locked', 'doc.incomplete', 'doc.future_date', 'period.closed', 'doc.party_locked', 'doc.total_not_positive', 'doc.below_converted'], audit: 'doc.correction_plan' },
  { method: 'POST', path: '/corrections', auth: 'session', rule: "every step's permission", agent: false, ...none, request: 'ExecuteCorrectionBody', response: 'CorrectionResult', errors: ['correction.plan_not_found', 'correction.plan_stale', 'correction.empty_plan', 'doc.confirmation_required'], audit: 'doc.revise | doc.cancel | doc.reissue | doc.issue (per step)' },
  { method: 'POST', path: '/docs/{type}/{id}/convert', auth: 'session', permission: P('read'), rule: 'and doc.<target>.create', agent: false, ...none, request: 'ConvertBody', response: 'Doc (201, the target draft)', errors: ['doc.not_convertible', 'doc.conversion_not_allowed', 'doc.type_not_available', 'doc.invalid_qty', 'doc.over_conversion', 'doc.line_not_found', 'doc.closed', 'qt.rejected'], audit: 'doc.convert' },
  { method: 'POST', path: '/docs/{type}/{id}/marks', auth: 'session', permission: P('issue'), agent: false, ...body, request: 'MarkBody', response: 'Doc', errors: ['mark.not_allowed', 'doc.not_live', DVC, 'mark.already_set', 'mark.reason_required'], audit: 'doc.mark' },
  { method: 'POST', path: '/docs/{type}/{id}/close-remainder', auth: 'session', permission: P('issue'), agent: false, ...body, request: 'CloseRemainderBody', response: 'Doc', errors: ['mark.not_allowed', 'doc.not_live', DVC, 'mark.reason_required', 'doc.already_closed', 'doc.nothing_remaining'], audit: 'doc.mark' },
  { method: 'GET', path: '/docs/{type}/{id}/remaining', auth: 'session', permission: P('read'), agent: true, ...none, response: 'RemainingLine[]', errors: [DNF] },
  { method: 'GET', path: '/docs/{type}/{id}/chain', auth: 'session', permission: P('read'), agent: true, ...none, response: 'ChainGraph', errors: [DNF] },
  { method: 'GET', path: '/docs/{type}/{id}/activity', auth: 'session', permission: P('read'), agent: true, ...none, response: 'ActivityEntry[] (newest first)', errors: [DNF] },
  { method: 'GET', path: '/docs/{type}/{id}/revisions', auth: 'session', permission: P('read'), agent: true, ...none, response: 'Revision[] (newest first)', errors: [DNF] },
  { method: 'GET', path: '/docs/{type}/{id}/ledger', auth: 'session', permission: P('read'), rule: 'and ledger.read, in that order', agent: true, ...none, response: 'JournalPreview (stored entries in seq order)', errors: [DNF] },
  { method: 'GET', path: '/docs/{type}/{id}/attachments', auth: 'session', permission: P('read'), agent: true, ...none, response: 'Attachment[]', errors: [DNF] },
  { method: 'POST', path: '/docs/{type}/{id}/attachments', auth: 'session', permission: P('create'), agent: false, ...none, request: 'AttachmentBody', response: 'Attachment (201)', errors: ['attachment.category_invalid', 'attachment.name_required', 'attachment.type_not_allowed', 'attachment.too_large', 'storage.full'], audit: 'attachment.add' },
  { method: 'DELETE', path: '/docs/{type}/{id}/attachments/{attId}', auth: 'session', permission: P('create'), agent: false, ...none, response: '204 (draft: deleted; else unlinked, file kept)', errors: ['attachment.not_found'], audit: 'attachment.remove' },
  { method: 'GET', path: '/docs/{type}/{id}/attachments/{attId}/content', auth: 'session', permission: P('read'), agent: true, ...none, response: 'the file bytes (stored MIME)', errors: ['attachment.not_found'] },
  { method: 'POST', path: '/docs/{type}/{id}/printed', auth: 'session', permission: P('read'), agent: false, ...none, request: 'PrintedBody', response: '{copy, printCount}', errors: ['doc.not_printable'], audit: 'doc.print' },
  { method: 'GET', path: '/docs/{type}/{id}/paper', auth: 'session', permission: P('read'), agent: true, ...none, response: 'PaperModel', errors: ['doc.paper_not_available', 'doc.not_printable'] },
  { method: 'GET', path: '/docs/{type}/{id}/public-links', auth: 'session', permission: P('read'), agent: false, ...none, response: 'PublicLinks', errors: [DNF] },
  { method: 'POST', path: '/docs/{type}/{id}/public-links', auth: 'session', permission: P('read'), agent: false, ...none, request: '{}', response: 'PublicLinkCreated (201; the only response with the token)', errors: ['public.not_shareable', 'public.not_issued'], audit: 'public_link.create' },
  { method: 'DELETE', path: '/docs/{type}/{id}/public-links', auth: 'session', permission: P('read'), agent: false, ...none, response: 'PublicLinksRevoked (0: no write, no audit)', errors: [DNF], audit: 'public_link.revoke' },
  { method: 'GET', path: '/public/p/{token}', auth: 'public', rule: 'rate-limited per IP', agent: false, ...none, response: 'PublicPaper (copy)', errors: ['public.link_invalid'] },
  { method: 'GET', path: '/docs/open-items', auth: 'session', rule: 'doc.<T>.read per requested available type', agent: true, ...none, response: '{items: OpenItem[], total}', errors: ['doc.open_items_query'] },
  { method: 'POST', path: '/docs/{type}/{id}/reverse', auth: 'session', permission: P('issue'), agent: false, ...none, request: 'ReverseBody', response: 'Doc (201, the reversing JV)', errors: ['ledger.reverse_document', 'doc.not_reversible', 'ledger.already_reversed', 'ledger.reverse_date', 'doc.future_date', 'period.closed', 'period.year_closed'], audit: 'doc.reverse' },
];
