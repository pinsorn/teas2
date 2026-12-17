import { inputVatExpired } from '@/domain/claim-window';
import type { FilingForm } from '@/domain/filings';
import { isValidTin } from '@/domain/tin';
import type { Allocation, DocHeader, DocLine, DocType, PartySummary, VendorInvoice } from '@/domain/types';
import { type ExpenseCategory } from '../fixtures/expense-categories';
import { categoriesOf } from './posting';
import type { MockState } from '../store';
import { MockError } from './log';
import { RATE_BP, vatOf } from './vat';
import { whtInactiveProblem } from './wht';

/** Input VAT rules of the vendor documents (PB, and the notes PCN / PDN that adjust one). [SP-R] - the statute references are the cited sections of the Revenue Code. */
export const isVendorBill = (t: DocType): boolean => t === 'PB' || t === 'PCN' || t === 'PDN';

/** EX (expense claim, §7.6): the vendor tax invoice behind a line. All four details or none; with them, the invoice date opens the same claim window as a bill's (ม.82/3), per line.
 *  Judged on what the line CARRIES: a line with no tax invoice has VAT that is cost, whatever its tax code says. */
export const invoiceComplete = (v: Partial<VendorInvoice> | undefined): v is VendorInvoice => !!v && !!v.vendorName?.trim() && !!v.vendorTin?.trim() && !!v.number?.trim() && !!v.date;
/** True when the input VAT of this EX line is NOT claimable: no complete vendor tax invoice, or the invoice's window had closed when the claim was recorded (D > V+6). */
export const exForfeited = (h: Pick<DocHeader, 'documentDate'>, l: DocLine): boolean => !invoiceComplete(l.vendorInvoice) || l.vendorInvoice.fullTaxInvoice !== true || inputVatExpired(h.documentDate, l.vendorInvoice.date); // ม.86/4: only a FULL tax invoice made out to the company is claimable (M2)

/** The expense category of a purchase line: the code STORED on the line (C1). A posted line never reads the item master; `snapshotCategories` copies the item's category onto the line at save / revise / issue. */
export const categoryOf = (st: MockState, companyId: string, l: DocLine): ExpenseCategory | undefined => categoriesOf(st, companyId).find((c) => c.code === l.expenseCategory); // ST2: the company's own (editable) categories

/** C1: a line with no category of its own takes its picked item's NOW and keeps it (idempotent: a line that has one is left alone). */
export const snapshotCategories = (st: MockState, companyId: string, lines: DocLine[]): DocLine[] =>
  lines.map((l) => {
    if (l.expenseCategory) return l;
    const code = st.items.find((i) => i.id === l.itemId && i.companyId === companyId)?.expenseCategory;
    return code ? { ...l, expenseCategory: code } : l;
  });

/** EX: a line's vendor tax invoice is stored trimmed; one with nothing in it is no invoice at all (the line's VAT is cost). */
export const cleanInvoices = (lines: DocLine[]): DocLine[] => lines.map((l) => {
  const v = l.vendorInvoice;
  if (!v) return l;
  const t: VendorInvoice = { vendorName: (v.vendorName ?? '').trim(), vendorTin: (v.vendorTin ?? '').trim(), number: (v.number ?? '').trim(), date: v.date ?? '', ...(v.fullTaxInvoice === true ? { fullTaxInvoice: true } : {}) };
  const { vendorInvoice: _v, ...rest } = l; void _v;
  return [t.vendorName, t.vendorTin, t.number, t.date].every((x) => !x) ? rest : { ...rest, vendorInvoice: t };
});

/** C1 (WHT): a PB line with no WHT type of its own takes its picked item's NOW and keeps it, so a later edit of the item master never moves what a voucher withholds (the same pattern as the category). */
export const snapshotWhtTypes = (st: MockState, companyId: string, lines: DocLine[]): DocLine[] =>
  lines.map((l) => {
    if (l.whtTypeCode !== undefined) return l; // '' = cleared on purpose: the item master does not refill it
    const code = st.items.find((i) => i.id === l.itemId && i.companyId === companyId)?.whtTypeCode;
    return code ? { ...l, whtTypeCode: code } : l;
  });

/** ม.82/5 and ม.82/3: input VAT is claimed only by a VAT-registered company, and not on a category whose VAT cannot be claimed (e.g. entertainment), nor on a document whose claim window
 *  had already expired when it was recorded (`inputVatForfeited`). Everything else is cost (`InputVatUnclaimed`, or part of the asset on a capex line - TAS 16): the VAT on a vendor's
 *  tax invoice still exists, it is part of what the purchase cost (A.4). */
