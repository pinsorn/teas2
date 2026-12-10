// tools/golden-capture/scenarios.mjs
// One async function per scenario op that TEAS 1 can run: ops[<op>](client, step, ctx) -> { docIds: [...], ...extras }.
//
// docIds entries are { kind, id, docNo?, journalId? }. docIds[0] is the step's primary document: it is what a later
// step's "of" resolves to (resolveRef below). Request body field names come from the TEAS 1 request DTOs under
// Y:\ClaudePlayground\TEAS-Project\backend\src\Accounting.Application\ (file:line cited). Everything marked
// "unverified" is a best-effort reading that Task 8 Step 5 / Task 9 must confirm against a live TEAS 1.
//
// ctx (built by run.mjs): { runDate, partiesByCompany, results, current, cache } where
//   ctx.current = { scenarioId, company, stepResults: [<result of each finished step of this scenario>] }
//   ctx.results = { 'S-NN': [<step results>] } for the scenarios already run.
import { E, route } from './endpoints.mjs';
import { Teas1Error } from './teas1-client.mjs';

// ---- small helpers --------------------------------------------------------------------------------------------
const num = (s) => Number(s);
const round2 = (x) => Math.round(x * 100) / 100;
export const addDays = (iso, n) => new Date(Date.parse(iso) + n * 86400000).toISOString().slice(0, 10);
export const dayOfMonth = (iso, day) => `${iso.slice(0, 7)}-${String(day).padStart(2, '0')}`;
export const periodOf = (iso) => Number(iso.slice(0, 4) + iso.slice(5, 7)); // YYYYMM, the ?period= of every filing
const THB = { currencyCode: 'THB', exchangeRate: 1 };
const UOM = { uomId: 1, uomText: 'หน่วย' }; // frontend default: TaxInvoiceForm.tsx:158-159

// Payment method for every receipt / PV: Cash needs no bank account (ReceiptDtos.cs / PaymentVoucherDtos.cs only
// require a cheque number for Cheque). It decides the cash-vs-bank GL account (GlPostingService.cs:106, :237),
// so TEAS 2 must expect the same account. unverified: whether Transfer without a bank account is also accepted.
const PAY = 'Cash';

// tax step value -> [tax code, rate]. Codes are the per-company seed (MasterDataServices.cs:224 DefaultTaxCodes). The
// server re-derives the rate from the company and the code (SalesLineBackstop.cs), so taxRate is only informational.
const TAX = { standard: ['VAT7', 0.07], zero: ['VAT-OUT-0-EXP', 0], exempt: ['EXEMPT-BOOK', 0] };

// scenario whtType -> TEAS 1 WHT type code (DefaultWhtTypes, MasterDataServices.cs:516). unverified: the rate is read
// back from GET /wht-types and compared with the code's name.
const WHT_CODE = { 'transport-1': 'TRANS', 'service-3': 'SVC-IND', 'foreign-royalty-15': 'FOR-ROYAL' };

// scenario mode -> PaymentVoucher WhtPayerMode (PaymentVoucherDtos.cs:46-50)
const FORCED_BY_SERVER = null; // whtPayerMode null = TEAS 1 derives the mode itself
const PAYER_MODE = { deduct: 'DEDUCT', 'gross-up-once': 'GROSS_UP_ONCE', 'gross-up-forever': 'GROSS_UP_FOREVER' };

// A foreign vendor ALWAYS gets the server-derived mode, whatever the step says. Never send PAYER_MODE[...] for one.
export function payerModeFor(vendor, mode) {
  if (!vendor) throw new Error('payerModeFor: vendor is unknown, refusing to fall back to the step mode');
  return vendor.foreign ? FORCED_BY_SERVER : PAYER_MODE[mode];
}

// Expense category per line (DefaultExpenseCategorySpecs, MasterDataServices.cs:464). unverified: the free-text
// mapping is a choice of this tool; the category fixes the GL account (5200 for everything but CAPEX / COGS / ...) and
// the recoverable-VAT default, and is part of the PV doc number.
function categoryFor(line) {
  if (line.capex) return 'CAPEX';
  if (/รับรอง/.test(line.desc)) return 'ENT'; // entertainment: DefaultIsRecoverableVat = false
  if (/software|subscription/i.test(line.desc)) return 'IT';
  if (/ค่าจ้าง|ออกแบบ|ถ่ายภาพ/.test(line.desc)) return 'PROF';
  return 'MISC';
}

