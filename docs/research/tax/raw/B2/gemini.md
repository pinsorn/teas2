# Thai Tax & Accounting Law Specification for SME Accounting Systems — Batch 2 (As of 2026-10-14)

**Scope**: Legal and system-specification analysis of Thai Value Added Tax (`ภาษีมูลค่าเพิ่ม`) and Corporate Income Tax (`ภาษีเงินได้นิติบุคคล`) requirements applicable to Thai SMEs (both VAT-registered and non-registered companies) across rules **R-01**, **R-05**, **R-07**, **R-10**, **R-12**, and **R-20** as of **14 October 2026**.

## R-01 — Is VAT on a Tax Invoice Computed Per Line or on the Invoice Total, and How Is It Rounded to Satang? Is Per-Line Half-Away-From-Zero Acceptable?

### 1. Answer

* **Invoice-Total Computation Is the Statutory Standard (`มาตรา 86/4(5)–(6)` & `คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(5)–(6), ข้อ 9`)**:
  * Under [ประมวลรัษฎากร มาตรา 86/4(5) และ (6)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) and [คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(5), ข้อ 4(6), และข้อ 9(1)–(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html), each line item on a full tax invoice states the net value of that good or service (`มูลค่าของสินค้าหรือของบริการ` excluding VAT), and the Value Added Tax (`จำนวนภาษีมูลค่าเพิ่ม`) is computed on the **sum of the net values of all goods or services on the tax invoice (`มูลค่ารวมของสินค้าหรือของบริการทั้งหมดคูณด้วยอัตราภาษีมูลค่าเพิ่มหารด้วยหนึ่งร้อย`)**.
  * **VAT-Inclusive Pricing (`มาตรา 82/4 วรรคสอง`)**: Where a VAT registrant quotes or sells at VAT-inclusive prices (or converts an abbreviated tax invoice `ใบกำกับภาษีอย่างย่อ` into a full tax invoice), [คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(6) วรรคหนึ่ง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html) and Revenue Department rulings ([ข้อหารือ ที่ กค 0811/พ.5044](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F23993.html) and [ข้อหารือ ที่ กค 0706/พ./691](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F30745.html)) require extracting VAT from the **invoice total VAT-inclusive amount** using the statutory fraction `Total Gross Value × 7 ÷ 107` (at the 7% rate), rounding the resulting VAT to 2 decimal places (`สตางค์`), and deriving the net value of goods/services as `Total Gross Value − Rounded VAT`.

* **How VAT Is Rounded to Satang (`คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(6)(ก)–(ข)`)**:
  * Whenever computing VAT (`Net Total × 7 ÷ 100` or `Gross Total × 7 ÷ 107`) produces more than 2 decimal places, [คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(6)(ก)–(ข)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html) mandates rounding at the **3rd decimal place (`จำนวนเงินตัวที่สามหลังจุดทศนิยม`)** using standard commercial **half-away-from-zero** (`round half up` for positive tax amounts):
    * **(`ก`) 3rd decimal digit `< 5` (`มีค่าไม่ถึง 5`, i.e., `0–4`)**: Drop the 3rd and subsequent decimal digits (`ให้ปัดเศษนั้นทิ้ง`). For example, `100 × 7 ÷ 107 = 6.542...` rounds to **THB 6.54**.
    * **(`ข`) 3rd decimal digit `>= 5` (`มีค่าตั้งแต่ 5 ขึ้นไป`, i.e., `5–9`)**: Round the 2nd decimal digit (`หลักสตางค์`) up by 1 satang (`ให้ปัดเศษขึ้น`). For example, `180 × 7 ÷ 107 = 11.775...` rounds to **THB 11.78**.
  * Subsequent digits beyond the 3rd decimal place (4th, 5th, etc.) are ignored when deciding whether the 3rd digit is `< 5` or `>= 5`.

* **Is Per-Line Half-Away-From-Zero Acceptable? (`ป. 86/2542 ข้อ 4(6) วรรคสาม` & `ข้อ 10`)**:
  * **Legally Valid Document (Does Not Disqualify the Tax Invoice)**: Yes, if a seller's software computes VAT per line item (`คำนวณภาษีมูลค่าเพิ่มจากมูลค่าของสินค้าหรือของบริการแต่ละรายการ`), rounds each line's VAT half-away-from-zero at the 3rd decimal place, and sums those rounded line VAT amounts to display as the invoice VAT total, the resulting tax invoice **remains legally valid under `มาตรา 86/4`**. Under [คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 10 วรรคหนึ่ง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html), a tax invoice whose VAT differs from `Net Subtotal × 7%` **solely due to decimal rounding (`อันเนื่องมาจากการคำนวณภาษีมูลค่าเพิ่มมีเศษเป็นจุดทศนิยม`)** is still a valid full tax invoice (unlike non-rounding math errors, which completely disqualify the buyer's input tax claim under `ข้อ 10 วรรคสอง` and [ข้อหารือ ที่ กค 0811/6268](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25395.html) unless cancelled and reissued).
  * **However, Per-Line Rounding Creates an Asymmetric Tax Penalty / Input VAT Haircut**:
    * **On the Seller (`ป. 86/2542 ข้อ 4(6) วรรคสาม` & `มาตรา 82/4`)**: Even if the seller prints the sum of per-line rounded VAT on the tax invoice, `ข้อ 4(6) วรรคสาม` explicitly states that in computing its Output VAT (`ภาษีขาย`), the seller **must still compute Output VAT from the total net value of all lines (`มูลค่ารวมของสินค้าหรือของบริการทั้งหมดคูณด้วยอัตราภาษีมูลค่าเพิ่มหารด้วยหนึ่งร้อย`)** and round that total under `(ก)` and `(ข)` (while also remaining liable under [มาตรา 82/4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) for the full VAT actually shown/collected if the per-line sum is higher).
    * **On the Buyer (`ป. 86/2542 ข้อ 10(ก)–(ข)`)**: If the sum of per-line rounded VAT printed on the tax invoice differs from `Invoice Net Subtotal × 7 ÷ 100`:
      * **(`ก`) Printed VAT > `Invoice Net Subtotal × 7 ÷ 100`**: The buyer may deduct Input VAT (`ภาษีซื้อ`) **only up to `Invoice Net Subtotal × 7 ÷ 100`** (losing the extra satang caused by per-line rounding up).
      * **(`ข`) Printed VAT < `Invoice Net Subtotal × 7 ÷ 100`**: The buyer may deduct Input VAT **only up to the printed VAT amount on the invoice** (`ตามจำนวนที่ปรากฏในใบกำกับภาษี`).
  * **Practical Conclusion for Accounting Software**: Because the buyer always gets the **lesser** of per-line summed VAT and invoice-total VAT while the seller is held to the **greater**, computing and rounding VAT **once on the invoice subtotal** is the gold standard for Thai accounting software.

| VAT Calculation Method | Legal Status of Tax Invoice (`มาตรา 86/4`) | Seller Output VAT Liability (`ภาษีขาย`) | Buyer Deductible Input VAT (`ภาษีซื้อ`) |
|---|---|---|---|
| **Invoice-Total Computation + 3rd-Decimal Half-Away-From-Zero** ([ป. 86/2542 ข้อ 4(6)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html)) | Fully valid | Exact match: `round_half_up_3rd(Net_Total × 7 / 100)` | Exact match: `100%` of VAT shown on invoice |
| **Per-Line Half-Away-From-Zero where `SUM(Line_VAT) > Total_VAT`** ([ป. 86/2542 ข้อ 10(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html)) | Valid (decimal rounding exception applies) | Liable for VAT collected (`SUM(Line_VAT)`) under [มาตรา 82/4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) | Capped at lower `Total_VAT` (`Net_Total × 7 / 100`) — buyer loses excess satang |
| **Per-Line Half-Away-From-Zero where `SUM(Line_VAT) < Total_VAT`** ([ป. 86/2542 ข้อ 10(ข)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html)) | Valid (decimal rounding exception applies) | Must remit higher `Total_VAT` (`Net_Total × 7 / 100`) per [ป. 86/2542 ข้อ 4(6) วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html) | Capped at lower printed `SUM(Line_VAT)` |
| **Non-Rounding Calculation Error** ([ป. 86/2542 ข้อ 10 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html)) | Defective under `มาตรา 86/4(6)` | Liable on true tax base or amount shown | **0.00 (`ภาษีซื้อต้องห้าม` under `ม.82/5(2)`)** until cancelled & reissued |

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), `มาตรา 86/4(5)–(6)` (and [มาตรา 82/4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)), enacted by the National Legislative Assembly (`สภานิติบัญญัติแห่งชาติ`) via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, dated 3 November 1991 (`3 พฤศจิกายน พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "(6) จำนวนภาษีมูลค่าเพิ่มที่คำนวณจากมูลค่าของสินค้าหรือของบริการ โดยให้แยกออกจากมูลค่าของสินค้าหรือของบริการให้ชัดแจ้ง"

* [คำสั่งกรมสรรพากร ที่ ป. 86/2542 เรื่อง หลักเกณฑ์การจัดทำใบกำกับภาษีตามมาตรา 86/4 และมาตรา 86/5 แห่งประมวลรัษฎากร เฉพาะที่มีลักษณะเป็นแบบเต็มรูป](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3568.html), `ข้อ 4(5)`, `ข้อ 4(6)(ก)–(ข)`, `ข้อ 9(1)–(2)`, `ข้อ 10(ก)–(ข)`, issued by the Revenue Department (`กรมสรรพากร`), dated 19 July 1999 (`19 กรกฎาคม พ.ศ. 2542`), effective 19 July 1999 (`19 กรกฎาคม พ.ศ. 2542`).
  > "ทั้งนี้ ในการคำนวณภาษีขายของผู้ประกอบการจดทะเบียนนั้น จะต้องคำนวณจากมูลค่ารวมของสินค้าหรือของบริการทั้งหมดคูณด้วยอัตราภาษีมูลค่าเพิ่มหารด้วยหนึ่งร้อย"

* [ข้อหารือกรมสรรพากร ที่ กค 0811/พ.5044 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการปัดเศษในการคำนวณภาษีมูลค่าเพิ่ม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F23993.html), issued by the Revenue Department (`กรมสรรพากร`), dated 19 June 2000 (`19 มิถุนายน พ.ศ. 2543`), and [ข้อหารือกรมสรรพากร ที่ กค 0706/พ./691 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการออกใบกำกับภาษีแบบเต็มรูป](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F30745.html), dated 26 January 2006 (`26 มกราคม พ.ศ. 2549`).
  > "ให้ผู้ประกอบการจดทะเบียนคำนวณภาษีมูลค่าเพิ่มจากมูลค่ารวมของสินค้าตามใบกำกับภาษีอย่างย่อคูณด้วย 7 หารด้วย 107"

* [ข้อหารือกรมสรรพากร ที่ กค 0811/6268 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการคำนวณภาษีมูลค่าเพิ่มผิดพลาด](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25395.html), issued by the Revenue Department (`กรมสรรพากร`), dated 21 June 2001 (`21 มิถุนายน พ.ศ. 2544`).
  > "เกิดจากการคำนวณภาษีมูลค่าเพิ่มผิดพลาด อันมิใช่เนื่องจากการคำนวณภาษีมีเศษเป็นจุดทศนิยม จึงไม่เข้าลักษณะเป็นใบกำกับภาษีที่มีข้อความสมบูรณ์ครบถ้วน"

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory or regulatory amendments** to `มาตรา 86/4(5)–(6)` or `คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(6), ข้อ 9, และข้อ 10`. Under the ETDA / Revenue Department e-Tax Invoice XML validation rules (`ขมธอ. 3-2560`), header-level tax total validation allows a minor tolerance when line-level tax amounts are transmitted, but the underlying tax deductibility rules of `ป. 86/2542 ข้อ 4(6)` and `ข้อ 10` remain unchanged as of 2026-10-14.

### 4. Software implications

* **Default to Header-Level (Invoice Subtotal) VAT Computation**:
  * On outbound sales (`ใบกำกับภาษี`), compute each line's net amount `line_net = round_3rd_half_up(qty * unit_price - line_discount)`.
  * Sum `invoice_net_subtotal = SUM(line_net)` across all taxable lines sharing the same VAT rate (`7%`), and compute `invoice_vat = round_3rd_half_up(invoice_net_subtotal * vat_rate / 100)`.
  * For VAT-inclusive mode (`ราคาที่รวมภาษีมูลค่าเพิ่มแล้ว`), compute `invoice_gross_total = SUM(line_gross)`, then `invoice_vat = round_3rd_half_up(invoice_gross_total * 7 / 107)`, and `invoice_net_subtotal = invoice_gross_total - invoice_vat`.
* **Exact 3rd-Decimal Rounding Function (`ป. 86/2542 ข้อ 4(6)(ก)–(ข)`)**:
  * Do **not** use IEEE-754 binary floating-point (`float`/`double`) or banker's rounding (`ROUND_HALF_EVEN`).
  * Implement exact fixed-point `Decimal` arithmetic: truncate/inspect at the 3rd decimal place (`floor(abs(x) * 1000) % 10`): if `>= 5`, add `0.01` to `floor(abs(x) * 100) / 100`; if `< 5`, keep `floor(abs(x) * 100) / 100`.
* **GL Line Allocation vs. Invoice Header**:
  * If individual line items on a single invoice map to different general ledger revenue or expense accounts and require per-line VAT allocation in sub-ledgers, allocate `line_vat = round_3rd_half_up(line_net * 7 / 100)` and automatically apply any $\pm 0.01\text{–}0.05$ THB rounding residual to the largest line (or a rounding adjustment line) so that `SUM(line_vat) == invoice_vat`.
* **Accounts Payable (Incoming Vendor Invoice) Validation (`ป. 86/2542 ข้อ 10`)**:
  * When recording a supplier's tax invoice, allow the user to override the system-calculated `expected_vat = round_3rd_half_up(vendor_net_subtotal * 7 / 100)` with the `printed_vat` shown on the vendor's invoice.
  * If `abs(printed_vat - expected_vat) <= 0.01 * line_count` (attributable to per-line rounding):
    * If `printed_vat < expected_vat`, cap claimable `ภาษีซื้อ` at `printed_vat` (`ข้อ 10(ข)`).
    * If `printed_vat > expected_vat`, warn the user that under `ป. 86/2542 ข้อ 10(ก)` only `expected_vat` is strictly claimable as `ภาษีซื้อ`, and post the excess satang (`printed_vat - expected_vat`) to non-deductible VAT / expense.
  * If `abs(printed_vat - expected_vat)` exceeds plausible per-line decimal rounding, flag the invoice as a **non-rounding calculation error (`ข้อ 10 วรรคสอง`)** and block claiming Input VAT until a replacement tax invoice is obtained.

### 5. Confidence

* **High**. Verified directly from the text of `มาตรา 86/4(5)–(6)` and `คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(5), ข้อ 4(6), ข้อ 9, และข้อ 10`, plus `ข้อหารือ กค 0811/พ.5044`, `กค 0811/6268`, and `กค 0706/พ./691`.

### 6. Open points

* When a single tax invoice contains multiple lines with **unit prices carrying 3 or 4 decimal places** (e.g., fuel, electricity, plastic pellets, or electronic components billed at THB `1.2345` per unit), `คำสั่งกรมสรรพากร ที่ ป. 86/2542 ข้อ 4(5)` does not explicitly specify whether each line's net value (`มูลค่าของสินค้า`) must be rounded to 2 decimal places before summing `invoice_net_subtotal` or summed at 4 decimal places and rounded once. In practice, rounding each displayed line's `มูลค่าสินค้า` to 2 decimal places (`สตางค์`) so the printed column visibly sums to the printed subtotal avoids audit friction.

## R-05 — Input VAT: Claim Window and Month, Vendor Not VAT-Registered, Forbidden Input VAT (ม.82/5) and Its Treatment as Cost, Documents That Qualify

### 1. Answer

* **Claim Month and 6-Month Claim Window (`มาตรา 82/3 วรรคหนึ่ง และวรรคสี่`, `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) ข้อ 1–2`)**:
  * **Default Claim Month**: Under [ประมวลรัษฎากร มาตรา 82/3 วรรคหนึ่ง และวรรคสี่](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), input tax (`ภาษีซื้อ`) is deducted from output tax (`ภาษีขาย`) in the **tax month in which the tax invoice was issued (`เดือนภาษีที่ออกใบกำกับภาษี`)**, subject to three statutory timing exceptions where the claim month is determined by receipt or payment:
    1. **Credit Notes (`ใบลดหนี้`) and Debit Notes (`ใบเพิ่มหนี้`)**: Included in Input VAT in the **tax month the buyer actually receives** the CN/DN ([มาตรา 82/9](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 82/10](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [คำสั่งกรมสรรพากร ที่ ป. 80/2542 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3574.html)).
    2. **Reverse-Charge VAT (`ภ.พ.36`) and Import VAT (`ใบเสร็จรับเงินของกรมศุลกากร`)**: Claimed in the **tax month the official receipt is issued by the Revenue Department / Customs Department** ([คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html)).
  * **Late Claim Window on `ภ.พ.30` (`ไม่เกิน 6 เดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี`)**: If a registrant does not deduct a tax invoice in its month of issuance because of trade practice, force majeure, or receiving the tax invoice after that tax month ([ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) ข้อ 1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3417.html)), then under [มาตรา 82/3 วรรคสี่](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) and [ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) ข้อ 2](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3417.html) (as amended by [ฉบับที่ 76](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3386.html), effective 1 May 1998), the registrant has the right to deduct that input tax in a subsequent tax month's `ภ.พ.30` return **for up to 6 months counting from the month following the month in which the tax invoice was issued (`ไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี`)**.
  * **Mandatory Endorsement When Claimed in a Later Month**: Under [ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) ข้อ 2 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3417.html) and [ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 8](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3374.html), whenever a tax invoice is claimed in a tax month after its issue month, the registrant **must** state on that tax invoice the legend `"ถือเป็นภาษีซื้อในเดือนภาษี ..."` (specifying the month/year claimed).
  * **3-Year Refund Fallback After the `ภ.พ.30` Window (`มาตรา 82/3 วรรคสี่` & `มาตรา 84/1(2)`)**: If the 6-month `ภ.พ.30` window has expired, the registrant can no longer include the invoice in a current month's `ภ.พ.30`, but may still claim a tax refund (`แบบ ค.10`) or amend the original month's return within **3 years from the date the tax invoice was issued** under [มาตรา 84/1(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html).

* **Vendor Not VAT-Registered (`ผู้ขายมิใช่ผู้ประกอบการจดทะเบียน`)**:
  * **Normal Case**: A non-VAT vendor is prohibited from charging VAT or issuing a tax invoice ([มาตรา 86/13](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html)) and issues only a commercial receipt (`ใบเสร็จรับเงิน`) or delivery note (`ใบส่งของ`). No input VAT arises; **100% of the purchase price** is recorded directly as cost of goods sold, expense, or asset cost for Corporate Income Tax (CIT).
  * **Unauthorized Tax Invoice Issued by Non-VAT Vendor (`มาตรา 82/5(5)`)**: If a non-VAT vendor (or a gross-turnover registrant under `มาตรา 82/16`, or a foreign VES registrant under `มาตรา 86/1(1/1)`) unlawfully issues a document labeled `"ใบกำกับภาษี"`, the VAT shown on it is **strictly forbidden as Input VAT under [มาตรา 82/5(5)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)**, AND is **also disallowed as a CIT expense under [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html)** (unless the buyer can prove damages or recover the sum from the vendor).

* **Forbidden Input VAT (`ภาษีซื้อต้องห้าม` — [มาตรา 82/5(1)–(6)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)) and Its Treatment as Cost / Expense in Corporate Income Tax ([มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) & [พระราชกฤษฎีกา (ฉบับที่ 243) พ.ศ. 2534](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2380.html))**:
  * Crucial rule: **Not all forbidden Input VAT (`ภาษีซื้อต้องห้าม`) can be expensed or capitalized for Corporate Income Tax!** Under [ประมวลรัษฎากร มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), Input VAT of a VAT registrant is **prohibited as a CIT deductible expense (`รายจ่ายต้องห้าม`)**, **EXCEPT** for specific categories expressly carved out in `มาตรา 65 ตรี (6 ทวิ)` and [พระราชกฤษฎีกา (ฉบับที่ 243) พ.ศ. 2534 มาตรา 3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2380.html):

| Category of Forbidden Input VAT (`มาตรา 82/5`) | Allowed as Input VAT in `ภ.พ.30`? | Deductible as Cost / Expense in Corporate Income Tax (`ภ.ง.ด.50`)? | Legal Authority for CIT Cost Treatment |
|---|---|---|---|
| **1. `มาตรา 82/5(1)` — Missing tax invoice** or inability to produce the tax invoice (absent force majeure under [ฉบับที่ 17 ข้อ 2](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3409.html)) | **No** | **No — Non-deductible (`รายจ่ายต้องห้าม`)** | Barred by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) |
| **2. `มาตรา 82/5(2)` — Tax invoice has incorrect or incomplete essential elements** under `มาตรา 86/4` (not excused under [ฉบับที่ 17 ข้อ 3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3409.html)) | **No** | **No — Non-deductible (`รายจ่ายต้องห้าม`)** | Barred by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) |
| **3. `มาตรา 82/5(3)` — Input VAT not directly related to the registrant's business** (`ไม่เกี่ยวข้องโดยตรงกับการประกอบกิจการ`) | **No** | **No — Non-deductible (`รายจ่ายต้องห้าม`)** | Barred by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) & `มาตรา 65 ตรี (13)` |
| **4. `มาตรา 82/5(4)` — Entertainment expenses (`ค่ารับรอง` / `ค่าบริการแต่มีลักษณะทำนองเดียวกับค่ารับรอง`)** per [ประกาศอธิบดีฯ VAT (ฉบับที่ 17) ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3409.html) | **No** | **Yes — Deductible as Entertainment Expense (`ค่ารับรอง`)**, included in the 0.3% of gross revenue / THB 10M cap under `มาตรา 65 ตรี (4)` | Expressly permitted by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) |
| **5. `มาตรา 82/5(5)` — Tax invoice issued by a person without authority** under `หมวด 4` (e.g., non-VAT vendor, fake/shell issuer) | **No** | **No — Non-deductible (`รายจ่ายต้องห้าม`)** | Barred by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) |
| **6. `มาตรา 82/5(6)` — Input VAT prohibited by Director-General under [ประกาศอธิบดีฯ VAT (ฉบับที่ 42) ข้อ 2(1)–(12)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3398.html)**:<br>• `(1)` Passenger cars (`รถยนต์นั่ง`) & buses with **$\le 10$ seats** (purchase, hire-purchase, lease, repair, insurance, fuel, parts — except for car-sales/car-rental/insurance businesses)<br>• `(2)` Abbreviated tax invoices (`ใบกำกับภาษีอย่างย่อ` per `ม.86/6`, `86/7`)<br>• `(3)` Assets/expenses used in **VAT-exempt business (`กิจการประเภทที่ไม่ต้องเสียภาษีมูลค่าเพิ่ม`)**<br>• `(4)` Construction of buildings sold/leased for VAT-exempt use within 3 years<br>• `(5)–(7), (10), (12)` Technical form defects (missing `"เอกสารออกเป็นชุด"`, rubber-stamped `"สำเนาใบกำกับภาษี"`, buyer TIN/address handwritten/altered without initialing, missing branch code)<br>• `(8)–(9)` Non-recoverable portion of **apportioned Input VAT (`การเฉลี่ยภาษีซื้อ` under `มาตรา 82/6`)**<br>• `(11)` Goods/services exempted from VAT | **No** | **Yes — Deductible as Expense or Capitalized into Asset Cost** (provided the underlying expense itself is not barred by another clause of `มาตรา 65 ตรี`, e.g., passenger car cost cap of THB 1M under `ม.65 ทวิ (10)`) | Expressly permitted by [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) and [พระราชกฤษฎีกา (ฉบับที่ 243) พ.ศ. 2534 มาตรา 3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2380.html) |

* **Documents That Qualify to Claim Input VAT (`มาตรา 77/1(22)` & `มาตรา 86/14`)**:
  * Under [ประมวลรัษฎากร มาตรา 77/1(22)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), [มาตรา 82/3 วรรคสี่](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), and [มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), **only** the following documents qualify as a valid tax invoice (`ใบกำกับภาษี`) for claiming Input VAT in `ภ.พ.30`:
    1. **Original Full Tax Invoice (`ใบกำกับภาษีแบบเต็มรูป`)** under [มาตรา 86/4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) (or specific tax invoice under `มาตรา 86/5`, including valid e-Tax Invoices under `มาตรา 3 โสฬส`).
    2. **Original Debit Note (`ใบเพิ่มหนี้`)** under [มาตรา 86/9](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) and **Original Credit Note (`ใบลดหนี้`)** under [มาตรา 86/10](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) (which reduces Input VAT).
    3. **Substitute Tax Invoice (`ใบแทนใบกำกับภาษี`, `ใบแทนใบเพิ่มหนี้`, `ใบแทนใบลดหนี้`)** duly issued under [มาตรา 86/12](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) when the original was lost or destroyed, or a **photocopy (`ภาพถ่าย`) certified by the Revenue Department** when the original was destroyed by force majeure (`เหตุสุดวิสัย` such as fire or flood) under [ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 17) ข้อ 2](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3409.html).
    4. **Official Receipts Deemed to Be Tax Invoices under [มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html)**:
       * Official receipt of the **Revenue Department (`ใบเสร็จรับเงินของกรมสรรพากร`)** for reverse-charge VAT remitted via `ภ.พ.36` (`มาตรา 83/6` or `83/7`);
       * Official receipt of the **Customs Department (`ใบเสร็จรับเงินของกรมศุลกากร`)** or **Excise Department (`ใบเสร็จรับเงินของกรมสรรพสามิต`)** collecting import VAT for the Revenue Department (`มาตรา 83/10(1)–(2)`);
       * Official receipt issued by a government ministry/department selling confiscated goods or conducting an auction (`มาตรา 83/5`).
  * *Documents That Do NOT Qualify*: Abbreviated tax invoices (`ใบกำกับภาษีอย่างย่อ` under `มาตรา 86/6` — barred by `ฉบับที่ 42 ข้อ 2(2)`), plain commercial receipts (`ใบเสร็จรับเงิน`), billing notes/invoices (`ใบแจ้งหนี้`), uncertified photocopies, or foreign VAT/GST invoices.

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), `มาตรา 77/1(18)`, `มาตรา 77/1(22)`, [มาตรา 82/3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 82/5(1)–(6)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 82/6](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 84/1(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), [มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), and [มาตรา 65 ตรี (6 ทวิ)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), enacted via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, dated 3 November 1991 (`3 พฤศจิกายน พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "ภาษีซื้อตาม (4) และภาษีซื้อที่ต้องห้ามนำมาหักในการคำนวณภาษีตาม (6) รัฐมนตรีมีอำนาจออกกฎกระทรวงกำหนดให้นำไปหักในการคำนวณกำไรสุทธิ"

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไข กรณีไม่นำภาษีซื้อไปหักในการคำนวณภาษีในเดือนภาษี เพราะมีเหตุจำเป็นตามมาตรา 82/3 วรรคสี่ แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3417.html), `ข้อ 1`, `ข้อ 2`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 25 December 1991 (`25 ธันวาคม พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`), as amended by [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 76)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3386.html), dated 1 April 1998 (`1 เมษายน พ.ศ. 2541`), effective 1 May 1998 (`1 พฤษภาคม พ.ศ. 2541`).
  > "แต่ต้องไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี"

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 17) เรื่อง กำหนดหลักเกณฑ์และเงื่อนไขเกี่ยวกับภาษีซื้อที่ไม่ให้นำไปหักในการคำนวณภาษีตามมาตรา 82/5(1)(2)(3) และ (4) แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3409.html), `ข้อ 2`, `ข้อ 3`, `ข้อ 4`, `ข้อ 5`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 27 December 1991 (`27 ธันวาคม พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "ภาษีซื้อที่เกิดจากรายจ่ายเพื่อการรับรองหรือเพื่อการบริการอันมีลักษณะทำนองเดียวกันตามมาตรา 82/5(4)"

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 42) เรื่อง การกำหนดภาษีซื้อที่ไม่ให้นำไปหักในการคำนวณภาษีมูลค่าเพิ่ม ตามมาตรา 82/5(6) แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3398.html), `ข้อ 2(1)–(12)`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 29 December 1992 (`29 ธันวาคม พ.ศ. 2535`), effective 1 January 1993 (`1 มกราคม พ.ศ. 2536`) (consolidated with amendments through `ฉบับที่ 244`, `ฉบับที่ 250`, and `ฉบับที่ 252`).
  > "ภาษีซื้อที่เกิดจากการซื้อ เช่าซื้อ เช่า หรือรับโอนรถยนต์นั่งและรถยนต์โดยสารที่มีที่นั่งไม่เกิน 10 คน"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยภาษีซื้อที่ให้ถือเป็นรายจ่ายในการคำนวณกำไรสุทธิ (ฉบับที่ 243) พ.ศ. 2534](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2380.html), `มาตรา 3(1)–(2)`, issued under `มาตรา 65 ตรี (6 ทวิ)`, given on 25 December 1991 (`25 ธันวาคม พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "(1) ภาษีซื้อต้องห้ามตามมาตรา 82/5(6) แห่งประมวลรัษฎากร"

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3374.html), `ข้อ 8`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 29 April 1999 (`29 เมษายน พ.ศ. 2542`), effective 1 May 1999 (`1 พฤษภาคม พ.ศ. 2542`).
  > "โดยจะต้องระบุข้อความว่า ถือเป็นภาษีซื้อในเดือนภาษี... ไว้ในใบกำกับภาษีดังกล่าวด้วย"

