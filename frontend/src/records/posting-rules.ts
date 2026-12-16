import type { PostingPreviewRequest, PostingPreviewResult, PostingRuleBody, PostingRuleRow, PostingRulesView, UpdatePostingRuleBody } from '@/contract/ledger';
import type { RecordDescriptor } from '@/domain/records';
import { api } from '@/lib/api/client';

const f = (key: string) => `settings.posting.${key}`;

export { POSTING_LEVELS } from '@/contract/ledger';
export type { PostingLevel, PostingPreviewRequest, PostingPreviewResult, PostingRuleRow, PostingRulesView } from '@/contract/ledger';

/** The wire of the posting tab (ledger.posting.manage). A rule's id is `level|key|role`. */
export const postingApi = {
  rules: () => api<PostingRulesView>('GET', '/settings/posting/rules'),
  create: (body: PostingRuleBody) => api<PostingRuleRow>('POST', '/settings/posting/rules', body),
  update: (id: string, body: UpdatePostingRuleBody) => api<PostingRuleRow>('PUT', `/settings/posting/rules/${encodeURIComponent(id)}`, body),
  remove: (id: string, version: number) => api<{ ok: true }>('DELETE', `/settings/posting/rules/${encodeURIComponent(id)}?version=${version}`),
  preview: (body: PostingPreviewRequest) => api<PostingPreviewResult>('POST', '/settings/posting/preview', body),
};

/** ST2 posting rules (SP0 §5.5): which account each accounting role posts to, by level. Metadata for the settings page (custom: tabs rules / categories / test); wire `/settings/posting/rules`. */
export const postingRule: RecordDescriptor = {
  kind: 'posting-rule', basePath: '/settings/posting', titleKey: 'records.postingRule.title', searchPlaceholderKey: 'records.postingRule.search',
  permissions: { read: 'ledger.posting.manage', manage: 'ledger.posting.manage' }, detail: false,
  columns: [{ key: 'level', labelKey: f('columns.level') }, { key: 'key', labelKey: f('columns.key') }, { key: 'role', labelKey: f('columns.role') }, { key: 'accountCode', labelKey: f('columns.account') }],
  fields: [
    { key: 'level', kind: 'select', labelKey: f('fields.level'), required: true, readOnlyAfterUse: true },
    { key: 'key', kind: 'text', labelKey: f('fields.key') },
    { key: 'role', kind: 'select', labelKey: f('fields.role'), required: true, readOnlyAfterUse: true },
    { key: 'accountCode', kind: 'account', labelKey: f('fields.account'), required: true },
  ],
};
