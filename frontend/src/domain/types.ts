import type { FilingForm } from './filings';
import type { Actor, ApiProblem, AuditEntry, Company, CompanySettings, Me, Membership, Page, RoleRow, StaffMember, UserRow } from '@/contract/platform';
// SP3 P0: the platform types live in the frozen contract; this file re-exports them so no import in the app changes.
export type { Actor, ApiProblem, AuditEntry, Company, CompanySettings, Me, Membership, Page, RoleRow, StaffMember, UserRow };
// SP4.1 L0: the ledger types live in the contract too (contract/ledger.ts).
import type { ChecklistItem, JournalEntryPreview, JournalLinePreview, JournalPreview, PeriodMonth, PeriodsView, YearCloseView } from '@/contract/ledger';
export type { ChecklistItem, JournalEntryPreview, JournalLinePreview, JournalPreview, PeriodMonth, PeriodsView, YearCloseView };
/** `Me` once the user has a company (`useMe().me`): the screens under the shell guard only ever see this. `activeCompanyId: null` (no company yet) goes to /onboarding. */
export type CompanyMe = Omit<Me, 'activeCompanyId'> & { activeCompanyId: string };
import type { IsoDate, Money } from '@/contract/scalars';
export type { IsoDate, Money };
// SP4.2 D0: the documents types live in the contract too (contract/documents.ts). `DocType` stays below: the platform and ledger freezes hash it from this file.
import type { ActivityEntry, Allocation, ApprovalPolicy, AssetData, Attachment, AttachmentCategory, ChainEdge, ChainGraph, ChainNode, ComputeResult, Confirmation, CorrectionClass, CorrectionNote, CorrectionPlan, CorrectionResult, CorrectionStep, Disposal, Doc, DocHeader, DocLine, DocMarks, DocOpening, DocStatus, DocSummary, DocTotals, DocWarning, DpData, DpRow, EmployeeSnapshot, FaCodes, FaSource, FieldChange, IssueLook, ItemSummary, LineAmount, LinkKind, Lock, MarkKey, MissingItem, ObAsset, ObBank, ObCheck, ObOpenItem, ObPayrollYtd, ObSide, OpenItem, PaperModel, PaperParty, PartySummary, PayItems, PayrollData, PayrollSlip, PayrollTables, PayrollTotals, PayslipLine, PayslipPaperModel, PrintTemplate, Qty, RemainingLine, Revision, SearchHit, StoredConfirmation, TaxCode, TaxCodeTotal, VatStatus, VendorInvoice, WhtFrozen, WhtLine, WhtMode } from '@/contract/documents';
export type { ActivityEntry, Allocation, ApprovalPolicy, AssetData, Attachment, AttachmentCategory, ChainEdge, ChainGraph, ChainNode, ComputeResult, Confirmation, CorrectionClass, CorrectionNote, CorrectionPlan, CorrectionResult, CorrectionStep, Disposal, Doc, DocHeader, DocLine, DocMarks, DocOpening, DocStatus, DocSummary, DocTotals, DocWarning, DpData, DpRow, EmployeeSnapshot, FaCodes, FaSource, FieldChange, IssueLook, ItemSummary, LineAmount, LinkKind, Lock, MarkKey, MissingItem, ObAsset, ObBank, ObCheck, ObOpenItem, ObPayrollYtd, ObSide, OpenItem, PaperModel, PaperParty, PartySummary, PayItems, PayrollData, PayrollSlip, PayrollTables, PayrollTotals, PayslipLine, PayslipPaperModel, PrintTemplate, Qty, RemainingLine, Revision, SearchHit, StoredConfirmation, TaxCode, TaxCodeTotal, VatStatus, VendorInvoice, WhtFrozen, WhtLine, WhtMode };
export type DocType = 'QT' | 'SO' | 'DO' | 'BL' | 'IV' | 'TI' | 'RC' | 'CN' | 'DN' | 'PO' | 'PB' | 'PCN' | 'PDN'
  | 'PV' | 'WT' | 'EX' | 'JV' | 'FA' | 'DP' | 'PR' | 'OB';
export type Role = 'operator' | 'accountant' | 'admin';

