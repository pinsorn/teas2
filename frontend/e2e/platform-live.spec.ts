import { createHmac } from 'node:crypto';
import { expect, test, type Page } from '@playwright/test';

// SP3 P10: the hybrid build (NEXT_PUBLIC_API_MODE=hybrid) against the composed stack: Postgres + migrator + API + web, run by the CI `compose` job
// (deploy/compose.ci.yml, .github/workflows/backend.yml). Routes 1-33 are answered by the real API through proxy.ts; the rest of the app is still
// the mock worker, except the ledger routes (SP4.1 L7: chart of accounts, posting rules, dimensions, period close, TB / GL / GJ, and route 36, company create); customer / vendor / item records and the posting preview stay on the mock. Needs: TEAS_E2E_BASE_URL (playwright.config.ts then runs only this file),
// TEAS_E2E_ADMIN_EMAIL, TEAS_E2E_ADMIN_LINK (the one-time link `bootstrap-admin` printed; the user starts with NO company: the spec creates two through route 36).
const BASE = process.env.TEAS_E2E_BASE_URL ?? 'http://localhost:3000';
const EMAIL = process.env.TEAS_E2E_ADMIN_EMAIL ?? '';
const LINK = process.env.TEAS_E2E_ADMIN_LINK ?? '';
// RATE LIMIT: the API allows 20 requests per minute per IP on /internal/v1/auth/* (GET /auth/session is exempt; Program.cs, TEAS_AUTH_RATE_LIMIT is NOT raised for CI).
// Counted from the page code, this one flow makes 16 explicit limited calls from one IP: admin link GET x3, link POST x1, login x2, password x2, TOTP enrol x3 (start, 2 verifies),
// logout x1, TOTP login x1, invitee link GET x1 + POST x1 + login x1; the profile page's own reads come on top (GET /auth/profile x2, GET /auth/sessions x2): 20 inside ~11 s in a CI run. NO headroom:
// a new step must stay off /auth/* (route 36, /me and /me/active-company are not limited): never add a login or a logout.
// SP4.1 L7 adds ONE step (the ledger screens) inside the signed-in session of this same test: it makes 0 calls to /auth/* (the ledger routes, /me and GET /auth/session, which is exempt, are all it touches), so the count above is unchanged.
const FIRST = 'Ci-First#Pass2026', SECOND = 'Ci-Second#Pass2026', INVITEE_PW = 'Ci-Invitee#Pass2026';

type Reply<T = Record<string, unknown>> = { status: number; json: T };
const call = <T = Record<string, unknown>>(page: Page, method: string, path: string, body?: unknown, headers: Record<string, string> = {}) =>
  page.evaluate(async ([m, p, b, h]) => {
    const r = await fetch(`/bff/v1${p}`, { method: m as string, headers: { 'content-type': 'application/json', ...(h as Record<string, string>) }, body: b ? JSON.stringify(b) : undefined });
    return { status: r.status, json: await r.json().catch(() => undefined) };
  }, [method, path, body, headers] as const) as Promise<Reply<T>>;
type MeReply = { userId: string; activeCompanyId: string | null; memberships: { companyId: string; companyName: string; roleId: string }[]; permissions: string[] };

/** A valid 13-digit taxpayer id from its first 12 digits (check digit = (11 - sum(d[i] * (13 - i)) mod 11) mod 10). */
const tin = (d: string) => d + String((11 - ([...d].reduce((s, c, i) => s + Number(c) * (13 - i), 0) % 11)) % 10);

/** RFC 6238, SHA-1, 6 digits, 30 s: what an authenticator app computes from the secret shown at enrolment. */
function totp(secret: string, at = Date.now()): string {
  const alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ234567';
  const bits = [...secret.toUpperCase().replace(/[^A-Z2-7]/g, '')].map((c) => alphabet.indexOf(c).toString(2).padStart(5, '0')).join('');
  const key = Buffer.from(bits.match(/.{8}/g)!.map((b) => parseInt(b, 2)));
  const counter = Buffer.alloc(8);
  counter.writeBigUInt64BE(BigInt(Math.floor(at / 30_000)));
  const h = createHmac('sha1', key).update(counter).digest();
  const o = h[h.length - 1] & 15;
  return String((h.readUInt32BE(o) & 0x7fffffff) % 1_000_000).padStart(6, '0');
}

