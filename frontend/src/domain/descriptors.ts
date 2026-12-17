// SP4.2 D0: the document descriptor types live in the contract (contract/documents.ts); this file re-exports them so no import in the app changes.
export { routesOf } from '@/contract/documents';
export type { LineEditorKind, ListColumnKey, SavedViewKey, HeaderFieldKey, DocDescriptor } from '@/contract/documents';