### 3. Amendments

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 244)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3398.html) (dated 12 April 2022, effective for tax invoices issued from 1 April 2022), **(ฉบับที่ 250)** (dated 6 January 2023), and **(ฉบับที่ 252)** (dated 23 May 2023): Amended `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 42) ข้อ 2(1)` to clarify that the passenger car (`รถยนต์นั่งไม่เกิน 10 ที่นั่ง`) input-tax prohibition does **not** apply to VAT registrants in the business of selling passenger cars, renting out passenger cars, or non-life insurance companies repairing insured passenger cars (expanding and clarifying the trade-inventory/fleet exceptions). None of these amendments altered the general SME rules for passenger cars, the 6-month claim window, or the CIT deductibility boundary between `มาตรา 82/5(1)–(3),(5)` and `มาตรา 82/5(4),(6)`.

### 4. Software implications

* **Four-State VAT Classification on Accounts Payable / Expenses**:
  * Do **not** model purchase VAT as a simple binary (`Claimable` vs. `Unclaimable`). The system must enforce **four distinct tax treatments**:
    1. `CLAIMABLE_INPUT_VAT` (`ภาษีซื้อเครดิตได้`): Posts VAT to `Input VAT Receivable (ภาษีซื้อ)` and includes it in `รายงานภาษีซื้อ` and `ภ.พ.30 Line 7`.
    2. `DEFERRED_INPUT_VAT` (`ภาษีซื้อยังไม่ถึงกำหนด` — e.g., unpaid service invoice where vendor issued a billing note, or tax invoice received but deferred to a later month): Posts to `Unclaimed / Deferred Input VAT (ภาษีซื้อรอขอคืน)` until marked claimed in a specific `vat_claim_month`.
    3. `FORBIDDEN_VAT_DEDUCTIBLE_COST` (`ภาษีซื้อต้องห้ามแต่ถือเป็นรายจ่าย/ต้นทุนได้` — `มาตรา 82/5(4)` entertainment & `มาตรา 82/5(6)` / `ฉบับที่ 42` such as passenger cars $\le 10$ seats, abbreviated tax invoices `ใบกำกับภาษีอย่างย่อ`, VAT-exempt business inputs): Automatically merges the 7% VAT into the expense line or fixed-asset cost (or posts to a CIT-deductible `Non-Creditable VAT Expense` account) and **excludes** it from `รายงานภาษีซื้อ` (except when apportioned under `มาตรา 82/6`).
    4. `FORBIDDEN_VAT_NON_DEDUCTIBLE_CIT` (`ภาษีซื้อต้องห้ามและเป็นรายจ่ายต้องห้าม` — `มาตรา 82/5(1), (2), (3), (5)` such as lost tax invoice, defective buyer name/address, personal/non-business expense, or unauthorized issuer): Excludes from `รายงานภาษีซื้อ` AND posts the VAT to a dedicated `Non-Deductible Tax Expense (ภาษีซื้อต้องห้าม-บวกกลับภ.ง.ด.50)` account that automatically adds back on the annual Corporate Income Tax return (`ภ.ง.ด.50`).