export interface CustomRole { id: string; companyId: string; name: string; description?: string; permissions: string[]; version: number }


/** PY2: a payroll run paid out (whole run only). Frozen at pay: the run's stored net, the date, the account and its snapshot (the payment never re-reads the live account), who and when. A reversed (unpaid) payment stays as history; `journalId` is its bank journal (kind 'payroll'). */
export interface PayrollPayment { id: string; companyId: string; runId: string; amount: Money; date: IsoDate; accountId: string;
  account: { kind: 'bank' | 'cash'; bankName?: string; accountNo?: string; accountName: string; accountCode: string };
  journalId: string; actor: Actor; at: string; reversed?: { at: string; by: Actor; reason: string; date: IsoDate } }
/** FN1: a bank statement line. `amount` is signed (+ in, - out); `balance` is the statement's running balance after the line. Importing never posts (FN2 matches / posts). */
/** FN2: what one document matched on one line, frozen at match time (CLAUDE.md money rule): `amount` = this line's share of the document's cash (positive), `docCash` / `accountId` / `docDate` = the document as it was matched. */
export interface BankMatch { docId: string; type: 'RC' | 'PV'; number: string; amount: Money; docCash: Money; accountId: string; docDate: IsoDate }
/** `matches` / `diff` (matched lines), `journalId` (a posted line), `locked` (derived at read: on or before the account's reconciled-to date).
 *  `diff.amount` is in the line's own sign: Σ matched cash (in the line's direction) + diff = line amount, so a bank fee is negative on a receipt and on a payment alike. */
export interface BankLine { id: string; accountId: string; importId: string; date: IsoDate; description: string; amount: Money; balance: Money;
  status: 'unmatched' | 'matched' | 'ignored' | 'posted'; matchedDocIds?: string[]; matches?: BankMatch[]; diff?: { role: 'BankFee' | 'RoundingDifference'; amount: Money; journalId: string };
  journalId?: string; locked?: boolean; note?: string;
  /** Unmatched, but a transfer journal it made is still in force (the exit: transfer again to the same account, or reverse it). */ transferPending?: string;
  /** Matched to a transfer journal between two own accounts (instead of documents): `side` is this line's own side of it. */ transfer?: { journalId: string; side: 'out' | 'in' };
  /** TX2c: posted by a tax payment (derived at read) */ taxPayment?: { form: FilingForm; period: string; journalId: string; href: string } }
/** A journal the reconciliation wrote (no document behind it): the fee / rounding difference of a match, an inline journal of a statement line, or the seeded opening balance. A reversal is appended, an entry is never edited. */
export interface BankJournal { id: string; companyId: string; accountId: string; lineId?: string; kind: 'fee' | 'inline' | 'opening' | 'transfer' | 'tax' | 'payroll'; label: string; entries: JournalEntryPreview[];
  /** TX2c: a tax payment - the finalized return it pays and the tax it paid, frozen at payment */ filing?: { form: FilingForm; period: string; amount: Money };
  /** A transfer: the account on the other side (the journal is Dr receiving / Cr paying, `accountId` is the one whose line made it). */ otherAccountId?: string; /** every statement line ever matched to a transfer (for the history of a reversal) */ lineIds?: string[] }
export interface BankImport { id: string; accountId: string; fileName: string; format: 'kbiz-csv' | 'kplus-pdf'; from: IsoDate; to: IsoDate;
  opening: Money; closing: Money; lines: number; at: string; warnings: string[] }


/** FN3 settlement record (D-13): applies deposits / prepayments, nets AR against AP, or writes off a small difference. Everything on it is frozen at posting; nothing is re-derived from the documents. */
export type SettlementKind = 'apply_deposit' | 'apply_prepayment' | 'netting' | 'write_off';
export type SettlementDifferenceRole = 'RoundingDifference' | 'SmallWriteOff' | 'BankFee';
/** `type` / `number` / `partyId` / `partyName`: the document as it was when the settlement was posted. */
export interface SettlementLeg { docId: string; amount: Money; type?: DocType; number?: string; partyId?: string; partyName?: string }
export interface SettlementRecord { id: string; companyId: string; kind: SettlementKind; date: IsoDate; partyId: string;
  /** netting: the vendor side (`partyId` is the customer side) */ counterPartyId?: string;
  sources: SettlementLeg[];   // deposit RC / prepayment PV / the AP side (netting: PB)
  targets: SettlementLeg[];   // TI / IV (or PB for a prepayment / write-off of a payable)
  difference?: { role: SettlementDifferenceRole; amount: Money };
  status: 'posted' | 'reversed'; journal: JournalEntryPreview[]; reason?: string; createdBy: Actor; postedAt: string;
  reversal?: { at: string; by: Actor; reason?: string } }
