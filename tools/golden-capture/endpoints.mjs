// tools/golden-capture/endpoints.mjs
// TEAS 1 route map for the golden capture runner. Read from
//   Y:\ClaudePlayground\TEAS-Project\backend\src\Accounting.Api\Endpoints\*.cs  (and Program.cs for /system/info)
//   Y:\ClaudePlayground\TEAS-Project\docs\api\openapi.yaml
// Each entry is { method, path } (path template, {name} = path parameter). The comment above each entry is
// "<File>.cs:<line>" of the MapXxx call. Every entry also carries "status: unverified (Task 8 Step 5, live)":
// no HTTP status has been observed yet (no TEAS 1 boots in Task 8 Steps 1-4). Never invent a status here.
// A `null` entry means TEAS 1 has no such route; the comment says why.
//
// Request / response notes (read from the DTOs, not observed):
//  - JSON is camelCase on input and output; enums travel as strings (Program.cs:55).
//  - POST create routes answer 201 with a snake_case id field ({ tax_invoice_id }, { customer_id }, ...), or with
//    NO body for /companies and /payroll/runs (id only in the Location header).
//  - POST /tax-filings/* take period=YYYYMM and mode=preview in the QUERY STRING, no body.

const r = (method, path) => Object.freeze({ method, path });

export const E = {
  // ---- auth / onboarding -------------------------------------------------------------------------------------
  // AuthEndpoints.cs:17 (openapi.yaml:3240). Body { username, password, mfaCode? } -> { access_token, expires_at, token_type }
  // status: unverified (Task 8 Step 5, live)
  login: r('POST', '/auth/login'),
  // AuthEndpoints.cs:49 (openapi.yaml:3275). Super-admin only; the way to get a token scoped to one company.
  // status: unverified (Task 8 Step 5, live)
  switchCompany: r('POST', '/auth/switch-company/{companyId}'),
  // BootstrapAdminEndpoints.cs:122 (openapi.yaml:2701). Anonymous probe -> { needs_setup }
  // status: unverified (Task 8 Step 5, live)
  setupStatus: r('GET', '/system/setup/status'),
  // BootstrapAdminEndpoints.cs:40 (openapi.yaml:2720). Anonymous, only while the system has zero users.
  // Body { username, password (>= 12), email?, fullName? } -> { ok, userId, username }
  // status: unverified (Task 8 Step 5, live)
  bootstrapAdmin: r('POST', '/system/setup/bootstrap-admin'),
  // InstanceSetupEndpoints.cs:54 (openapi.yaml:2760). Super-admin only (needs the bootstrap login first).
  // Body { mfaAesKeyBase64 (32 bytes), jwtAccessTokenMinutes (5..1440) }
  // status: unverified (Task 8 Step 5, live)
  instanceKeys: r('POST', '/system/setup/instance-keys'),

  // ---- system -------------------------------------------------------------------------------------------------
  // Program.cs:526 (openapi.yaml:2675). Lives in Program.cs, not in Endpoints/. -> { version, vat_mode, ... }
  // status: unverified (Task 8 Step 5, live)
  systemInfo: r('GET', '/system/info'),

  // ---- master data --------------------------------------------------------------------------------------------
  // MasterEndpoints.cs:120 (openapi.yaml:2800). 201, no body; id in Location. Super-admin (Master.CompanyManage).
  // status: unverified (Task 8 Step 5, live)
  companyCreate: r('POST', '/companies'),
  // MasterEndpoints.cs:136 (openapi.yaml:2824)
  // status: unverified (Task 8 Step 5, live)
  companyGet: r('GET', '/companies/{id}'),
  // CustomerEndpoints.cs:19 (openapi.yaml:1555) -> 201 { customer_id }
  // status: unverified (Task 8 Step 5, live)
  customerCreate: r('POST', '/customers'),
  // MasterEndpoints.cs:61 (openapi.yaml:4695) -> 201
  // status: unverified (Task 8 Step 5, live)
  vendorCreate: r('POST', '/vendors'),
  // EmployeeEndpoints.cs:31 (openapi.yaml:3649) -> 201
  // status: unverified (Task 8 Step 5, live)
  employeeCreate: r('POST', '/employees'),
  // ProductEndpoints.cs:16 (openapi.yaml:1627). Not used: the scenarios' TI lines carry free text, no product master.
  // status: unverified (Task 8 Step 5, live)
  productCreate: r('POST', '/products'),
  // MasterEndpoints.cs:182 (openapi.yaml:1681). Seeded per company by CompanyService.CreateAsync
  // (MasterDataServices.cs:224); items carry { categoryId, categoryCode, defaultIsRecoverableVat, ... }
  // status: unverified (Task 8 Step 5, live)
  expenseCategories: r('GET', '/expense-categories'),
  // MasterEndpoints.cs:196 (openapi.yaml:4778). Not read by the runner (tax codes go by code on the request).
  // status: unverified (Task 8 Step 5, live)
  taxCodes: r('GET', '/tax-codes'),
  // WhtTypeEndpoints.cs:16 (openapi.yaml:3528). Items carry { whtTypeId, code, rate, formType }.
  // status: unverified (Task 8 Step 5, live)
  whtTypes: r('GET', '/wht-types'),

  // ---- sales --------------------------------------------------------------------------------------------------
  // TaxInvoiceEndpoints.cs:14 (openapi.yaml:483) -> 201 { tax_invoice_id }
  // status: unverified (Task 8 Step 5, live)
  tiCreate: r('POST', '/tax-invoices'),
  // TaxInvoiceEndpoints.cs:44 (openapi.yaml:556) -> { taxInvoiceId, docNo, postedAt, totalAmount, taxAmount }
  // status: unverified (Task 8 Step 5, live)
  tiPost: r('POST', '/tax-invoices/{id}/post'),
  // TaxInvoiceEndpoints.cs:61 (openapi.yaml:583)
  // status: unverified (Task 8 Step 5, live)
  tiGet: r('GET', '/tax-invoices/{id}'),
  // TaxInvoiceEndpoints.cs:76 (openapi.yaml:648)
  // status: unverified (Task 8 Step 5, live)
  tiPdf: r('GET', '/tax-invoices/{id}/pdf'),
  // TaxInvoiceEndpoints.cs:96. Absent from openapi.yaml (the code is authoritative). Body { reasonCode, reason };
  // -> { taxInvoiceId, status, reversalJournalId, reversalDocNo, glDate, replacementTaxInvoiceId }
  // status: unverified (Task 8 Step 5, live)
  tiCancelAndReissue: r('POST', '/tax-invoices/{id}/cancel-and-reissue'),
  // ReceiptEndpoints.cs:19 (openapi.yaml:803) -> 201 { receipt_id }
  // status: unverified (Task 8 Step 5, live)
  rcCreate: r('POST', '/receipts'),
  // ReceiptEndpoints.cs:50 (openapi.yaml:827) -> { receiptId, docNo, postedAt, amount, cashReceived, whtAmount }
  // status: unverified (Task 8 Step 5, live)
  rcPost: r('POST', '/receipts/{id}/post'),
  // ReceiptEndpoints.cs:80 (openapi.yaml:836)
  // status: unverified (Task 8 Step 5, live)
  rcGet: r('GET', '/receipts/{id}'),
  // BillingNoteEndpoints.cs:24 (openapi.yaml:978) -> 201 { billing_note_id }. TEAS 1 calls it "Invoice" (ใบแจ้งหนี้).
  // status: unverified (Task 8 Step 5, live)
  bnCreate: r('POST', '/billing-notes'),
  // BillingNoteEndpoints.cs:46 (openapi.yaml:1023) -> 204. Non-VAT company: posts the accrual JE here.
  // status: unverified (Task 8 Step 5, live)
  bnIssue: r('POST', '/billing-notes/{id}/issue'),
  // BillingNoteEndpoints.cs:65 (openapi.yaml:998). Carries journalEntryId for a non-VAT company.
  // status: unverified (Task 8 Step 5, live)
  bnGet: r('GET', '/billing-notes/{id}'),
  // TaxAdjustmentNoteEndpoints.cs:15 (openapi.yaml:719) -> 201 { note_id }
  // status: unverified (Task 8 Step 5, live)
  cnCreate: r('POST', '/tax-adjustment-notes'),
  // TaxAdjustmentNoteEndpoints.cs:44 (openapi.yaml:758) -> { noteId, docNo, postedAt, noteType, totalAmount, taxAmount }
  // status: unverified (Task 8 Step 5, live)
  cnPost: r('POST', '/tax-adjustment-notes/{id}/post'),
  // TaxAdjustmentNoteEndpoints.cs:71 (openapi.yaml:743)
  // status: unverified (Task 8 Step 5, live)
  cnGet: r('GET', '/tax-adjustment-notes/{id}'),

  // ---- purchases / WHT ---------------------------------------------------------------------------------------
  // VendorInvoiceEndpoints.cs:14 (openapi.yaml:1096) -> 201 { vendor_invoice_id }
  // status: unverified (Task 8 Step 5, live)
  viCreate: r('POST', '/vendor-invoices'),
  // VendorInvoiceEndpoints.cs:48 (openapi.yaml:1196) -> { vendorInvoiceId, docNo, postedAt, totalAmount, vatAmount, vatClaimPeriod }
  // status: unverified (Task 8 Step 5, live)
  viPost: r('POST', '/vendor-invoices/{id}/post'),
  // VendorInvoiceEndpoints.cs:57 (openapi.yaml:1145)
  // status: unverified (Task 8 Step 5, live)
  viGet: r('GET', '/vendor-invoices/{id}'),
  // PaymentVoucherEndpoints.cs:14 (openapi.yaml:1213) -> 201 { payment_voucher_id }. DocDate must equal today in Bangkok.
  // status: unverified (Task 8 Step 5, live)
  pvCreate: r('POST', '/payment-vouchers'),
  // PaymentVoucherEndpoints.cs:28 (openapi.yaml:1275)
  // status: unverified (Task 8 Step 5, live)
  pvApprove: r('POST', '/payment-vouchers/{id}/approve'),
  // PaymentVoucherEndpoints.cs:32 (openapi.yaml:1296) -> { paymentVoucherId, docNo, totalPaid, vatAmount, whtAmount, whtCertificateId, whtCertNo }
  // status: unverified (Task 8 Step 5, live)
  pvPost: r('POST', '/payment-vouchers/{id}/post'),
  // PaymentVoucherEndpoints.cs:68 (openapi.yaml:1261). Carries whtCertificates[] (downward link to the 50 tawi).
  // status: unverified (Task 8 Step 5, live)
  pvGet: r('GET', '/payment-vouchers/{id}'),
  // PaymentVoucherEndpoints.cs:74 (openapi.yaml:1346)
  // status: unverified (Task 8 Step 5, live)
  pvPdf: r('GET', '/payment-vouchers/{id}/pdf'),
  // WhtCertificateEndpoints.cs:22 (openapi.yaml:1530). Read-only: certificates are issued by the PV post.
  // status: unverified (Task 8 Step 5, live)
  whtCertGet: r('GET', '/wht-certificates/{id}'),
  // WhtCertificateEndpoints.cs:25 (openapi.yaml:1540)
  // status: unverified (Task 8 Step 5, live)
  whtCertPdf: r('GET', '/wht-certificates/{id}/pdf'),
  // ExpenseClaimEndpoints.cs:14 (openapi.yaml:4277) -> 201 { expense_claim_id }
  // status: unverified (Task 8 Step 5, live)
  claimCreate: r('POST', '/expense-claims'),
  // ExpenseClaimEndpoints.cs:42 (openapi.yaml:4321) -> 204
  // status: unverified (Task 8 Step 5, live)
  claimSubmit: r('POST', '/expense-claims/{id}/submit'),
  // ExpenseClaimEndpoints.cs:49 (openapi.yaml:4330)
  // status: unverified (Task 8 Step 5, live)
  claimApprove: r('POST', '/expense-claims/{id}/approve'),
  // ExpenseClaimEndpoints.cs:67 (openapi.yaml:4356). Body { paymentMethod: CASH | TRANSFER, bankAccountId? }
  // -> { expenseClaimId, docNo, paidAt, totalAmount, journalEntryId }
  // status: unverified (Task 8 Step 5, live)
  claimPay: r('POST', '/expense-claims/{id}/pay'),
  // ExpenseClaimEndpoints.cs:94 (openapi.yaml:4300)
  // status: unverified (Task 8 Step 5, live)
  claimGet: r('GET', '/expense-claims/{id}'),

  // ---- fixed assets -------------------------------------------------------------------------------------------
  // FixedAssetEndpoints.cs:35 (openapi.yaml:4108) -> 201 { fixed_asset_id }
  // status: unverified (Task 8 Step 5, live)
  assetCreate: r('POST', '/fixed-assets'),
  // FixedAssetEndpoints.cs:61 (openapi.yaml:4184) -> 204
  // status: unverified (Task 8 Step 5, live)
  assetActivate: r('POST', '/fixed-assets/{id}/activate'),
  // FixedAssetEndpoints.cs:75 (openapi.yaml:4202). Body { disposalDate, proceeds, vatAmount?, buyerName? }
  // -> { fixedAssetId, nbv, gainLoss, journalEntryId, status }
  // status: unverified (Task 8 Step 5, live)
  assetDispose: r('POST', '/fixed-assets/{id}/dispose'),
  // FixedAssetEndpoints.cs:31 (openapi.yaml:4163)
  // status: unverified (Task 8 Step 5, live)
  assetGet: r('GET', '/fixed-assets/{id}'),
  // FixedAssetEndpoints.cs:101 (openapi.yaml:4241). Body { year, month } -> { depreciationRunId, totalAmount, journalEntryId, ... }
  // status: unverified (Task 8 Step 5, live)
  depreciationRun: r('POST', '/depreciation-runs'),

  // ---- payroll ------------------------------------------------------------------------------------------------
  // PayrollEndpoints.cs:34 (openapi.yaml:3682). Body { periodYearMonth: 'YYYYMM', payDate, notes? } -> 201, no body (Location)
  // status: unverified (Task 8 Step 5, live)
  payrollCreate: r('POST', '/payroll/runs'),
  // PayrollEndpoints.cs:53 (openapi.yaml:3733) -> 204
  // status: unverified (Task 8 Step 5, live)
  payrollApprove: r('POST', '/payroll/runs/{id}/approve'),
  // PayrollEndpoints.cs:59 (openapi.yaml:3742) -> 204. Assigns the PR doc number and posts the JV.
  // status: unverified (Task 8 Step 5, live)
  payrollPost: r('POST', '/payroll/runs/{id}/post'),
  // PayrollEndpoints.cs:65 (openapi.yaml:3751). Body { bankAccountId? } -> 204
  // status: unverified (Task 8 Step 5, live)
  payrollPay: r('POST', '/payroll/runs/{id}/pay'),
  // PayrollEndpoints.cs:82 (openapi.yaml:3719). { docNo, journalId, payslips[]: { pitWithheld, ssoEmployee, ... } }
  // status: unverified (Task 8 Step 5, live)
  payrollGet: r('GET', '/payroll/runs/{id}'),
  // PayrollEndpoints.cs:87 (openapi.yaml:3760)
  // status: unverified (Task 8 Step 5, live)
  payslipPdf: r('GET', '/payroll/runs/{id}/payslips/{employeeId}/pdf'),
  // PayrollEndpoints.cs:103 (openapi.yaml:3785). PDF only.
  // status: unverified (Task 8 Step 5, live)
  pnd1Pdf: r('GET', '/payroll/runs/{id}/pnd1/pdf'),
  // PayrollEndpoints.cs:131 (openapi.yaml:3709). JSON of the SSO monthly schedule.
  // status: unverified (Task 8 Step 5, live)
  ssoSchedule: r('GET', '/payroll/runs/{id}/sso-schedule'),
  // No JSON ภ.ง.ด.1 preview exists in TEAS 1 (PayrollEndpoints.cs:103 is a PDF). The "pnd1" capture is the payroll
  // run detail (GET payrollGet: per-payslip pitWithheld).
  // status: unverified (Task 8 Step 5, live)
  pnd1Preview: null,

  // ---- ledger / registers -------------------------------------------------------------------------------------
  // JournalEndpoints.cs:54 (openapi.yaml:4455). ?search=<docNo>&pageSize=200. There is no "journals of a document"
  // route: the runner matches reference / description on the document number.
  // status: unverified (Task 8 Step 5, live)
  journalList: r('GET', '/journals'),
  // JournalEndpoints.cs:34 (openapi.yaml:4479). { lines[]: { accountCode, accountNameTh, debit, credit, ... } }
  // status: unverified (Task 8 Step 5, live)
  journalGet: r('GET', '/journals/{id}'),
  // TaxFilingEndpoints.cs:285 (openapi.yaml:1937). ?period=YYYYMM. Lives in TaxFilingEndpoints.cs, not ReportEndpoints.cs.
  // status: unverified (Task 8 Step 5, live)
  outputVatRegister: r('GET', '/reports/output-vat-register'),
  // TaxFilingEndpoints.cs:280 (openapi.yaml:1954). ?period=YYYYMM
  // status: unverified (Task 8 Step 5, live)
  inputVatRegister: r('GET', '/reports/input-vat-register'),
  // ReportEndpoints.cs:46 (openapi.yaml:1783). ?fromDate=&toDate= (ISO dates). The plan names /wht-receivable-register;
  // the real route sits under /reports.
  // status: unverified (Task 8 Step 5, live)
  whtReceivableRegister: r('GET', '/reports/wht-receivable-register'),

  // ---- filings (preview = POST with ?period=YYYYMM&mode=preview; PDF = GET ?period=YYYYMM) -----------------------
  // TaxFilingEndpoints.cs:39 (openapi.yaml:2022)
  // status: unverified (Task 8 Step 5, live)
  pnd30Preview: r('POST', '/tax-filings/pnd30'),
  // TaxFilingEndpoints.cs:70 (openapi.yaml:2273)
  // status: unverified (Task 8 Step 5, live)
  pnd3Preview: r('POST', '/tax-filings/pnd3'),
  // TaxFilingEndpoints.cs:80 (openapi.yaml:2283)
  // status: unverified (Task 8 Step 5, live)
  pnd53Preview: r('POST', '/tax-filings/pnd53'),
  // TaxFilingEndpoints.cs:90 (openapi.yaml:2293)
  // status: unverified (Task 8 Step 5, live)
  pnd54Preview: r('POST', '/tax-filings/pnd54'),
  // TaxFilingEndpoints.cs:165 (openapi.yaml:2303). The ภ.พ.36 preview route is named pnd36 (the PDF below is pp36).
  // status: unverified (Task 8 Step 5, live)
  pp36Preview: r('POST', '/tax-filings/pnd36'),
  // TaxFilingEndpoints.cs:50 (openapi.yaml:2222)
  // status: unverified (Task 8 Step 5, live)
  pnd30Pdf: r('GET', '/tax-filings/pnd30/pdf'),
  // TaxFilingEndpoints.cs:101 (openapi.yaml:2362)
  // status: unverified (Task 8 Step 5, live)
  pnd3Pdf: r('GET', '/tax-filings/pnd3/pdf'),
  // TaxFilingEndpoints.cs:106 (openapi.yaml:2379)
  // status: unverified (Task 8 Step 5, live)
  pnd53Pdf: r('GET', '/tax-filings/pnd53/pdf'),
  // TaxFilingEndpoints.cs:111 (openapi.yaml:2394)
  // status: unverified (Task 8 Step 5, live)
  pnd54Pdf: r('GET', '/tax-filings/pnd54/pdf'),
  // TaxFilingEndpoints.cs:118 (openapi.yaml:2206). There is no /tax-filings/pnd36/pdf.
  // status: unverified (Task 8 Step 5, live)
  pp36Pdf: r('GET', '/tax-filings/pp36/pdf'),
};