* **Claim-Month Window & Endorsement Enforcement (`ฉบับที่ 4 ข้อ 2` & `ฉบับที่ 89 ข้อ 8`)**:
  * Separate `document_date` (`วันที่ในใบกำกับภาษี`) from `vat_claim_period` (`เดือนภาษีที่นำมาหัก`).
  * If `vat_claim_period > month(document_date)`:
    * Validate that `vat_claim_period` does not exceed the 6-month statutory window (`month(document_date) + 6` under the literal text of `ฉบับที่ 4 ข้อ 2`, with an optional conservative toggle at `month(document_date) + 5`, i.e., 6 tax months inclusive of the issue month).
    * Automatically stamp/print `"ถือเป็นภาษีซื้อในเดือนภาษี [MM/YYYY]"` on the stored digital attachment/voucher (`ฉบับที่ 89 ข้อ 8`).
  * For Purchase CN/DN (`ใบลดหนี้/ใบเพิ่มหนี้`), lock `vat_claim_period = month(received_date)` (`เดือนภาษีที่ได้รับ`).
  * For `ภ.พ.36` and Customs import entries, lock `vat_claim_period >= month(official_receipt_date)`.

### 5. Confidence

* **High**. Verified directly against `มาตรา 65 ตรี (6 ทวิ)`, `มาตรา 77/1(22)`, `มาตรา 82/3`, `มาตรา 82/5`, `มาตรา 86/14`, `พระราชกฤษฎีกา (ฉบับที่ 243) พ.ศ. 2534`, and `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4), (ฉบับที่ 17), (ฉบับที่ 42), และ (ฉบับที่ 89)`.

### 6. Open points

* **Counting "6 Months" in `มาตรา 82/3 วรรคสี่` vs. `ประกาศอธิบดีฯ (ฉบับที่ 4) ข้อ 2`**: There is a well-known textual tension between the statute (`มาตรา 82/3 วรรคสี่`, enacted by `พ.ร.บ.แก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 34) พ.ศ. 2541`, which states `"แต่ต้องไม่เกินสามปีนับแต่วันที่ออกใบกำกับภาษี"` while delegating the `ภ.พ.30` carry-over rules to the Director-General) and `ประกาศอธิบดีฯ (ฉบับที่ 4) ข้อ 2` (as amended by `ฉบับที่ 76`), which reads `"แต่ต้องไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี"` (not exceeding 6 months counting from the month *following* the month of issuance, which mathematically spans $M+1$ through $M+6$), whereas the Revenue Department's general website guidance and e-Filing validation frequently interpret the window as **6 tax months inclusive of the month of issuance** ($M$ through $M+5$, e.g., a January invoice claimed no later than June). To protect SMEs from e-Filing rejection, the software should **hard-warn at $M+5$ (6 months inclusive of the issue month)** while allowing an override for $M+6$ with an explicit audit warning.

## R-07 — Reverse Charge ม.83/6: When VAT on Imported Services Is Due, ภ.พ.36 Filing, Whether and in Which Month It Is Claimable as Input VAT in ภ.พ.30

### 1. Answer

* **When Reverse-Charge VAT under `มาตรา 83/6` Is Triggered and Due**:
  * **Scope of `มาตรา 83/6` ([ประมวลรัษฎากร มาตรา 83/6](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html))**: Reverse-charge VAT (`การนำส่งเงินภาษีมูลค่าเพิ่มตามแบบ ภ.พ.36`) applies when a payer in Thailand pays for goods or services to an overseas/non-registered provider in three statutory situations:
    1. **Temporary Foreign Operator in Thailand (`มาตรา 83/6(1)`)**: Payment for goods or services to a business residing outside Thailand (`ผู้ประกอบการที่อยู่นอกราชอาณาจักร`) that temporarily enters Thailand to sell goods or provide services without registering for temporary VAT under `มาตรา 85/3`.
    2. **Foreign Services Used in Thailand (`มาตรา 83/6(2)`, read with [มาตรา 77/2 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) and [มาตรา 82/13](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html))**: Payment for a service performed in a foreign country (`ได้ให้บริการในต่างประเทศ`) and **used in Thailand (`และได้มีการใช้บริการนั้นในราชอาณาจักร`)**, bifurcated since 1 September 2021 (`พ.ร.บ.แก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564`) into two sub-rules based on whether the service is an **electronic service (`บริการทางอิเล็กทรอนิกส์`)**:
       * **(`ก`) Foreign Electronic Services (`บริการทางอิเล็กทรอนิกส์` per `มาตรา 77/1(10/1)`)**: Reverse charge (`ภ.พ.36`) applies **ONLY when the recipient in Thailand is a VAT registrant (`เฉพาะการให้บริการแก่ผู้ใช้ซึ่งเป็นผู้ประกอบการจดทะเบียน`)**!
         * *What if the Thai SME is NOT VAT-registered?* If a non-VAT Thai SME (or individual) buys foreign electronic services (e.g., cloud hosting, SaaS, online ads, streaming), the non-VAT Thai SME **does NOT file `ภ.พ.36`**. Instead, under [มาตรา 82/13 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), the foreign e-service provider or electronic platform (if its Thai B2C revenue exceeds THB 1.8 million/year) is required to register for VAT for Electronic Services (VES) and charge 7% VAT directly on the invoice (without issuing a Thai tax invoice per `มาตรา 86/1(1/1)`).
       * **(`ข`) Foreign Non-Electronic Services (`บริการอื่นนอกจากบริการทางอิเล็กทรอนิกส์`)**: Reverse charge (`ภ.พ.36`) applies to **EVERY payer in Thailand (`การให้บริการแก่ผู้ใช้ทุกราย`)**—meaning **both VAT-registered companies AND non-VAT-registered SMEs** must file `ภ.พ.36` and remit 7% VAT whenever paying a foreign vendor for non-electronic services used in Thailand (e.g., overseas consulting, architectural/engineering design, legal/financial advisory, offline software customization, royalty/franchise fees not delivered as automated e-services, or machinery repair advice).
    3. **Transfer of 0%-Rated Goods/Services to Exempt Person (`มาตรา 83/6(3)`)**: Transferee receiving goods or services that were previously zero-rated under `มาตรา 80/1(4)` (UN/embassy/international organization).
  * **Tax Point (`เมื่อความรับผิดเกิดขึ้น` — [มาตรา 78/1(3)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) & [คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html))**:
    * Liability arises **when full or partial payment of the service fee is made (`เมื่อได้มีการชำระราคาค่าบริการทั้งหมดหรือบางส่วน`)**, proportional to the amount paid. Merely receiving an invoice from the foreign supplier or accruing the expense in the general ledger does **not** trigger `ภ.พ.36`; only actual payment (cash, wire transfer, credit card charge, or offsetting intercompany accounts) triggers the obligation.
  * **Tax Base & Withholding Tax Interaction ([คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html))**:
    * The VAT base is the **full gross service fee before deducting cross-border Withholding Tax (`ภาษีเงินได้หัก ณ ที่จ่ายตามมาตรา 70`)**.
    * If the Thai payer agrees to absorb Withholding Tax on behalf of the foreign vendor (`ออกภาษีเงินได้หัก ณ ที่จ่ายแทน`), the absorbed WHT amount is treated as an additional benefit (`ประโยชน์อื่นใดอันอาจคิดคำนวณได้เป็นเงิน`) and **must be added to the service fee** to form the VAT base for `ภ.พ.36`.
    * Foreign currency payments are converted to Thai Baht using the exchange rate under [มาตรา 79/4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) and `ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 131)` (the commercial bank selling rate on the date of payment if actually converted, or the Bank of Thailand daily reference buying rate on the payment date if paid from a foreign currency account without conversion).

