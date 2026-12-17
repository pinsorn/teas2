# Staging preview (Coolify)

The mock-backed frontend (SP1: Next.js + MSW in the browser, no backend) is built and served by Coolify from
`deploy/frontend/Dockerfile`. Docker is not available on the dev box, so the image is only ever built by Coolify.

## Coolify application settings

| Setting | Value |
|---|---|
| Source | GitHub `pinsorn/teas2` |
| Branch | `main` |
| Build pack | Dockerfile |
| Dockerfile location | `deploy/frontend/Dockerfile` |
| Base directory | `/` (repo root; the Dockerfile copies `frontend/`) |
| Port | `3000` |
| Domain | `https://teas2-preview.kazaki-rio.com` |
| Access control | HTTP basic auth through a Traefik middleware |

Domain and basic auth were chosen by Ham on 2026-10-14.

**Basic auth credentials live only in Coolify** (the middleware label / Coolify's basic-auth setting). Never write them
in this repository, in `STATUS.md`, or in a commit message.

The image sets `NEXT_PUBLIC_API_MOCKING=enabled` at build time; no runtime environment variables are needed.

## Verify after a deploy

1. The public URL answers: `https://teas2-preview.kazaki-rio.com/` returns 401 without credentials (basic auth) and
   200 with them.
2. The browser shows the basic-auth prompt; after signing in the title is "TEAS 2".
3. `/mock/screens` loads and every "เปิด ..." link opens without an error page.
4. A print route renders: `/print/TI/ti-007` shows the tax invoice paper (and `/print/TI/spike-60` runs to 3 pages).
5. On a 390 px wide viewport `/mock/screens` has no horizontal scrolling.

---

# API staging runbook (SP3 P11a)

The staging stack is four Coolify resources on one host (**Postgres**, the **migrator** one-shot, the **API**, the **web** hybrid build) behind Coolify's own Traefik.
Docker is not available on the dev box: nothing below has run yet, the first staging deploy is its test. Every value in `<angle brackets>` is a placeholder;
**real values live only in Coolify's environment screens**, never in this repository, `STATUS.md`, a commit message or a report.

## 1. Resources

| Resource | Source | Notes |
|---|---|---|
| `teas-postgres` | Coolify PostgreSQL 18 | No public port. Persistent volume (Coolify default). Database `teas`, owner `teas_migrator` (section 2). |
| `teas-migrator` | Dockerfile `deploy/backend/Dockerfile`, **target `migrator`**, base directory `/` | One-shot: runs `migrate` and exits. Not routed, no domain, restart policy `no`. |
| `teas-api` | Dockerfile `deploy/backend/Dockerfile`, **target `api`**, base directory `/` | Port `8080` exposed to Traefik only. **No host port mapping.** Non-root image (`$APP_UID`). |
| `teas-web` | Dockerfile `deploy/frontend/Dockerfile`, base directory `/` | Port `3000`. The hybrid build (below): the SP1 preview plus the live routes through `proxy.ts`. |

The same Dockerfiles are built by the `compose` job of `.github/workflows/backend.yml`, which is the only place they have run so far.

## 2. One-time database setup (superuser, once per server)

From the Postgres resource's terminal, with the passwords in the environment, not on the command line (the file is `deploy/db/bootstrap-roles.sql`; copy it in or paste it):

```
export TEAS_MIGRATOR_PW='<generated>' TEAS_APP_PW='<generated>'
psql -U postgres -v ON_ERROR_STOP=1 -f bootstrap-roles.sql      # roles teas_migrator, teas_app (NOSUPERUSER NOBYPASSRLS)
psql -U postgres -v ON_ERROR_STOP=1 -c "CREATE DATABASE teas OWNER teas_migrator"
```

Never set `TEAS_TEST_ADMIN_PW` outside a dev box or CI.

## 3. Environment variables (names only; **S** = secret: a Coolify secret / hidden variable)

**teas-migrator** (runtime)

| Name | S | Value |
|---|---|---|
| `TEAS_MIGRATOR_CS` | S | `Host=<postgres-host>;Database=teas;Username=teas_migrator;Password=<TEAS_MIGRATOR_PW>` |
| `TEAS_PUBLIC_URL` | | The public https origin of the web (the base of the one-time links that `bootstrap-admin` / `reset-password` print). |

**teas-api** (runtime)

| Name | S | Value |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | | `Production` (turns the startup guards and the Secure session cookie on). Never `Development`. |
| `ConnectionStrings__Teas` | S | `Host=<postgres-host>;Database=teas;Username=teas_app;Password=<TEAS_APP_PW>` |
| `TEAS_BFF_SECRET` | S | At least 32 random characters. **The same value as on teas-web.** |
| `TEAS_FILES_DIR` | | `/data/files` (the image default). A persistent volume (3.1). |
| `TEAS_DP_KEYS_DIR` | | `/data/dp-keys` (the image default). A persistent volume, backed up apart from the database (3.1). |
| `TEAS_PUBLIC_URL` | | Same as the migrator's. |
| `TEAS_VERSION` | | The build id shown by `/version` (e.g. the short commit). |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | | `true`. Without it every client is Traefik's address and the per-IP limits (`/auth/*` 20 / min, `/api/v1` + `/mcp` 300 / min) are one bucket for everybody. |
| `TEAS_FORWARDED_KNOWN_NETWORKS` | | Recommended: Traefik's address on the network it shares with the API, as CIDR (`<traefik-ip>/32`, or that network's CIDR), comma separated. Then only Traefik's `X-Forwarded-For` is believed. Unset = the framework trusts any peer (the API port must then be unreachable except through Traefik). A bad CIDR stops the start. It does not switch forwarded headers on by itself. |
| `TEAS_AUTH_RATE_LIMIT`, `TEAS_MACHINE_RATE_LIMIT` | | Optional overrides of 20 and 300 per minute per IP. |

