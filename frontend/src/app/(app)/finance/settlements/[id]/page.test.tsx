import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { HttpResponse, http } from 'msw';
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it, vi } from 'vitest';
import { setSettings } from '@/mocks/settings';
import { resetState } from '@/mocks/store';
import { testServer } from '@/mocks/test-server';
import SettlementPage from './page';

// SP4.1 L7 (the L2 review note): a refused reversal shows the problem's `detail` (the owner text of `ledger.control_account`), not only the title.
vi.mock('next/navigation', () => ({ useParams: () => ({ id: 'st-1' }) }));
beforeAll(() => testServer.listen({ onUnhandledFrame: 'error' }));
afterEach(() => { cleanup(); testServer.resetHandlers(); });
afterAll(() => testServer.close());
beforeEach(() => { localStorage.clear(); resetState(); setSettings({ companyKey: 'vat', role: 'accountant', screenState: 'normal' }); });

const DETAIL = 'บัญชี 1130 เป็นบัญชีคุมของลูกหนี้ ปรับได้จากเอกสารของลูกหนี้เท่านั้น';
const leg = { docId: 'd1', amount: '100.00', type: 'IV', number: 'IV-1', partyId: 'p1', partyName: 'ลูกค้า' };

describe('settlement page', () => {
  it('a refused reversal shows the title and the detail', async () => {
    testServer.use(
      http.get('*/bff/v1/finance/settlements/:id', () => HttpResponse.json({ id: 'st-1', companyId: 'c', kind: 'apply_deposit', date: '2026-07-01', partyId: 'p1', sources: [{ ...leg, type: 'RC', number: 'RC-1' }], targets: [leg], status: 'posted', journal: [], createdBy: { kind: 'user', id: 'u', name: 'x' }, postedAt: '2026-07-01T00:00:00Z' })),
      http.post('*/bff/v1/finance/settlements/:id/reverse', () => HttpResponse.json({ status: 422, code: 'ledger.control_account', title: 'ลงบัญชีคุมไม่ได้', detail: DETAIL, traceId: 't' }, { status: 422, headers: { 'content-type': 'application/problem+json' } })),
    );
    render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><SettlementPage /></QueryClientProvider>);
    await userEvent.click(await screen.findByRole('button', { name: 'ย้อนรายการหักกลบ' }));
    await userEvent.type(screen.getByLabelText('เหตุผลที่ย้อนรายการ'), 'ผิดรายการ');
    await userEvent.click(screen.getByRole('button', { name: 'ย้อนรายการ' }));
    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent('ลงบัญชีคุมไม่ได้');
    expect(alert).toHaveTextContent(DETAIL);
  });
});