export const isRecoverable = (st: MockState, companyId: string, l: DocLine, forfeited?: boolean): boolean => vatOf(st, companyId) && !forfeited && categoryOf(st, companyId, l)?.recoverableVat !== false;

const YM = /^(\d{4})-(0[1-9]|1[0-2])$/;
const monthIndex = (ym: string): number => { const m = YM.exec(ym)!; return Number(m[1]) * 12 + Number(m[2]) - 1; };
/** The claim period a document is filed in: a PB / PDN the one chosen, else the month it is recorded in (D); a PCN always the month of its document date (I2). */
export const claimPeriodOf = (type: DocType, h: Pick<DocHeader, 'claimPeriod' | 'documentDate'>): string => (type === 'PCN' || type === 'EX' ? undefined : h.claimPeriod) ?? h.documentDate.slice(0, 7); // an EX is filed in the month it is recorded
/** R1-I1 / ม.82/3: the period P is D .. V+6, V = the month of the vendor's tax invoice (else the document), D = the document month - never before D (a month already filed) [SP-R]. */
export const claimWindowOk = (documentDate: string, vendorDocDate: string | undefined, period: string): boolean => {
  const v = (vendorDocDate || documentDate).slice(0, 7);
  if (!YM.test(period) || !YM.test(documentDate.slice(0, 7)) || !YM.test(v)) return false;
  return monthIndex(period) >= monthIndex(documentDate.slice(0, 7)) && monthIndex(period) <= monthIndex(v) + 6;
};

/** R1-I1: is this document's input VAT forfeited (cost, never claimed)? A VAT company's PB / PDN recorded after the window of its own vendor invoice closed; a PCN follows the bill it credits
 *  (it gives back exactly what the bill claimed: nothing). Derived by the server, never taken from the client. */
export function forfeitedOf(st: MockState, companyId: string, type: DocType, h: DocHeader): boolean {
  if (!isVendorBill(type) || !vatOf(st, companyId)) return false;
  if (type === 'PCN') return !!st.docs.find((d) => d.id === h.refDocId && d.companyId === companyId && d.type === 'PB')?.header.inputVatForfeited;
  return !!h.documentDate && inputVatExpired(h.documentDate, h.vendorDocDate);
}

/** The header with the forfeit flag derived (a client-sent one is dropped) and no claim period on a forfeited document. */
export function withForfeit(st: MockState, companyId: string, type: DocType, h: DocHeader): DocHeader {
  if (!isVendorBill(type)) return h;
  const { inputVatForfeited: _f, ...rest } = h; void _f;
  if (!forfeitedOf(st, companyId, type, h)) return rest;
  const { claimPeriod: _c, ...kept } = rest; void _c;
  return { ...kept, inputVatForfeited: true };
}

/** The header as stored at issue / revise: forfeit derived; a VAT company's PB / PDN is filed in a claim period (the month it is recorded in unless chosen); a PCN keeps none, its period
 *  is its document month (a non-VAT company claims nothing). */
export const withClaimPeriod = (st: MockState, companyId: string, type: DocType, h0: DocHeader): DocHeader => {
  const h = withForfeit(st, companyId, type, h0);
  if (!isVendorBill(type) || !vatOf(st, companyId) || !h.documentDate) return h;
  if (type === 'PCN') { const { claimPeriod: _c, ...rest } = h; void _c; return rest; }
  return h.claimPeriod || h.inputVatForfeited ? h : { ...h, claimPeriod: openClaimMonth(st, companyId, h.documentDate, h.vendorDocDate) ?? claimPeriodOf(type, h) };
};

/** TX1: a month whose ภ.พ.30 is finalized takes nothing new (nothing enters a filed month). */
export const isFiledPeriod = (st: MockState, companyId: string, period: string, form: FilingForm = 'PP30'): boolean => st.filings.some((f) => f.companyId === companyId && f.form === form && f.period === period);
/** TX1 / ม.82/3: the first month inside the claim window (D .. V+6) whose ภ.พ.30 is not finalized - where a late vendor invoice is claimed by default. Undefined = every month of the window is filed. */
export function openClaimMonth(st: MockState, companyId: string, documentDate: string, vendorDocDate?: string): string | undefined {
  const d = documentDate.slice(0, 7), v = (vendorDocDate || documentDate).slice(0, 7);
  if (!YM.test(d) || !YM.test(v)) return undefined;
  for (let i = monthIndex(d); i <= monthIndex(v) + 6; i++) {
    const p = `${Math.floor(i / 12)}-${String((i % 12) + 1).padStart(2, '0')}`;
    if (!isFiledPeriod(st, companyId, p)) return p;
  }
  return undefined;
}

