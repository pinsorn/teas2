import type { IsoDate, Money } from './types';

export { reportPermission } from '@/contract/ledger';
export type { ReportChip, ReportColumn, ReportKind, ReportModel, ReportParamSpec, ReportRow, TieOut } from '@/contract/ledger';

/** TX3b G1: a non-VAT company's last 12 months of sales against the registration threshold. `level` warns from 80 %, `danger` from 100 %; `percent` is rounded down to 0.01. */
export interface VatThresholdWatch { revenue: Money; threshold: Money; percent: string; level: 'ok' | 'warning' | 'danger'; from: IsoDate; to: IsoDate }
/** TX3b: a form of the Revenue Department as the catalogue lists it. `href` opens the page where it is prepared; `printable` = a React rendition of the paper form from the company data (D-21). */
export interface FormCatalogueItem { form: string; nameTh: string; periodKind: 'month' | 'year' | 'half-year' | 'event'; dueRuleTh: string; lastFinalized: string | null; href: string; printable?: boolean }
export interface FilingHistoryRow { form: string; nameTh: string; period: string; finalizedAt: string; finalizedBy: string; exports: ('rdprep-txt' | 'pdf')[]; href: string }
export interface FormCatalogue { forms: FormCatalogueItem[]; history: FilingHistoryRow[]; company: { legalNameTh: string; taxId: string; branchCode: string; address: string } }