const call = (client, entry, params, body, query) => {
  const { method, path } = route(entry, params, query);
  return client.call(method, path, body);
};
const list = (r) => (Array.isArray(r) ? r : (r?.items ?? []));

// idOf(res, key): res[key] when numeric (the create response's own id field), else res.id (the Location-header case,
// client.call returns { location, id }), else throws listing the response's key NAMES only (never values).
export function idOf(res, key) {
  if (typeof res?.[key] === 'number') return res[key];
  if (typeof res?.id === 'number') return res.id;
  const names = res && typeof res === 'object' ? Object.keys(res).join(', ') : typeof res;
  throw new Error(`create response has no numeric "${key}" (nor "id"); keys: [${names}]`);
}

export function party(ctx, id) {
  const p = ctx.partiesByCompany?.[ctx.current.company]?.[id];
  if (!p) throw new Error(`party ${id} was not created for company ${ctx.current.company}`);
  return p;
}
// Customers, vendors and employees are separate TEAS 1 tables, so their ids can collide: match the kind too.
// createParty (run.mjs) creates a 'customer-vendor' party as a vendor only (no customer record); no captured scenario
// uses that kind (S-30 is TEAS 2 only).
const VENDOR_KINDS = ['vendor', 'customer-vendor'];
const CUSTOMER_KINDS = ['customer', 'customer-vendor'];
export function partyByDbId(ctx, dbId, kinds) {
  const p = Object.values(ctx.partiesByCompany?.[ctx.current.company] ?? {}).find((x) => x.id === dbId && kinds.includes(x.kind));
  if (!p) throw new Error(`no party with db id ${dbId} of kind [${kinds.join(', ')}] in company ${ctx.current.company}`);
  return p;
}

async function lookups(client, ctx) {
  ctx.cache ??= {};
  const key = ctx.current.company;
  if (!ctx.cache[key]) {
    const wht = list(await call(client, E.whtTypes));
    const cats = list(await call(client, E.expenseCategories));
    ctx.cache[key] = {
      wht: new Map(wht.map((w) => [w.code, w])),
      cat: new Map(cats.map((c) => [c.categoryCode, c])),
    };
  }
  return ctx.cache[key];
}
function need(map, code, what) {
  const v = map.get(code);
  if (!v) throw new Error(`TEAS 1 has no ${what} "${code}" in this company`);
  return v;
}

// "of": "previous" | "step-N" (1-based, this scenario) | "S-NN" (first step's primary document of that scenario).
// A step without "of" refers to the previous step.
export function resolveRef(step, ctx) {
  const ref = step.of ?? 'previous';
  const here = ctx.current?.stepResults ?? [];
  let result;
  if (ref === 'previous') result = here[here.length - 1];
  else if (/^step-\d+$/.test(ref)) result = here[Number(ref.slice(5)) - 1];
  else if (/^S-\d+[a-z]?$/.test(ref)) result = ctx.results?.[ref]?.[0];
  else throw new Error(`unsupported "of": "${ref}"`);
  const doc = result?.docIds?.[0];
  if (!doc) throw new Error(`"of": "${ref}" does not resolve to a document`);
  return doc;
}

const lastDoc = (ctx, kind) => {
  for (const r of [...ctx.current.stepResults].reverse()) {
    const d = (r.docIds ?? []).find((x) => x.kind === kind);
    if (d) return d;
  }
  throw new Error(`no ${kind} was created earlier in this scenario`);
};