// The E keys each of the 15 TEAS 1 ops uses (scenarios.mjs), or { missing } when TEAS 1 cannot do it.
export const OPS = {
  'create-and-post': ['tiCreate', 'tiPost', 'tiGet'],
  'receipt-for': ['rcCreate', 'rcPost', 'rcGet', 'tiGet', 'bnGet', 'whtTypes'],
  'cancel-and-reissue': ['tiCancelAndReissue', 'tiPost', 'tiGet'],
  'credit-note': ['cnCreate', 'cnPost', 'cnGet'],
  'vendor-invoice-and-post': ['viCreate', 'viPost', 'viGet', 'expenseCategories'],
  'payment-voucher-for': ['pvCreate', 'pvApprove', 'pvPost', 'pvGet', 'viGet', 'whtTypes'],
  'payment-voucher': ['pvCreate', 'pvApprove', 'pvPost', 'pvGet', 'whtTypes', 'expenseCategories'],
  'billing-note-issue': ['bnCreate', 'bnIssue', 'bnGet'],
  'standalone-receipt': ['rcCreate', 'rcPost', 'rcGet'],
  'payroll-run': ['payrollCreate', 'payrollApprove', 'payrollPost', 'payrollPay', 'payrollGet'],
  'asset-acquire': ['viCreate', 'viPost', 'assetCreate', 'assetActivate', 'assetGet', 'expenseCategories'],
  'depreciation-run': ['depreciationRun'],
  'asset-dispose': ['assetDispose', 'assetGet'],
  'preview-filings': ['pnd30Preview', 'pnd3Preview', 'pnd53Preview', 'pnd54Preview', 'pp36Preview',
    'pnd30Pdf', 'pnd3Pdf', 'pnd53Pdf', 'pnd54Pdf', 'pp36Pdf'],
  'expense-claim-pay': ['claimCreate', 'claimSubmit', 'claimApprove', 'claimPay', 'claimGet', 'expenseCategories'],
};

// Fill a route: route(E.tiPost, { id: 5 }) -> { method, path: '/tax-invoices/5/post' };
// route(E.pnd30Preview, {}, { period: 202610, mode: 'preview' }) appends ?period=202610&mode=preview.
export function route(entry, params = {}, query = {}) {
  if (!entry) throw new Error('route: TEAS 1 has no such route (null entry in endpoints.mjs)');
  let path = entry.path.replace(/\{(\w+)\}/g, (_, k) => {
    if (params[k] === undefined) throw new Error(`route: missing path parameter ${k} for ${entry.path}`);
    return encodeURIComponent(params[k]);
  });
  const qs = Object.entries(query).map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v)}`).join('&');
  if (qs) path += `?${qs}`;
  return { method: entry.method, path };
}
