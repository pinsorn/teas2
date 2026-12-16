import { ROUTES } from './platform';
import type { RouteSpec } from './route-spec';

// Routes served by the real backend instead of the mock (SP3 P10, spec 4.8): the platform routes 1-33 = every frozen route that is not a machine route
// (auth 'key': /api/v1/whoami is called by an agent with a key, never through the BFF). In `hybrid` mode the mock worker passes these through and proxy.ts
// forwards them; a route that is not listed stays on the mock until its own task lists it.
// L7: route 36 is ALREADY listed here by L8 (COMPANY_CREATE below). When L7 adds the ledger routes 1-35 as literal paths, do NOT list route 36 again: the pass-through handlers and proxy.test.ts count each live route once.
// SP4.1 L8: route 36 (company create, ledger.ts) is the one ledger route that is live before L7 lists routes 1-35: the composed-stack e2e creates its companies through it (no SQL seed).
const COMPANY_CREATE = { method: 'POST', path: '/companies' } as const;
export const LIVE_ROUTES: readonly { method: RouteSpec['method']; path: string }[] =
  [...ROUTES.filter((r) => r.auth !== 'key').map(({ method, path }) => ({ method, path })), COMPANY_CREATE];

const matchers = LIVE_ROUTES.map((r) => ({ method: r.method, re: new RegExp(`^${r.path.replace(/\{[^}]+\}/g, '[^/]+')}/?$`) }));

/** Is `METHOD path` (the path after `/bff/v1`, no query) a live route? A `{param}` matches exactly one segment. */
export const isLiveRoute = (method: string, path: string): boolean => matchers.some((m) => m.method === method.toUpperCase() && m.re.test(path));