* **`ภ.พ.36` Filing Deadline (`มาตรา 83/6 วรรคสอง` ประกอบ `มาตรา 83/5 วรรคสอง` และ `มาตรา 52`, `ป. 104/2544 ข้อ 3`)**:
  * **Statutory Paper Filing Deadline**: The payer must file `แบบ ภ.พ.36` and remit the 7% VAT **within 7 days from the last day of the calendar month in which the payment was made to the foreign vendor (`ภายในเจ็ดวันนับแต่วันสิ้นเดือนของเดือนที่จ่ายเงินให้แก่ผู้ประกอบการที่อยู่นอกราชอาณาจักร`)**—i.e., by the **7th of the following month** (if the 7th falls on a weekend or official holiday, extended to the next business day under `มาตรา 3 อัฏฐ`).
  * **Online e-Filing Deadline Extension**: When filed and paid electronically via the Revenue Department's internet portal (`RD e-Filing`), the deadline is extended by 8 days to the **15th of the following month** under the Ministry of Finance's e-Filing extension notification ([ประกาศกระทรวงการคลัง เรื่อง การขยายกำหนดเวลาการยื่นแบบแสดงรายการและชำระภาษีผ่านระบบเครือข่ายอินเทอร์เน็ต](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F46202.html)).

* **Whether and in Which Month `ภ.พ.36` VAT Is Claimable as Input VAT in `ภ.พ.30`**:
  * **Who May Claim It**:
    * **VAT-Registered SME (`ผู้ประกอบการจดทะเบียนตามมาตรา 82/3`)**: **Yes, fully claimable as Input VAT (`ภาษีซื้อ`)** under [มาตรา 77/1(18)(ค)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) and [มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), provided the imported service is directly used in its VAT-taxable business and is not a forbidden input tax under `มาตรา 82/5` (if used in a mixed VAT/non-VAT business, it must be apportioned under `มาตรา 82/6`).
    * **Non-VAT-Registered SME (`ผู้มิใช่ผู้ประกอบการจดทะเบียน`)**: **Not claimable as Input VAT** (since a non-VAT SME does not file `ภ.พ.30`). Instead, the 7% VAT remitted via `ภ.พ.36` is treated as part of the **cost of the service or deductible business expense** for Corporate Income Tax (`ภ.ง.ด.50`) because `มาตรา 65 ตรี (6 ทวิ)` only bars VAT paid by a *VAT registrant*.
  * **Exact Month Claimable in `ภ.พ.30` ([มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), [คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html), & [ข้อหารือ ที่ กค 0706(กม.07)/พ./868](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25561.html))**:
    * Under [มาตรา 86/14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), the **official receipt issued by the Revenue Department (`ใบเสร็จรับเงินของกรมสรรพากร`)** upon payment of `ภ.พ.36` is the legal tax invoice (`ใบกำกับภาษี`), and its issuance date is the tax invoice date.
    * Therefore, under [คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html) and [ข้อหารือ ที่ กค 0706(กม.07)/พ./868](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25561.html), the VAT is claimable as Input VAT in `ภ.พ.30` **in the tax month in which `ภ.พ.36` is actually filed and the Revenue Department issues the official receipt (`ในเดือนภาษีที่มีการยื่นแบบนำส่งภาษีมูลค่าเพิ่ม (ภ.พ.36) และได้รับใบเสร็จรับเงินของกรมสรรพากร`)**—**NOT** the month the foreign supplier was paid if `ภ.พ.36` is remitted in the following month!
    * *Concrete Example*: If a VAT-registered SME pays a foreign supplier on **20 October 2026**, and files/pays `ภ.พ.36` on **7 November 2026** (or 15 November 2026 via e-Filing), the Revenue Department receipt is dated **November 2026**. The company **cannot** claim that Input VAT in its October 2026 `ภ.พ.30`; it must claim it in its **November 2026 `ภ.พ.30`** (or in any subsequent month within the 6-month window under `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4)`). Conversely, if the company files and pays `ภ.พ.36` early on **30 October 2026** so that the Revenue Department receipt is dated in October 2026, it may claim the Input VAT in the **October 2026 `ภ.พ.30`**.

