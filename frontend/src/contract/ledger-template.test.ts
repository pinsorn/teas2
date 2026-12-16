// SP4.1 L1 parity gate (spec 4.5): the backend's thai-sme v1 template catalog file equals the mock's fixtures, with no edits.
// Not skipped when the file is missing: a missing file is the failure this test exists to catch.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { describe, expect, it } from 'vitest';
import { dimTypesOf, dimValuesOf } from '@/mocks/engine/posting';
import type { MockState } from '@/mocks/store';
import { chartOfAccounts } from '@/mocks/fixtures/coa';
import { EXPENSE_CATEGORIES } from '@/mocks/fixtures/expense-categories';
import { postingRulesFor } from '@/mocks/fixtures/posting-profiles';

const file = join(process.cwd(), '..', 'backend', 'src', 'Teas.Migrator', 'Catalog', 'ledger-template.thai-sme.v1.json');
const template = JSON.parse(readFileSync(file, 'utf8')) as Record<string, unknown>;

// the mock rows carry a tenant id and optional (undefined) fields; the template has neither
const plain = <T extends object>(rows: T[]) => rows.map((r) => JSON.parse(JSON.stringify(Object.fromEntries(Object.entries(r).filter(([k]) => k !== 'companyId')))));
const noState = {} as MockState;

describe('ledger template thai-sme v1 equals the mock fixtures', () => {
  it('names itself and records its sources (R11)', () => {
    expect(template.code).toBe('thai-sme');
    expect(template.version).toBe(1);
    expect(template.sources).toBe('statutory lines: DBD notice 2566, carried item 70 pending evidence; version-stamped; manual check');
  });
  it('accounts = chartOfAccounts()', () => expect(template.accounts).toEqual(plain(chartOfAccounts())));
  it('posting rules = postingRulesFor without bank-keyed Cash rules', () => expect(template.postingRules).toEqual(plain(postingRulesFor('c', {}))));
  it('expense categories = EXPENSE_CATEGORIES', () => expect(template.expenseCategories).toEqual(plain(EXPENSE_CATEGORIES)));
  it('seed dimension types and values', () => {
    expect(template.dimensionTypes).toEqual(plain(dimTypesOf(noState, 'c')));
    expect(template.dimensionValues).toEqual(plain(dimValuesOf(noState, 'c')));
  });
  it('counts (spec 4.5 / 12): 69 accounts, 54 rules (37 keyless defaults), 9 categories, 2 dimension types, 5 values', () => {
    const rules = template.postingRules as { level: string; key?: string }[];
    expect((template.accounts as unknown[]).length).toBe(69);
    expect(rules.length).toBe(54);
    expect(rules.filter((r) => r.level === 'default' && r.key === undefined).length).toBe(37);
    expect((template.expenseCategories as unknown[]).length).toBe(9);
    expect((template.dimensionTypes as unknown[]).length).toBe(2);
    expect((template.dimensionValues as unknown[]).length).toBe(5);
  });
});
