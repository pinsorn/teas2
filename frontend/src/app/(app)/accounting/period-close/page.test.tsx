import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { HttpResponse, http } from 'msw';
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it } from 'vitest';
import { setSettings } from '@/mocks/settings';
import { resetState } from '@/mocks/store';
import { testServer } from '@/mocks/test-server';
import PeriodClosePage from './page';

// SP4.1 L7 (the L2 review note): the problem's `detail` carries the owner text of `ledger.control_account`; the page shows it, not only the title.
beforeAll(() => testServer.listen({ onUnhandledFrame: 'error' }));
afterEach(() => { cleanup(); testServer.resetHandlers(); });
afterAll(() => testServer.close());
beforeEach(() => { localStorage.clear(); resetState(); setSettings({ companyKey: 'vat', role: 'accountant', screenState: 'normal' }); });

const month = (m: string) => ({ month: m, status: 'closed', acknowledged: [], reopened: [], inClosedYear: false });
const DETAIL = 'บัญชี 1130 เป็นบัญชีคุมของลูกหนี้ ปรับได้จากเอกสารของลูกหนี้เท่านั้น';

describe('period close page', () => {
  it('a refused year close shows the title and the detail', async () => {
    testServer.use(
      http.get('*/bff/v1/periods', () => HttpResponse.json({ year: 2026, years: [2026], yearReopened: [], next: { closeYear: true, reopenYear: false }, months: Array.from({ length: 12 }, (_, i) => month(`2026-${String(i + 1).padStart(2, '0')}`)) })),
      http.post('*/bff/v1/periods/year/:year/close', () => HttpResponse.json({ status: 422, code: 'ledger.control_account', title: 'ลงบัญชีคุมไม่ได้', detail: DETAIL, traceId: 't' }, { status: 422, headers: { 'content-type': 'application/problem+json' } })),
    );
    render(<QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}><PeriodClosePage /></QueryClientProvider>);
    await userEvent.click(await screen.findByRole('button', { name: /^ปิดบัญชีสิ้นปี/ }));
    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent('ลงบัญชีคุมไม่ได้');
    expect(alert).toHaveTextContent(DETAIL);
  });
});