`TEAS_JOBS_DISABLED` is for test hosts only: do not set it.

**teas-web** build arguments (mark them "Build Variable" in Coolify: `NEXT_PUBLIC_*` is fixed at build time)

| Name | Value |
|---|---|
| `NEXT_PUBLIC_API_MOCKING` | `enabled` (the mock worker answers every route that is not live yet) |
| `NEXT_PUBLIC_API_MODE` | `hybrid` (live routes, platform 1-33 and ledger 1-36 except 12 (the posting preview), go to the API; `mock` is the default of the SP1 preview) |

**teas-web** (runtime)

| Name | S | Value |
|---|---|---|
| `TEAS_API_INTERNAL_URL` | | The API's address on the Docker network, e.g. `http://<api-container-name>:8080` (not the public domain). |
| `TEAS_BFF_SECRET` | S | Identical to the API's. |
| `TEAS_TRUSTED_PROXY_HOPS` | | The real number of proxies in front of the web that append to `X-Forwarded-For`: `1` = Traefik only (default); `2` when a CDN in front also appends. Wrong in either direction lets a client choose its own IP or merges everyone into one bucket. |

### 3.1 Volumes (teas-api)

| Mount | Why |
|---|---|
| `/data/files` | `TEAS_FILES_DIR`: stored images and attachments. Losing it loses every stored file. |
| `/data/dp-keys` | `TEAS_DP_KEYS_DIR`: the Data Protection key ring. Without it each restart makes every stored TOTP secret unreadable (users locked out of 2FA). |

A new named volume is created writable for the non-root user. An existing volume or a bind mount keeps its owner: `chown -R <APP_UID> <path>` once
(`docker run --rm --entrypoint sh <api-image> -c 'echo $APP_UID'` prints the id).

## 4. Order of a deploy

1. Deploy `teas-postgres`; section 2 the first time only.
2. Run `teas-migrator`. It prints `schema is at ...` and `catalog permissions=N roleTemplates=M`, then exits. **Write N and M down** (probe step 1).
3. Deploy `teas-api`, then `teas-web`. The API refuses to start on a schema other than its own, so a migrator run always precedes an API deploy.
4. First deploy only: create the first admin, then the admin creates a company (section 6).

