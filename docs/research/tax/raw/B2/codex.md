# B2 — Thai VAT rules for SME accounting software

Research cut-off: **2026-10-14 (14 October 2569)**. English explanations retain Thai legal terms. The conclusions concern ordinary Thai SME companies; special industries and transaction-specific exemptions require separate classification. “Software recommendation” identifies an implementation inference, not statutory wording. Dates below are Gregorian unless a Buddhist Era year is part of a document's name.

Amendment checks used the Revenue Department's [new-law register](https://www.rd.go.th/23.html), [Royal Decree register](https://www.rd.go.th/1603.html), [VAT notification register](https://www.rd.go.th/28331.html), consolidated provisions, and linked instruments. The new-law register inspected included entries through 12 October 2026. “No relevant amendment found” reports the search result, not a guarantee that every special concession or individual ruling has been indexed. Older consolidated HTML contains occasional transcription errors; unresolved date or text issues are identified below. No inference is made from a website's “last updated” date to a law's effective date.

## R-01 — Invoice VAT calculation and rounding

### 1. Answer

For a full tax invoice, VAT is calculated on the taxable consideration and shown separately. **Round the VAT amount to two decimal places:** discard a third decimal below 5; round up when it is 5 or more. This is ordinary half-up rounding for positive amounts. คำสั่งกรมสรรพากร ที่ ป.86/2542, clause 4(6), also says the seller owes VAT calculated from the value multiplied by the rate where decimal rounding makes the invoice amount differ. [ป.86/2542](https://www.rd.go.th/3568.html)

**Invoice-total calculation is the defensible default, but the text found does not explicitly command a particular line-by-line algorithm.** It does not expressly approve summing independently rounded line VAT as the controlling liability. Therefore, an unconditional claim that “per-line half-away-from-zero is legally acceptable” is **not established**. For positive amounts its rounding direction agrees with the rule; its calculation level may produce a different total. Negative signed amounts are not expressly addressed by this rounding instruction.

Software example, not an RD ruling: two net-price lines of ฿0.50 at 7% each produce ฿0.035. Rounding each gives ฿0.04 + ฿0.04 = ฿0.08; calculating on the ฿1.00 taxable total gives ฿0.07. The rounding mode alone cannot resolve this difference.

### 2. Legal basis

| Source and provision | Issuer, date and effective date | Relevance and URL |
|---|---|---|
| **ประมวลรัษฎากร**, ม.79, ม.82/4 and ม.86/4(5)–(6) | National legislation, administered by กระทรวงการคลัง/กรมสรรพากร. Current consolidated text inspected. Original enactment dates of these individual provisions were not independently verified. | Taxable value, collection and separate invoice VAT: [ม.79](https://www.rd.go.th/5205.html), [ม.82/4](https://www.rd.go.th/5206.html), [ม.86/4](https://www.rd.go.th/5208.html). |
| **คำสั่งกรมสรรพากร ที่ ป.86/2542 เรื่อง หลักเกณฑ์การจัดทำใบกำกับภาษีตามมาตรา 86/4 และมาตรา 86/5 แห่งประมวลรัษฎากร เฉพาะที่มีลักษณะเป็นแบบเต็มรูป**, ข้อ 4(6) | กรมสรรพากร; signed 19 July 1999. No separate commencement clause was identified in the published text; it is an instruction for officers' inspection/advice. | Explicit satang rounding and liability reconciliation: [official text](https://www.rd.go.th/3568.html). |

### 3. Amendments

No 2020–2026 amendment changing clause 4(6)'s rounding rule was found. The consolidated order identifies a 2017 amendment to clause 1, outside the requested interval. The 2020–2026 VAT-rate extensions change the effective-dated rate reference, not the rounding method; see R-20. Electronic invoice wording changed in 2023 under Notification 247, described in R-05, without creating a per-line rounding permission. [Consolidated order](https://www.rd.go.th/3568.html), [Notification 247](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat247A.pdf)

### 4. Software implications

These are implementation recommendations derived from the rules above:

- Store quantities, unit prices, discounts, taxable/exempt/zero-rated classification, tax point and the applicable rate. Calculate with decimal arithmetic, retaining intermediate precision.
- For a single-rate invoice, calculate `VAT = round_half_up(taxable_net_total × rate, 2)`. For an inclusive total, use `round_half_up(taxable_gross_total × rate / (1 + rate), 2)`; at 7%, the fraction is `7/107`.
- Exclude exempt lines and separate different tax treatments before aggregation. Do not impose VAT on the gross total of a mixed invoice.
- If line VAT is displayed, reconcile its sum to the document VAT and retain any allocation adjustment. A particular adjustment-allocation algorithm is a software choice, not a verified legal prescription.
- Preserve a supplier's actual invoice VAT; flag discrepancies for review instead of silently replacing the evidence or claiming additional input VAT.
- Model ใบลดหนี้ as a distinct document linked to the original transaction. Reversing an original amount avoids inventing a legal rule for rounding negative ties.

### 5. Confidence

**Medium overall; High for positive-amount satang rounding.** The explicit rounding rule is clear. Confidence is lower for a universal assertion about line versus invoice aggregation and signed negative ties. An RD ruling expressly accepting a specified line algorithm would change that assessment.

### 6. Open points

The primary text found does not establish a general one-satang tolerance, a compulsory method of allocating rounding differences among lines, or approval of half-away-from-zero for negative values. A system should not advertise those as legally approved rules without further authority. Original enactment metadata for the consolidated Code provisions remains unverified.

## R-05 — Input VAT: timing, supplier status, exclusions, cost and documents

### 1. Answer

**Timing.** Claim eligible ภาษีซื้อ in its proper tax month, normally the tax-invoice month when the invoice is available. Where a prescribed necessary cause prevented that claim—commercial practice, force majeure, or receipt in a later month—Notification 4 permits a later-month claim **no later than six months counted from the month following issuance**. Annotate the invoice with the month used. A January invoice can therefore enter an eligible later return through July, not August. This is not an unrestricted election to move purchases between months. [Notification 4](https://www.rd.go.th/3417.html)

After that window, do not simply insert it in the current return. RD's ruling directs an additional return for the original month and a refund claim. The applicable three-year refund limitation must be checked; the Code's three-year outer limit is not a general three-year current-month carry-in permission. [Ruling กค 0811(กม.06)/พ.941](https://www.rd.go.th/23990.html), [ม.84/1](https://www.rd.go.th/5207.html)

**Supplier status.** A domestic supplier without the right to issue a ใบกำกับภาษี cannot create creditable input VAT by labelling a charge “VAT.” An ordinary receipt from a nonregistered vendor supports the purchase, not a VAT credit. A nonregistered purchasing company also has no ordinary ภ.พ.30 input credit. Foreign services and import receipts follow the statutory exceptions described below and in R-07. [ม.82/4–82/5](https://www.rd.go.th/5206.html), [ม.86/13–86/14](https://www.rd.go.th/5208.html)

**Forbidden input VAT under ม.82/5:** missing/unproducible invoice, materially defective invoice, expenditure unrelated to the business, entertainment or similar expenditure, an invoice issued without authority, and additional prescribed exclusions. Notification 17 supplies narrow force-majeure relief where an invoice existed but was destroyed and a replacement cannot be obtained. [ม.82/5](https://www.rd.go.th/5206.html), [Notification 17](https://www.rd.go.th/3409.html)

Notification 42 additionally excludes, among other cases, passenger cars and passenger vehicles with no more than ten seats and related expenditure; abbreviated invoices; exempt-business purchases; and certain property-use changes. The car rule has exceptions for specified vehicle sales, direct rental of one's own vehicles, and non-life insurance businesses. Common inputs of taxable and exempt activities require allocation. These are classification rules, not a blanket prohibition on every vehicle or every mixed-business purchase. [Notification 42](https://www.rd.go.th/3398.html), [Notification 29](https://www.rd.go.th/3403.html)

**Cost is a separate question.** Irrecoverable VAT can require an accounting expense or asset/inventory-cost treatment, but that does not establish corporate-income-tax deductibility. For a registered company, ม.65 ตรี(6 ทวิ) generally disallows VAT/input VAT as a tax expense, with express exceptions including ม.82/5(4); Decree 243 permits ม.82/5(6) input VAT. Other deduction restrictions still apply. Missing, invalid or unauthorized invoices do not automatically turn denied VAT into a deductible tax expense. A nonregistered company normally records the gross business purchase, subject to ordinary expense evidence, capitalization and deduction rules. [ม.65 ตรี](https://www.rd.go.th/5939.html), [Decree 243](https://www.rd.go.th/2380.html)

**Qualifying evidence.** Usually a valid full ใบกำกับภาษี, including a legally compliant electronic invoice; statutory ใบเพิ่มหนี้/ใบลดหนี้ adjustments; an authorized ใบแทนใบกำกับภาษี; or an RD, Customs or Excise receipt deemed a tax invoice by ม.86/14. A commercial invoice, bank payment slip or abbreviated receipt alone does not establish the credit. All documentary eligibility remains subject to business use and exclusions. [ม.86/4 and ม.86/9–86/14](https://www.rd.go.th/5208.html), [Notification 17](https://www.rd.go.th/3409.html)

### 2. Legal basis

| Source and provision | Issuer, date and effective date | URL / scope |
|---|---|---|
| **ประมวลรัษฎากร**, ม.82/3–82/6; ม.83/4, ม.84–84/1; ม.86/4, 86/9–86/14; ม.65 ตรี(6 ทวิ) | National legislation; administered by กรมสรรพากร. Consolidated operative text inspected; individual historical enactment dates not independently verified. | [Input VAT](https://www.rd.go.th/5206.html), [additional returns/refunds](https://www.rd.go.th/5207.html), [documents](https://www.rd.go.th/5208.html), [corporate tax](https://www.rd.go.th/5939.html). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไข กรณีภาษีซื้อที่มิได้นำไปหักในการคำนวณภาษีในเดือนภาษี เพราะมีเหตุจำเป็นฯ**, ข้อ 1–2; amended by **ฉบับที่ 76**, ข้อ 1 | อธิบดีกรมสรรพากร; No.4 dated 25 December 1991, effective 1 January 1992. No.76 dated 8 April 1998, effective 1 May 1998. | [No.4](https://www.rd.go.th/3417.html), [No.76](https://www.rd.go.th/3386.html). |
| **ข้อหารือกรมสรรพากร กค 0811(กม.06)/พ.941 เรื่อง ภาษีมูลค่าเพิ่ม กรณีภาษีซื้อที่มิได้นำไปหักในการคำนวณภาษีในเดือนภาษี**, แนววินิจฉัย 1 | กรมสรรพากร; 9 June 2000. Interpretive ruling on stated facts, not a new commencement rule. | [Ruling](https://www.rd.go.th/23990.html). The HTML appears to mistype the additional return as ภ.พ.03; use the governing additional ภ.พ.30 procedure, not that apparent typo. |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 17) เรื่อง กำหนดหลักเกณฑ์ และเงื่อนไขเกี่ยวกับภาษีซื้อที่ไม่ให้นำไปหักในการคำนวณภาษี ตามมาตรา 82/5(1)(2)(3) และ (4)**, ข้อ 1–5 | อธิบดีกรมสรรพากร; 27 December 1991; effective 1 January 1992. | [No.17](https://www.rd.go.th/3409.html). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 42) เรื่อง การกำหนดภาษีซื้อที่ไม่ให้นำไปหักในการคำนวณภาษีมูลค่าเพิ่มตามมาตรา 82/5(6)**, ข้อ 2–3 | อธิบดีกรมสรรพากร with Finance Minister's approval; 29 December 1992; generally effective 30 December 1992, with clauses 2(5)–(6) effective 1 January 1993 and later amendments separately dated. | [No.42](https://www.rd.go.th/3398.html). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 29) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไขการเฉลี่ยภาษีซื้อตามมาตรา 82/6**, allocation provisions including ข้อ 2–3 | อธิบดีกรมสรรพากร; dated 9 March 1992. Original commencement clause not independently verified here. | [Allocation text](https://www.rd.go.th/3403.html). Detailed allocation engines need separate specification. |
| **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยภาษีซื้อที่ให้ถือเป็นรายจ่ายในการคำนวณกำไรสุทธิ (ฉบับที่ 243) พ.ศ.2534**, ม.2–3 | Royal enactment; Finance Minister administers. Dated 25 December 1991; effective 1 January 1992. | [Official legal text](https://www.rd.go.th/2380.html). |
| **พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ.2564**, ม.2–3 and 10 | Royal enactment with Parliament's advice and consent; 9 February 2021; Gazette 10 February; generally effective 11 February 2021, with specified VAT charging provisions effective 1 September 2021. | [Act 53](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/p53.pdf). Electronic processes and foreign e-service invoice exception. |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 247) เรื่อง กำหนดข้อความอื่นในใบกำกับภาษีตามมาตรา 86/4(8)**, ข้อ 1–2 | อธิบดีกรมสรรพากร; dated and effective 6 January 2023; Gazette 17 February 2023. | [No.247](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat247A.pdf). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 244), (ฉบับที่ 250), (ฉบับที่ 252) เรื่อง การกำหนดภาษีซื้อที่ไม่ให้นำไปหักในการคำนวณภาษีมูลค่าเพิ่ม ตามมาตรา 82/5(6)** | อธิบดีกรมสรรพากร with Finance Minister's approval. No.244: 19 May 2022, Gazette 30 May, qualifying transactions 1 January 2022–31 December 2026. No.250: 17 January 2023, Gazette 2 March, specified transactions from 14 July 2021 and 19 July 2022. No.252: 22 September 2023, Gazette 18 October, specified transaction exception from 16 August 2023. | No.244 clauses 1–2 amend No.42 clause 2(4); Nos.250/252 add exceptions there. [244](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/DGVAT244A3.pdf), [250](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat250A.pdf), [252](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat252A.pdf). No.252's extracted PDF text is partly corrupted; its narrow exception needs manual verification before implementation. |

### 3. Amendments

- **2020–2026 timing/exclusions:** no change found to the six-month rule or the six statutory categories in ม.82/5. Their application still depends on amendments to subordinate instruments.
- **2021:** Act 53 modernized electronic-document authority and the foreign e-service regime. A simplified foreign e-service charge is not an ordinary Thai full invoice. See R-07 for registered versus nonregistered recipients.
- **2022:** Notification 244 updated qualifying debt-restructuring exceptions to the property-change restriction, including a transaction period ending **31 December 2026**.
- **2023:** Notification 250 added specified collateral-transfer and sale-to-repurchase-trust exceptions; Notification 252 added an LNG Receiving Terminal project exception. These do not generally make SME passenger-car or entertainment VAT creditable.
- **2023 documents:** Notification 247 requires cross-reference wording when a full electronic invoice replaces an abbreviated one, and prescribed wording on printouts of digitally signed electronic invoices. The software must preserve those relationships. Sources and operative dates are in the table above.

### 4. Software implications

Recommended controls:

- Separate `invoice_month`, `received_date`, `claim_month`, necessary-cause code, latest later-claim month, and original-return/refund deadlines. Prevent duplicate claims across original, deferred and amended returns.
- Validate historical supplier registration/authority and purchaser identity, invoice number/date, taxable description/value, separately stated VAT and applicable tax-ID/branch particulars. Store the actual evidence, including original electronic records where applicable.
- Maintain independent flags for **VAT creditability**, **accounting expense/capitalization**, and **corporate-tax deductibility**. Record the precise exclusion and any exception. A failed VAT check must not automatically approve a tax deduction.
- Route delayed invoices outside the six-month window to an original-period amendment/refund review; do not silently expense or discard them.
- Classify vehicle use, entertainment, exempt activity and common inputs. Allow documented exceptions and allocation, with effective dates.
- Require the RD/Customs receipt for deemed-invoice claims and distinguish tax principal from penalties and surcharge.
- Treat asset-cost versus expense treatment as an accounting-policy decision requiring the relevant reporting framework; this VAT research alone does not supply an accounting-standard citation.

### 5. Confidence

**High for the ordinary claim window, unauthorized vendor exclusion, statutory categories and separation of VAT from income-tax deductibility; Medium overall for every specialized exception and document workflow.** A new notification, corrected primary text, a particular taxpayer ruling, or the applicable accounting framework could change those details.

### 6. Open points

This is not a complete specification of the mixed-activity allocation formula or electronic-invoice technical standards. Materiality of invoice defects and exceptional lost-document relief are fact-dependent. The late-invoice ruling's apparent form-number typo and No.252's damaged text extraction are disclosed rather than silently treated as reliable wording. No verified rule was found permitting all denied input VAT to become a deductible tax cost.

## R-07 — Imported services, ม.83/6, ภ.พ.36 and input-credit month

### 1. Answer

Where a foreign service is supplied from abroad and used in Thailand, VAT liability generally arises when the recipient **pays all or part of the service price**, for the part paid. An accrual or foreign invoice date alone is not this payment tax point. [ม.78/1(3)](https://www.rd.go.th/5205.html)

Since 1 September 2021, distinguish:

| Recipient and service | Normal route |
|---|---|
| Thai VAT-registered recipient; imported electronic service | Recipient remits through ภ.พ.36 under ม.83/6(2)(ก). |
| Any recipient, including a nonregistered company; imported service other than an electronic service | Recipient remits through ภ.พ.36 under ม.83/6(2)(ข), assuming the underlying service is taxable and used in Thailand. |
| Non-VAT-registered recipient; foreign electronic service | Foreign supplier/platform regime under ม.82/13 applies where its statutory conditions are met; this case is excluded from recipient remittance under ม.83/6(2). |

The amended charging mechanism comes from [Act 53, sections 6–7](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/p53.pdf). Foreign location or payment abroad alone does not prove use in Thailand.

For the ordinary imported-service case, submit **ภ.พ.36 and pay by the seventh day after the payment month's end**. Eligible internet filing/payment currently receives an eight-day extension, ordinarily to the **15th**. Holiday and specifically applicable extensions must also be checked. [RD ภ.พ.36 instructions](https://www.rd.go.th/fileadmin/tax_pdf/vat/vat36.pdf), [Finance Ministry extension, clause 1.6(2)](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf)

A registered recipient may claim eligible VAT in **the month it actually remits the tax to RD**, using the RD receipt as a deemed tax invoice. It is not necessarily the supplier-payment month and is not the month after remittance. Normal exclusions still apply. A nonregistered recipient cannot use ภ.พ.30 to recover it. [Ruling กค 0706(กม.07)/พ./868](https://www.rd.go.th/25561.html)

Example: supplier paid 20 September 2026; ภ.พ.36 tax paid to RD on 7 October. The remittance relates to September payments, but eligible input VAT enters **October ภ.พ.30**, filed in November. Late remittance in December ordinarily moves the input-tax month to December; it does not retroactively create a September input credit. Penalty/surcharge is not input VAT.

### 2. Legal basis

| Source and provision | Issuer, date and effective date | URL |
|---|---|---|
| **ประมวลรัษฎากร**, ม.77/1(18)(ค), ม.77/2, ม.78/1(3), ม.82/13, ม.83/6 and ม.86/14 | National legislation; กรมสรรพากร administers. Consolidated texts inspected; original dates of the unchanged provisions not independently verified. Current ม.83/6(2) derives from Act 53 below. | [Tax point/definitions](https://www.rd.go.th/5205.html), [foreign provider](https://www.rd.go.th/5206.html), [remittance](https://www.rd.go.th/5207.html), [deemed invoice](https://www.rd.go.th/5208.html). |
| **พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ.2564**, ม.2, 5–8, 10 | Royal enactment with Parliament's advice/consent; dated 9 February 2021, published 10 February. General commencement 11 February; relevant VAT receipts/payments from 1 September 2021. | [Act](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/p53.pdf). |
| **คำแนะนำการกรอกและยื่นแบบ ภ.พ.36**, section กำหนดเวลา สถานที่ยื่นแบบและนำส่งเงินภาษี, item 1 | กรมสรรพากร. Publication/commencement date not stated in the retrieved instructions; administrative explanation, not an amendment. | [Instructions](https://www.rd.go.th/fileadmin/tax_pdf/vat/vat36.pdf). Use for the ordinary deadline, with later e-service law controlling scope. |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 236) เรื่อง กำหนดแบบเกี่ยวกับภาษีมูลค่าเพิ่ม**, ข้อ 2(20), 3 | อธิบดีกรมสรรพากร; dated/effective 22 October 2020; Gazette 9 November 2020. | [Form authority](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat236.pdf). |
| **ประกาศกระทรวงการคลัง เรื่อง การขยายกำหนดเวลาการยื่นแบบแสดงรายการและชำระภาษีผ่านระบบเครือข่ายอินเทอร์เน็ต (ฉบับที่ 7)**, ข้อ 1.6(2), 2, as amended | รัฐมนตรีว่าการกระทรวงการคลัง; 12 January 2024; statutory filing deadlines from 1 February 2024 through 31 January 2027. Consolidation records No.8 effective 19 March 2024 and No.9 effective 17 December 2025. | [Consolidated notification](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mofexpandfornet7A.pdf). |
| **ข้อหารือกรมสรรพากร กค 0706(กม.07)/พ./868 เรื่อง ภาษีมูลค่าเพิ่ม กรณีขอคืนภาษีมูลค่าเพิ่ม**, แนววินิจฉัย 1–4 | กรมสรรพากร; 13 October 2004. Interpretive ruling, no separate legislative effective date. | [Ruling](https://www.rd.go.th/25561.html). Explicitly rejects claiming in the earlier royalty-payment month. |

### 3. Amendments

Act 53 is a substantive **2021** change: applying pre-September-2021 advice indiscriminately to all foreign digital purchases is wrong. Notification 236 changed form authority in **2020**. The **2024** internet extension, as amended in **2024–2025**, governs eligible electronic deadlines; the consolidated amendments concerning platform reports and annual withholding returns do not move the VAT credit to a different month. No further general amendment changing the payment/remittance distinction was found through the cut-off. Rate extensions are in R-20.

### 4. Software implications

- Capture supplier jurisdiction, service type, evidence of Thai use, recipient's VAT status at the relevant date, supplier payment dates/instalments, currency, THB tax base, applied rate, filing channel and RD receipt date/number.
- Keep separate states for accrued expense, foreign payment, VAT remittance payable, actual remittance and eligible input credit. Do not automatically net reverse-charge VAT into the payment month's ภ.พ.30.
- Generate deadlines from the payment month and the valid channel-specific extension, not the expense posting date. The internet concession has eligibility conditions, including restrictions where the original filing was on paper.
- Prevent claiming before remittance. Reconcile principal paid to the RD receipt; exclude penalties/surcharge from input VAT.
- In the example above, enforce September ภ.พ.36 payment-period identification and October input-credit recognition.
- Flag foreign supplier VAT charged to a registered recipient for correction/review rather than assuming it substitutes for ภ.พ.36.

These controls are implementation inferences. Currency conversion, contractual gross-up and unusual settlement mechanisms require separately sourced rules.

### 5. Confidence

**High for the ordinary payment tax point, filing deadline and remittance-month input credit; Medium for transaction classification.** Evidence that a service is used wholly abroad, exempt, supplied through a Thai establishment, or outside the statutory electronic-service definition changes the treatment.

### 6. Open points

The six-subsection rule does not determine the facts of Thai use, mixed-country use, barter/set-off settlement, or the correct currency conversion for every contract. Those should be reviewable inputs. A foreign invoice by itself neither proves the remittance nor establishes the Thai input-credit month.

## R-10 — VAT-registration threshold and monitoring

### 1. Answer

The small-business exemption ceiling is **฿1,800,000 per year**. Exceeding it triggers an application for VAT registration **within 30 days of the excess date** under ม.85/1(1). Exactly ฿1,800,000 does not exceed the ceiling. For a company, “year” means its **accounting period**, with the first period running from commencement of the VAT-taxable business to the accounting-period end; it is not automatically a rolling twelve-month test. [Decree 432, sections 4–5](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc432.pdf), [ม.85/1](https://www.rd.go.th/5208.html)

Measure the VAT tax base of the entity's otherwise VAT-taxable sales/services, including zero-rated taxable activities, rather than profit or every accounting credit. Genuine exempt/out-of-scope activity is classified separately. Include qualifying sales across branches and channels; selling a business asset may itself be a taxable sale. Capital contributions and loan principal are not sales consideration merely because cash was received. These conclusions follow from the taxable-business exemption and the Code's definitions and valuation rules. [ม.77/1, 77/2, 79](https://www.rd.go.th/5205.html), [ม.80/1, 81/1](https://www.rd.go.th/5206.html)

Use the applicable VAT tax point, not simply accrual accounting revenue. For services, old receivables collected in the current period can matter; special tax-point rules and earlier triggering events must be considered. The RD ruling also confirms that making the registration application within 30 days does **not** eliminate VAT exposure between losing the exemption and effective registration. [กค 0702/พ./1315](https://www.rd.go.th/40589.html)

A below-threshold taxable business may elect registration under the statutory voluntary-registration route. An independently exempt business does not become taxable solely because total receipts exceed ฿1.8 million. Nonregistration also does not remove separate imported-service obligations; see R-07.

### 2. Legal basis

| Source and provision | Issuer, date and effective date | URL |
|---|---|---|
| **ประมวลรัษฎากร**, ม.77/1–77/2, 78–78/1, 79, 81/1, 81/3 and 85/1(1) | National legislation; กรมสรรพากร administers. Consolidated text inspected; individual original enactment dates not independently verified. | [Scope/timing/value](https://www.rd.go.th/5205.html), [exemption/election](https://www.rd.go.th/5206.html), [registration](https://www.rd.go.th/5208.html). |
| **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดมูลค่าของฐานภาษีของกิจการขนาดย่อม ซึ่งได้รับยกเว้นภาษีมูลค่าเพิ่ม (ฉบับที่ 432) พ.ศ.2548**, ม.2, 4–6 | Royal enactment; Finance Minister administers. Dated 21 January 2005; Gazette 26 January 2005; effective 1 April 2005. | [Gazette copy at RD](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc432.pdf). |
| **ข้อหารือกรมสรรพากร กค 0702/พ./1315 เรื่อง ภาษีเงินได้ กรณีมูลค่าฐานภาษีที่จะต้องจดทะเบียนภาษีมูลค่าเพิ่ม**, แนววินิจฉัย | กรมสรรพากร; 19 February 2009. Fact-specific interpretation; no separate commencement date. | [Ruling](https://www.rd.go.th/40589.html). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 245) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไขเกี่ยวกับการยื่นคำขอจดทะเบียนภาษีมูลค่าเพิ่ม และการออกใบทะเบียนภาษีมูลค่าเพิ่ม**, ข้อ 1–3 | อธิบดีกรมสรรพากร; dated/effective 14 September 2022; Gazette 26 October 2022. | [No.245](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat245A.pdf). |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 246) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไขเกี่ยวกับการยื่นคำขอจดทะเบียนภาษีมูลค่าเพิ่มผ่านระบบเครือข่ายอินเทอร์เน็ต และการออกใบทะเบียนภาษีมูลค่าเพิ่ม**, ข้อ 1–6 | อธิบดีกรมสรรพากร; dated/effective 14 September 2022; Gazette 26 October 2022. | [No.246](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat246A.pdf). |

### 3. Amendments

No **2020–2026** amendment changing the ฿1.8 million ceiling, company accounting-period definition or 30-day application deadline was found. The **2022** Notifications 245–246 amended registration procedures, including a specific Thai individual online-business/condominium case and administrative/document requirements; they did not increase the threshold. **Act 53 (2021)** changed foreign electronic-service registration/remittance arrangements, not the ordinary domestic SME threshold. Form authority also changed in **2020** under Notification 236, cited in R-07. These distinctions matter when adapting registration workflows.

### 4. Software implications

Recommended monitoring:

- Record entity type, commencement date, accounting-period boundaries, VAT registration status and effective date; retain historical states.
- Maintain a VAT-base ledger separate from the profit-and-loss revenue total. Classify taxable standard-rate, zero-rate, exempt and out-of-scope entries and store why each is included/excluded.
- Aggregate across all branches and sales channels of the same legal person. Reconcile marketplace gross sales and commissions instead of using only net bank settlements.
- Compute cumulative qualifying base within the relevant accounting period and detect the **first date greater than ฿1,800,000**. Preserve the triggering transactions and a 30-day registration task. A configurable early-warning threshold is a product choice.
- Track potential tax exposure from threshold crossing separately from permission to issue tax invoices. Do not offer an automatic tax-free 30-day grace period.
- Preserve below-threshold status without disabling import/reverse-charge checks. Do not cancel an existing registration automatically when a later period's turnover falls.

### 5. Confidence

**High for amount, annual period and registration deadline; Medium for classifying unusual receipts.** A transaction-specific exemption, deemed-supply rule, revised threshold decree or changed accounting period may alter the calculation.

### 6. Open points

Unusual asset transfers, subsidies, compensation, agency collections, extended/changed accounting periods and borderline taxable/exempt bundles require their own legal classification. The sources establish a tax-base test; they do not justify including every bank deposit or excluding every non-operating revenue account.

## R-12 — Excess input VAT: carry-forward or refund

### 1. Answer

A registered business with excess eligible input VAT can **carry the remaining credit into the immediately following month or request repayment**. Continued month-to-month carry-forward is available while a balance remains; the decree found does not impose a general twelve-month expiry. Do not use the same amount both as a refund claim and as an available carry-forward. [ม.84](https://www.rd.go.th/5207.html), [Decree 242, section 3](https://www.rd.go.th/2381.html)

On an ordinary ภ.พ.30, elect repayment through the refund portion of the return. Under the current printed instructions, failure to sign for repayment means carry-forward. “Cash refund” describes repayment rather than credit; RD's 2025 form identifies **PromptPay bank transfer as the principal repayment channel**. [Current ภ.พ.30](https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf)

The next month's ordinary return puts the unrefunded brought-forward balance in **item 10, ภาษีที่ชำระเกินยกมา**, separately from current-month input VAT. It offsets current tax payable or adds to the current excess. Additional returns are different: brought-forward credit is not used in their calculation, and an unsigned additional-return refund requires **ค.10**, rather than automatic carry-forward. The three-year refund periods in ม.84/1 remain relevant; they are distinct from uninterrupted credit carry-forward. [Current instructions](https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf), [ม.84/1](https://www.rd.go.th/5207.html)

### 2. Legal basis

| Source and provision | Issuer, date and effective date | URL |
|---|---|---|
| **ประมวลรัษฎากร**, ม.82/3, ม.83/4, ม.84 and ม.84/1 | National legislation; กรมสรรพากร administers. Consolidated text inspected; individual original enactment dates not independently verified. | [Credit calculation](https://www.rd.go.th/5206.html), [returns/refunds](https://www.rd.go.th/5207.html). |
| **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการนำเครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีไปชำระภาษีมูลค่าเพิ่ม (ฉบับที่ 242) พ.ศ.2534**, ม.3 | Royal enactment; Finance Minister administers. Dated 25 December 1991; RD HTML reports Gazette 26 December 1991. Its section 2 displays 1 January 2534 (1991), an apparent historical transcription issue; original scan's commencement year was not verified. | [HTML legal text](https://www.rd.go.th/2381.html), [official scan](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc242.pdf). The unresolved historical date does not affect its application in 2026. |
| **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 236) เรื่อง กำหนดแบบเกี่ยวกับภาษีมูลค่าเพิ่ม**, ข้อ 2(17), 3 | อธิบดีกรมสรรพากร; 22 October 2020, effective for filings from that date; Gazette 9 November 2020. | [Notification](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat236.pdf). |
| **แบบ ภ.พ.30 และคำแนะนำการกรอกและยื่นแบบ ภ.พ.30**, items 8–12 and การขอคืนภาษี | กรมสรรพากร; form printed 2568 (2025), file version 010968. A separate legal commencement date for that print version was not identified. | [Current form and reverse-side instructions](https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf). |
| **ข้อหารือกรมสรรพากร กค 0702/พ.1383 เรื่อง ภาษีมูลค่าเพิ่ม**, credit-carry/refund ruling | กรมสรรพากร; 2021 ruling. Exact signed day/month not verified here; a fact-specific ruling, not a legislative commencement date. | [Official ruling](https://rd.go.th/64538.html). Shows that broken filing/credit continuity cannot simply be repaired by unilateral carry-forward. |

### 3. Amendments

No **2020–2026** change to the basic carry-forward/refund election was found. **Notification 236 (2020)** replaced earlier form authority. The **2025** form updates repayment presentation, including PromptPay, while retaining items 10–12 and the distinction for additional returns. The **2021** ruling cited above concerned relief on its facts; it is not a general extension of refund limitation periods or permission to restart a broken credit chain.

### 4. Software implications

For an ordinary return, let `O` be current output VAT, `I` current eligible input VAT and `C` valid credit brought forward:

```text
item 8  = max(O - I, 0)
item 9  = max(I - O, 0)
item 10 = C
item 11 = max(item 8 - C, 0)
item 12 = max(C - item 8, 0) + item 9
```

Example: previous credit ฿10,000, current output ฿7,000 and input ฿3,000 produce items 8 = ฿4,000, 10 = ฿10,000, 11 = zero and 12 = ฿6,000. If carried forward, the next ordinary return starts with ฿6,000 in item 10. This is an arithmetic illustration of the cited form.

Recommended controls: keep filing-month credit movements and the return evidence; reserve an amount when a refund is requested; prevent duplicate consumption; track filing-unit/branch consolidation; and require review of amendments affecting subsequent returns. Separate additional-return calculation from the ordinary workflow, and retain refund request date, limitation calculation, status and repayment details. Penalty/surcharge calculations and items 13–16 require their own workflow.

### 5. Confidence

**High for the election and ordinary-return field mapping; Medium for historical commencement metadata and repairing broken carry-forward chains.** An amended official form, corrected decree scan or taxpayer-specific relief can change procedural details.

### 6. Open points

The historic commencement year of Decree 242 needs image-level verification. The materials do not support a guaranteed repayment time or unconditional reinstatement of credit omitted from intervening returns. The remedy for an interrupted chain depends on the returns and limitation periods, not only the general ledger balance.

## R-20 — Current VAT rate, decree, expiry and effective-dated tables

### 1. Answer

**As of 14 October 2026, the ordinary combined VAT charge remains 7%.** The national component is **6.3%**, with **0.7% local tax**. The latest extension found is **พระราชกฤษฎีกาฯ (ฉบับที่ 807) พ.ศ.2569**, effective **1 October 2026**, extending the reduced-rate period through **30 September 2027**. It replaces section 4 of Decree 646 as previously amended by Decree 799. [Gazette No.807](https://ratchakitcha.soc.go.th/documents/126052.pdf), [RD decree register](https://www.rd.go.th/1603.html)

The local component is explained in RD's SME guidance; use that source for the composition, not its superseded 2023 expiry. Zero-rated transactions and exempt transactions remain distinct from the ordinary 7% charge. [RD SME VAT guide](https://rd.go.th/fileadmin/user_upload/SMEs/infographic/SME_lv3_1.pdf), [ม.80–81](https://www.rd.go.th/5206.html)

The rate reduction is enacted by **Royal Decree under ม.80** and published in the **ราชกิจจานุเบกษา**. Cabinet approval, a press release or an RD news date is not itself a substitute for the operative instrument. Select the rate by the legally relevant **VAT liability date**, within the decree's effective period. Do not treat the 7% reduction as permanent or infer the precise post-expiry combined rate without checking the then-operative national and local provisions.

### 2. Legal basis

| Source and provision | Issuer, date and effective date | URL |
|---|---|---|
| **ประมวลรัษฎากร**, ม.80, 80/1 and 81 | National legislation; กรมสรรพากร administers. Consolidated text inspected; original enactment metadata not independently verified. ม.80 specifies the unreduced national rate and the Royal Decree power. | [Code](https://www.rd.go.th/5206.html). |
| **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ.2569**, ม.2–3, substituting ม.4 of No.646 | Royal enactment under ม.80, countersigned by the Prime Minister; dated 20 August 2026; Gazette volume 143, part 50 ก, 23 August 2026, pp.20–22; effective 1 October 2026. Reduced period ends 30 September 2027. | [Gazette original](https://ratchakitcha.soc.go.th/documents/126052.pdf), [RD copy](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf). PDF text extraction is partly corrupted; RD's legal register independently confirms the decree number and new expiry. |
| **คู่มือภาษีมูลค่าเพิ่ม (Value Added Tax: VAT) ที่ผู้ประกอบการ SME ควรรู้**, introductory rate explanation | กองบริหารภาษีธุรกิจขนาดกลางและขนาดเล็ก, กรมสรรพากร; exact publication date not stated. Guidance, not an enactment. Refers to No.724's historical period through September 2023. | [RD guide](https://rd.go.th/fileadmin/user_upload/SMEs/infographic/SME_lv3_1.pdf). Used only for 6.3% + 0.7% composition. |

The historical decrees in the following table all have the Thai document title **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม**, with the listed number/year. Each is a Royal enactment under ม.80; section 2 states commencement and section 3 replaces section 4 of No.646. The table supplies their source metadata and amendment effect.

### 3. Amendments

| Amendment | Enactment date; Gazette date | Effective date | Reduced-rate expiry under that amendment | Primary text |
|---|---|---|---|---|
| **ฉบับที่ 715 พ.ศ.2563** | 21 September 2020; 23 September 2020 | 1 October 2020 | 30 September 2021 | [715](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc715.pdf) |
| **ฉบับที่ 724 พ.ศ.2564** | 26 August 2021; 27 August 2021 | 1 October 2021 | 30 September 2023 | [724](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc724.pdf) |
| **2022** | No separate general extension identified; No.724 covered this year | — | 30 September 2023 | [724](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc724.pdf) |
| **ฉบับที่ 780 พ.ศ.2566** | 15 September 2023; 16 September 2023 | 1 October 2023 | 30 September 2024 | [780](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc780.pdf) |
| **ฉบับที่ 790 พ.ศ.2567** | 19 September 2024; 20 September 2024 | 1 October 2024 | 30 September 2025 | [790](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc790.pdf) |
| **ฉบับที่ 799 พ.ศ.2568** | 13 September 2025; 14 September 2025 | 1 October 2025 | 30 September 2026 | [799](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc799.pdf) |
| **ฉบับที่ 807 พ.ศ.2569** | 20 August 2026; 23 August 2026 | 1 October 2026 | **30 September 2027** | [807](https://ratchakitcha.soc.go.th/documents/126052.pdf) |

These amendments extend the reduced period without changing the ordinary combined 7% rate. Using only No.799 would leave the software with an obsolete 30 September 2026 expiry. The RD new-law register records No.807 on 24 August 2026; that website posting date is distinct from its Gazette and effective dates. [RD new-law entry](https://www.rd.go.th/23/page-2.html)

### 4. Software implications

Recommended rate-table fields: jurisdiction, transaction classification, national rate, local component, combined rate, instrument number, Gazette URL/date, effective start, inclusive end, enactment date, verification status and superseded version.

- Use `0.07` as the ordinary combined rate for applicable tax points through **2027-09-30** under the current extension. Preserve historical intervals and the source of each extension even though the numeric rate is unchanged.
- Choose the interval from the VAT tax point, including payment-triggered imported services. Posting date, return filing date and cash receipt from RD are not general rate-selection substitutes.
- Keep zero-rate and exempt classifications separate. Zero output tax does not establish the same input-credit treatment for both.
- Require review before the verified rate interval ends. Do not silently extend 7% indefinitely or automatically change all invoices based solely on an expired announcement.
- Preserve original tax treatment when correcting historic transactions, and route transition-specific debit/credit-note questions for review.
- Convert Buddhist Era dates deliberately (`2569 = 2026`), preserve the original date text, and distinguish inclusive legal end dates from an implementation's exclusive end boundary.

### 5. Confidence

**High for the continued ordinary 7% charge and 30 September 2027 expiry; Medium for fully verified image-level metadata.** No.807 appears both in RD's legal register and in the official Gazette. Some recent PDF text layers use corrupted font mappings, so the precise transcription of signing dates should receive a visual check before being used as archival metadata. A later published decree or a transaction-specific exemption would change the applicable table.

### 6. Open points

No extension beyond **30 September 2027** was established by this cut-off. The exact post-expiry combined fallback rate and transition treatment should be verified from the then-operative instruments, rather than inferred from the current reduction. The underlying local-tax enactment and clause were not independently retrieved; the 0.7% component here is supported by RD's own guidance, with no invented section citation.
