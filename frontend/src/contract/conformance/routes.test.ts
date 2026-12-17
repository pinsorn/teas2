// SP3 4.8: the OpenAPI path + method set is a subset of the frozen ROUTES, every LIVE route is documented, and every documented
// route has a conformance line in platform.ts. Reads the committed document (docs/api/openapi.v1.json), not the generated types.
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { describe, expect, it } from 'vitest';
import { LIVE_ROUTES } from '../live-routes';
import { ROUTES as LEDGER_ROUTES } from '../ledger';
import { ROUTES as PLATFORM_ROUTES } from '../platform';
import { ROUTES as DOCUMENTS_ROUTES } from '../documents';
import type { RouteSpec } from '../route-spec';

// SP4.2 D2: the masters' `/records/{kind}` routes are served once per kind as literal paths (each with its own right), so the contract's `{kind}` routes expand over the
// kinds the contract names a right for (documents.ts KIND_RIGHT: `permission` throws for any other kind, e.g. `account`, which is the ledger's own literal route).
const kindsWithRoutes = ['customer', 'vendor', 'item', 'bank-account', 'account'].filter((kind) => {
  try { (DOCUMENTS_ROUTES[0].permission as (p: Record<string, string>) => string)({ kind }); return true; } catch { return false; }
});
const expandKind = (r: RouteSpec): RouteSpec[] => (r.path.includes('{kind}') ? kindsWithRoutes.map((kind) => ({ ...r, path: r.path.replace('{kind}', kind) })) : [r]);

const ROUTES = [...PLATFORM_ROUTES, ...LEDGER_ROUTES, ...DOCUMENTS_ROUTES.flatMap(expandKind)];   // every module's frozen routes (SP4.1 adds the ledger's, SP4.2 the documents')

const doc = JSON.parse(readFileSync(join(process.cwd(), '..', 'docs', 'api', 'openapi.v1.json'), 'utf8')) as {
  paths: Record<string, Record<string, unknown>>;
  components: { schemas: Record<string, { type?: string; pattern?: string }> };
};
// commented-out lines do not count as conformance lines
const conformance = readFileSync(join(__dirname, 'platform.ts'), 'utf8').replace(/\/\*[\s\S]*?\*\//g, '').replace(/\/\/.*$/gm, '');
const documented = Object.entries(doc.paths).flatMap(([path, ops]) => Object.keys(ops).map((m) => ({ method: m.toUpperCase(), path })));
const key = (r: { method: string; path: string }) => `${r.method} ${r.path}`;

describe('OpenAPI vs ROUTES', () => {
  it('every documented route is a contract route', () => {
    const routes = new Set(ROUTES.map(key));
    for (const r of documented) expect(routes, key(r)).toContain(key(r));
  });
  it('every live route is documented', () => {
    const docs = new Set(documented.map(key));
    for (const r of LIVE_ROUTES) expect(docs, key(r)).toContain(key(r));
  });
  it('every documented route has a conformance line', () => {
    for (const r of documented) expect(conformance, key(r)).toContain(`paths['${r.path}']['${r.method.toLowerCase()}']`);
  });
  it('Money is the two-decimal pattern string (Money.TryParse)', () => {
    expect(doc.components.schemas.Money).toEqual({ type: 'string', pattern: '^-?(0|[1-9][0-9]{0,15})\\.[0-9]{2}$' });
  });
});
