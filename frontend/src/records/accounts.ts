import { ACCOUNT_CLASSES, DBD_LINES, PND50_BOXES, SUB_CLASS_GROUP } from '@/contract/ledger';
import type { RecordDescriptor } from '@/domain/records';

const f = (key: string) => `records.fields.${key}`;
const opt = (group: string, values: readonly string[]) => values.map((value) => ({ value, labelKey: `records.options.${group}.${value}` }));

// SP4.1 L0: the account vocabulary (classes, groups, sub-classes, statutory lines) lives in the ledger contract; the descriptor below is UI metadata.
export { ACCOUNT_CLASSES, DBD_LINES, GROUP_OF, PND50_BOXES, SUB_CLASS_GROUP } from '@/contract/ledger';
export type { AccountClass, AccountGroup } from '@/contract/ledger';

/** AC2 chart of accounts (SP0 §5.4): a tree (`TreeRecordList`), edited in a dialog. Frozen once used (`readOnlyAfterUse` = the account has a journal line); `parent` is a header account of the same group (a used account may only move under a header of its present parent's class). Dimension rules are shown, edited in ST2. */
export const account: RecordDescriptor = {
  kind: 'account', basePath: '/accounting/chart-of-accounts', titleKey: 'records.account.title', searchPlaceholderKey: 'records.account.search',
  permissions: { read: 'ledger.read', manage: 'ledger.coa.manage' }, detail: false, tree: true,
  columns: [
    { key: 'code', labelKey: f('code') }, { key: 'name', labelKey: f('nameTh') }, { key: 'class', labelKey: f('accountClass'), optionKey: 'accountClass' },
    { key: 'subClass', labelKey: f('subClass'), optionKey: 'accountSubClass' },
    { key: 'dimensionRules', labelKey: f('dimensionRules') }, { key: 'active', labelKey: f('active'), kind: 'bool' },
  ],
  fields: [
    { key: 'code', kind: 'text', labelKey: f('code'), required: true, readOnlyAfterUse: true },
    { key: 'nameTh', kind: 'text', labelKey: f('nameTh'), required: true },
    { key: 'nameEn', kind: 'text', labelKey: f('nameEn') },
    { key: 'parent', kind: 'select', labelKey: f('parent'), optionsFrom: 'account-headers' },
    { key: 'postable', kind: 'bool', labelKey: f('postable'), defaultValue: true, readOnlyAfterUse: true },
    { key: 'class', kind: 'select', labelKey: f('accountClass'), required: true, readOnlyAfterUse: true, options: opt('accountClass', ACCOUNT_CLASSES) },
    { key: 'subClass', kind: 'select', labelKey: f('subClass'), required: true, readOnlyAfterUse: true, options: opt('accountSubClass', Object.keys(SUB_CLASS_GROUP)) },
    { key: 'dbdLine', kind: 'select', labelKey: f('dbdLine'), options: opt('dbdLine', DBD_LINES) },
    { key: 'pnd50Box', kind: 'select', labelKey: f('pnd50Box'), options: opt('pnd50Box', PND50_BOXES) },
  ],
};
