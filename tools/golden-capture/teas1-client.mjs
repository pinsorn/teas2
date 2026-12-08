// tools/golden-capture/teas1-client.mjs
// Minimal TEAS 1 HTTP client (stdlib fetch). Never logs a token, a credential or a request body.
import { randomUUID } from 'node:crypto';
import { E } from './endpoints.mjs';

export class Teas1Error extends Error {
  constructor(method, path, status, problem) {
    const detail = problem && typeof problem === 'object'
      ? [problem.title, problem.detail, problem.code].filter(Boolean).join(' | ')
      : String(problem ?? '');
    super(`${method} ${path.split('?')[0]} -> HTTP ${status}${detail ? `: ${detail.slice(0, 400)}` : ''}`);
    this.name = 'Teas1Error';
    this.status = status;
    this.problem = problem;
  }
}

const join = (base, path) => `${String(base).replace(/\/+$/, '')}${path}`;

async function readBody(res) {
  const text = await res.text();
  if (!text) return null;
  try { return JSON.parse(text); } catch { return text; }
}

// login(base, user, password) -> access token. The body of a failed login holds no credential.
export async function login(base, user, password) {
  const { method, path } = E.login;
  const res = await fetch(join(base, path), {
    method,
    headers: { 'content-type': 'application/json', accept: 'application/json' },
    body: JSON.stringify({ username: user, password }),
  });
  const body = await readBody(res);
  if (!res.ok) throw new Teas1Error(method, path, res.status, body);
  if (body?.mfa_required) throw new Error('login: the account requires MFA, which this tool does not drive');
  if (!body?.access_token) throw new Error('login: the response carried no access_token');
  return body.access_token;
}

// A client bound to one base URL and one (replaceable) token: setToken() moves it between companies.
export function createClient(base, token = null) {
  const client = {
    base,
    setToken(t) { token = t; },
    hasToken() { return Boolean(token); },

    // call(method, path, body?) -> parsed JSON.
    //  - POST sends Idempotency-Key: <uuid>.
    //  - status >= 400 throws Teas1Error carrying the status and the problem body.
    //  - an empty 2xx body (204, or a 201 with only a Location header) returns { location, id } when a Location
    //    header is present, else null.
    async call(method, path, body) {
      const headers = { accept: 'application/json' };
      if (token) headers.authorization = `Bearer ${token}`;
      if (body !== undefined) headers['content-type'] = 'application/json';
      if (method === 'POST') headers['idempotency-key'] = randomUUID();
      const res = await fetch(join(base, path), {
        method,
        headers,
        body: body === undefined ? undefined : JSON.stringify(body),
      });
      const parsed = await readBody(res);
      if (res.status >= 400) throw new Teas1Error(method, path, res.status, parsed);
      if (parsed === null) {
        const location = res.headers.get('location');
        if (!location) return null;
        const last = location.split('?')[0].split('/').filter(Boolean).pop();
        return { location, id: /^\d+$/.test(last) ? Number(last) : last };
      }
      return parsed;
    },

    // getBytes(path) -> Buffer (PDFs).
    async getBytes(path) {
      const headers = { accept: 'application/pdf, */*' };
      if (token) headers.authorization = `Bearer ${token}`;
      const res = await fetch(join(base, path), { method: 'GET', headers });
      if (res.status >= 400) throw new Teas1Error('GET', path, res.status, await readBody(res));
      return Buffer.from(await res.arrayBuffer());
    },
  };
  return client;
}