| Service Type & Thai Buyer Status | Must Thai Buyer File `ภ.พ.36` (`มาตรา 83/6`)? | When Is `ภ.พ.36` Due? | Claimable as Input VAT in `ภ.พ.30`? | Which Month's `ภ.พ.30` Can Claim It? |
|---|---|---|---|---|
| **Foreign Electronic Service** (`บริการทางอิเล็กทรอนิกส์`) bought by **VAT-Registered SME** | **Yes** ([มาตรา 83/6(2)(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html)) | 7th of month following payment (15th via e-Filing) | **Yes** (`มาตรา 86/14`) | Month shown on the **RD official receipt (`ใบเสร็จรับเงินของกรมสรรพากร`)** when `ภ.พ.36` is paid ([ป. 104/2544 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html)) |
| **Foreign Electronic Service** bought by **Non-VAT SME** | **No** (Foreign vendor/platform collects 7% VES directly under [มาตรา 82/13 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)) | N/A | **No** (Not VAT-registered; 7% VES charged by vendor is expensed in CIT) | N/A |
| **Foreign Non-Electronic Service** (`บริการอื่นฯ`) bought by **VAT-Registered SME** | **Yes** ([มาตรา 83/6(2)(ข)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html)) | 7th of month following payment (15th via e-Filing) | **Yes** (`มาตรา 86/14`) | Month shown on the **RD official receipt** when `ภ.พ.36` is paid ([ป. 104/2544 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html)) |
| **Foreign Non-Electronic Service** bought by **Non-VAT SME** | **Yes** ([มาตรา 83/6(2)(ข)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html)) | 7th of month following payment (15th via e-Filing) | **No** (Remitted `ภ.พ.36` VAT is expensed/capitalized as cost in CIT) | N/A |

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), `มาตรา 77/1(10/1)`, `มาตรา 77/1(18)(ค)`, `มาตรา 77/1(22)(ค)`, `มาตรา 77/2 วรรคสาม`, `มาตรา 78/1(3)`, [มาตรา 82/13](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 83/5 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), [มาตรา 83/6(1)–(3)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), and [มาตรา 86/14(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), enacted via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`), as amended by `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564`, dated 9 February 2021 (`9 กุมภาพันธ์ พ.ศ. 2564`), published 10 February 2021, effective for VAT from 1 September 2021 (`1 กันยายน พ.ศ. 2564`).
  > "(ก) เฉพาะการให้บริการแก่ผู้ใช้ซึ่งเป็นผู้ประกอบการจดทะเบียน ถ้าเป็นการให้บริการทางอิเล็กทรอนิกส์"

* [คำสั่งกรมสรรพากร ที่ ป. 104/2544 เรื่อง การเสียภาษีมูลค่าเพิ่ม กรณีการให้บริการที่กระทำในต่างประเทศและได้มีการใช้บริการนั้นในราชอาณาจักรตามมาตรา 77/2 วรรคสาม แห่งประมวลรัษฎากร และกรณีการให้บริการที่กระทำในราชอาณาจักรและได้มีการใช้บริการนั้นในต่างประเทศตามมาตรา 80/1(2) แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3549.html), `ข้อ 1`, `ข้อ 2`, `ข้อ 3`, `ข้อ 4`, `ข้อ 5`, issued by the Revenue Department (`กรมสรรพากร`), dated 7 February 2001 (`7 กุมภาพันธ์ พ.ศ. 2544`), effective 7 February 2001 (`7 กุมภาพันธ์ พ.ศ. 2544`) (as amended by `คำสั่งกรมสรรพากร ที่ ป. 116/2545`).
  > "ย่อมถือเป็นภาษีซื้อของผู้ประกอบการจดทะเบียนซึ่งเป็นผู้จ่ายเงินค่าบริการในเดือนภาษีที่มีการยื่นแบบนำส่งภาษีมูลค่าเพิ่ม (ภ.พ.36) และได้รับใบเสร็จรับเงินของกรมสรรพากร"

* [ข้อหารือกรมสรรพากร ที่ กค 0706(กม.07)/พ./868 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการเฉลี่ยภาษีซื้อและการนำใบเสร็จรับเงินของกรมสรรพากรมาหักเป็นภาษีซื้อ](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25561.html), issued by the Revenue Department (`กรมสรรพากร`), dated 13 October 2004 (`13 ตุลาคม พ.ศ. 2547`).
  > "ใบเสร็จรับเงินที่กรมสรรพากรออกให้สำหรับการนำส่งภาษีมูลค่าเพิ่มตามแบบ ภ.พ.36 ถือเป็นใบกำกับภาษี"

* [ข้อหารือกรมสรรพากร ที่ กค 0811/5015 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการนำส่งภาษีมูลค่าเพิ่มตามมาตรา 83/6 แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25024.html), issued by the Revenue Department (`กรมสรรพากร`), dated 4 June 2002 (`4 มิถุนายน พ.ศ. 2545`).
  > "แม้ผู้จ่ายจะเป็นผู้ได้รับยกเว้นภาษีมูลค่าเพิ่ม ก็ยังคงมีหน้าที่ต้องนำส่งเงินภาษีมูลค่าเพิ่มที่ผู้ประกอบการมีหน้าที่เสียตามมาตรา 83/6"

### 3. Amendments

* **พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564** (published 10 February 2021, VAT rules effective **1 September 2021 / `1 กันยายน พ.ศ. 2564`**, codified in [มาตรา 77/1(10/1), (10/2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), [มาตรา 82/13 วรรคสองและวรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 83/6(2)(ก)–(ข)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), and [มาตรา 86/1(1/1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html)): **Directly changed the answer for non-VAT-registered SMEs buying foreign electronic services.** Prior to 1 September 2021, *every* payer in Thailand (even a non-VAT SME or individual) was legally required to file `ภ.พ.36` on all foreign services used in Thailand. Effective 1 September 2021, `มาตรา 83/6(2)` was split into `(ก)` and `(ข)`:
  * For **foreign electronic services (`บริการทางอิเล็กทรอนิกส์`)**, only **VAT-registered buyers** (`ผู้ประกอบการจดทะเบียน`) file `ภ.พ.36` (`มาตรา 83/6(2)(ก)`). Non-VAT-registered SMEs do **not** file `ภ.พ.36` for foreign e-services ( instead, the foreign e-service vendor/platform collects 7% VES directly under `มาตรา 82/13 วรรคสอง`).
  * For **all other foreign services (`บริการอื่นนอกจากบริการทางอิเล็กทรอนิกส์`)**, **all buyers** (both VAT-registered and non-VAT SMEs) must still file `ภ.พ.36` (`มาตรา 83/6(2)(ข)`).

### 4. Software implications

* **Vendor & Service Classification for Cross-Border Payments**:
  * On foreign vendor bills / payments (`vendor_country != 'TH'` and `is_temporary_vat_registered_85_3 == false`), require classifying the service as:
    1. `FOREIGN_ELECTRONIC_SERVICE` (`บริการทางอิเล็กทรอนิกส์จากต่างประเทศ` per `มาตรา 77/1(10/1)`)
    2. `FOREIGN_OTHER_SERVICE_USED_IN_TH` (`บริการอื่นจากต่างประเทศที่ใช้ในไทย` per `มาตรา 83/6(2)(ข)`)
    3. `FOREIGN_SERVICE_USED_ENTIRELY_ABROAD` (Outside `มาตรา 77/2 วรรคสาม` — no `ภ.พ.36`)
* **Conditional `ภ.พ.36` Trigger Matrix**:
  * Trigger `ภ.พ.36` generation **upon payment recording (`วันที่จ่ายชำระเงิน`)**, NOT upon bill/accrual posting:
    * If `company.is_vat_registered == true`: Generate a pending `ภ.พ.36` item for **both** `FOREIGN_ELECTRONIC_SERVICE` (`ม.83/6(2)(ก)`) and `FOREIGN_OTHER_SERVICE_USED_IN_TH` (`ม.83/6(2)(ข)`). (Also remind the user to provide its 13-digit VAT TIN to foreign e-service vendors so the foreign vendor does not charge 7% VES on top of the invoice.)
    * If `company.is_vat_registered == false` (Non-VAT SME): Generate a pending `ภ.พ.36` item **ONLY** for `FOREIGN_OTHER_SERVICE_USED_IN_TH` (`ม.83/6(2)(ข)`) and `TEMP_FOREIGN_OPERATOR_IN_TH` (`ม.83/6(1)`). Do **not** generate `ภ.พ.36` for `FOREIGN_ELECTRONIC_SERVICE`.
* **Gross-Up Calculation When Absorbing WHT (`ป. 104/2544 ข้อ 4`)**:
  * If WHT under `มาตรา 70` (e.g., 15%) is withheld from the vendor (`หัก ณ ที่จ่าย`): `pp36_tax_base = gross_service_fee_thb`.
  * If WHT is absorbed by the Thai company (`ออกให้ตลอดไป` / `ออกให้ครั้งเดียว`): `pp36_tax_base = gross_service_fee_thb + absorbed_wht_thb`.
  * Compute `pp36_vat = round_3rd_half_up(pp36_tax_base * 7 / 100)`.
* **Two-Step Accounting & `ภ.พ.30` Input VAT Recognition (`ป. 104/2544 ข้อ 5`)**:
  * **Step 1 (When foreign vendor is paid in Month $M$)**: Record payment to foreign vendor. Do **not** post claimable Input VAT yet (or post to `Deferred Reverse-Charge VAT / ภาษีซื้อรอใบเสร็จ ภ.พ.36`). Set `ภ.พ.36` due date to the 7th of Month $M+1$ (or 15th of Month $M+1$ for e-Filing).
  * **Step 2 (When `ภ.พ.36` is paid and RD Receipt `เลขที่ใบเสร็จรับเงินของกรมสรรพากร` is recorded)**:
    * Require input of `rd_receipt_number` (`เลขที่ใบเสร็จรับเงินของกรมสรรพากร`) and `rd_receipt_date` (`วันเดือนปีที่ออกใบเสร็จรับเงิน`).
    * For a VAT registrant: Recognize claimable `ภาษีซื้อ` in `รายงานภาษีซื้อ` and `ภ.พ.30` in **`month(rd_receipt_date)`** (applying `เลขที่ใบเสร็จรับเงินของกรมสรรพากร` as the tax invoice number in `รายงานภาษีซื้อ`). Block claiming it in any tax month earlier than `month(rd_receipt_date)`.
    * For a Non-VAT SME: Expense the paid `ภ.พ.36` VAT directly to the relevant service expense / asset cost account.

### 5. Confidence

* **High**. Verified directly from `มาตรา 77/1(10/1)`, `มาตรา 77/2 วรรคสาม`, `มาตรา 78/1(3)`, `มาตรา 82/13`, `มาตรา 83/6`, `มาตรา 86/14`, `คำสั่งกรมสรรพากร ที่ ป. 104/2544 ข้อ 1–5`, and `ข้อหารือ กค 0706(กม.07)/พ./868`.

### 6. Open points

* If a VAT-registered Thai SME forgets to enter its 13-digit VAT TIN in a foreign SaaS/cloud portal (e.g., AWS, Google, Meta, Adobe), the foreign vendor may treat the buyer as a non-VAT consumer and charge 7% VES on the invoice under `มาตรา 82/13 วรรคสอง`. However, because a VES invoice is **not** a tax invoice (`มาตรา 86/1(1/1)`), the VAT-registered Thai SME **cannot** claim that 7% VES charge as Input VAT in `ภ.พ.30` AND **still remains legally obligated** under `มาตรา 83/6(2)(ก)` to file `ภ.พ.36` and remit 7% reverse-charge VAT on the payment (and request a refund of the mistakenly charged VES from the foreign vendor). The software should warn VAT-registered users whenever a foreign e-service bill includes foreign-collected VAT.

## R-10 — VAT Registration Threshold (ม.85/1): Amount, Which Revenue Counts, When to Register; What a Non-VAT Company Should Monitor

### 1. Answer

* **Threshold Amount (`มูลค่าของฐานภาษีของกิจการขนาดย่อม` — THB 1,800,000 per Year)**:
  * Under [ประมวลรัษฎากร มาตรา 81/1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) and [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดมูลค่าของฐานภาษีของกิจการขนาดย่อมซึ่งได้รับยกเว้นภาษีมูลค่าเพิ่ม (ฉบับที่ 432) พ.ศ. 2548 มาตรา 4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F22646.html), a small business (`กิจการขนาดย่อม`) is exempt from VAT if its gross tax base (`มูลค่าของฐานภาษีในการประกอบกิจการ`) does not exceed **THB 1,800,000 per year (`หนึ่งล้านแปดแสนบาทต่อปี`)**.
  * Once its gross taxable turnover exceeds **THB 1,800,000.00** in a year, the exemption ceases and mandatory VAT registration applies under [มาตรา 85/1(1)(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html).

* **How "Per Year (`ต่อปี`)" Is Defined ([พระราชกฤษฎีกา (ฉบับที่ 432) พ.ศ. 2548 มาตรา 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F22646.html))**:
  * **For a Juristic Person (`นิติบุคคล` — Limited Company or Registered Partnership)**: "Per year" means per **accounting period (`รอบระยะเวลาบัญชี`)**. If a newly incorporated company starts engaging in VAT-taxable business part-way through its first accounting period, the THB 1,800,000 threshold is measured from the day it commences the taxable business to the last day of that accounting period (`นับแต่วันเริ่มประกอบกิจการที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่มถึงวันสุดท้ายของรอบระยะเวลาบัญชีนั้น`)—it is **not** pro-rated downward for a short first accounting period! At the start of the next accounting period (if it did not exceed THB 1,800,000 in the prior period), the cumulative counter resets to `0.00`.
  * **For an Individual or Non-Juristic Group (`บุคคลธรรมดาหรือคณะบุคคลที่มิใช่นิติบุคคล`)**: "Per year" means per **calendar year (`ปีปฏิทิน` — 1 January to 31 December)**.

* **Which Revenue Counts Toward the THB 1,800,000 Threshold (`มูลค่าของฐานภาษีในการประกอบกิจการที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม`)**:
  * **Gross Tax Base (`มาตรา 79`) Across All Branches**: Measured on the **gross value received or receivable (`มูลค่าของฐานภาษี` before deducting any cost or expenses)** aggregated across the Head Office and all branches of the entity.
  * **Only VAT-Taxable Goods and Services Count (`ที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม`)**:
    * Because [มาตรา 81/1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) applies to `"ผู้ประกอบการซึ่งประกอบกิจการขายสินค้าหรือให้บริการที่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม"`, only revenue from activities **within the scope of VAT and not exempt under `มาตรา 81`** counts toward the THB 1,800,000 threshold.
    * **Included in the THB 1,800,000 Counter**:
      1. Domestic sales of non-exempt goods and provision of non-exempt services (`มาตรา 77/2(1)`);
      2. Zero-rated (`0%`) exports of goods or international services under `มาตรา 80/1` (though exporters usually register voluntarily to claim input VAT refunds);
      3. Customer deposits, advance payments, and milestone receipts that trigger a VAT tax point under `มาตรา 78` or `78/1` (`คำสั่งกรมสรรพากร ที่ ป. 73/2541`).
    * **Excluded from the THB 1,800,000 Counter**:
      1. **VAT-Exempt Businesses under [มาตรา 81(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)**: For example, sale of unprocessed agricultural products (`ม.81(1)(ก)`), live animals (`ม.81(1)(ข)`), fertilizers/animal feed/pesticides (`ม.81(1)(ค)–(ง)`), newspapers/magazines/textbooks (`ม.81(1)(ฉ)`), domestic land transportation (`การขนส่งในราชอาณาจักร` `ม.81(1)(ณ)`), healthcare services by medical facilities (`ม.81(1)(ญ)`), education (`ม.81(1)(ช)`), professional auditing/legal defense services (`ม.81(1)(ซ)`), and **leasing of immovable property (`การให้บริการเช่าอสังหาริมทรัพย์` `ม.81(1)(ต)`)**. Even if a company earns THB 50 million per year from immovable property rental or domestic land transport, that exempt revenue is `0.00` toward the THB 1.8M VAT threshold; only its non-exempt revenue (e.g., common-area/utility services, management fees, or general merchandise sales) is counted.
      2. **Transactions Subject to Specific Business Tax (`ภาษีธุรกิจเฉพาะ`) and Exempt from VAT under `มาตรา 77/3`** (e.g., commercial banking/interest, sale of immovable property in a commercial manner).
      3. **Out-of-Scope Transactions Outside `มาตรา 77/2`** (e.g., sale of goods located abroad that are never imported into Thailand, pure dividend income, or statutory compensation/damages where no goods/services are supplied).

* **When to Register (`กำหนดเวลาจดทะเบียนภาษีมูลค่าเพิ่ม` — [มาตรา 85](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) & [มาตรา 85/1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html))**:
  * **1. Crossing the THB 1,800,000 Threshold During Operations ([มาตรา 85/1(1)(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html))**: Must submit the VAT registration application (`แบบ ภ.พ.01`) **within 30 days from the exact day on which the cumulative taxable base exceeds THB 1,800,000 (`ภายในสามสิบวันนับแต่วันที่มูลค่าของฐานภาษีในการประกอบกิจการเกินมูลค่าของฐานภาษีของกิจการขนาดย่อม`)**.
  * **2. Pre-Opening Registration When Having a Project Plan Exceeding THB 1.8M ([มาตรา 85 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html))**: A business may apply to register **before commencing business (`ก่อนวันเริ่มประกอบกิจการ`)** if it has a business plan and can prove it is preparing to operate a VAT-taxable business (e.g., constructing a factory, purchasing machinery/inventory).
  * **3. Voluntary Registration by a Small or Exempt Business ([มาตรา 81/3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html) & [มาตรา 85/1(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html))**: A small business with taxable turnover $\le$ THB 1,800,000 (or an exempt agricultural/newspaper/book business under `มาตรา 81(1)(ก)–(ฉ)`) may voluntarily opt into VAT by filing a notification (`แบบ ภ.พ.01.1`) with the Director-General and submitting `แบบ ภ.พ.01` **within 30 days from the date of filing `ภ.พ.01.1`**.
  * **4. When Does the Business Officially Become a VAT Registrant (`ผู้ประกอบการจดทะเบียน`)?**: Under [มาตรา 85 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html) and `ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 57) ข้อ 12` (and `ฉบับที่ 159` for internet registration), the applicant becomes a VAT registrant **from the date of submitting `แบบ ภ.พ.01`** (unless a later commencement date is specified in the application under `มาตรา 85 วรรคสอง`). Crucially, until the date the company becomes a registered VAT operator, it **cannot** charge VAT or issue tax invoices (`มาตรา 86/13`) and **cannot** claim Input VAT on purchases made prior to its registration effective date.

* **What a Non-VAT Company Should Monitor**:
  1. **Real-Time Accounting-Period Taxable Turnover Counter (Tax-Point Basis, Not Just Accrual Revenue)**: Because `มาตรา 81/1` measures `"มูลค่าของฐานภาษี"` under `มาตรา 78`, `78/1`, and `79`, a service company must track **cash/payments and deposits actually received** (plus any services already used), and a goods company must track **deliveries + customer deposits/advances received**, even if accounting revenue recognition differs.
  2. **Exact Crossing Date & 30-Day `ภ.พ.01` Deadline**: If a company crosses THB 1,800,000 on Day $D$ and fails to register within 30 days (or continues selling without VAT registration after crossing), the Revenue Department assesses **Output VAT (`ภาษีขาย`) on all sales exceeding THB 1,800,000** (or from the deadline), imposes a **200% civil penalty (`เบี้ยปรับสองเท่า`)** under [มาตรา 89(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html) plus a **1.5% monthly surcharge (`เงินเพิ่ม`)** under [มาตรา 89/1](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html), and **disallows all Input VAT (`ภาษีซื้อ`)** incurred during the unregistered period!
  3. **Segregation of `มาตรา 81` Exempt Revenue vs. Taxable Revenue**: Ensure invoices for exempt lines (e.g., land transport, property rent) are tagged separately from taxable lines (e.g., packing fees, equipment rental, utility markups) so neither false alarms nor missed thresholds occur.
  4. **Foreign Non-Electronic Service Payments (`ภ.พ.36` under `มาตรา 83/6(2)(ข)`)**: Monitor all overseas payments for non-electronic services used in Thailand, which require filing `ภ.พ.36` by the 7th/15th of the next month despite the company not being VAT-registered.

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), `มาตรา 81`, `มาตรา 81/1`, `มาตรา 81/2`, `มาตรา 81/3` and [มาตรา 85](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), [มาตรา 85/1(1)–(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), [มาตรา 89(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html), enacted via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, dated 3 November 1991 (`3 พฤศจิกายน พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "(ก) ในกรณีที่มีมูลค่าของฐานภาษีในการประกอบกิจการเกินมูลค่าของฐานภาษีของกิจการขนาดย่อมตามที่กำหนดโดยพระราชกฤษฎีกาที่ออกตามมาตรา 81/1 ให้ยื่นคำขอจดทะเบียนภายในสามสิบวันนับแต่วันที่มูลค่าของฐานภาษีในการประกอบกิจการเกินมูลค่าของฐานภาษีของกิจการขนาดย่อม"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดมูลค่าของฐานภาษีของกิจการขนาดย่อมซึ่งได้รับยกเว้นภาษีมูลค่าเพิ่ม (ฉบับที่ 432) พ.ศ. 2548](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F22646.html), `มาตรา 3`, `มาตรา 4`, `มาตรา 5`, issued under `มาตรา 81/1`, given on 21 January 2005 (`21 มกราคม พ.ศ. 2548`), effective **1 April 2005 (`1 เมษายน พ.ศ. 2548`)**.
  > "มาตรา 4 มูลค่าของฐานภาษีของกิจการขนาดย่อมตามมาตรา 81/1 แห่งประมวลรัษฎากร ต้องไม่เกินหนึ่งล้านแปดแสนบาทต่อปี"

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory or Royal Decree amendments** changing the THB 1,800,000 threshold under `พระราชกฤษฎีกา (ฉบับที่ 432) พ.ศ. 2548` or the 30-day registration window under `มาตรา 85/1(1)(ก)`. (Although policy proposals to raise the SME threshold above THB 1.8 million have occasionally been discussed in public media, no Royal Decree amending `ฉบับที่ 432` has been enacted as of 14 October 2026.)

