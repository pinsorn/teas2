// tools/golden-capture/run.test.mjs - pure helpers only: no network, no files outside the repo.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { parseArgs, CAPTURE_SET, scenariosToRun, partiesFor, resolveRef, prepare, outputFor } from './run.mjs';
import { E, OPS, route } from './endpoints.mjs';
import { ops, idOf, partyByDbId, payerModeFor } from './scenarios.mjs';
import { normalize } from './normalize.mjs';

const catalogue = JSON.parse(readFileSync(fileURLToPath(new URL('../../fixtures/golden/scenarios.json', import.meta.url)), 'utf8'));
const fullIds = () => scenariosToRun(catalogue).map((s) => s.id);

test('CAPTURE_SET is S-01..S-18 except S-11, plus S-20', () => {
  const want = [];
  for (let i = 1; i <= 18; i++) if (i !== 11) want.push(`S-${String(i).padStart(2, '0')}`);
  want.push('S-20');
  assert.deepEqual([...CAPTURE_SET], want);
  assert.equal(CAPTURE_SET.length, 18);
});

test('a full run includes S-11, which is not in CAPTURE_SET', () => {
  assert.ok(fullIds().includes('S-11'));
  assert.ok(!CAPTURE_SET.includes('S-11'));
  assert.deepEqual(fullIds().filter((id) => !CAPTURE_SET.includes(id)), ['S-11']);
});

test('--only pulls in the scenarios it references, in catalogue order', () => {
  assert.deepEqual(scenariosToRun(catalogue, ['S-07']).map((s) => s.id), ['S-02', 'S-07']);
  assert.deepEqual(scenariosToRun(catalogue, ['S-05', 'S-01']).map((s) => s.id), ['S-01', 'S-05']);
  assert.throws(() => scenariosToRun(catalogue, ['S-99']), /unknown scenario S-99/);
});

test('partiesFor over the full run is exactly the parties the capture set uses', () => {
  assert.deepEqual(partiesFor(fullIds(), catalogue),
    ['C-001', 'C-002', 'C-003', 'V-001', 'V-002', 'V-003', 'V-004', 'V-005', 'E-001', 'E-002']);
  assert.deepEqual(partiesFor(['S-01'], catalogue), ['C-001']);
});

test('resolveRef resolves previous, step-N and S-NN', () => {
  const doc = (n) => ({ docIds: [{ kind: 'tax-invoice', id: n }] });
  const ctx = { results: { 'S-01': [doc(1)] }, current: { stepResults: [doc(10), doc(11), doc(12)] } };
  assert.equal(resolveRef({ of: 'previous' }, ctx).id, 12);
  assert.equal(resolveRef({}, ctx).id, 12);
  assert.equal(resolveRef({ of: 'step-1' }, ctx).id, 10);
  assert.equal(resolveRef({ of: 'step-2' }, ctx).id, 11);
  assert.equal(resolveRef({ of: 'S-01' }, ctx).id, 1);
  assert.throws(() => resolveRef({ of: 'S-02' }, ctx), /does not resolve/);
  assert.throws(() => resolveRef({ of: 'later' }, ctx), /unsupported/);
});

test('parseArgs requires --base and reads --only / --onboard', () => {
  assert.throws(() => parseArgs([]), /--base/);
  assert.throws(() => parseArgs(['--only', 'S-01']), /--base/);
  const a = parseArgs(['--base', 'http://localhost:5080', '--only', 'S-01,S-02', '--onboard']);
  assert.equal(a.base, 'http://localhost:5080');
  assert.deepEqual(a.only, ['S-01', 'S-02']);
  assert.equal(a.onboard, true);
  assert.throws(() => parseArgs(['--base']), /needs a value/);
  assert.throws(() => parseArgs(['--base', 'x', '--bogus']), /unknown argument/);
});

test('prepare turns datetimes into dates and rewrites embedded doc numbers', () => {
  const ctx = { runDate: '2026-12-09', series: new Map() };
  const out = normalize(prepare({ at: '2026-12-09T03:04:05.123Z', note: 'TI 10-2026-TI-0001 / 10-2026-TI-0002' }, ctx), ctx);
  assert.equal(out.at, 'D+0');
  assert.equal(out.note, 'TI {TI}#1 / {TI}#2');
});