/** M2 / R1-M2: a draft carries no vendor VAT status (the party master is read when it is checked); a client-sent value is dropped, and an empty `vendorDocDate` means absent (R1-M3).
 *  An issued document keeps the status it was issued with (`prev`) while its vendor stays the same. */
export function withVendorStatus(_st: MockState, _companyId: string, type: DocType, h: DocHeader, prev?: DocHeader): DocHeader {
  if (!isVendorBill(type)) return h;
  const { vendorVatRegistered: _v, vendorDocDate, ...rest } = h; void _v;
  const kept = prev && prev.partyId === h.partyId ? prev.vendorVatRegistered : undefined;
  return { ...rest, ...(vendorDocDate ? { vendorDocDate } : {}), ...(kept !== undefined ? { vendorVatRegistered: kept } : {}) };
}

/** The snapshot of a party's VAT status: `yes` -> true, `no` -> false, `unknown` -> none (absent). */
const statusFlag = (s: PartySummary['vatStatus'] | undefined) => (s === 'yes' ? true : s === 'no' ? false : undefined);

/** R1-M1 / R1-M2: the vendor's VAT status is recorded AT ISSUE (a draft issued later takes it afresh). A PB / PDN reads the party master as it is now; a PCN inherits the bill's (it gives the
 *  bill's VAT back, whatever the vendor is now). */
export function issueVendorStatus(st: MockState, companyId: string, type: DocType, h: DocHeader): DocHeader {
  if (!isVendorBill(type)) return h;
  const bill = type === 'PCN' ? st.docs.find((d) => d.id === h.refDocId && d.companyId === companyId && d.type === 'PB') : undefined;
  const status = bill?.header.vendorVatRegistered ?? statusFlag(st.parties.find((p) => p.id === h.partyId && p.companyId === companyId)?.vatStatus);
  const { vendorVatRegistered: _v, ...rest } = h; void _v;
  return status === undefined ? rest : { ...rest, vendorVatRegistered: status };
}

/** Every command-time input VAT rule of a PB / PCN / PDN, first violation wins (undefined = fine): the vendor can only charge VAT when registered (ม.82/5, judged on the status recorded
 *  with the document, else the party master now), the category exists, the vendor invoice is not dated after the bill, the claim period is inside D .. V+6 (R1-I1; an expired window is not
 *  refused, the VAT is forfeited) - and a PCN has none (I2). Judged on the TAX CODE, not on the computed VAT, so a zero-priced line cannot slip through. */