### 4. Software implications

* **Revenue Stream VAT-Scope Tagging on Chart of Accounts / Products**:
  * Even when a tenant company has `is_vat_registered = false`, require every revenue account and item/service master to carry a `vat_scope_category` enum:
    * `TAXABLE_STANDARD_OR_ZERO` (`อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม` — counts toward THB 1.8M)
    * `EXEMPT_SECTION_81` (`ได้รับยกเว้นตามมาตรา 81` — excluded from THB 1.8M)
    * `OUT_OF_SCOPE_OR_SBT` (`ไม่อยู่ในบังคับ VAT / เสียภาษีธุรกิจเฉพาะ` — excluded from THB 1.8M)
* **Automated THB 1,800,000 Threshold Tracker (Scoped to Accounting Period)**:
  * For a corporate tenant (`entity_type == JURISTIC`), accumulate `ytd_vat_taxable_base` from `accounting_period_start_date` to `accounting_period_end_date` across all branches (`00000` + all branches) using VAT tax-point rules:
    * For goods (`TAXABLE_STANDARD_OR_ZERO`): count upon delivery or earlier payment/deposit (`มาตรา 78(1)`).
    * For services (`TAXABLE_STANDARD_OR_ZERO`): count upon receipt of payment or deposit (`มาตรา 78/1(1)`).
  * **Tiered Alerting & 30-Day Countdown**:
    * At **80% (`THB 1,440,000`)** and **95% (`THB 1,710,000`)**: Display dashboard warnings advising the SME to prepare `ภ.พ.01` registration documents and evaluate input VAT timing on upcoming capital/inventory purchases (since purchases made *before* the `ภ.พ.01` filing date cannot have their Input VAT claimed).
    * Upon crossing **`> THB 1,800,000.00`**: Record `threshold_exceeded_date = transaction_tax_point_date`, calculate `registration_deadline_date = threshold_exceeded_date + 30 days` (`มาตรา 85/1(1)(ก)`), and display a persistent compliance banner with a daily countdown.
* **Cut-Over Date Control Upon Registration (`มาตรา 85 วรรคสาม` & `มาตรา 86/13`)**:
  * When the company transitions from `is_vat_registered = false` to `true`, require entering `vat_registration_effective_date` (the `ภ.พ.01` submission/approval date on `ภ.พ.20`).
  * Enforce that transactions with a tax point **before** `vat_registration_effective_date` remain non-VAT (cannot print `"ใบกำกับภาษี"` or claim `ภาษีซื้อ`), and transactions with a tax point **on or after** `vat_registration_effective_date` automatically calculate Output VAT and unlock `"ใบกำกับภาษี"`.

### 5. Confidence

* **High**. Verified directly from `มาตรา 81`, `81/1`, `81/3`, `85`, `85/1` and the full text of `พระราชกฤษฎีกา (ฉบับที่ 432) พ.ศ. 2548 มาตรา 3–5`.

### 6. Open points

* For a service-based non-VAT SME that keeps its books on an accrual basis (`เกณฑ์สิทธิ์` under `มาตรา 65` for Corporate Income Tax) and issues billing notes (`ใบแจ้งหนี้`) before collecting cash, a practical edge case arises when invoiced accrual revenue crosses THB 1,800,000 in Month $M$ while cash collected (`เมื่อได้รับชำระราคาค่าบริการ`, the general service VAT tax point under `มาตรา 78/1(1)`) has not yet crossed THB 1,800,000—unless the customer has already "used the service" (`ได้ใช้บริการ` under `มาตรา 78/1(1)(ข)`). Because the Revenue Department can treat completed and delivered services as "used" (`ได้ใช้บริการ`) even before payment, the software should display **both** `YTD Taxable Base (Cash/Tax-Point Basis)` and `YTD Taxable Base (Accrual/Billed Basis)` and alert the user as soon as *either* metric crosses THB 1,800,000.

## R-12 — Excess Input VAT in ภ.พ.30: Carry Forward vs Cash Refund, How the Next Month's Return Shows It

### 1. Answer