async function setPassword(page: Page, linkPath: string, password: string) {
  await page.goto(linkPath);
  await page.getByLabel('รหัสผ่านใหม่', { exact: true }).fill(password);
  await page.getByLabel('ยืนยันรหัสผ่านใหม่').fill(password);
  await page.getByRole('button', { name: 'ตั้งรหัสผ่าน' }).click();
  await expect(page.getByTestId('link-done')).toBeVisible();
}
async function signIn(page: Page, email: string, password: string) {
  await page.goto('/login');
  await page.getByLabel('อีเมล').fill(email);
  await page.getByLabel('รหัสผ่าน').fill(password);
  await page.getByRole('button', { name: 'เข้าสู่ระบบ' }).click();
}

test.skip(!EMAIL || !LINK, 'needs the composed stack (TEAS_E2E_ADMIN_EMAIL, TEAS_E2E_ADMIN_LINK)');

test('hybrid: the platform routes are live, the rest of the app is still the mock', async ({ page, browser }) => {
  test.setTimeout(420_000);
  const linkPath = new URL(LINK, BASE).pathname; // the link was minted for TEAS_PUBLIC_URL; the page is served at BASE

  await test.step('the bootstrap link sets the first password (route 13 + 14), once', async () => {
    await page.goto(linkPath);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await expect(page.getByText(EMAIL).first()).toBeVisible();
    await setPassword(page, linkPath, FIRST);
    await page.goto(linkPath);
    await expect(page.getByTestId('link-invalid')).toBeVisible(); // spent
  });

  const KEYS = ['0a1b2c3d-0000-4000-8000-000000000001', '0a1b2c3d-0000-4000-8000-000000000002'];
  await test.step('sign in (route 1) as a user with no company; two are created through route 36 with fixed keys, a replay makes no third; then the session is the API\'s with two memberships (15)', async () => {
    await signIn(page, EMAIL, FIRST);
    // a user with no company may be sent to the mock-only /onboarding: do not wait for '/', wait for the session (GET /me is not rate limited)
    await expect.poll(async () => { try { return (await call(page, 'GET', '/me')).status; } catch { return 0; } }, { timeout: 30_000 }).toBe(200);
    expect((await call<MeReply>(page, 'GET', '/me')).json.memberships).toHaveLength(0);
    const body = (name: string, id12: string) => ({ legalNameTh: name, taxId: tin(id12), branchCode: '00000', address: '1 ถ.ทดสอบ กรุงเทพฯ', vatRegistered: true, fiscalYearStartMonth: 1, template: 'thai-sme' });
    const first = await call<{ companyId: string }>(page, 'POST', '/companies', body('บริษัท ซีไอ หนึ่ง จำกัด', '010556905678'), { 'idempotency-key': KEYS[0] });
    expect(first.status).toBe(201);
    const second = await call<{ companyId: string }>(page, 'POST', '/companies', body('บริษัท ซีไอ สอง จำกัด', '010556905679'), { 'idempotency-key': KEYS[1] });
    expect(second.status).toBe(201);
    expect(second.json.companyId).not.toBe(first.json.companyId);
    expect(await call(page, 'POST', '/companies', body('บริษัท ซีไอ หนึ่ง จำกัด', '010556905678'), { 'idempotency-key': KEYS[0] })).toEqual(first);
    expect((await call(page, 'POST', '/me/active-company', { companyId: first.json.companyId })).status).toBe(200); // the session is unchanged by route 36
    await page.goto('/');
    await expect(page).toHaveURL(/\/$/);
    const me = (await call<MeReply>(page, 'GET', '/me')).json;
    expect(me.memberships.map((m) => m.roleId)).toEqual(['admin', 'admin']);
    expect(me.activeCompanyId).toBe(first.json.companyId);
    expect(me.permissions).toContain('users.manage');
    expect((await page.context().cookies()).some((c) => c.name === '__Host-teas_session' && c.httpOnly)).toBe(true); // Set-Cookie passed through the BFF
  });

  await test.step('switch company from the shell (route 16)', async () => {
    const me = (await call<MeReply>(page, 'GET', '/me')).json;
    const active = me.memberships.find((m) => m.companyId === me.activeCompanyId)!;
    const other = me.memberships.find((m) => m.companyId !== me.activeCompanyId)!;
    await page.getByRole('button', { name: new RegExp(active.companyName) }).first().click();
    await page.getByRole('menuitem', { name: new RegExp(other.companyName) }).click();
    await expect.poll(async () => (await call<MeReply>(page, 'GET', '/me')).json.activeCompanyId).toBe(other.companyId);
  });

  await test.step('change the password (route 8): a wrong current one is refused, then it changes', async () => {
    await page.goto('/profile');
    await expect(page.getByRole('heading', { level: 1, name: 'โปรไฟล์ของฉัน' })).toBeVisible();
    await page.getByLabel('รหัสผ่านปัจจุบัน').fill('not-the-password');
    await page.getByLabel('รหัสผ่านใหม่', { exact: true }).fill(SECOND);
    await page.getByLabel('ยืนยันรหัสผ่านใหม่').fill(SECOND);
    await page.getByRole('button', { name: 'เปลี่ยนรหัสผ่าน' }).click();
    await expect(page.getByRole('alert').filter({ hasText: 'รหัสผ่านปัจจุบันไม่ถูกต้อง' })).toBeVisible();
    await page.getByLabel('รหัสผ่านปัจจุบัน').fill(FIRST);
    await page.getByRole('button', { name: 'เปลี่ยนรหัสผ่าน' }).click();
    await expect(page.getByRole('status').filter({ hasText: 'เปลี่ยนรหัสผ่านแล้ว' })).toBeVisible();
  });

  let recovery: string[] = [];
  await test.step('enrol TOTP (routes 9 + 10): a real QR, the secret, a code computed from it, recovery codes shown once', async () => {
    await page.getByRole('button', { name: 'ตั้งค่ายืนยันตัวตนสองขั้น' }).click();
    await expect(page.getByRole('img', { name: 'QR code' })).toBeVisible();
    const secret = (await page.getByTestId('totp-secret').textContent())!;
    expect(secret).toMatch(/^[A-Z2-7]{16,}$/);
    expect(await page.getByRole('img', { name: 'QR code' }).locator('path').getAttribute('d')).toMatch(/^M\d+ \d+h1v1h-1z/); // modules, not a placeholder
    await page.getByLabel('รหัส 6 หลัก').fill('000000');
    await page.getByRole('button', { name: 'ยืนยันและเปิดใช้งาน' }).click();
    await expect(page.getByRole('alert').filter({ hasText: 'รหัสยืนยันไม่ถูกต้อง' })).toBeVisible();
    await page.getByLabel('รหัส 6 หลัก').fill(totp(secret));
    await page.getByRole('button', { name: 'ยืนยันและเปิดใช้งาน' }).click();
    const dlg = page.getByRole('dialog', { name: 'รหัสกู้คืน' });
    await expect(dlg.getByTestId('recovery-codes').getByRole('listitem')).toHaveCount(8);
    recovery = await dlg.getByTestId('recovery-codes').getByRole('listitem').allTextContents();
    await dlg.getByRole('button', { name: 'ฉันบันทึกรหัสไว้แล้ว' }).click();
    await expect(page.getByTestId('totp-status')).toContainText('เปิดใช้งานแล้ว');
  });

  await test.step('sign out (route 5) and back in with the new password and a recovery code (routes 1 + 2)', async () => {
    expect((await call(page, 'POST', '/auth/logout')).json).toEqual({ state: 'out' });
    expect((await call(page, 'GET', '/auth/session')).json).toEqual({ state: 'out' });
    await signIn(page, EMAIL, SECOND);
    await expect(page).toHaveURL(/\/login\/totp$/);
    await page.getByRole('button', { name: 'ใช้รหัสกู้คืนแทน' }).click();
    await page.getByLabel('รหัสกู้คืน').fill(recovery[0]);
    await page.getByRole('button', { name: 'ยืนยัน' }).click();
    await expect(page).toHaveURL(/\/$/);
  });

  const inviteeEmail = `invitee-${Date.now()}@ci.example.test`;
  await test.step('invite a user (routes 20 + 21), who sets a password through the link in a fresh browser (13 + 14)', async () => {
    const roles = (await call<{ items: { id: string; name: string }[] }>(page, 'GET', '/settings/roles')).json.items;
    const role = roles.find((r) => r.id !== 'admin') ?? roles[0];
    const made = await call<{ id: string; link: string }>(page, 'POST', '/settings/users', { name: 'ผู้ใช้ทดสอบ CI', email: inviteeEmail, roleId: role.id });
    expect(made.status).toBe(201);
    const token = made.json.link.split('/link/')[1];
    expect(token).toMatch(/^[\w-]{16,}$/);
    expect(JSON.stringify((await call(page, 'GET', '/settings/users')).json)).not.toContain(token); // shown once

    const ctx = await browser.newContext({ baseURL: BASE, locale: 'th-TH' });
    try {
      const guest = await ctx.newPage();
      await setPassword(guest, `/link/${token}`, INVITEE_PW);
      await signIn(guest, inviteeEmail, INVITEE_PW);
      await expect(guest).toHaveURL(/\/$/);
      const me = (await call<MeReply>(guest, 'GET', '/me')).json;
      expect(me.memberships).toHaveLength(1);
    } finally { await ctx.close(); }
  });

  await test.step('create, rotate and revoke an API key (routes 30-33): the secret is shown once', async () => {
    await page.goto('/settings/connect');
    await expect(page.getByRole('heading', { level: 1, name: 'TEAS Connect' })).toBeVisible();
    const table = page.getByRole('table', { name: 'คีย์ API' });
    await page.getByRole('button', { name: 'สร้างคีย์' }).click();
    const form = page.getByRole('dialog', { name: 'สร้างคีย์ API' });
    await form.getByLabel('ชื่อคีย์').fill('คีย์ทดสอบ CI');
    await form.getByRole('checkbox').first().check();
    await form.getByRole('button', { name: 'สร้างคีย์' }).click();
    const once = page.getByRole('dialog', { name: /คีย์ใหม่: คีย์ทดสอบ CI/ });
    const secret = (await once.getByTestId('secret-once').textContent())!;
    expect(secret).toMatch(/^teas_\w+_[0-9a-f]{48}$/);
    await once.getByRole('button', { name: 'ฉันเก็บคีย์แล้ว' }).click();
    await expect(table.getByRole('row', { name: /คีย์ทดสอบ CI/ })).toContainText(secret.slice(0, 14));
    expect(JSON.stringify((await call(page, 'GET', '/connect/keys')).json)).not.toContain(secret.slice(14));

    await page.getByRole('button', { name: 'หมุนเวียนคีย์ คีย์ทดสอบ CI' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'หมุนเวียนคีย์' }).click();
    const second = page.getByRole('dialog', { name: /คีย์ใหม่: คีย์ทดสอบ CI/ });
    const secret2 = (await second.getByTestId('secret-once').textContent())!;
    expect(secret2).not.toBe(secret);
    await second.getByRole('button', { name: 'ฉันเก็บคีย์แล้ว' }).click();
    await expect(table.getByRole('row', { name: /คีย์ทดสอบ CI/ }).filter({ hasText: 'เพิกถอนแล้ว' })).toHaveCount(1); // the old one

    await page.getByRole('button', { name: 'เพิกถอนคีย์ คีย์ทดสอบ CI' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'เพิกถอนคีย์' }).click();
    await expect(table.getByRole('row', { name: /คีย์ทดสอบ CI/ }).filter({ hasText: 'เพิกถอนแล้ว' })).toHaveCount(2);
  });

  await test.step('SP4.1 L7: the ledger screens on the real API (0 /auth calls): COA, posting rules, dimensions, period close, TB / GL / GJ (the posting preview stays the mock\u2019s)', async () => {
    // The company creator is `admin`, which holds no ledger.* permission (SP3 catalog). Inside today's role model, with no /auth call: a custom role with EVERY permission of the
    // live catalog (the union of the roles the API lists), the creator moved onto it (PUT /settings/users/{self}: another admin remains, KeepAnAdmin), then /me re-read.
    const roles = (await call<{ items: { id: string; permissions: string[] }[] }>(page, 'GET', '/settings/roles')).json;
    const all = [...new Set(roles.items.flatMap((r) => r.permissions))].sort();
    expect(all).toEqual(expect.arrayContaining(['users.manage', 'ledger.read', 'ledger.coa.manage', 'ledger.posting.manage', 'ledger.period.close', 'settings.manage', 'report.read']));
    const role = await call<{ id: string }>(page, 'POST', '/settings/roles', { name: 'ซีไอ ทุกสิทธิ์', permissions: all });
    expect(role.status).toBe(201);
    const staff = (await call<{ items: { id: string; email: string; version: number }[] }>(page, 'GET', '/settings/users')).json.items.find((u) => u.email.toLowerCase() === EMAIL.toLowerCase())!; // UserRow.id is the membership id, not /me.userId
    expect((await call(page, 'PUT', `/settings/users/${staff.id}`, { version: staff.version, roleId: role.json.id })).status).toBe(200);
    await expect.poll(async () => (await call<MeReply>(page, 'GET', '/me')).json.permissions, { timeout: 15_000 }).toContain('ledger.coa.manage');
    // every API call of this step must succeed: a 403 (a role without the ledger permissions) fails here, not three lines later
    const ok = async <T = Record<string, unknown>>(_p: Page, method: string, path: string, body?: unknown) => {
      const r = await call<T>(page, method, path, body);
      expect(r.status, `${method} ${path}`).toBeLessThan(300);
      return r;
    };
    const csv = async (path: string, name: string) => {
      await page.goto(path);
      const [download] = await Promise.all([page.waitForEvent('download', { timeout: 30_000 }), page.getByRole('button', { name: 'ส่งออก CSV' }).click()]);
      expect(download.suggestedFilename()).toBe(name);
      const bytes = await (await import('node:fs/promises')).readFile((await download.path())!);
      expect([...bytes.subarray(0, 3)]).toEqual([0xef, 0xbb, 0xbf]); // BOM
      expect(bytes.toString('utf8')).toContain('\r\n');
      return bytes.toString('utf8');
    };
    const row = (code: string) => page.getByRole('row', { name: new RegExp(`(^| )${code} `) });
    const year = (await ok<{ year: number }>(page, 'GET', '/periods')).json.year; // the business year: the initializer made its 12 periods, all open

    // route 1-5: the chart is a tree by CODE (the API's ids are uuids); add 5190 under 5000; 1130 (the receivable) cannot be switched off, and the refusal names the rule
    await page.goto('/accounting/chart-of-accounts');
    await expect(page.getByRole('heading', { level: 1, name: 'ผังบัญชี' })).toBeVisible();
    await expect(row('1130')).toBeVisible();
    await page.getByRole('button', { name: 'ย่อ 1100' }).click();
    await expect(row('1130')).toHaveCount(0);
    await page.getByRole('button', { name: 'ขยาย 1100' }).click();
    await expect(row('1130')).toBeVisible();
    await page.getByRole('button', { name: 'เพิ่มผังบัญชี' }).first().click();
    const dlg = page.getByRole('dialog', { name: 'เพิ่มผังบัญชี' });
    await dlg.getByLabel('รหัส').fill('5190');
    await dlg.getByLabel('ชื่อบัญชี (ไทย)').fill('ค่าใช้จ่ายเบ็ดเตล็ด');
    await expect(dlg.getByRole('option', { name: /^5000 · / })).toBeAttached();
    await dlg.getByLabel('บัญชีหมวดที่อยู่ภายใต้').selectOption('5000');
    await dlg.getByLabel('หมวดบัญชี').selectOption('selling-admin-expense');
    await dlg.getByLabel('ประเภทย่อย').selectOption('expense');
    await dlg.getByRole('button', { name: 'บันทึก' }).click();
    await expect(row('5190')).toContainText('ค่าใช้จ่ายเบ็ดเตล็ด');
    const created = (await ok<{ items: { code: string; id: string; parent?: string; version: number }[] }>(page, 'GET', '/records/account?active=all&limit=100')).json.items.find((r) => r.code === '5190');
    expect(created).toMatchObject({ parent: '5000', version: 1 });
    expect(created!.id).not.toBe('5190'); // a uuid: the tree must not rely on id = code (the mock's)
    await row('1130').getByRole('button', { name: 'ปิดใช้งาน' }).click();
    await page.getByRole('alertdialog').getByRole('button', { name: 'ปิดใช้งาน' }).click();
    const refusal = page.getByRole('alert').filter({ hasText: 'แก้ที่ ตั้งค่า → การลงบัญชี' });
    await expect(refusal).toContainText('“AR”');
    await expect(row('1130').getByRole('button', { name: 'ปิดใช้งาน' })).toBeVisible(); // still active: the button still offers to switch it off

    // route 8-11: re-point the company default of the Expense role to 5190 (an expense account it accepts), then the test tab (the mock answers: the live preview is SP4.3)
    const rules = (await ok<{ items: { id: string; level: string; role: string; key?: string; accountCode: string }[]; roles: { role: string; accountCodes: string[] }[] }>(page, 'GET', '/settings/posting/rules')).json;
    expect(rules.roles.find((r) => r.role === 'Expense')!.accountCodes).toContain('5190');
    await page.goto('/settings/posting');
    await expect(page.getByRole('heading', { level: 1, name: 'การลงบัญชี' })).toBeVisible();
    await page.getByRole('button', { name: 'แก้ไขกฎ ค่าใช้จ่าย ระดับ ค่าเริ่มต้นบริษัท', exact: true }).click();
    const edit = page.getByRole('dialog', { name: 'แก้บัญชีของกฎ' });
    await edit.getByLabel('บัญชี', { exact: true }).selectOption({ value: '5190' });
    await edit.getByRole('button', { name: 'บันทึก' }).click();
    await expect(edit).toHaveCount(0);
    const after = (await ok<{ items: { level: string; role: string; key?: string; accountCode: string; version: number }[] }>(page, 'GET', '/settings/posting/rules')).json.items;
    expect(after.find((r) => r.level === 'default' && r.role === 'Expense' && !r.key)).toMatchObject({ accountCode: '5190', version: 2 });
    await page.getByRole('tab', { name: 'ทดสอบการลงบัญชี' }).click();
    await page.getByLabel('ประเภทเอกสาร').selectOption('TI');
    await page.getByRole('button', { name: 'ทดสอบ' }).click();
    await expect(page.getByTestId('preview-result')).toBeVisible();
    expect((await ok(page, 'POST', '/settings/posting/preview', { docType: 'TI' })).status).toBe(200); // the mock: the real route answers 422 posting.preview_type until SP4.3

    // route 17-24: a dimension type, a value and an account rule
    await page.goto('/settings/dimensions');
    await expect(page.getByRole('heading', { level: 1, name: 'มิติ' })).toBeVisible();
    await page.getByRole('button', { name: 'เพิ่มมิติ' }).click();
    const typeDlg = page.getByRole('dialog', { name: 'เพิ่มประเภทมิติ' });
    await typeDlg.getByLabel('ชื่อมิติ').fill('ภูมิภาคซีไอ');
    await typeDlg.getByLabel('รหัสมิติ').fill('ci_region');
    await typeDlg.getByRole('button', { name: 'บันทึก' }).click();
    const group = page.getByRole('group', { name: 'ภูมิภาคซีไอ' });
    await expect(group).toBeVisible();
    await page.getByLabel('รหัสค่าของภูมิภาคซีไอ').fill('R-1');
    await page.getByLabel('ชื่อค่าของภูมิภาคซีไอ').fill('ภาคกลาง');
    await page.getByRole('button', { name: 'เพิ่มค่าของภูมิภาคซีไอ' }).click();
    await expect(group).toContainText('R-1');
    await page.getByLabel('ค้นหาบัญชี').fill('5190');
    await page.getByLabel(/^5190 .* มิติภูมิภาคซีไอ$/).selectOption({ label: 'ต้องระบุ' });
    await expect.poll(async () => (await ok<{ items: { code: string; rules: Record<string, string> }[] }>(page, 'GET', '/settings/dimensions/account-rules')).json.items.find((a) => a.code === '5190')?.rules).toEqual({ ci_region: 'required' });

    // route 26-29: months close in order. The business year's months 1-6 through the route, the 7th through the screen. The checklist providers are the later specs',
    // so no warning is open on a new company and the acknowledge tick is not offered; that path is the integration tests' (PeriodCloseTests) until a provider is registered.
    for (let m = 1; m <= 6; m++) expect((await ok(page, 'POST', `/periods/${year}-${String(m).padStart(2, '0')}/close`, { acknowledge: [] })).status).toBe(200);
    await page.goto('/accounting/period-close');
    await expect(page.getByRole('heading', { level: 1, name: 'ปิดงวดและปิดปี' })).toBeVisible();
    await expect(page.getByTestId(`status-${year}-06`)).toHaveText('ปิดแล้ว');
    await expect(page.getByTestId(`status-${year}-07`)).toHaveText('เปิดอยู่');
    await page.getByRole('button', { name: /^ปิดงวด ก\.ค\./ }).click();
    await expect(page.getByTestId(`status-${year}-07`)).toHaveText('ปิดแล้ว');
    await expect(page.getByTestId(`status-${year}-08`)).toHaveText('เปิดอยู่');

    // route 30-35: TB (zero lines included: a new company has no journal), GL of 1130 and GJ render, and each exports a BOM + CRLF CSV
    const tb = await csv(`/reports/financial-statements?tab=tb&asOf=${year}-12-31&includeZero=true`, 'trial-balance.csv');
    expect(tb).toContain('5190');
    expect(JSON.stringify((await ok(page, 'GET', `/reports/trial-balance?asOf=${year}-12-31&includeZero=true`)).json)).toContain('5190');
    await csv(`/reports/financial-statements?tab=gl&account=1130&from=${year}-01-01&to=${year}-12-31`, 'general-ledger.csv');
    await csv('/accounting/journals', 'general-journal.csv');
  });

  await test.step('the rest of the app is still the mock worker (hybrid), the mock-only routes are not live', async () => {
    expect((await call(page, 'GET', '/connect/apps')).status).toBe(200); // route not in LIVE_ROUTES: answered in the browser
    expect((await call(page, 'GET', '/auth/demo')).status).toBe(200); // F11: mock only
    await page.goto('/settings/connect?tab=apps');
    await expect(page.getByRole('heading', { level: 1, name: 'TEAS Connect' })).toBeVisible();
  });

  await test.step('S7 against the real stack: a cross-origin or non-JSON POST is refused by the BFF before the API sees it', async () => {
    const r = await page.evaluate(async () => {
      const wrongType = await fetch('/bff/v1/auth/logout', { method: 'POST', headers: { 'content-type': 'text/plain' }, body: '{}' });
      const form = await fetch('/bff/v1/auth/logout', { method: 'POST', headers: { 'content-type': 'application/x-www-form-urlencoded' }, body: 'a=b' });
      return [wrongType.status, form.status];
    });
    expect(r).toEqual([403, 403]);
    expect((await call(page, 'GET', '/auth/session')).json).toMatchObject({ state: 'active' }); // and it did not sign anybody out
  });
});