test('datetimes with an offset become the Asia/Bangkok date; without one they keep their own date', () => {
  const ctx = { runDate: '2026-12-09', series: new Map() };
  assert.equal(prepare('2026-12-08T18:00:00+00:00', ctx), '2026-12-09');
  assert.equal(prepare('2026-12-08T16:59:59Z', ctx), '2026-12-08');
  assert.equal(prepare('2026-12-08T23:30:00', ctx), '2026-12-08');
});

test('placeholder series restart per scenario output: normalising another scenario first changes nothing', () => {
  const doc = { docNo: '10-2026-TI-0007', note: 'see 10-2026-TI-0008' };
  const fresh = () => ({ runDate: '2026-12-09', series: new Map() });
  const alone = normalize(prepare(doc, fresh()), fresh());
  const other = fresh();
  normalize(prepare({ docNo: '10-2026-TI-0001' }, other), other);
  const after = normalize(prepare(doc, fresh()), fresh()); // run.mjs builds a fresh ctx per output file
  assert.deepEqual(after, alone);
  assert.equal(alone.docNo, '{TI}#1');
});

test('outputFor: S-11 has no file, S-17 carries the notes, S-01 has none', () => {
  const data = { teas1: { version: 'x', commit: '712db15' }, outputs: {} };
  assert.equal(outputFor('S-11', data), null);
  assert.equal(outputFor('S-19', data), null);
  assert.equal(outputFor('S-17', data).notes.length, 1);
  assert.match(outputFor('S-17', data).notes[0], /forced in-full mode/);
  assert.equal('notes' in outputFor('S-01', data), false);
});

test('OPS keys equal ops keys and every listed E key is defined', () => {
  assert.deepEqual(Object.keys(OPS).sort(), Object.keys(ops).sort());
  for (const keys of Object.values(OPS)) {
    for (const k of keys) {
      assert.ok(k in E, `E.${k} is missing`);
      if (E[k] === null) assert.equal(k, 'pnd1Preview');
    }
  }
});

test('route fills placeholders, builds the query and throws on a missing parameter', () => {
  assert.deepEqual(route(E.tiGet, { id: 5 }), { method: 'GET', path: '/tax-invoices/5' });
  assert.equal(route(E.journalList, {}, { search: 'a b', pageSize: 200 }).path, '/journals?search=a%20b&pageSize=200');
  assert.throws(() => route(E.tiGet, {}), /./);
  assert.throws(() => route(null, {}), /./);
});

test('partyByDbId matches the kind: the vendor, not a customer with the same db id', () => {
  const ctx = { current: { company: 'vat' }, partiesByCompany: { vat: {
    'C-003': { kind: 'customer', id: 7, foreign: false }, 'V-004': { kind: 'vendor', id: 7, foreign: true } } } };
  assert.equal(partyByDbId(ctx, 7, ['vendor', 'customer-vendor']).foreign, true);
  assert.equal(partyByDbId(ctx, 7, ['customer', 'customer-vendor']).foreign, false);
  assert.throws(() => partyByDbId(ctx, 8, ['vendor']), /db id 8 of kind \[vendor\]/);
  assert.throws(() => partyByDbId(ctx, 7, ['employee']), /no party/);
});

test('payerModeFor: null for a foreign vendor whatever the mode, throws on an unknown vendor', () => {
  for (const m of ['deduct', 'gross-up-once', 'gross-up-forever']) assert.equal(payerModeFor({ foreign: true }, m), null);
  assert.equal(payerModeFor({ foreign: false }, 'deduct'), 'DEDUCT');
  assert.throws(() => payerModeFor(undefined, 'deduct'), /vendor is unknown/);
});

test('idOf prefers the named key, falls back to id, and throws without echoing values', () => {
  assert.equal(idOf({ customerId: 1, tax_invoice_id: 5 }, 'tax_invoice_id'), 5);
  assert.equal(idOf({ location: '/x/9', id: 9 }, 'id'), 9);
  assert.equal(idOf({ location: '/x/9', id: 9 }, 'receipt_id'), 9);
  assert.throws(() => idOf({ customerId: 1, secret: 'tok-123' }, 'receipt_id'), (e) =>
    /customerId, secret/.test(e.message) && !/tok-123/.test(e.message) && !/\b1\b/.test(e.message));
  assert.throws(() => idOf(null, 'x'), /keys: \[object|keys: \[object\]/);
});
