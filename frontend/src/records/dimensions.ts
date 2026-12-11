import type { AccountRuleRow, AccountRulesBody, DimensionRule, DimensionsView, DimensionTypeBody, DimensionTypeRow, DimensionValueBody, DimensionValueRow, UpdateDimensionTypeBody, UpdateDimensionValueBody } from '@/contract/ledger';
import type { RecordDescriptor } from '@/domain/records';
import { api } from '@/lib/api/client';

const f = (key: string) => `settings.dimensions.${key}`;

export type { AccountRuleRow, DimensionRule, DimensionsView, DimensionTypeRow, DimensionValueRow };

const B = '/settings/dimensions';
/** The wire of the dimensions (read: any signed-in user; write and the account rules: settings.manage). */
export const dimensionApi = {
  list: () => api<DimensionsView>('GET', B),
  createType: (body: DimensionTypeBody) => api<DimensionTypeRow>('POST', B, body),
  updateType: (key: string, body: UpdateDimensionTypeBody) => api<DimensionTypeRow>('PUT', `${B}/${key}`, body),
  removeType: (key: string, version: number) => api<{ ok: true }>('DELETE', `${B}/${key}?version=${version}`),
  createValue: (key: string, body: DimensionValueBody) => api<DimensionValueRow>('POST', `${B}/${key}/values`, body),
  updateValue: (key: string, code: string, body: UpdateDimensionValueBody) => api<DimensionValueRow>('PUT', `${B}/${key}/values/${encodeURIComponent(code)}`, body),
  removeValue: (key: string, code: string, version: number) => api<{ ok: true }>('DELETE', `${B}/${key}/values/${encodeURIComponent(code)}?version=${version}`),
  accountRules: () => api<{ items: AccountRuleRow[] }>('GET', `${B}/account-rules`),
  setAccountRules: (code: string, body: AccountRulesBody) => api<AccountRuleRow>('PUT', `${B}/account-rules/${code}`, body),
};

/** ST2 dimensions (SP0 §5.6): up to four types, each with values; per-account rules. Metadata for the settings page (custom: types, values and the account matrix are commands); wire `/settings/dimensions`. */
export const dimension: RecordDescriptor = {
  kind: 'dimension', basePath: '/settings/dimensions', titleKey: 'records.dimension.title', searchPlaceholderKey: 'records.dimension.search',
  permissions: { read: 'settings.manage', manage: 'settings.manage' }, detail: false,
  columns: [{ key: 'nameTh', labelKey: f('columns.name') }, { key: 'key', labelKey: f('columns.key') }, { key: 'values', labelKey: f('columns.values') }],
  fields: [
    { key: 'key', kind: 'text', labelKey: f('fields.key'), required: true, readOnlyAfterUse: true },
    { key: 'nameTh', kind: 'text', labelKey: f('fields.name'), required: true },
  ],
};
