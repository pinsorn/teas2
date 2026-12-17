import { api } from '@/lib/api/client';
import type { ApprovalRuleBody, ApprovalRuleRow, ApprovalsView, NumberingBody, NumberingPreview, NumberingRow, NumberingScope, SelfApprovalBody, ToleranceBody } from '@/contract/documents';
// SP4.2 D0: these wire types live in the contract (contract/documents.ts); re-exported so no import in the app changes.
export type { ApprovalRuleRow, ApprovalsView, NumberingBody, NumberingPreview, NumberingRow, NumberingScope };

// SP1c ST3: the wire of /settings/tax, /settings/numbering and /settings/approvals (custom pages; the mock engine is mocks/engine/{wht,numbering,approval}.ts).

export interface WhtRateRow { effectiveFrom: string; rateBp: number; rate: string }
export interface WhtTypeSetting { code: string; nameTh: string; incomeType: string; active: boolean; version: number; /** the rate in force today */ rate: string; /** a document carries it */ inUse: boolean; rows: WhtRateRow[] }
export interface VatRequestRow { id: string; register: boolean; effectiveFrom: string; status: 'pending'; requestedBy: string; requestedAt: string }
export interface TaxSettings {
  vat: { registered: boolean; rate: string; source: string; requests: VatRequestRow[] };
  taxCodes: { code: string; nameTh: string; rate: string }[];
  whtTypes: WhtTypeSetting[];
}
const T = '/settings/tax';
export const taxApi = {
  get: () => api<TaxSettings>('GET', T),
  changeRate: (code: string, body: { rateBp: number; effectiveFrom?: string; version: number }) => api<WhtTypeSetting>('POST', `${T}/wht-types/${encodeURIComponent(code)}/rate`, body),
  setActive: (code: string, body: { active: boolean; version: number }) => api<WhtTypeSetting>('POST', `${T}/wht-types/${encodeURIComponent(code)}/active`, body),
  requestVat: (body: { register: boolean; effectiveFrom: string }) => api<VatRequestRow>('POST', `${T}/vat-request`, body),
};

const N = '/settings/numbering';
export const numberingApi = {
  list: () => api<{ items: NumberingRow[] }>('GET', N),
  preview: (docType: string, body: NumberingBody) => api<NumberingPreview>('POST', `${N}/preview`, { docType, ...body }),
  save: (docType: string, body: NumberingBody & { version: number }) => api<NumberingRow>('PUT', `${N}/${docType}`, body),
};

const A = '/settings/approvals';
export const approvalApi = {
  get: () => api<ApprovalsView>('GET', A),
  saveRule: (docType: string, body: ApprovalRuleBody) => api<ApprovalRuleRow>('PUT', `${A}/${docType}`, body),
  saveSelf: (body: SelfApprovalBody) => api<ApprovalsView>('PUT', `${A}/self-approval`, body),
  saveTolerance: (body: ToleranceBody) => api<ApprovalsView['tolerance']>('PUT', `${A}/tolerance`, body),
};
