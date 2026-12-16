import { ROUTES as LEDGER_ROUTES } from './ledger';
import { ROUTES } from './platform';
import type { RouteSpec } from './route-spec';

// Routes served by the real backend instead of the mock (SP3 P10, spec 4.8): the platform routes 1-33 = every frozen route that is not a machine route
// (auth 'key': /api/v1/whoami is called by an agent with a key, never through the BFF). In `hybrid` mode the mock worker passes these through and proxy.ts
// forwards them; a route that is not listed stays on the mock until its own task lists it.
// SP4.1 L7: the ledger routes 1-36 (contract/ledger.ts) are live as LITERAL paths (`/records/account`, ...): MSW serves `/records/:kind` for every kind with one generic handler,
// so customer / vendor / item stay on the mock until SP4.2 D9. Route 12 (POST /settings/posting/preview) stays on the mock until SP4.3: it answers 422 for every type until a JV type is registered.
// Route 36 (company create) is one of the ledger ROUTES: listed once. The pass-through handlers and proxy.test.ts count each live route once.
const POSTING_PREVIEW = { method: 'POST', path: '/settings/posting/preview' } as const;
export const LIVE_ROUTES: readonly { method: RouteSpec['method']; path: string }[] =
  [...ROUTES, ...LEDGER_ROUTES].filter((r) => r.auth !== 'key' && !(r.method === POSTING_PREVIEW.method && r.path === POSTING_PREVIEW.path)).map(({ method, path }) => ({ method, path }));

const matchers = LIVE_ROUTES.map((r) => ({ method: r.method, re: new RegExp(`^${r.path.replace(/\{[^}]+\}/g, '[^/]+')}/?$`) }));

/** Is `METHOD path` (the path after `/bff/v1`, no query) a live route? A `{param}` matches exactly one segment. */
export const isLiveRoute = (method: string, path: string): boolean => matchers.some((m) => m.method === method.toUpperCase() && m.re.test(path));