export function purchaseProblem(st: MockState, companyId: string, type: DocType, body: { header: DocHeader; lines: DocLine[]; allocations?: Allocation[] }, before?: { lines: DocLine[]; allocations?: Allocation[] }): MockError | undefined {
  const inactive = whtInactiveProblem(st, companyId, body, before); // ST3: a deactivated WHT type is refused where it is introduced, on any document
  if (inactive) return inactive;
  if (type === 'EX') return expenseClaimProblem(st, companyId, body);
  if (!isVendorBill(type)) return undefined;
  const h = body.header;
  const vendor = st.parties.find((p) => p.id === h.partyId && p.companyId === companyId);
  const registered = h.vendorVatRegistered ?? statusFlag(vendor?.vatStatus);
  const unknown = registered === undefined && vendor?.vatStatus === 'unknown'; // Q-R2 ก (interim): treated like "no" for ม.82/5, with its own message
  if (vendor && (registered === false || unknown) && body.lines.some((l) => RATE_BP[l.taxCode] > 0n)) {
    if (unknown) return new MockError(422, 'pb.vendor_not_vat_registered', 'ยังไม่ทราบสถานะ VAT ของผู้ขาย ให้ระบุในข้อมูลผู้ขายก่อน');
    return new MockError(422, 'pb.vendor_not_vat_registered', `ผู้ขาย “${vendor.name}” ไม่ได้จดทะเบียนภาษีมูลค่าเพิ่ม จึงมีภาษีซื้อไม่ได้ (ม.82/5) ให้เลือกรหัสภาษี “ไม่มีภาษี” ในรายการ`);
  }
  for (const l of body.lines) {
    if (l.expenseCategory && !categoriesOf(st, companyId).some((c) => c.code === l.expenseCategory)) {
      return new MockError(422, 'pb.unknown_category', `รายการ “${l.description}” ใช้หมวดค่าใช้จ่าย “${l.expenseCategory}” ที่ไม่มีในระบบ`);
    }
    // ST2b M2: a deactivated category is refused where it is INTRODUCED (a new document or line); a document already carrying it keeps it
    if (l.expenseCategory && categoriesOf(st, companyId).some((c) => c.code === l.expenseCategory && c.active === false) && !before?.lines.some((b) => b.id === l.id && b.expenseCategory === l.expenseCategory)) {
      return new MockError(422, 'pb.category_inactive', `หมวดค่าใช้จ่าย “${l.expenseCategory}” ปิดใช้งานแล้ว ทางออก: เลือกหมวดอื่น หรือเปิดใช้งานหมวดนี้ในหน้าตั้งค่าการลงบัญชี`);
    }
  }
  if (type !== 'PCN' && h.vendorDocDate && (!/^\d{4}-\d{2}-\d{2}$/.test(h.vendorDocDate) || h.vendorDocDate > h.documentDate)) {
    return new MockError(422, 'pb.vendor_invoice_after_document', `วันที่ใบกำกับภาษีของผู้ขาย (${h.vendorDocDate}) ต้องไม่เกินวันที่เอกสาร (${h.documentDate})`);
  }
  if (!vatOf(st, companyId) || !h.documentDate) return undefined;
  if (type === 'PCN') {
    if (h.claimPeriod && h.claimPeriod !== h.documentDate.slice(0, 7)) {
      return new MockError(422, 'pcn.claim_period_fixed', `ใบลดหนี้จากผู้ขายต้องลดภาษีซื้อในเดือนที่ได้รับ (${h.documentDate.slice(0, 7)}) เลื่อนงวดไม่ได้`);
    }
    return undefined;
  }
  if (inputVatExpired(h.documentDate, h.vendorDocDate)) return undefined; // forfeited: no period is claimed, so none is judged
  const period = claimPeriodOf(type, h);
  if (!claimWindowOk(h.documentDate, h.vendorDocDate, period)) {
    return new MockError(422, 'pb.claim_period_out_of_range', `งวดที่ขอคืนภาษีซื้อ “${period}” ต้องไม่ก่อนเดือนที่บันทึกเอกสาร (${h.documentDate.slice(0, 7)}) และไม่เกิน 6 เดือนนับจากเดือนของใบกำกับภาษีของผู้ขาย (ม.82/3)`);
  }
  return undefined;
}

/** The command-time rules of an expense claim's lines (first violation wins): a known category, and a vendor tax invoice that is whole (four details or none), has a valid TIN and is not dated after the claim.
 *  A line WITHOUT an invoice is fine - its VAT is cost (InputVatUnclaimed), never input VAT. */
function expenseClaimProblem(st: MockState, companyId: string, body: { header: DocHeader; lines: DocLine[] }): MockError | undefined {
  for (const l of body.lines) {
    if (l.expenseCategory && !categoriesOf(st, companyId).some((c) => c.code === l.expenseCategory)) {
      return new MockError(422, 'ex.unknown_category', `รายการ “${l.description}” ใช้หมวดค่าใช้จ่าย “${l.expenseCategory}” ที่ไม่มีในระบบ`);
    }
    const v = l.vendorInvoice;
    if (!v) continue;
    const given = [v.vendorName, v.vendorTin, v.number, v.date].filter((x) => !!x?.trim()).length;
    if (given === 0) continue;
    if (given < 4) return new MockError(422, 'ex.invoice_incomplete', `รายการ “${l.description}”: ใบกำกับภาษีของผู้ขายต้องมีครบ 4 อย่าง (ชื่อผู้ขาย เลขผู้เสียภาษี เลขที่ใบกำกับ วันที่) หรือไม่ระบุเลย (ภาษีซื้อจะเป็นต้นทุน)`);
    if (!isValidTin(v.vendorTin.trim())) return new MockError(422, 'ex.invoice_tin_invalid', `รายการ “${l.description}”: เลขประจำตัวผู้เสียภาษีของผู้ขายไม่ถูกต้อง (13 หลัก ตรวจสอบหลักสุดท้าย)`);
    if (!/^\d{4}-\d{2}-\d{2}$/.test(v.date) || v.date > body.header.documentDate) {
      return new MockError(422, 'ex.invoice_after_document', `รายการ “${l.description}”: วันที่ใบกำกับภาษีของผู้ขาย (${v.date}) ต้องไม่เกินวันที่ใบเบิก (${body.header.documentDate})`);
    }
  }
  return undefined;
}