## 5. Traefik routes (SP3 4.8)

One public host `<host>` (today `teas2-preview.kazaki-rio.com`):

| Path prefix | To | |
|---|---|---|
| `/api/v1`, `/mcp`, `/oauth`, `/.well-known`, `/health`, `/version` | **teas-api** (`:8080`) | machine and probe surface |
| everything else (including `/bff/v1`) | **teas-web** (`:3000`) | the BFF reaches the API on the internal network |
| `/internal/v1` | **not routed** | the BFF-only surface; it answers 404 from the public host |

In Coolify: on `teas-api` set Domains to the six prefixed URLs (`https://<host>/api/v1,https://<host>/mcp,https://<host>/oauth,https://<host>/.well-known,https://<host>/health,https://<host>/version`);
on `teas-web` set `https://<host>`. Traefik gives the longer path rules priority over the catch-all. If you write the labels by hand, the API router rule is
``Host(`<host>`) && (PathPrefix(`/api/v1`) || PathPrefix(`/mcp`) || PathPrefix(`/oauth`) || PathPrefix(`/.well-known`) || PathPrefix(`/health`) || PathPrefix(`/version`))``
with a higher `priority` than the web router. `/internal/v1` appears in no rule.

The binding deploy lines (P10a): the API and web ports are reachable **only** through Traefik (no host port mapping, no other published path);
`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` on the API; `TEAS_TRUSTED_PROXY_HOPS` equal to the real proxy count; both volumes persistent;
`TEAS_BFF_SECRET` on both services. Traefik's default overwrites a client-sent `X-Forwarded-For` unless told to trust the sender (`forwardedHeaders.trustedIPs`):
keep that default, and behind a CDN trust only the CDN's ranges. If the staging basic auth stays on, keep it on the **web** router only: machine clients cannot send it.

## 6. First admin (staging only, by hand)

`bootstrap-admin` creates the user with no company. There is no seed: no superuser script writes a company. The admin opens the set-password link (below), sets a password and signs in.
On the hybrid staging build a user with no company is sent to the mock-only `/onboarding` wizard, which makes no real company: create the first company from the browser console of the signed-in page
(same origin, the session cookie, a JSON body and an `Idempotency-Key`; the BFF asks for nothing else: it refuses a non-JSON body or a foreign `Origin`, and the browser sets `Origin` itself; under the staging basic auth the page already holds the credentials):

```js
const key = crypto.randomUUID();   // keep it: the same key + the same body again returns the same company, a new key makes a second one
await (await fetch('/bff/v1/companies', { method: 'POST', credentials: 'same-origin', headers: { 'content-type': 'application/json', 'idempotency-key': key },
  body: JSON.stringify({ legalNameTh: '<company name>', taxId: '<13-digit tax id>', branchCode: '00000', address: '<address>', vatRegistered: true, fiscalYearStartMonth: 1, template: 'thai-sme' }) })).json()   // { companyId }
```

Then switch to it: `await fetch('/bff/v1/me/active-company', { method: 'POST', credentials: 'same-origin', headers: { 'content-type': 'application/json' }, body: JSON.stringify({ companyId: '<companyId>' }) })`, and reload.

**Ledger rights for the creator (Ham ruling 2026-12-17 ก).** The creator is `admin`, which holds no ledger right (admin ≠ accountant), so the chart of accounts, posting rules, period close and
the general journal answer 403 until the creator moves onto a role that holds them. Once per company, signed in as the creator:

1. ตั้งค่า → บทบาทและสิทธิ์ (`/settings/roles`) → เพิ่มบทบาท. Name it `เจ้าของ`, tick ให้สิทธิ์ทั้งหมด in every group (the role must keep `users.manage`, or the next step is
   refused with `user.last_admin`), save.
