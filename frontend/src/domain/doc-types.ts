import type { DocType } from './types';

// SP4.2 D0: the document-type tables live in the contract (contract/documents.ts); this file re-exports them so no import in the app changes.
export { LIVE, DOC_TYPES, carriesBalance, CLASS, isTypeAvailable, CONVERSIONS, SETTLES, GROUPS, MARKS, convertTargets, CLOSEABLE, ADJUSTS, CREDIT_NOTES } from '@/contract/documents';
export type { VatScope, DocTypeInfo } from '@/contract/documents';

/** CN / DN reason codes `[SP-R]` (reference data, wording awaits SP-R): the codes a note of each type accepts. The Thai wording the paper prints is `mocks/fixtures/reason-codes.ts`. */
export const REASON_CODES: Partial<Record<DocType, string[]>> = {
  CN: ['RETURN', 'PRICE_REDUCTION', 'DISCOUNT', 'SERVICE_SHORT', 'OTHER'],
  DN: ['PRICE_INCREASE', 'QTY_EXCESS', 'OTHER'],
  PCN: ['RETURN', 'PRICE_REDUCTION', 'DISCOUNT', 'SERVICE_SHORT', 'OTHER'],
  PDN: ['PRICE_INCREASE', 'QTY_EXCESS', 'OTHER'],
};