// ---- the ops --------------------------------------------------------------------------------------------------
export const ops = {
  // TaxInvoiceDtos.cs:6-34 (CreateTaxInvoiceRequest / TaxInvoiceLineInput)
  async 'create-and-post'(client, step, ctx) {
    if (step.doc !== 'tax-invoice') throw new Error(`create-and-post: unsupported doc "${step.doc}"`);
    const customer = party(ctx, step.party);
    const lines = step.lines.map((l) => {
      const [taxCode, taxRate] = TAX[l.tax];
      return {
        productId: null, productCode: null, descriptionTh: l.desc, quantity: num(l.qty), ...UOM,
        unitPrice: num(l.unitPrice), discountPercent: num(l.discountPct ?? 0),
        taxCodeId: null, taxCode, taxRate,
      };
    });
    const created = await call(client, E.tiCreate, {}, {
      docDate: ctx.runDate, customerId: customer.id, isTaxInclusive: Boolean(step.priceIncludesVat), ...THB,
      notes: null, paymentTerms: null, dueDate: addDays(ctx.runDate, 30), lines,
      businessUnitId: null, quotationId: null,
    });
    const id = idOf(created, 'tax_invoice_id') /* TaxInvoiceEndpoints.cs:24 */;
    const posted = await call(client, E.tiPost, { id });
    return { docIds: [{ kind: 'tax-invoice', id, docNo: posted.docNo }] };
  },

  // ReceiptDtos.cs:34-55 (CreateReceiptRequest), :9-12 application, :24 WHT line. The whole TI total is applied and the
  // WHT base is the TI subtotal ex-VAT. unverified: AppliedAmount semantics (gross TI settled) and the WHT type pick
  // (SVC for a juristic customer, SVC-IND for an individual, matched on the rate).
  async 'receipt-for'(client, step, ctx) {
    const target = resolveRef(step, ctx);
    const isBn = target.kind === 'billing-note';
    const detail = await call(client, isBn ? E.bnGet : E.tiGet, { id: target.id });
    const application = { taxInvoiceId: isBn ? null : target.id, appliedAmount: detail.totalAmount,
      deliveryOrderId: null, billingNoteId: isBn ? target.id : null };
    let whtLines = null;
    if (step.whtPct) {
      const { wht } = await lookups(client, ctx);
      const cust = partyByDbId(ctx, detail.customerId, CUSTOMER_KINDS);
      const type = need(wht, cust?.type === 'individual' ? 'SVC-IND' : 'SVC', 'WHT type');
      if (Math.abs(type.rate * 100 - num(step.whtPct)) > 1e-9) {
        throw new Error(`receipt-for: WHT type ${type.code} is ${type.rate * 100}%, the step wants ${step.whtPct}%`);
      }
      whtLines = [{ whtTypeId: type.whtTypeId, baseAmount: detail.subtotalAmount }];
    }
    const created = await call(client, E.rcCreate, {}, {
      docDate: ctx.runDate, customerId: detail.customerId, paymentMethod: PAY, chequeNo: null, chequeDate: null,
      bankAccountId: null, ...THB, notes: null, applications: [application], businessUnitId: null,
      whtAmount: 0, whtTypeId: null, customerWhtCertNo: null, customerWhtCertDate: null, whtLines, lines: null,
    });
    const id = idOf(created, 'receipt_id'); // ReceiptEndpoints.cs:29
    const posted = await call(client, E.rcPost, { id });
    return { docIds: [{ kind: 'receipt', id, docNo: posted.docNo }] };
  },

  // TaxInvoiceEndpoints.cs:96 (CancelDocumentBody { reasonCode, reason }); reason codes: CancelReasonCodes.cs:10-11. The
  // replacement is a Draft: it is posted here. The replacement is docIds[0]; the cancelled original carries the reversal
  // journal id.
  async 'cancel-and-reissue'(client, step, ctx) {
    const original = resolveRef(step, ctx);
    const res = await call(client, E.tiCancelAndReissue, { id: original.id },
      { reasonCode: step.reasonCode ?? 'BUYER_DETAILS_ERROR', reason: step.reason });
    const id = res.replacementTaxInvoiceId;
    const posted = await call(client, E.tiPost, { id });
    return { docIds: [
      { kind: 'tax-invoice', id, docNo: posted.docNo },
      { kind: 'tax-invoice', id: original.id, docNo: original.docNo, journalId: res.reversalJournalId, cancelled: true },
    ] };
  },

  // TaxAdjustmentNoteDtos.cs:6-17. AdjustmentSubtotal is read as the ex-VAT amount and taxRate is 7%: unverified for a
  // mixed-rate TI (S-02) - the DTO has a single TaxRate. Reason code Credit set: AdjustmentReasonCode.cs:4-11.
  // "expect": "refused" must be refused (README Conventions) and leave no posting.
  async 'credit-note'(client, step, ctx) {
    const original = resolveRef(step, ctx);
    const run = async () => {
      const created = await call(client, E.cnCreate, {}, {
        noteType: 'Credit', docDate: ctx.runDate, originalTaxInvoiceId: original.id,
        reasonCode: step.reasonCode ?? 'PriceReduce', reason: step.reason,
        adjustmentSubtotal: num(step.amount), taxRate: 0.07, ...THB, notes: null, businessUnitId: null,
      });
      const id = idOf(created, 'note_id') /* TaxAdjustmentNoteEndpoints.cs:25 */;
      const posted = await call(client, E.cnPost, { id });
      return { docIds: [{ kind: 'credit-note', id, docNo: posted.docNo }] };
    };
    if (step.expect !== 'refused') return run();
    try { await run(); } catch (e) {
      if (e instanceof Teas1Error && e.status >= 400) return { docIds: [], refused: true, status: e.status };
      throw e;
    }
    throw new Error('credit-note: the step expected a refusal but TEAS 1 accepted it');
  },

  // VendorInvoiceDtos.cs:7-35. Line amount is the net ex-VAT (:10); vatPct becomes the 0..1 rate. The vendor tax invoice
  // number is generated (VTI-<scenario>-<step>): unverified that any non-empty value is accepted.
  async 'vendor-invoice-and-post'(client, step, ctx) {
    const vendor = party(ctx, step.party);
    const { cat } = await lookups(client, ctx);
    const lines = step.lines.map((l) => {
      const c = need(cat, categoryFor(l), 'expense category');
      const vatRate = num(l.vatPct) / 100;
      if (vatRate > 0 && l.recoverable !== undefined && c.defaultIsRecoverableVat !== l.recoverable) {
        throw new Error(`vendor-invoice-and-post: category ${c.categoryCode} recoverable=${c.defaultIsRecoverableVat}, step wants ${l.recoverable}`);
      }
      return { expenseCategoryId: c.categoryId, expenseAccountId: null, description: l.desc, amount: num(l.amount), vatRate, productType: null };
    });
    const n = ctx.current.stepResults.length + 1;
    const created = await call(client, E.viCreate, {}, {
      docDate: ctx.runDate, vendorId: vendor.id, vendorTaxInvoiceNo: `VTI-${ctx.current.scenarioId}-${n}`,
      vendorTaxInvoiceDate: ctx.runDate, vatClaimPeriod: null, ...THB, notes: null, lines,
      hasInputVat: null, purchaseOrderId: null, businessUnitId: null, expenseCategoryId: null,
    });
    const id = idOf(created, 'vendor_invoice_id') /* VendorInvoiceEndpoints.cs:23 */;
    const posted = await call(client, E.viPost, { id });
    return { docIds: [{ kind: 'vendor-invoice', id, docNo: posted.docNo }] };
  },

  // PaymentVoucherDtos.cs:21-50 (CreatePaymentVoucherRequest). Create -> approve -> post.
  // Foreign vendor without Thai VAT-D: TEAS 1 derives GROSS_UP_FOREVER only when whtPayerMode is null
  // (PaymentVoucherService.cs:223-228); its validator rejects only self-withhold modes on a VI-linked PV
  // (PaymentVoucherDtos.cs:136-139), so an explicit DEDUCT would be accepted. This tool sends null ON PURPOSE for such a
  // vendor (payerModeFor), overriding the step's "mode": the capture plan (2026-12-09) runs S-11 in TEAS 1's in-full
  // mode only for S-17's totals, and the TEAS 1 UI forces that toggle (docs/discovery/01-ui-feature-inventory.md:1087).
  async 'payment-voucher-for'(client, step, ctx) {
    const vi = resolveRef(step, ctx);
    const detail = await call(client, E.viGet, { id: vi.id });
    const vendor = partyByDbId(ctx, detail.vendorId, VENDOR_KINDS);
    const { wht } = await lookups(client, ctx);
    const type = need(wht, WHT_CODE[step.whtType], 'WHT type');
    const forced = Boolean(vendor?.foreign);
    const created = await call(client, E.pvCreate, {}, {
      docDate: ctx.runDate, vendorId: detail.vendorId, expenseCategoryId: detail.lines[0].expenseCategoryId,
      paymentMethod: PAY, chequeNo: null, chequeDate: null, bankAccountId: null, ...THB, description: null, notes: null,
      lines: detail.lines.map((l) => ({
        expenseAccountId: l.expenseAccountId, description: l.description, amount: l.amount, taxCodeId: null,
        vatRate: l.vatRate, isRecoverableVat: l.isRecoverableVat, whtTypeId: type.whtTypeId, whtRate: type.rate,
        productType: l.productType ?? null,
      })),
      vendorInvoiceId: vi.id, selfWithholdMode: null, businessUnitId: null,
      whtPayerMode: payerModeFor(vendor, step.mode),
    });
    return pvFinish(client, created, forced ? { forcedMode: 'GROSS_UP_FOREVER (server-derived, foreign vendor without Thai VAT-D)' } : {});
  },

  // Standalone PV (no vendor invoice): an explicit WhtPayerMode is allowed here (the validator only blocks it when
  // vendorInvoiceId is set). Input VAT is 0: the payees are non-VAT individuals (pv.vendor_not_vat_registered otherwise).
  async 'payment-voucher'(client, step, ctx) {
    const vendor = party(ctx, step.party);
    const { wht, cat } = await lookups(client, ctx);
    const type = need(wht, WHT_CODE[step.whtType], 'WHT type');
    const category = need(cat, categoryFor(step.lines[0]), 'expense category');
    const forced = Boolean(vendor.foreign);
    const created = await call(client, E.pvCreate, {}, {
      docDate: ctx.runDate, vendorId: vendor.id, expenseCategoryId: category.categoryId, paymentMethod: PAY,
      chequeNo: null, chequeDate: null, bankAccountId: null, ...THB, description: null, notes: null,
      lines: step.lines.map((l) => ({
        expenseAccountId: null, description: l.desc, amount: num(l.amount), taxCodeId: null, vatRate: 0,
        isRecoverableVat: false, whtTypeId: type.whtTypeId, whtRate: type.rate, productType: 'SERVICE',
      })),
      vendorInvoiceId: null, selfWithholdMode: null, businessUnitId: null,
      whtPayerMode: payerModeFor(vendor, step.mode),
    });
    return pvFinish(client, created, forced ? { forcedMode: 'GROSS_UP_FOREVER (server-derived)' } : {});
  },

  // BillingNoteDtos.cs:8-39. A non-VAT company's BN ("Invoice") posts the accrual JE at issue (BillingNoteEndpoints.cs:46);
  // the journal id comes back on GET (journalEntryId, BillingNoteDtos.cs:52-60).
  async 'billing-note-issue'(client, step, ctx) {
    const customer = party(ctx, step.party);
    const created = await call(client, E.bnCreate, {}, {
      docDate: ctx.runDate, dueDate: addDays(ctx.runDate, 30), customerId: customer.id, businessUnitId: null,
      quotationId: null, taxInvoiceIds: null, ...THB, notes: null, internalNotes: null,
      lines: step.lines.map((l) => ({
        productId: null, taxInvoiceId: null, descriptionTh: l.desc, quantity: num(l.qty), uomText: UOM.uomText,
        unitPrice: num(l.unitPrice), discountPercent: 0, taxCodeId: null, taxCode: null, taxRate: 0, productType: null,
      })),
    });
    const id = idOf(created, 'billing_note_id') /* BillingNoteEndpoints.cs:30 */;
    await call(client, E.bnIssue, { id });
    const d = await call(client, E.bnGet, { id });
    return { docIds: [{ kind: 'billing-note', id, docNo: d.docNo, journalId: d.journalEntryId ?? undefined }] };
  },

  // ReceiptDtos.cs:21-26 (ReceiptLineInput): a non-VAT standalone cash bill carries lines and no applications.
  async 'standalone-receipt'(client, step, ctx) {
    const customer = party(ctx, step.party);
    const created = await call(client, E.rcCreate, {}, {
      docDate: ctx.runDate, customerId: customer.id, paymentMethod: PAY, chequeNo: null, chequeDate: null,
      bankAccountId: null, ...THB, notes: null, applications: [], businessUnitId: null,
      whtAmount: 0, whtTypeId: null, customerWhtCertNo: null, customerWhtCertDate: null, whtLines: null,
      lines: step.lines.map((l) => ({
        descriptionTh: l.desc, quantity: num(l.qty), unitPrice: num(l.unitPrice),
        amount: round2(num(l.qty) * num(l.unitPrice)), productId: null, productCode: null, productType: 'GOOD',
        uomText: UOM.uomText,
      })),
    });
    const id = idOf(created, 'receipt_id'); // ReceiptEndpoints.cs:29
    const posted = await call(client, E.rcPost, { id });
    return { docIds: [{ kind: 'receipt', id, docNo: posted.docNo }] };
  },

  // PayrollDtos.cs:15-18. The run covers every employee active in the period (the step's employee list is the
  // scenario's description of who exists, not a filter): the employees are created with hire dates in the run month by
  // run.mjs. Create -> approve -> post -> pay.
  async 'payroll-run'(client, step, ctx) {
    const created = await call(client, E.payrollCreate, {}, {
      periodYearMonth: String(periodOf(ctx.runDate)), payDate: ctx.runDate, notes: null,
    });
    const id = idOf(created, 'id') /* PayrollEndpoints.cs:39: no body, id from Location */;
    await call(client, E.payrollApprove, { id });
    await call(client, E.payrollPost, { id });
    await call(client, E.payrollPay, { id }, { bankAccountId: null });
    const d = await call(client, E.payrollGet, { id });
    return { docIds: [{ kind: 'payroll-run', id, docNo: d.docNo, journalId: d.journalId ?? undefined }] };
  },

  // FixedAssetDtos.cs:5-18. The asset is bought on a posted CAPEX vendor invoice (VAT 7%: V-001 is VAT-registered), then
  // created with that invoice and activated. unverified: that this is the intended way to book the purchase (the step
  // names only the vendor and the cost); salvage 0 and the day-of-month acquire date are this tool's reading.
  async 'asset-acquire'(client, step, ctx) {
    const vendor = party(ctx, step.party);
    const { cat } = await lookups(client, ctx);
    const capex = need(cat, 'CAPEX', 'expense category');
    const n = ctx.current.stepResults.length + 1;
    const vi = await call(client, E.viCreate, {}, {
      docDate: ctx.runDate, vendorId: vendor.id, vendorTaxInvoiceNo: `VTI-${ctx.current.scenarioId}-${n}`,
      vendorTaxInvoiceDate: ctx.runDate, vatClaimPeriod: null, ...THB, notes: null,
      lines: [{ expenseCategoryId: capex.categoryId, expenseAccountId: null, description: step.desc, amount: num(step.cost), vatRate: 0.07, productType: null }],
      hasInputVat: null, purchaseOrderId: null, businessUnitId: null, expenseCategoryId: null,
    });
    const viId = idOf(vi, 'vendor_invoice_id') /* VendorInvoiceEndpoints.cs:23 */;
    const viPosted = await call(client, E.viPost, { id: viId });
    const created = await call(client, E.assetCreate, {}, {
      name: step.desc, category: null, acquireDate: dayOfMonth(ctx.runDate, step.acquireDay), vendorInvoiceId: viId,
      cost: num(step.cost), salvageValue: 0, usefulLifeMonths: step.lifeYears * 12, depreciationStartDate: null,
      assetCostAccountId: null, accumDepAccountId: null, depExpenseAccountId: null, notes: null, businessUnitId: null,
    });
    const id = idOf(created, 'fixed_asset_id') /* FixedAssetEndpoints.cs:44 */;
    await call(client, E.assetActivate, { id });
    const d = await call(client, E.assetGet, { id });
    return { docIds: [
      { kind: 'fixed-asset', id, docNo: d.docNo },
      { kind: 'vendor-invoice', id: viId, docNo: viPosted.docNo },
    ] };
  },

  // FixedAssetDtos.cs:42 (GenerateDepreciationRequest { year, month }). Runs the acquire month and the following
  // months. unverified: a month after the run month may be refused as a future period.
  async 'depreciation-run'(client, step, ctx) {
    const asset = lastDoc(ctx, 'fixed-asset');
    const y0 = Number(ctx.runDate.slice(0, 4));
    const m0 = Number(ctx.runDate.slice(5, 7)) - 1;
    const docIds = [];
    for (let i = 0; i < step.months; i++) {
      const year = y0 + Math.floor((m0 + i) / 12);
      const month = ((m0 + i) % 12) + 1;
      const r = await call(client, E.depreciationRun, {}, { year, month });
      docIds.push({ kind: 'depreciation-run', id: r.depreciationRunId ?? undefined, journalId: r.journalEntryId ?? undefined, assetId: asset.id });
    }
    return { docIds };
  },

  // FixedAssetDtos.cs:44-45 (DisposeFixedAssetRequest). vatAmount stays null: TEAS 1's dispose posts no output VAT
  // (the TI with output VAT is the TEAS 2 delta G4 in scenarios.json). unverified.
  async 'asset-dispose'(client, step, ctx) {
    const asset = lastDoc(ctx, 'fixed-asset');
    const r = await call(client, E.assetDispose, { id: asset.id },
      { disposalDate: ctx.runDate, proceeds: num(step.price), vatAmount: null, buyerName: null });
    return { docIds: [{ kind: 'fixed-asset-disposal', id: asset.id, docNo: asset.docNo, journalId: r.journalEntryId ?? undefined }] };
  },

  // POST /tax-filings/<form>?period=YYYYMM&mode=preview (no body) plus GET /tax-filings/<form>/pdf?period=YYYYMM.
  // The ภ.พ.36 preview route is pnd36, its PDF route pp36 (endpoints.mjs). The period is the run month. unverified:
  // pnd36 Preview needs no ?acknowledge= (the ack guard is Finalize-only, WhtFilingService.cs ~337-345).
  async 'preview-filings'(client, step, ctx) {
    const period = periodOf(ctx.runDate);
    const previews = {};
    const pdfs = {};
    for (const form of step.forms) {
      previews[form] = await call(client, E[`${form}Preview`], {}, undefined, { period, mode: 'preview' });
      const { path } = route(E[`${form}Pdf`], {}, { period });
      pdfs[form] = await client.getBytes(path);
    }
    return { docIds: [], previews, pdfs };
  },

  // ExpenseClaimDtos.cs:6-30. Line amount is read as the net ex-VAT (ambiguous in the scenario: 1070.00 at 7% could be
  // gross); recoverable is checked against the category default. create -> submit -> approve -> pay (CASH).
  async 'expense-claim-pay'(client, step, ctx) {
    const employee = party(ctx, step.employee);
    const { cat } = await lookups(client, ctx);
    const lines = step.lines.map((l) => {
      const c = need(cat, categoryFor(l), 'expense category');
      const vatRate = num(l.vatPct) / 100;
      if (vatRate > 0 && l.recoverable !== undefined && c.defaultIsRecoverableVat !== l.recoverable) {
        throw new Error(`expense-claim-pay: category ${c.categoryCode} recoverable=${c.defaultIsRecoverableVat}, step wants ${l.recoverable}`);
      }
      return { expenseCategoryId: c.categoryId, expenseAccountId: null, description: l.desc, expenseDate: ctx.runDate,
        amount: num(l.amount), taxCodeId: null, vatRate, isRecoverableVat: Boolean(l.recoverable) };
    });
    const created = await call(client, E.claimCreate, {}, {
      employeeId: employee.id, claimDate: ctx.runDate, title: null, notes: null, lines, businessUnitId: null,
    });
    const id = idOf(created, 'expense_claim_id') /* ExpenseClaimEndpoints.cs:24 */;
    await call(client, E.claimSubmit, { id });
    await call(client, E.claimApprove, { id });
    const paid = await call(client, E.claimPay, { id }, { paymentMethod: 'CASH', bankAccountId: null });
    return { docIds: [{ kind: 'expense-claim', id, docNo: paid.docNo, journalId: paid.journalEntryId }] };
  },
};

async function pvFinish(client, created, extra) {
  const id = idOf(created, 'payment_voucher_id') /* PaymentVoucherEndpoints.cs:24 */;
  await call(client, E.pvApprove, { id });
  const posted = await call(client, E.pvPost, { id });
  return { docIds: [{ kind: 'payment-voucher', id, docNo: posted.docNo, whtCertificateId: posted.whtCertificateId ?? undefined }], ...extra };
}