2. ตั้งค่า → ผู้ใช้และสิทธิ์ (`/settings/users`) → แก้ไข on your own row → บทบาท `เจ้าของ` → save.
3. Reload the page: the menu now shows the ledger screens (no new sign-in; the rights follow the member's role at once).

SP4.11's onboarding wizard will do this for the creator automatically.
The migrator's `seed-ledger --all-missing` runs after every migrate (compose command): a company made before SP4.1 (on the first staging, the two the old superuser seed made) gets its chart on that deploy;
it prints each company it filled, skips every company that has accounts, and exits 0 when nothing is missing (safe to repeat).
The migrator's verbs run from the image Coolify built for `teas-migrator`, on the Coolify host:

```
docker run --rm -e TEAS_MIGRATOR_CS -e TEAS_PUBLIC_URL --network <postgres-network> <migrator-image> bootstrap-admin --email <admin email> --name '<admin name>'
```

It prints exactly one line on stdout, the set-password link; the database keeps only its hash. Open it once.

## 7. Deploy probe (SP3 section 8; row counts, not exit codes)

Run after every deploy. `H=https://<host>`; add `-u '<basic-auth user>:<password>'` to the curl lines for routes that sit behind the staging basic auth.

1. **Migrator**, in the Postgres terminal as the owner:
   ```
   psql -U teas_migrator -d teas -tAc 'SELECT count(*) FROM teas.permissions'        # = N printed by the migrator
   psql -U teas_migrator -d teas -tAc 'SELECT count(*) FROM teas.role_templates'     # = M printed by the migrator
   psql -U teas_migrator -d teas -tAc 'SELECT max("MigrationId") FROM teas."__EFMigrationsHistory"'   # = the `schema` of step 2
   ```
2. **API readiness through the public domain**:
   ```
   curl -fsS "$H/health/ready"   # {"db":"ok","schema":"<id>","catalog":{"permissions":N,"roleTemplates":M}} equal to step 1; 503 on a schema mismatch
   curl -fsS "$H/version"
   ```
3. **As `teas_app`** (`PGPASSWORD=<TEAS_APP_PW>`):
   ```
   psql -h <postgres-host> -U teas_app -d teas -tAc 'SELECT count(*) FROM teas.companies'                                     # 0 (no company set)
   psql -h <postgres-host> -U teas_app -d teas -tAc "SELECT rolsuper, rolbypassrls FROM pg_roles WHERE rolname = 'teas_app'"  # f|f
   ```
4. **Public routes**:
   ```
   curl -s "$H/bff/v1/auth/session"                                       # 200 {"state":"out"}
   curl -s -o /dev/null -w '%{http_code}\n' "$H/internal/v1/me"           # 404 (not routed)
   curl -s -w '\n%{http_code}\n' "$H/api/v1/whoami"                       # 401, code connect.key_invalid
   curl -s -o /dev/null -w '%{http_code}\n' -X POST -H 'content-type: application/json' -H 'origin: https://evil.example' -d '{}' "$H/bff/v1/auth/logout"   # 403
   ```
5. **Staging only, the first sign-in** (a user with no company writes no audit row, so the order matters): open the bootstrap link in a browser, set the password, sign in, create a company (section 6), sign out and sign in again; `GET $H/bff/v1/me` (with the session cookie) returns the user with one membership, and
   ```
   psql -U postgres -d teas -tAc "SELECT count(*) FROM teas.audit_log WHERE command = 'auth.login'"      # >= 1
   psql -U postgres -d teas -tAc "SELECT count(*) FROM teas.audit_log WHERE command = 'company.create'"   # >= 1
   ```
6. **Logs** (Coolify, both services): no real `/auth/links/` token appears in the web or the API log. The route template `/auth/links/{token}` (the literal text `{token}`, logged at startup or in route tables) is not a token and does not fail this step.

A failed probe line is a failed deploy: do not hand the staging URL to anyone.

---

# Test stack (one Coolify resource)

`deploy/compose.coolify.yml` runs Postgres, migrator, API and web as ONE Coolify Docker Compose resource (base directory `/deploy`, compose location `/compose.coolify.yml`).
Coolify generates the `SERVICE_PASSWORD_*` secrets itself. Set the domains and variables below, then deploy.

**Domains.** On `web`: `https://<web-host>:3000`. On `api`, paste this single string into its domain field (replace `<web-host>`; port 8080 before each path):

```
https://<web-host>:8080/api/v1,https://<web-host>:8080/mcp,https://<web-host>:8080/.well-known,https://<web-host>:8080/health,https://<web-host>:8080/version
```

Route nothing else to `api`: `/internal/v1` must stay unrouted. `/oauth` stays on the web until the API serves OAuth; runbook §5 routes it to the API, and that clash with the web's `/oauth/consent` screen is open for the OAuth task.
Switch **Strip Prefixes** OFF: Coolify strips the path prefix by default, and while it is on, `/api/v1/whoami` reaches the API as `/whoami`.
Source: Coolify docs, "Add a custom domain", https://coolify.io/docs/core/networking/domains: the port goes before the path (`https://app.example.com:8080/api`, not `/api:8080`) and URLs are comma-separated.

Probe after the deploy (`H=https://<web-host>`); a 404 on either of the first two means the routing or the prefix stripping is wrong:

```
curl -s -w '\n%{http_code}\n' $H/health/ready   # 200 JSON
curl -s -w '\n%{http_code}\n' $H/api/v1/whoami   # 401 connect.key_invalid
curl -s -o /dev/null -w '%{http_code}\n' $H/api/v1/internal/v1/me   # 404, not 401 / 403
```

**Environment variables** (Coolify, on the resource):

| Name | Value |
|---|---|
| `TEAS_PUBLIC_URL` | Required: set it before the first deploy from `main` (the old hard-coded default is gone). `https://<web-host>`, no trailing slash. Nothing validates it, so a wrong value breaks the admin set-password, invite and reset links. |
| `TEAS_TRUSTED_PROXY_HOPS` | `1` when Traefik is the only proxy; `2` behind a proxied CDN only when Traefik trusts just the CDN's ranges (`forwardedHeaders.trustedIPs`, section 5). It moves the client IP of the web / BFF (`/auth`) limits only; the API's `/api/v1` and `/mcp` limits still key on the CDN edge IP. |
| `TEAS_VERSION` | Optional, what `/version` reports (default `coolify-test`). |
| `WEB_BASIC_AUTH_USERS` | Required. `<user>:<bcrypt hash>` for the web's basic auth, with **Literal** on; see "Basic auth on the web" below. Never in this repository or a chat. |

**Basic auth on the web** (`web` only; the `api` routes stay open because machine clients cannot send it). Set both of these on the resource before the deploy:

1. **Configuration → General:** switch **Escape special characters in labels?** OFF. While it is on, Coolify writes every `$` in a label as `$$`, so `${WEB_BASIC_AUTH_USERS}` reaches Traefik as text and no password ever matches.
2. **Environment variable** `WEB_BASIC_AUTH_USERS`: one line `<user>:<bcrypt hash>`, runtime, with **Literal** (keep `$` as is) on. Paste the hash exactly as the command prints it, with single `$` signs. Until it is set, the deploy stops with "required variable".

Make the line on your own machine, so the password never goes into a file, a chat or shell history. Run `python -m pip install bcrypt` once, then this in PowerShell (it asks for the password without showing it; replace `<user>`):

    python -c "import bcrypt,getpass; print('<user>:' + bcrypt.hashpw(getpass.getpass().encode(), bcrypt.gensalt(8)).decode())"

Cost 8, not the default 12: Traefik checks the hash on every request, and one page load is dozens of requests.

Probe after the deploy, without credentials: `curl -sI $H/sales/invoices` returns 401 with `www-authenticate: Basic`; `$H/health/ready` returns 200; `$H/api/v1/whoami` returns the API's own 401 JSON, with no basic challenge. Then sign in once in a browser. If the right password is refused, check step 1 first: with the escape setting on, the deploy still succeeds but no login can match. Remove any basic-auth label or setting added by hand in Coolify before, or two prompts with different passwords stack.
