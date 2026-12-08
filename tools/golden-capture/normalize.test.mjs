// tools/golden-capture/normalize.test.mjs
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { normalize } from './normalize.mjs';

const ctx = { runDate: '2026-10-14', series: new Map() };

test('dates become offsets from the run day', () => {
  assert.deepEqual(normalize({ docDate: '2026-10-14', dueDate: '2026-11-13' }, ctx),
    { docDate: 'D+0', dueDate: 'D+30' });
});

test('document numbers become per-prefix placeholders, stable across calls', () => {
  const c = { runDate: '2026-10-14', series: new Map() };
  const out = normalize({ a: '10-2026-TI-0007', b: '10-2026-TI-0008', c: '10-2026-TI-0007', d: '10-2026-RC-0002' }, c);
  assert.deepEqual(out, { a: '{TI}#1', b: '{TI}#2', c: '{TI}#1', d: '{RC}#1' });
});

test('ids, timestamps and versions are dropped; money strings are kept', () => {
  const out = normalize({ id: 991, companyId: 3, createdAt: '2026-10-14T09:01:02+07:00', version: 4, amount: '64200.00' }, ctx);
  assert.deepEqual(out, { amount: '64200.00' });
});

test('arrays are normalised element-wise and keep order', () => {
  const out = normalize({ lines: [{ id: 1, debit: '64200.00' }, { id: 2, credit: '60000.00' }] }, ctx);
  assert.deepEqual(out, { lines: [{ debit: '64200.00' }, { credit: '60000.00' }] });
});
