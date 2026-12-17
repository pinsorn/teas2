import { PERMISSION_CODES } from '@/contract/platform';
import { isTypeAvailable } from '@/domain/doc-types';
import type { ApprovalPolicy, DocType } from '@/domain/types';

/** The document types with an approve right (`doc.<T>.approve` in the permission catalogue): the types an approval rule can be about. */
const APPROVABLE = [...new Set(PERMISSION_CODES.flatMap((c) => /^doc\.([A-Z]+)\.approve$/.exec(c)?.[1] ?? []))] as DocType[];

/** Q-D2: one rule row per approvable type the company can use, all off (nothing waits for approval until someone turns a rule on), the creator may approve their own document. */
export const approvalRulesFor = (companyId: string, vatRegistered: boolean): ApprovalPolicy[] =>
  APPROVABLE.filter((t) => isTypeAvailable(t, vatRegistered)).map((docType) => ({ companyId, docType, enabled: false, selfApproval: true }));

/** Approval rules (§7.6; ST3 edits them). Every company has a row for each approvable type, off. The demo VAT company then switches two on: expense claims always, payment vouchers above 50,000.00 (strictly above). */
export const approvalPolicies = (): ApprovalPolicy[] => [
  ...approvalRulesFor('co-vat', true).map((p) =>
    p.docType === 'EX' ? { ...p, enabled: true } : p.docType === 'PV' ? { ...p, enabled: true, minAmount: '50000.00' } : p),
  ...approvalRulesFor('co-nonvat', false),
];