* **Two Statutory Options When Input VAT Exceeds Output VAT (`เครดิตภาษี` — [มาตรา 82/3 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), [มาตรา 84](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), & [พระราชกฤษฎีกา (ฉบับที่ 242) พ.ศ. 2534 มาตรา 3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2381.html))**:
  * Under [ประมวลรัษฎากร มาตรา 82/3 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), if a VAT registrant's deductible Input VAT (`ภาษีซื้อ`) in a tax month is greater than its Output VAT (`ภาษีขาย`), the excess (`ภาษีที่ชำระเกิน`) is a **tax credit (`เครดิตภาษี`)**.
  * Under [มาตรา 84](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html) and [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการนำเครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีไปชำระภาษีมูลค่าเพิ่ม (ฉบับที่ 242) พ.ศ. 2534 มาตรา 3 วรรคหนึ่ง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2381.html), the registrant has the right on that month's `แบบ ภ.พ.30` return to choose between two mutually exclusive paths for the cumulative excess credit at the end of that month:
    1. **Claim a Refund (`ขอคืนภาษีมูลค่าเพิ่ม`)**: Claim the excess tax credit as a refund (by cash or direct bank deposit into the registrant's bank account / PromptPay) directly on the `แบบ ภ.พ.30` return when filing (`ในขณะยื่นแบบแสดงรายการภาษี`).
    2. **Carry Forward to the Next Tax Month (`นำเครดิตภาษีไปชำระภาษีมูลค่าเพิ่มในเดือนภาษีถัดไป`)**: Elect to carry the entire excess tax credit forward to offset VAT payable in the **immediately following tax month (`ในเดือนภาษีถัดไป`)**. If, after offsetting in that next month, an excess credit still remains, `พ.ร.ฎ. (ฉบับที่ 242) มาตรา 3 วรรคหนึ่ง` permits carrying the remaining balance forward to each subsequent tax month indefinitely (`ให้นำไปชำระภาษีมูลค่าเพิ่มในเดือนภาษีถัดไปได้`), or claiming a refund at the end of any subsequent month's `ภ.พ.30`.
  * **No Partial Split on a Single `ภ.พ.30` Return**: On a given month's `ภ.พ.30`, the registrant cannot split `Line 12` (`ชำระเกิน`) partly into a cash refund and partly into a carry-forward to next month; the election applies to the full `Line 12` excess of that tax month.

* **What Happens If the Registrant Elects Carry-Forward (or Does Not Claim a Refund) and Fails to Carry It into the Next Month's `ภ.พ.30`? ([พ.ร.ฎ. (ฉบับที่ 242) มาตรา 3 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2381.html), [มาตรา 84/1(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), & [ข้อหารือ ที่ กค 0706/พ./5714](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F24671.html))**:
  * **Strict Month-to-Month Chain Rule**: Under [พระราชกฤษฎีกา (ฉบับที่ 242) พ.ศ. 2534 มาตรา 3 วรรคหนึ่งและวรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2381.html) and Revenue Department rulings (e.g., [ข้อหารือ ที่ กค 0706/พ./5714](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F24671.html)), an excess tax credit from Month $M$ may only be carried forward into `Line 10` of **Month $M+1$'s `ภ.พ.30`**.
  * If the registrant omits the Month $M$ excess credit from Month $M+1$'s `ภ.พ.30`, the registrant **cannot** jump over Month $M+1$ and insert the skipped credit into Month $M+2$ or a later month's `ภ.พ.30` (`ไม่สามารถยกเครดิตภาษีข้ามเดือนได้`).
  * Instead, under `พ.ร.ฎ. (ฉบับที่ 242) มาตรา 3 วรรคสอง` and [มาตรา 84/1(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), if the registrant did not carry the credit forward into Month $M+1$, the registrant must file a standalone refund application (`คำร้องขอคืนเงินภาษีอากร แบบ ค.10`) within **3 years from the due date of filing the `ภ.พ.30` return** for the month in which the excess arose (or file amended `ภ.พ.30` returns to restore the chain, though `ภ.พ.30` amendments cannot increase brought-forward credit after a cash refund election was already made).

* **How the Current Month's and Next Month's `แบบ ภ.พ.30` Returns Show It ([แบบ ภ.พ.30](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Ftax_pdf%2Fvat%2Fpp30_300160.pdf))**:
  * On the official `แบบ ภ.พ.30` form (`รายการคำนวณภาษี`), the lines work as follows:

| `แบบ ภ.พ.30` Line No. & Thai Label | Formula / Meaning | Month $M$ (Excess Arises) | Month $M+1$ — **If Carry-Forward Elected in Month $M$** | Month $M+1$ — **If Cash Refund Claimed in Month $M$** |
|---|---|---|---|---|
| **Line 5**: `ภาษีขายเดือนนี้` | Current month Output VAT | $O_M$ | $O_{M+1}$ | $O_{M+1}$ |
| **Line 7**: `ภาษีซื้อเดือนนี้` | Current month deductible Input VAT | $I_M$ | $I_{M+1}$ | $I_{M+1}$ |
| **Line 8**: `ภาษีที่ต้องชำระเดือนนี้ ((5) - (7))` | Current month net payable (if $O > I$, else `0.00`) | `0.00` (assuming $I_M > O_M$) | $\max(0,\; O_{M+1} - I_{M+1})$ | $\max(0,\; O_{M+1} - I_{M+1})$ |
| **Line 9**: `ภาษีที่ชำระเกินเดือนนี้ ((7) - (5))` | Current month excess input tax (if $I > O$, else `0.00`) | $I_M - O_M$ | $\max(0,\; I_{M+1} - O_{M+1})$ | $\max(0,\; I_{M+1} - O_{M+1})$ |
| **Line 10**: `ภาษีที่ชำระเกินยกมา` | **Excess tax brought forward from immediately preceding month ($M$)** | $C_{M-1}$ (if carried from $M-1$) | **Equals Month $M$'s `Line 12` (`ชำระเกิน`)** | **`0.00`** (Because Month $M$'s `Line 12` was claimed as a cash refund!) |
| **Line 11**: `ต้องชำระ ((8) - (10))` | Final net tax payable (if `Line 8 > Line 10`) | `0.00` | $\max(0,\; \text{Line 8} - \text{Line 10})$ | $\text{Line 8}$ |
| **Line 12**: `ชำระเกิน ((9) + (10)) หรือ ((10) - (8))` | **Cumulative excess tax credit at end of month** | $\text{Line 9} + \text{Line 10}$ | $\text{Line 9} + \text{Line 10}$ (if $\text{Line 8} = 0$) or $\text{Line 10} - \text{Line 8}$ (if $\text{Line 10} > \text{Line 8}$) | $\text{Line 9}$ |
| **Section 2 (`การขอคืนภาษี`)**: Refund vs. Carry-Forward Election | User selects **Cash/Bank Refund** OR **Carry Forward to Next Month** | User selects either `Carry Forward` or `Cash/Bank Refund` for `Line 12` | Applies to Month $M+1$'s new `Line 12` (if $> 0$) | Applies to Month $M+1$'s new `Line 12` (if $> 0$) |

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), `มาตรา 82/3 วรรคสาม` and [มาตรา 84](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), [มาตรา 84/1(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5207.html), enacted via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, dated 3 November 1991 (`3 พฤศจิกายน พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "เครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีจากการคำนวณภาษีตามมาตรา 82/3 ให้ผู้ประกอบการจดทะเบียนมีสิทธินำไปชำระภาษีมูลค่าเพิ่มได้ตามหลักเกณฑ์ วิธีการ และเงื่อนไขที่กำหนดโดยพระราชกฤษฎีกา หรือมีสิทธิขอคืนพร้อมกับการยื่นแบบแสดงรายการภาษีของเดือนภาษีนั้น"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการนำเครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีไปชำระภาษีมูลค่าเพิ่ม (ฉบับที่ 242) พ.ศ. 2534](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2381.html), `มาตรา 3 วรรคหนึ่งและวรรคสอง`, issued under `มาตรา 84`, given on 25 December 1991 (`25 ธันวาคม พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "ผู้ประกอบการจดทะเบียนผู้ใดประสงค์จะนำเครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีไปชำระภาษีมูลค่าเพิ่ม ให้ระบุความประสงค์นั้นในแบบแสดงรายการภาษีและให้นำเครดิตภาษีที่เหลืออยู่นั้นไปชำระภาษีมูลค่าเพิ่มในเดือนภาษีถัดไป"

* [ข้อหารือกรมสรรพากร ที่ กค 0706/พ./5714 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการนำเครดิตภาษีที่เหลืออยู่ไปชำระภาษีมูลค่าเพิ่ม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F24671.html), issued by the Revenue Department (`กรมสรรพากร`), dated 22 June 2004 (`22 มิถุนายน พ.ศ. 2547`).
  > "หากมิได้นำเครดิตภาษีไปชำระภาษีมูลค่าเพิ่มในเดือนภาษีถัดไป ให้ยื่นคำร้องขอคืนภาษีมูลค่าเพิ่มตามแบบที่อธิบดีกำหนด"

* [แบบแสดงรายการภาษีมูลค่าเพิ่ม ตามประมวลรัษฎากร (ภ.พ.30)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Ftax_pdf%2Fvat%2Fpp30_300160.pdf), `ส่วนที่ 1 รายการคำนวณภาษี ข้อ 5–12` and `ส่วนที่ 2 การขอคืนภาษี`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`) under `มาตรา 83`.

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory or Royal Decree amendments** to `มาตรา 82/3 วรรคสาม`, `มาตรา 84`, `มาตรา 84/1(1)`, or `พระราชกฤษฎีกา (ฉบับที่ 242) พ.ศ. 2534`. The carry-forward and cash-refund mechanics on `แบบ ภ.พ.30` remain unchanged as of 2026-10-14.

### 4. Software implications

* **Explicit Monthly Closing Election on `ภ.พ.30` (`Line 12 > 0`)**:
  * Whenever a monthly `ภ.พ.30` calculation produces `Line 12 (ชำระเกิน) > 0.00`, require the user to select an explicit radio option before finalizing the return:
    1. `CARRY_FORWARD_NEXT_MONTH` (`ขอนำภาษีที่ชำระเกินไปชำระภาษีมูลค่าเพิ่มในเดือนภาษีถัดไป` — recommended default for domestic SMEs to avoid triggering an immediate refund audit unless exporting or ceasing operations); OR
    2. `CLAIM_CASH_BANK_REFUND` (`ขอคืนเป็นเงินสด / โอนเข้าบัญชีธนาคาร`).
* **Automated `Line 10` (`ภาษีที่ชำระเกินยกมา`) Roll-Forward Engine & GL Posting**:
  * **If Month $M$ election == `CARRY_FORWARD_NEXT_MONTH`**:
    * Automatically populate Month $M+1$'s `ภ.พ.30 Line 10 (ภาษีที่ชำระเกินยกมา)` with `Month_M.line_12`.
    * In the General Ledger at Month $M$ VAT closing: Dr. `Output VAT (ภาษีขาย)` $O_M$, Dr. `VAT Credit Carried Forward (ลูกหนี้กรมสรรพากร - เครดิตภาษียกไป)` $(I_M - O_M)$, Cr. `Input VAT (ภาษีซื้อ)` $I_M$. In Month $M+1$, apply `VAT Credit Carried Forward` against any net VAT payable (`Line 8`).
  * **If Month $M$ election == `CLAIM_CASH_BANK_REFUND`**:
    * Lock Month $M+1$'s `ภ.พ.30 Line 10 (ภาษีที่ชำระเกินยกมา)` to **`0.00`**.
    * In the General Ledger at Month $M$ VAT closing: Transfer `Month_M.line_12` into a separate `VAT Refund Receivable — Month M (ลูกหนี้กรมสรรพากร - ขอคืนภาษีเดือน M)` account so that it does not mingle with Month $M+1$'s VAT clearing calculation, and track the refund status until the Revenue Department deposit is received.
* **No-Skip Month Validation (`พ.ร.ฎ. (ฉบับที่ 242) มาตรา 3`)**:
  * Prevent the user from manually typing a brought-forward credit into `Line 10` of Month $M+1$ unless it matches `Line 12` of the finalized Month $M$ `ภ.พ.30` where `CARRY_FORWARD_NEXT_MONTH` was elected.
  * For a company filing a consolidated return across multiple branches (`ยื่นรวมตามมาตรา 83 วรรคสอง`), maintain `Line 10` and `Line 12` at the consolidated tax-return level; for a company filing separate per-branch `ภ.พ.30` returns (`มาตรา 83 วรรคสอง`), track `Line 10` and `Line 12` strictly per branch (`branch_id`).

### 5. Confidence

* **High**. Verified directly from `มาตรา 82/3 วรรคสาม`, `มาตรา 84`, `มาตรา 84/1`, `พระราชกฤษฎีกา (ฉบับที่ 242) พ.ศ. 2534 มาตรา 3`, `ข้อหารือ กค 0706/พ./5714`, and the official `แบบ ภ.พ.30` form layout.

### 6. Open points

* If a registrant files an **additional return (`ภ.พ.30 ยื่นเพิ่มเติม`)** for a past Month $M$ (e.g., because an omitted Output VAT invoice was discovered), and in Month $M$'s original return (`ยื่นปกติ`) the registrant had carried forward an excess credit (`Line 12`) that has already been consumed in Month $M+1$, Revenue Department rulings (e.g., `ข้อหารือ กค 0706/พ./5714`) require the additional return for Month $M$ to compute additional tax payable without re-consuming the already-carried-forward credit (or else require cascading amendments across subsequent months). Software supporting `ภ.พ.30 ยื่นเพิ่มเติม` should calculate the delta (`ผลต่าง`) of Output VAT and Input VAT for the amended month separately from `Line 10` brought-forward credits that were already rolled into subsequent months.

## R-20 — Current VAT Rate, the Decree That Sets It and Its Expiry; How Rate Changes Are Announced (For Effective-Dated Tax Tables)

### 1. Answer

* **Statutory Rate vs. Current Effective VAT Rate as of `2026-10-14`**:
  * **Statutory Ceiling Rate (`ประมวลรัษฎากร มาตรา 80`)**: Under [ประมวลรัษฎากร มาตรา 80](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), the statutory Value Added Tax rate is **9.0%**, which—together with the mandatory **1/9 local government tax (`ภาษีส่วนท้องถิ่น`)** of **1.0%**—totals **10.0% (`อัตราร้อยละ 10.0`)**.
  * **Current Effective Reduced Rate as of `14 October 2026` (`7.0%`)**:
    * For all domestic sales of goods, provision of services, and imports (other than zero-rated exports under `มาตรา 80/1` or exempt transactions under `มาตรา 81`), the effective combined VAT rate in force on **14 October 2026** is **7.0% (`อัตราร้อยละ 7.0`)**, composed of:
      1. **6.3%** central Value Added Tax (`ภาษีมูลค่าเพิ่มอัตราร้อยละหกจุดสาม`) under `มาตรา 80`; PLUS
      2. **0.7%** local tax (`ภาษีส่วนท้องถิ่นอัตราร้อยละศูนย์จุดเจ็ด`), collected by the Revenue Department on behalf of local administrations at **one-ninth ($\frac{1}{9}$) of the central VAT rate** ($6.3\% \times \frac{1}{9} = 0.7\%$) pursuant to `พระราชบัญญัติจัดสรรรายได้ประเภทภาษีมูลค่าเพิ่มและภาษีธุรกิจเฉพาะให้แก่ราชการส่วนท้องถิ่น พ.ศ. 2534 มาตรา 4` and `พระราชบัญญัติรายได้เทศบาล (ฉบับที่ 3) พ.ศ. 2534` (as explained in [คำชี้แจงกรมสรรพากร เรื่อง การลดอัตราภาษีมูลค่าเพิ่ม เป็นอัตราร้อยละ 7](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F59935.html)).
    * **Other Statutory Rates in the Tax Table**:
      * **0.0% (`อัตราร้อยละ 0`)**: Exports of goods (`การส่งออกสินค้า`), international transport by aircraft or sea-going vessels, services performed in Thailand and used in a foreign country (`มาตรา 80/1(2)`), sales between bonded warehouses or free zones (`มาตรา 80/1(3)`), and sales to UN agencies/embassies under [มาตรา 80/1(1)–(6)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html).
      * **Gross-Turnover Rate (`มาตรา 80/2` & `มาตรา 82/16`)**: Statutorily capped at 2.5% (2.777% inclusive of local tax), reduced to 0% since 1 April 2005 because businesses up to THB 1.8M are completely exempt under `พ.ร.ฎ. (ฉบับที่ 432) พ.ศ. 2548`.

* **The Royal Decree That Sets the Rate as of `2026-10-14` and Its Exact Expiry Date**:
  * **Base Rate-Reduction Decree**: [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 646) พ.ศ. 2560](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F59935.html) (`มาตรา 4`), issued under `มาตรา 80 วรรคสอง`.
  * **Active Amending Decree in Force on `2026-10-14`**: [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569](https://www.google.com/search?q=https%3A%2F%2Flawplayer.com%2Fth%2Fact%2Frkj-2026-08-23-00126052) (indexed on the Revenue Department's [กฎหมายออกใหม่](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F21221.html) and [รวมพระราชกฤษฎีกา](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F1603.html) registries):
    * **Date Given**: **20 August 2026 (`20 สิงหาคม พ.ศ. 2569`)**.
    * **Date Published in the Royal Gazette (`ราชกิจจานุเบกษา เล่ม 143 ตอนที่ 50 ก`)**: **22 August 2026 (`22 สิงหาคม พ.ศ. 2569`)**.
    * **Effective Date (`วันบังคับใช้`)**: **1 October 2026 (`1 ตุลาคม พ.ศ. 2569`)** (`มาตรา 2`).
    * **Expiry Date (`วันสิ้นสุดการลดอัตรา`)**: Under `มาตรา 3` of `พ.ร.ฎ. (ฉบับที่ 807) พ.ศ. 2569` (which amends `มาตรา 4` of `พ.ร.ฎ. (ฉบับที่ 646) พ.ศ. 2560`), the reduced rate of 6.3% (7.0% inclusive of local tax) applies to all sales of goods, provision of services, and imports for which the VAT tax point (`ความรับผิดในการเสียภาษีมูลค่าเพิ่ม`) arises through **30 September 2027 (`ถึงวันที่ 30 กันยายน พ.ศ. 2570`)**!
    * **Statutory Default Upon Expiry**: Unless a further Royal Decree is enacted before 1 October 2027, the rate in `มาตรา 4` of `พ.ร.ฎ. (ฉบับที่ 646)` (or the statutory ceiling in `มาตรา 80`) reverts to **9.0% central VAT + 1.0% local tax = 10.0%** starting **1 October 2027 (`1 ตุลาคม พ.ศ. 2570`)**.

* **How VAT Rate Changes Are Announced and Applied (For Effective-Dated Tax Tables)**:
  * **Legal Mechanism (`มาตรา 80 วรรคสอง`)**: Under [มาตรา 80 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), the 9.0% statutory VAT rate cannot be increased above 9.0% (10.0% total) without an Act of Parliament (`พระราชบัญญัติ`) amending the Revenue Code, whereas any **reduction or extension of a reduced rate** below 9.0% is enacted by a **Royal Decree (`พระราชกฤษฎีกา`)** proposed by the Ministry of Finance, approved by a **Cabinet resolution (`มติคณะรัฐมนตรี`)** (typically in July–September before the end of the Thai government fiscal year on 30 September), signed by H.M. the King, and published in the **Royal Gazette (`ราชกิจจานุเบกษา`)** with an effective date aligned to the start of the government fiscal year (**1 October / `1 ตุลาคม`**).
  * **Crucial Transition Rule — Keyed to the VAT Tax Point (`ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้นเมื่อใด`)**:
    * Every VAT rate-reduction Royal Decree uses the exact legal trigger: `"สำหรับการขายสินค้า การให้บริการ หรือการนำเข้าทุกกรณี ซึ่งความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้นตั้งแต่วันที่ ... ถึงวันที่ ..."`.
    * Consequently, when a VAT rate changes on an effective date $E$ (e.g., `1 October`), the applicable VAT rate for any transaction is determined **100% by the date on which the VAT tax point (`ความรับผิดในการเสียภาษีมูลค่าเพิ่ม`) arises under `มาตรา 78` (for goods), `มาตรา 78/1` (for services), or `มาตรา 78/2` (for imports)**—**NOT** by the quotation date, purchase order date, contract signing date, or accounting accrual date:
      * **Advance Payment / Deposit Before Rate Change**: If a deposit is received on 25 September (while the rate is $R_1$) and goods are delivered or final service payment is received on 5 October (when the rate is $R_2$), the deposit is taxed at $R_1$ and only the remaining balance whose tax point arises on 5 October is taxed at $R_2$.
      * **Credit Notes (`ใบลดหนี้`) and Debit Notes (`ใบเพิ่มหนี้`) Issued After a Rate Change**: Because a CN (`มาตรา 86/10`) or DN (`มาตรา 86/9`) adjusts the tax base of a specific original tax invoice whose tax point already occurred (`คำนวณจากผลต่างของมูลค่า`), a CN or DN must calculate the VAT adjustment using **the historical VAT rate that applied on the original tax invoice being adjusted**, even if the CN/DN is issued after the general VAT rate has changed!

| Royal Decree (`พระราชกฤษฎีกา`) | Date Given / Published | Effective Period (`ความรับผิดฯ เกิดขึ้นตั้งแต่วันที่ – ถึงวันที่`) | Central VAT Rate (`ม.80`) | Local Tax (`1/9`) | Combined Effective VAT Rate |
|---|---|---|---|---|---|
| [พ.ร.ฎ. (ฉบับที่ 646) พ.ศ. 2560](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F59935.html) | 28 Sep 2017 / 29 Sep 2017 | 1 Oct 2017 – 30 Sep 2019 | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 684) พ.ศ. 2562** | 24 Sep 2019 / 27 Sep 2019 | 1 Oct 2019 – 30 Sep 2020 | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 715) พ.ศ. 2563** | 12 Sep 2020 / 16 Sep 2020 | 1 Oct 2020 – 30 Sep 2021 | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 724) พ.ศ. 2564** | 29 Aug 2021 / 31 Aug 2021 | 1 Oct 2021 – 30 Sep 2023 (2 yrs) | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 780) พ.ศ. 2566** | 26 Sep 2023 / 28 Sep 2023 | 1 Oct 2023 – 30 Sep 2024 | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 790) พ.ศ. 2567** | 23 Sep 2024 / 24 Sep 2024 | 1 Oct 2024 – 30 Sep 2025 | 6.3% | 0.7% | **7.0%** |
| **พ.ร.ฎ. (ฉบับที่ 799) พ.ศ. 2568** | 14 Sep 2025 / 16 Sep 2025 | 1 Oct 2025 – 30 Sep 2026 | 6.3% | 0.7% | **7.0%** |
| [พ.ร.ฎ. (ฉบับที่ 807) พ.ศ. 2569](https://www.google.com/search?q=https%3A%2F%2Flawplayer.com%2Fth%2Fact%2Frkj-2026-08-23-00126052) | **20 Aug 2026 / 22 Aug 2026** | **1 Oct 2026 – 30 Sep 2027** *(Active as of 2026-10-14)* | **6.3%** | **0.7%** | **7.0%** |
| *Statutory Fallback if Not Extended* ([มาตรา 80](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html)) | N/A | From **1 Oct 2027** onwards (unless extended by new `พ.ร.ฎ.`) | 9.0% | 1.0% | **10.0%** |

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5206.html), `มาตรา 80 วรรคหนึ่งและวรรคสอง`, `มาตรา 80/1`, `มาตรา 80/2`, enacted via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, dated 3 November 1991 (`3 พฤศจิกายน พ.ศ. 2534`), effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "มาตรา 80 ให้ใช้อัตราภาษีร้อยละ 9.0 ในการคำนวณภาษีมูลค่าเพิ่ม สำหรับการประกอบกิจการดังต่อไปนี้ ทั้งนี้ เว้นแต่กรณีที่กำหนดไว้ในมาตรา 80/1 และมาตรา 80/2"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 646) พ.ศ. 2560](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F59935.html) (and `คำชี้แจงกรมสรรพากร เรื่อง การลดอัตราภาษีมูลค่าเพิ่ม เป็นอัตราร้อยละ 7`), `มาตรา 1–4`, given on 28 September 2017 (`28 กันยายน พ.ศ. 2560`), published in the Royal Gazette on 29 September 2017 (`29 กันยายน พ.ศ. 2560`), effective 1 October 2017 (`1 ตุลาคม พ.ศ. 2560`).
  > "คงจัดเก็บในอัตราร้อยละ 7.0 (ภาษีมูลค่าเพิ่มอัตราร้อยละ 6.3 และภาษีส่วนท้องถิ่นอัตราร้อยละ 0.7)"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569](https://www.google.com/search?q=https%3A%2F%2Flawplayer.com%2Fth%2Fact%2Frkj-2026-08-23-00126052) (listed on the Revenue Department's [กฎหมายออกใหม่](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F21221.html) and [รวมพระราชกฤษฎีกา](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F1603.html) pages), `มาตรา 1`, `มาตรา 2`, `มาตรา 3`, given on 20 August 2026 (`20 สิงหาคม พ.ศ. 2569`), published in the Royal Gazette (`ราชกิจจานุเบกษา เล่ม 143 ตอนที่ 50 ก หน้า 1–2`) on 22 August 2026 (`22 สิงหาคม พ.ศ. 2569`), effective **1 October 2026 (`1 ตุลาคม พ.ศ. 2569`)**.
  > "ร้อยละหกจุดสาม สำหรับการขายสินค้า การให้บริการ หรือการนำเข้าทุกกรณี ซึ่งความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้นตั้งแต่วันที่ 1 ตุลาคม พ.ศ. 2560 ถึงวันที่ 30 กันยายน พ.ศ. 2570"

### 3. Amendments

* Between 2020 and 2026, six successive Royal Decrees amended `มาตรา 4` of `พระราชกฤษฎีกา (ฉบับที่ 646) พ.ศ. 2560` to continuously maintain the 7.0% rate (6.3% central VAT + 0.7% local tax) without interruption:
  1. **พ.ร.ฎ. (ฉบับที่ 715) พ.ศ. 2563** (effective 1 Oct 2020 – 30 Sep 2021);
  2. **พ.ร.ฎ. (ฉบับที่ 724) พ.ศ. 2564** (effective 1 Oct 2021 – 30 Sep 2023);
  3. **พ.ร.ฎ. (ฉบับที่ 780) พ.ศ. 2566** (effective 1 Oct 2023 – 30 Sep 2024);
  4. **พ.ร.ฎ. (ฉบับที่ 790) พ.ศ. 2567** (effective 1 Oct 2024 – 30 Sep 2025);
  5. **พ.ร.ฎ. (ฉบับที่ 799) พ.ศ. 2568** (effective 1 Oct 2025 – 30 Sep 2026); and
  6. [พ.ร.ฎ. (ฉบับที่ 807) พ.ศ. 2569](https://www.google.com/search?q=https%3A%2F%2Flawplayer.com%2Fth%2Fact%2Frkj-2026-08-23-00126052) (given 20 Aug 2026, published 22 Aug 2026, effective **1 Oct 2026 – 30 Sep 2027**).
* **Impact on the Answer as of `2026-10-14`**: `พ.ร.ฎ. (ฉบับที่ 807) พ.ศ. 2569` is the decisive legal instrument in effect on 14 October 2026, confirming that the 7.0% rate was extended past 30 September 2026 and currently expires on **30 September 2027 (`30 กันยายน พ.ศ. 2570`)**.

### 4. Software implications

* **Effective-Dated Tax Rate Table Schema (`tax_rates`)**:
  * Never hardcode `0.07` or `7 / 107` in application code or SQL views. Store VAT rates in an effective-dated configuration table keyed by `tax_code` (`VAT_STD`, `VAT_ZERO`, `VAT_EXEMPT`) and `effective_from` / `effective_to`:
    * `tax_code`: `VAT_STD`
    * `central_vat_rate`: `6.30` (`DECIMAL(5,2)`)
    * `local_tax_rate`: `0.70` (`DECIMAL(5,2)`, computed as `central_vat_rate / 9`)
    * `combined_vat_rate`: `7.00` (`DECIMAL(5,2)`, computed as `central_vat_rate * 10 / 9`)
    * `inclusive_extract_numerator`: `7.00`, `inclusive_extract_denominator`: `107.00`
    * `effective_from`: `2017-10-01`, `effective_to`: `2027-09-30`
    * `legal_reference`: `'พ.ร.ฎ. (ฉบับที่ 646) พ.ศ. 2560 แก้ไขเพิ่มเติมโดย พ.ร.ฎ. (ฉบับที่ 807) พ.ศ. 2569'`
* **Tax-Point Lookup Logic (Not Document Creation or PO Date)**:
  * Resolve the active `combined_vat_rate` by querying `WHERE tax_point_date BETWEEN effective_from AND effective_to`:
    * For a standard tax invoice (`ใบกำกับภาษี`): use `invoice_tax_point_date` (`วัน เดือน ปี ที่ความรับผิดเกิดขึ้น`).
    * For a Credit Note (`ใบลดหนี้`), Debit Note (`ใบเพิ่มหนี้`), or Cancel-and-Reissue replacement invoice (`ป. 86/2542 ข้อ 25`): **inherit the `combined_vat_rate` that was locked on the original referenced tax invoice**, even if `current_date` falls in a new rate period!
    * For a final invoice deducting an earlier deposit (`หักเงินมัดจำ`): keep the deposit line at the deposit's historical tax-point rate and tax only the net remaining balance at the final invoice's tax-point rate.
* **Proactive Expiry Admin Alert (30 Days Before `effective_to`)**:
  * Rather than silently auto-switching all SME tenants to `10.0%` on `2027-10-01` (which would cause chaos if an annual Royal Decree extension is enacted in August/September 2027 before a tenant updates its configuration), trigger an administrative alert starting **1 September** of any expiry year (`effective_to - 30 days`) prompting system administrators to push the new Royal Decree `effective_to` date (or confirm a rate change if announced in the Royal Gazette).

### 5. Confidence

* **High**. Verified directly from `ประมวลรัษฎากร มาตรา 80` and the full Royal Gazette text of `พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569` (published 22 August 2026, effective 1 October 2026 through 30 September 2027).

### 6. Open points

* If the Thai government ever changes the effective VAT rate on a future `1 October` (e.g., from 7.0% to 8.0% or 10.0%) and a VAT registrant receives a supplier's tax invoice dated in **September** (at 7.0%) but claims it as Input VAT in **October** (within the 6-month claim window under `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4)`), the `ภ.พ.30` form and `รายงานภาษีซื้อ` simply sum the actual Baht amount of VAT shown on the qualifying tax invoices (`จำนวนภาษีมูลค่าเพิ่มตามใบกำกับภาษี`) rather than recalculating `7%` or `10%` on the purchase base on `ภ.พ.30`. Thus, the software's `ภ.พ.30 Line 7` aggregation must always sum the stored `vat_amount` of each claimed document rather than multiplying `SUM(purchase_base)` by the current month's VAT rate.