/** One unapplied customer deposit (RC) or vendor prepayment (PV): what was kept, what settlements took, what is left. */
export interface DepositRow { docId: string; type: 'RC' | 'PV'; number: string; documentDate: IsoDate; partyId: string; partyName: string; amount: Money; applied: Money; remaining: Money }
/** AC4 schedules. Recurring: a frozen copy of the template, "run now" makes a DRAFT dated `nextRun`. Amortisation: everything is FROZEN at creation (total, months, startMonth, both accounts, the plan table);
 *  a run posts a system JV (`resultDocId`), a reversed run (`reversed`) lets its month run again. `active` is false once stopped, exhausted (recurring `endAfter`) or done (every month run). */
export type ScheduleFrequency = 'monthly' | 'quarterly' | 'yearly';
export interface SchedulePlanRow { month: string; amount: Money }
export interface ScheduleRun { at: IsoDate; resultDocId?: string; amount?: Money; /** amortisation: the plan month */ month?: string; reversed?: boolean }
export interface ScheduleRecord { id: string; companyId: string; version: number; kind: 'recurring' | 'amortisation'; name: string; active: boolean;
  frequency: ScheduleFrequency; nextRun: IsoDate; endAfter?: number; /** recurring: the day of month the schedule started on (a 31st is kept through a short month) */ day?: number;
  template?: { type: DocType; header: Omit<DocHeader, 'documentDate'>; lines: DocLine[]; /** the party's name as at the last template save (frozen; the master may be renamed later) */ partyName?: string };
  /** AC7b: every template this schedule had before an edit (who / when), newest last. Drafts already made are never touched. */ templateHistory?: { at: string; by: Actor; template: NonNullable<ScheduleRecord['template']> }[];
  source?: { docId: string; lineId?: string }; total?: Money; months?: number; startMonth?: string; expenseAccount?: string; prepaidAccount?: string; plan?: SchedulePlanRow[];
  runs: ScheduleRun[]; stopped?: { at: string; by: Actor; reason?: string }; createdAt: string; createdBy: Actor }




/** HC1: Home is one query per section. */
export type HomeSection = 'kpis' | 'approvals' | 'drafts' | 'overdue' | 'deadlines' | 'bank' | 'agent' | 'alerts';
/** A tile the role may not see (the right of the engine behind it), or the VAT tile of a non-VAT company, is null. */
export interface HomeKpis { cash: Money | null; ar: Money | null; ap: Money | null; vatThisMonth: Money | null }
/** A pending document the signed-in user may approve: the requester and the age come from the approval trail (submittedBy / submittedAt), the amount is the document's total. */
export interface HomeApproval { id: string; type: DocType; number?: string; partyName: string; total: Money; version: number; requester: string; ageDays: number;
  /** why it waits: set for an agent-routed document */ reason?: string; agentReportId?: string }
export type HomeAlertCode = 'number_gaps' | 'number_duplicates' | 'vat_threshold' | 'pb_incomplete' | 'old_drafts' | 'depreciation_due';
/** count = documents / series / months; percent only for the VAT threshold. */
export interface HomeAlert { code: HomeAlertCode; count: number; href: string; severity: 'warning' | 'danger'; percent?: string }
export interface HomeDeadline { form: string; due: IsoDate }
export interface HomeAgentDigest { posted: number; waiting: number }
export interface HomeData { kpis: HomeKpis; approvals: HomeApproval[]; drafts: DocSummary[]; overdue: DocSummary[]; deadlines: HomeDeadline[]; bank: number; agent: HomeAgentDigest; alerts: HomeAlert[] }



