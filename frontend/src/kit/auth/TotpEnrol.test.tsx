import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { http, HttpResponse } from 'msw';
import { afterAll, afterEach, beforeAll, describe, expect, it, vi } from 'vitest';
import { testServer } from '@/mocks/test-server';
import type { ProfileView } from '@/records/auth';
import * as nav from '@/test/next-navigation';
import { TotpEnrol } from './TotpEnrol';

vi.mock('next/navigation', () => import('@/test/next-navigation'));
beforeAll(() => testServer.listen({ onUnhandledFrame: 'error' }));
afterEach(() => { cleanup(); testServer.resetHandlers(); vi.clearAllMocks(); });
afterAll(() => testServer.close());

const profile = { totpEnabled: false, recoveryRemaining: 0 } as ProfileView;
const mount = () => render(<QueryClientProvider client={new QueryClient({ defaultOptions: { mutations: { retry: false } } })}><TotpEnrol profile={profile} onChanged={vi.fn()} /></QueryClientProvider>);
const problem = (status: number, code: string, title: string) => HttpResponse.json({ type: 'about:blank', status, code, title }, { status, headers: { 'content-type': 'application/problem+json' } });
const START = 'ตั้งค่ายืนยันตัวตนสองขั้น';

describe('TotpEnrol', () => {
  it('shows the freshness hint before the start button is pressed', () => {
    mount();
    expect(screen.getByText('ต้องตั้งค่าให้เสร็จภายใน 10 นาทีหลังเข้าสู่ระบบ')).toBeVisible();
  });

  it('a 403 auth.forbidden on start says to sign in again, and the button signs out then goes to /login', async () => {
    const logout = vi.fn();
    testServer.use(
      http.post('*/bff/v1/auth/totp/enrol', () => problem(403, 'auth.forbidden', 'คุณไม่มีสิทธิ์ดูข้อมูลนี้')),
      http.post('*/bff/v1/auth/logout', () => { logout(); return HttpResponse.json({ state: 'out' }); }),
    );
    mount();
    await userEvent.click(screen.getByRole('button', { name: START }));
    expect(await screen.findByRole('alert')).toHaveTextContent('ต้องเข้าสู่ระบบใหม่ก่อน');
    expect(screen.queryByText('คุณไม่มีสิทธิ์ดูข้อมูลนี้')).toBeNull();
    await userEvent.click(screen.getByRole('button', { name: 'ออกจากระบบเพื่อเข้าใหม่' }));
    await waitFor(() => expect(logout).toHaveBeenCalledTimes(1));
    await waitFor(() => expect(nav.useRouter().replace).toHaveBeenCalledWith('/login'));
  });

  it('any other start error keeps its own title and offers no sign-out', async () => {
    testServer.use(http.post('*/bff/v1/auth/totp/enrol', () => problem(500, 'http.500', 'เซิร์ฟเวอร์ขัดข้อง')));
    mount();
    await userEvent.click(screen.getByRole('button', { name: START }));
    expect(await screen.findByRole('alert')).toHaveTextContent('เซิร์ฟเวอร์ขัดข้อง');
    expect(screen.queryByRole('button', { name: 'ออกจากระบบเพื่อเข้าใหม่' })).toBeNull();
  });
});
