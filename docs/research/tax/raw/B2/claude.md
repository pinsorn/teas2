# B2 research - Claude answer (as of 2026-10-14)

Method note. WebFetch returns text summarised by a small model, not the raw page. Every "quote" below taken from an rd.go.th HTML page is therefore a summariser's rendering of the page and is flagged "(fetched, paraphrase risk)". Where I downloaded a PDF and extracted its text layer locally (ภ.พ.30 form instructions, ภ.พ.36 form instructions, RD seminar slides, RD tax-invoice handbook, RD refund guide, English translation of Act 53) I say "text extracted". The Royal Gazette PDF of Decree 807 has a broken font map: only the gazette header was readable, the operative sections were not. I did not find or open any ratchakitcha.soc.go.th or krisdika.go.th page for these rules; everything primary comes from rd.go.th. Rulings found by search are cited only where I opened them.

Summary of confidence: R-01 Medium, R-05 High (rule) / Medium (6-month vs 3-year mechanics), R-07 High, R-10 High (amount) / Medium (what revenue counts), R-12 High, R-20 High (rate to 30 Sep 2027) / Medium (decree 807 operative text unread).

---

## R-01 - VAT on a tax invoice: per line or on total; satang rounding

### 1. Answer
- No section of the Revenue Code I could open prescribes per-line versus total computation. The Code (ม.79, ม.82/4, ม.86/4) says VAT is computed on the tax base (value of goods/services at the rate) and the tax invoice must show "the VAT amount computed from the value of the goods or services", separately from the value. A search of ม.77/1-79/7 found no rounding wording (fetched, paraphrase risk).
- The only rounding rule found is in คำสั่งกรมสรรพากร ที่ ป.86/2542 ข้อ 4(6): the VAT amount is rounded to 2 decimals using the third decimal: below 5 drop it; 5 or more round up. Worked examples in the order: 7/107 x 100 = 6.542 shown as 6.54; 7/107 x 180 = 11.775 shown as 11.78. That is half-up on the satang, which equals half-away-from-zero for positive amounts.
- If the VAT shown on the invoice differs from the computed amount because of that rounding, the registrant must pay the VAT "computed from the value" (ข้อ 4(6) last paragraph, fetched, paraphrase risk). The buyer (ข้อ 10) may claim the computed VAT if the invoice figure is higher, and the invoice figure if it is lower; a difference not caused by rounding blocks the credit and needs a corrected invoice.
- Per line vs total: ป.86/2542 does not say. The text speaks of "the VAT computed from the value of the goods or services" (singular value) and, for multi-sheet invoices (ข้อ 9), puts the total value and total VAT only on the last sheet. The reading that fits both is: the legally operative figure is VAT on the invoice taxable total, rounded once. Per-line VAT is not required by ม.86/4 (it requires VAT amount, separately from value, not per item).
- Is per-line half-away-from-zero acceptable? Only conditionally. Rounding rule itself (half-up at 3rd decimal) is the same as half-away for positive numbers. But if each line is rounded and the lines are summed, the invoice VAT can differ by a few satang from VAT computed on the total. ข้อ 4(6) and ข้อ 10 tolerate a rounding-caused difference (taxpayer pays the computed amount; buyer claims the lower of the two), so it is not fatal, but it creates a compliance wrinkle. No ruling that blesses per-line summing was found.

### 2. Legal basis
- ประมวลรัษฎากร ม.86/4 (invoice contents; item (6) VAT amount separately from value) - กรมสรรพากร page https://www.rd.go.th/5208.html (fetched, paraphrase risk). Quote: "จำนวนภาษีมูลค่าเพิ่มที่คำนวณจากมูลค่าของสินค้าหรือของบริการ" is how ป.86/2542 phrases it.
- ประมวลรัษฎากร ม.79 (tax base) and ม.77/1 - https://www.rd.go.th/5205.html (fetched, paraphrase risk); no rounding wording found.
- คำสั่งกรมสรรพากร ที่ ป.86/2542 (เรื่อง การออกใบกำกับภาษี ... ), issued by กรมสรรพากร 19 July 2542 (1999); amended in ข้อ 1 by ป.155/2560 effective 26 Jan 2560; no amendment to ข้อ 4, 9, 10 shown on the page; https://www.rd.go.th/3568.html (fetched twice, paraphrase risk; search snippet cited "ข้อ 6" but the page itself places the rounding rule in ข้อ 4(6) - I trust the page). Quotes: "ให้ปัดเศษนั้นทิ้ง" / "ให้ปัดเศษขึ้น".
- Press report only (not law): Revenue Dept deputy DG said no rule requires rounding 50 satang up to 1 baht; https://www.isranews.org/isranews-news/77455-mallikarrrrr.html (secondary).

### 3. Amendments (2020-2026)
None found for ป.86/2542 ข้อ 4(6) or ข้อ 10; the only amendment listed on the page is ป.155/2560 (ข้อ 1). Act 53 B.E. 2564 changed e-service rules but not rounding (text extracted from English translation). Not verified: a possible later RD order on e-Tax invoices touching rounding.

### 4. Software implications
- Use exact decimal arithmetic (never binary floating point). Round VAT once per invoice with round-half-up at the third decimal: ROUND_HALF_UP(x, 2) on the positive magnitude.
- Compute invoice VAT = round(sum of taxable line net values x rate). VAT-inclusive prices: VAT = round(inclusive total x 7/107) (rate/(100+rate)); do not derive per line then sum.
- Per-line VAT may be displayed only as informational; store the invoice-level VAT as the authoritative "ภาษีขาย" figure and have the sales/purchase tax report and ภ.พ.30 line 5 sum the invoice-level amounts.
- Credit/debit notes: compute on the magnitude and apply the sign afterwards (so -x rounds symmetric); document this as a design choice because the order is silent on negatives.
- Purchase side: if the vendor's printed VAT differs from computed by rounding, claim per ข้อ 10 (lower of printed and computed); if the difference is more than rounding, flag as "defective invoice - cannot claim".
- Multi-page invoices: totals only on last sheet.

### 5. Confidence: Medium
High that half-up at 3rd decimal is the rule. Medium on per-line vs total because no source says it. Would change: a ruling (ข้อหารือ) on per-line summation, or a revised order.

### 6. Open points
Per-line vs total is not decided by any source I opened; negative-amount rounding is not addressed; whether rounding applies to the VAT base converted from foreign currency (ม.79/5) was not checked; no database search of rulings by keyword was possible (rd.go.th rulings DB not searchable via my tools).

---

## R-05 - Input VAT: claim window, non-registered vendor, forbidden input VAT (ม.82/5), qualifying documents

### 1. Answer
- Basic rule: input tax is claimed in the tax month stated on the tax invoice (ม.82/3; RD slide: "ให้ใช้เป็นภาษีซื้อในเดือนภาษีที่ระบุในใบกำกับภาษี", text extracted). Net of output less input per month; excess is a credit (see R-12).
- Late claim window: if input tax was not claimed in that month for a reason the Director-General allows, it may be claimed in a later month. Three reasons (ประกาศ VAT ฉบับที่ 4 ข้อ 1): trade-custom necessity; force majeure; tax invoice received in a month other than the month on the invoice. Limit under ฉบับที่ 4 ข้อ 2: not later than six months counted from the month after the invoice month, and the registrant must write "ถือเป็นภาษีซื้อในเดือนภาษี..." on the invoice. Beyond six months: ม.82/3 last paragraph (as shown on rd.go.th) caps any later claim at three years from the invoice date; RD seminar slide says an invoice received after six months but within 3 years can be used only in the month stated on the invoice, by a supplementary return (ม.83/4) and only as a cash refund (text extracted from RD slides; the slide is a lecture, not law).
- Vendor not VAT-registered: such a person has no right to issue a tax invoice (RD handbook: "ห้ามบุคคลซึ่งมิใช่ผู้ประกอบการจดทะเบียน" ออกใบกำกับภาษี; text extracted). An invoice issued by a person without that right is forbidden input tax under ม.82/5(5). So VAT charged by an unregistered vendor can never be input tax; software must treat the whole gross amount as cost (for corporate income tax purposes it is an expense if it meets the ordinary deductibility tests - not checked here).
- Forbidden input VAT, ม.82/5 (all text from https://www.rd.go.th/5206.html, fetched, paraphrase risk): (1) no tax invoice, or cannot show it (exception where the Director-General's conditions are met, e.g. ประกาศ ฉบับที่ 17); (2) invoice incorrect or incomplete in a material respect; (3) not directly related to the business; (4) entertainment ("รายจ่ายเพื่อการรับรอง") or similar; (5) invoice issued by someone without the right to issue; (6) others the Director-General prescribes with Minister's approval = ประกาศ VAT ฉบับที่ 42 (passenger cars of <=10 seats and related goods/services; abbreviated tax invoices ม.86/6, ม.86/7; non-VAT activities; apportioned input tax; certain building-construction input tax; defective printing/copy/altered full-form invoices; election when VAT revenue >=90%, etc.; https://www.rd.go.th/3398.html fetched, paraphrase risk).
- Treatment as cost: ม.65 ตรี (6 ทวิ) of the Code makes some forbidden input VAT non-deductible for CIT; entertainment input VAT and those prescribed by พ.ร.ฎ. ฉบับที่ 243 พ.ศ.2534 (ม.82/5(6) and ประกาศ 42 items) are deductible expenses; the RD slide lists which: entertainment (82/5(4)), passenger cars, abbreviated invoices, non-VAT-activity input tax, apportioned part, etc. are "ภาษีซื้อต้องห้ามที่ถือเป็นรายจ่ายได้", whereas 82/5(1),(2),(3),(5) are non-deductible expenses; plus a claimable-but-unclaimed input tax is also a non-deductible expense (ม.65 ตรี (6 ทวิ)) (text extracted from the RD seminar PDF; I did not open the ม.65 ตรี text itself).
- Qualifying documents: full-form tax invoice (ใบกำกับภาษี) meeting ม.86/4, original (copies and "เอกสารออกเป็นชุด" copies are forbidden per ประกาศ 42 and ruling กค 0811/พ.4711 per search snippet only); debit note (ใบเพิ่มหนี้) and credit note (ใบลดหนี้) where applicable; customs import receipts and the Revenue Dept receipt for tax remitted by ภ.พ.36 (ม.77/1(18), per RD rulings - see R-07). Abbreviated tax invoice never qualifies (ม.82/5(6) + ประกาศ 42 ข้อ 2(2)). E-Tax invoices: Act 53 rewrote ม.3 เศษ to permit electronic tax invoices by ministerial regulation (translation text extracted); the e-Tax invoice regulations themselves were not opened.

### 2. Legal basis
- ประมวลรัษฎากร ม.82/3, 82/4, 82/5 - กรมสรรพากร https://www.rd.go.th/5206.html (page last updated 30-10-2023, fetched, paraphrase risk). Quote: "ภาษีซื้อตามใบกำกับภาษีซึ่งออกโดยผู้ที่ไม่มีสิทธิออกใบกำกับภาษี" (ม.82/5(5)).
- ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 4), signed 25 Dec 2534, effective 1 Jan 2535; amended by ฉบับที่ 76 effective 1 May 2541 (content of change not shown) - https://www.rd.go.th/3417.html (fetched, paraphrase risk). Quote: "ไม่เกินหกเดือนนับแต่เดือนถัดจากเดือนที่ออกใบกำกับภาษี".
- ประกาศอธิบดี ฉบับที่ 42, signed 29 Dec 2535, effective next day (items 2(5),(6) from 1 Jan 2536); many later amendments (ฉบับที่ 50 ... 252) - https://www.rd.go.th/3398.html (page updated 2 Oct 2023).
- ประกาศอธิบดี ฉบับที่ 17 (no-invoice exceptions): content seen only via a search snippet (https://www.rd.go.th/3409.html appeared in results; I did not open it).
- พระราชกฤษฎีกา ฉบับที่ 243 พ.ศ.2534 and ม.65 ตรี (6 ทวิ): cited via the RD seminar slides https://www.rd.go.th/publish/seminar/25601121VAT_document.pdf (RD Legal Division, 2017; text extracted; a lecture deck, not law).
- RD tax-invoice handbook https://www.rd.go.th/fileadmin/user_upload/ebook/taxinvoice.pdf (text extracted) for the ban on non-registered persons issuing tax invoices and penalties (3 months-7 years, fine 2,000-200,000 baht, 2x penalty surcharge).

### 3. Amendments (2020-2026)
ประกาศ 42 has amendments through ฉบับที่ 252 (page lists ฉบับที่ 244, 250, 252 with effective dates not shown; they concern clause 2(4) building-construction exceptions and debt-restructuring), none that change the main list. ม.82/5 itself shows no 2020-2026 amendment text on the RD page, but the page's decree list stops at decrees of 2564, so it may be stale. Act 53 B.E. 2564 changed ม.82/13 (foreign e-service providers) and ม.86/1 (no tax invoices for them); a foreign e-service provider registered under that scheme does not issue tax invoices, so a Thai business buyer pays it as a consumer; Thai VAT-registered buyers of e-services from abroad use ม.83/6 (R-07).

### 4. Software implications
- Per purchase document store: issue date, "tax month" on invoice, vendor TIN/branch, vendor VAT status at invoice date, document type (full invoice / abbreviated / receipt / import / ภ.พ.36 receipt), original vs copy flag, completeness flags per ม.86/4 items.
- Auto-class: claimable only if full-form tax invoice from a VAT-registered vendor with all ม.86/4 items, original, related to the business, and not in ประกาศ 42 list. Else "forbidden", with sub-reason and a cost-treatment flag (deductible expense vs not).
- Claim window: default month = invoice month. Allow later claim with a reason code (1-3 above), enforce <= 6 months after the month following the invoice month, require the annotation; beyond that up to 3 years route to a supplementary-return/refund workflow with a warning. Dates are month-granular.
- Mixed-use apportionment and passenger-car rules need configuration (out of this batch).

### 5. Confidence: High on forbidden list and ม.82/5 text; Medium on the 6-month / 3-year interplay (the ม.82/3 wording I saw says three years; ประกาศ 4 says six months; the slide reconciles them as I described but I did not read a ruling that confirms the reconciliation). Would change: a current RD notice replacing ประกาศ 4, or a ruling on late claims.

### 6. Open points
Exact content of ประกาศ ฉบับที่ 76 amendment; ประกาศ ฉบับที่ 17 text; treatment of invoices from vendors who were de-registered; CIT treatment of input VAT on unregistered-vendor purchases is a different tax and was not verified; ม.65 ตรี text not opened.

---

## R-07 - Reverse charge ม.83/6 and ภ.พ.36

### 1. Answer
- Who: a person in Thailand that pays for goods or services to a foreign business, in the cases of ม.83/6 (currently, after Act 53: (2) foreign service used in Thailand where the provider supplies an electronic service to a VAT registrant, or a non-electronic service to any consumer), must remit the VAT. The foreign supplier electronic-service-to-non-registrant case is outside ม.83/6: the provider (or platform) registers and files under ม.82/13 and ม.83.
- When due: at payment. The VAT liability for the payer arises when it pays (ม.83/6 (2) "เมื่อชำระราคาค่าบริการ" per search snippet; ป.104/2544 cl.3). File ภ.พ.36 and remit within 7 days after the end of the month in which the payment is made (ภ.พ.36 form instructions, text extracted: "ให้นำส่งเงินภาษีภายใน 7 วัน นับแต่วันสิ้นเดือนของเดือนที่จ่ายเงิน"). So payment in March -> due 7 April. Late: surcharge 1.5% per month or part (form instructions).
- Tax base and rate: the amount paid (form line 1 "จำนวนเงินที่จ่ายจริง") times the VAT rate then in force; ภ.พ.36 lines: amount paid, VAT to remit, surcharge, penalty. Separate ภ.พ.36 per recipient and per payment type.
- Claim as input tax: if the payer is VAT-registered, the VAT remitted is input tax and the Revenue Dept receipt is treated as the tax invoice. It is claimed in ภ.พ.30 for the tax month in which the ภ.พ.36 tax was remitted, not the month of service or payment unless these coincide (ป.104/2544 cl.5; rulings กค 0706(กม.07)/พ./868 of 13 Oct 2547 and กค 0702พ./2693 of 3 Apr 2552: "ในเดือนที่มีการนำส่งภาษี"). Practical: pay Mar -> file/remit by 7 Apr (April tax month) -> claim in the April ภ.พ.30 (due 15 May, or 23 May if e-filed). If filed (early) in the same month as the payment, claim in that month.
- Non-registered payer (e.g., below threshold) still must remit via ภ.พ.36 but cannot claim; the VAT is cost.
- Consequence: no input tax if the payment is made without remitting; remitting when not liable -> refund under ม.84/1 per ruling 0706/พ./10129 (search snippet only).

### 2. Legal basis
- ประมวลรัษฎากร ม.83/6 (as amended by พ.ร.บ.แก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564, given 9 Feb 2564; published Feb 2564; sections 4-8, 10 effective for payments from the first day of the 7th month after the month of publication, i.e. 1 Sep 2564 - computed from the translation text, since the translation says "first date of the seventh month after the month ... published") - English translation (non-official, HLB) https://www.hlbthai.com/wp-content/uploads/2022/04/Eng_e-Service.pdf (text extracted). RD page notes ม.83/6 amended by Act 53 effective 11 Feb 2021 with transitional rules (https://www.rd.go.th/5207.html, fetched, paraphrase risk). The Thai original in the Gazette was not opened.
- คำสั่งกรมสรรพากร ที่ ป.104/2544 (signed 7 Feb 2544; amended by ป.116/2545; page updated 10 Feb 2022) - https://www.rd.go.th/3549.html (fetched, paraphrase risk). Quote: "ภายในเจ็ดวันนับแต่วันสิ้นเดือนของเดือนที่จ่ายเงินให้กับผู้ประกอบการ".
- แบบ ภ.พ.36 (version dated 1 Sep 2568) and instructions - https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp36_010968.pdf (text extracted). Files at สำนักงานสรรพากรพื้นที่สาขา (old order said district office).
- ข้อหารือ กค 0706(กม.07)/พ./868 (13 Oct 2547) https://www.rd.go.th/25561.html and กค 0702พ./2693 (3 Apr 2552) https://www.rd.go.th/41078.html (fetched, paraphrase risk).
- ม.77/1(18) (input tax definition) https://www.rd.go.th/5205.html (fetched; truncated).

### 3. Amendments (2020-2026)
Act 53 B.E. 2564 narrowed ม.83/6(2) to the two cases above and added the ม.82/13 regime for foreign e-service providers selling to non-registrants. This changes the answer: before Sep 2021 the payer remitted for any foreign service used in Thailand. I found no 2022-2026 change to the 7-day deadline; e-filing extension for ภ.พ.30 (23rd of next month, extended to 31 Jan 2570 per RD 2025 refund guide citing MoF notice (ฉบับที่ 8) of 1 Mar 2567) - I did not confirm that ภ.พ.36 e-filing gets any extension (the form says 7 days only).

### 4. Software implications
- Trigger a "foreign payment" workflow on payment date (not invoice date): payee country/non-resident flag, service type (electronic vs non-electronic), payee VAT-registered-in-Thailand flag (if provider has TH VAT registration under ม.82/13, no ภ.พ.36).
- Computed ภ.พ.36 due date = end of payment month + 7 days (adjust for weekend/holiday per general rules - not verified here); amount = payment x rate in force on payment date; round per R-01.
- Post: Dr VAT input (pending) / Cr VAT payable on filing; input tax claimable in the ภ.พ.30 of the month the ภ.พ.36 tax is remitted; produce an entry in the purchase-tax report using the RD receipt number/date as document.
- Validation: warn if ภ.พ.36 filed later than due (compute 1.5%/month surcharge); block input claim if no RD receipt reference or if payer is not registered.

### 5. Confidence: High (filing deadline and claim month are stated in a current RD form and consistent rulings). Medium for the exact case-split of ม.83/6(2) because I read an English translation, not the Thai text. Would change: a Thai-text check of Act 53 s.7 or a post-2021 RD order changing the claim month.

### 6. Open points
Which month is the "tax month" if the ภ.พ.36 is filed late; treatment of prepayments; withholding tax interplay; whether payment via credit card / netting counts as payment; rulings after 2021 on the claim month not located.

---

## R-10 - VAT registration threshold (ม.85/1)

### 1. Answer
- Threshold: tax-base value of VAT-taxable sales or services exceeding 1,800,000 baht per year (ม.81/1 + พ.ร.ฎ. ฉบับที่ 432 พ.ศ.2548 ข้อ 4: "ไม่เกินหนึ่งล้านแปดแสนบาทต่อปี" is the exempt ceiling). Above the ceiling, the business must register.
- Measuring period (decree ข้อ 5): individuals and unincorporated bodies: the calendar year; juristic persons: the accounting period; for a business starting mid-year: from start date to year/accounting period end (fetched, paraphrase risk).
- When to register: within 30 days from the date the tax base exceeds the ceiling (ม.85/1; RD page and ruling กค 0702/7643 of 14 Oct 2557: "ภายในสามสิบวันนับแต่วันที่มูลค่าของฐานภาษี" exceeds). Form ภ.พ.01. Late registration -> tax from the date the threshold was crossed, with surcharge and penalty (ruling above).
- Which revenue: ม.81/1 refers to "มูลค่าของฐานภาษี" of taxable sales/services, so revenue from exempt supplies (ม.81) is outside the base. Whether 0%-rated sales (exports) count was not stated in any source I read; the base in ม.79 covers supplies subject to tax including at 0%, so my reading is that they count - Low confidence on this specific point.
- Voluntary registration is allowed below the threshold (ม.81/3(2), after notifying the Director-General; once registered under 85/1(2) can leave only by deregistration).
- What a non-VAT company should monitor: cumulative taxable receipts for the calendar year / accounting period (running total versus 1,800,000, with an early-warning level), by supply; the date the cumulative total first exceeds the ceiling (starting the 30-day clock); exempt vs taxable split; any new royal decree changing the ceiling (30 days from the new decree's effect also triggers registration per ม.85/1).

### 2. Legal basis
- ประมวลรัษฎากร ม.81/1 (floor of the small-business ceiling: not less than 600,000 baht per year), ม.81/3, ม.85/1 - https://www.rd.go.th/5206.html and https://www.rd.go.th/5208.html (fetched, paraphrase risk); ม.85/1 paraphrase: apply "ภายใน 30 วัน" from exceeding the ceiling or from a decree's effect.
- พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดมูลค่าของฐานภาษีของกิจการขนาดย่อมซึ่งได้รับยกเว้นภาษีมูลค่าเพิ่ม (ฉบับที่ 432) พ.ศ. 2548, given 21 Jan 2548, Gazette 26 Jan 2548, effective 1 Apr 2548; repeals ฉบับที่ 354 พ.ศ.2542 - https://www.rd.go.th/22674.html (fetched, paraphrase risk).
- ข้อหารือ กค 0702/7643, 14 Oct 2557 - https://www.rd.go.th/54144.html (fetched, paraphrase risk).
- Stale RD page showing 1,200,000 (last updated 21-03-2007; do not rely): https://www.rd.go.th/21166.html. I note it because the figure appears online; it predates decree 432.
- Search of 2026 news found no proposal or decree changing the 1.8 million ceiling (negative search result only).

### 3. Amendments (2020-2026)
None found to พ.ร.ฎ. 432. ม.85/20 added by Act 53 (e-registration regulations) does not change the threshold. Act 53 and a foreign e-service provider rule (ม.85/3(2) narrowing) are about foreign operators, who register regardless of the threshold.

### 4. Software implications
- Maintain a monthly rolling tax-base total per entity for the measuring period (calendar year for natural persons; accounting period for companies), excluding exempt supplies, with the threshold as an effective-dated parameter (1,800,000 from 1 Apr 2548).
- Alerts at configurable percentages; hard flag at crossing, store the crossing date and compute registration deadline = crossing date + 30 days.
- After registration: begin charging VAT from the registration effective date; the system must not retroactively issue tax invoices from before registration.
- Voluntary registration option stored separately.

### 5. Confidence: High on 1.8 million and 30 days; Medium on which revenue counts; Low on treatment of 0%-rated supplies. Would change: a new royal decree; RD guidance on counting exports.

### 6. Open points
Whether the 30-day clock for a company runs from the date cumulative receipts first exceed the ceiling within the accounting period (my reading) - rulings use "วันที่มูลค่าของฐานภาษีเกิน"; treatment of receipts versus accrual (the ceiling is stated as base value, rulings use "รายรับ"); treatment of mixed natural-person income under PIT 40(8) etc.

---

## R-12 - Excess input VAT in ภ.พ.30: carry forward vs refund

### 1. Answer
- When input tax exceeds output tax in a month the excess is a tax credit (ม.82/3 paragraph 3). The registrant either (a) carries the credit forward to pay VAT in later months, or (b) claims a cash refund.
- Choice is made on the ภ.พ.30 itself: if the registrant signs the box "การขอคืนภาษี" the excess is refunded (cash or bank transfer, with PromptPay as main channel); if not signed it is treated as an election to carry it forward to the next month (form instructions, text extracted: "จะถือว่าท่านขอนำภาษีที่ชำระเกินเดือนนี้ไปชำระภาษีมูลค่าเพิ่มในเดือนถัดไป"). In a supplementary return, an unsigned refund box does not mean carry-forward; refund then needs form ค.10.
- Next month's ภ.พ.30 shows it at line 10 "ภาษีที่ชำระเกินยกมา": this month's line 8 (tax payable) minus line 10 gives line 11 net tax payable; if line 10 exceeds line 8, or line 9 plus line 10, the result goes to line 12 "ภาษีสุทธิที่ชำระเกิน". The line 10 amount may not be used when filing a supplementary return. Sequence: line 5 output, line 7 input, line 8 = 5-7 (if positive), line 9 = 7-5 (if positive).
- Time limit to claim a refund: 3 years from the end of the filing deadline for that tax month (or payment date); a credit carried forward but unused, or an unsigned/duplicate form, uses form ค.10 (RD VAT refund guide 2025, text extracted).
- A refund request leads to RD review; documents (sales/purchase tax reports, original purchase invoices, bank statements).

### 2. Legal basis
- ประมวลรัษฎากร ม.82/3 para. 3, ม.84 (excess credit may be used under Royal Decree or refunded with the return under ม.83; supplementary return also) - https://www.rd.go.th/5206.html and https://www.rd.go.th/5207.html (fetched, paraphrase risk); ม.84 refers to พ.ร.ฎ. ฉบับที่ 242 พ.ศ.2534.
- พระราชกฤษฎีกา ฉบับที่ 242 พ.ศ.2534 (ว่าด้วยการนำเครดิตภาษีที่เหลืออยู่ในแต่ละเดือนภาษีไปชำระภาษีมูลค่าเพิ่ม), signed 25 Dec 2534, Gazette 26 Dec 2534, effective 1 Jan 2534 per its ม.2 - https://www.rd.go.th/2381.html (fetched, paraphrase risk). Quote: "มีสิทธินำเครดิตภาษีที่เหลืออยู่นั้นไปชำระภาษีมูลค่าเพิ่ม".
- แบบ ภ.พ.30 (version 1 Sep 2568) and instructions - https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf (text extracted). Line wording above comes from it (the form text still says rate "ร้อยละ 7").
- คู่มือผู้ประกอบการ กรณีขอคืนภาษีมูลค่าเพิ่ม (RD, 2025) - https://www.rd.go.th/fileadmin/user_upload/lorkhor/newspr/2025/vat_refund.pdf (text extracted).

### 3. Amendments (2020-2026)
No change to the carry-forward/refund rule found. Form changes only (PromptPay refund channel; new 2568 form). E-filing extension of ภ.พ.30 to the 23rd of the next month, extended to 31 Jan 2570 per the 2025 guide (MoF notice ฉบับที่ 8 of 1 Mar 2567); I did not verify whether a later extension exists as of 2026-10-14.

### 4. Software implications
- ภ.พ.30 builder must reproduce lines 1-16: line 8/9 from output/input; line 10 pulled from prior month's closing excess where the prior return elected carry-forward (and not refunded); lines 11/12; surcharge 1.5% per month for late filing; penalties.
- Per period store "refund elected? (signed)". If refund elected, line 10 for next month = 0. Supplementary returns must exclude line 10.
- Validate: carry-forward chain unbroken month to month; flag unused credit; 3-year refund-window countdown.
- Filing deadlines: paper/regular 15th of next month; e-filing 23rd (subject to extension notices) - make it a dated parameter.

### 5. Confidence: High (current RD form instructions). Would change: a new ม.84-based decree or a revised form.

### 6. Open points
ม.84 conditions for refund beyond what I read (full text was longer than the fetch limit); treatment of refund processing deadlines and interest (ม.84/1-84/4 not read); registrants with exports (fast-track refund rules) not covered.

---

## R-20 - Current VAT rate, decree, expiry, how changes are announced

### 1. Answer
- Statutory rate: 10% (ม.80), reducible by royal decree, and must be the same rate for sales, services and imports ("ต้องกำหนดอัตราภาษีให้เป็นอัตราเดียวกัน", ม.80 paragraph 2-3, fetched, paraphrase risk).
- Current effective rate (as of 2026-10-14): 6.3% VAT plus 1/9 of that (0.7 points) for local government = 7% total, under พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569, which extends the reduction for VAT liabilities arising 1 Oct 2569 to 30 Sep 2570 (30 Sep 2027). It amends the base decree ฉบับที่ 646 พ.ศ.2560 (as amended).
- Publication: ราชกิจจานุเบกษา เล่ม 143 ตอนที่ 50 ก, pages 20-22, 23 August 2569 (read from the page header of the RD PDF; the operative text of the PDF was not readable). RD lists the decree dated 24 Aug 2569 on its new-law page.
- Expiry: the reduction ends 30 Sep 2570; from 1 Oct 2570 the statutory 10% would apply unless a further decree is made. Chain: 646 (2560) then 669, 684, 715, 724, 780, 790, 799 (13 Sep 2568, extends to 30 Sep 2569), 807 (to 30 Sep 2570). Only the 2017-2027 chain was verified; earlier history was not checked.
- How changes are announced: Cabinet approves the draft decree in principle (e.g., Cabinet 27 Jul 2569 for 807; reported by press and RD press release ฉบับที่ 18/2569 per secondary report), a royal decree under ม.80 is published in the Royal Gazette, then RD posts it on its new-law page and the decrees list. It normally takes effect on 1 October the day the prior one expires.

### 2. Legal basis
- ประมวลรัษฎากร ม.80 - https://www.rd.go.th/5206.html (fetched, paraphrase risk); RD page lists decrees 479, 549, 592, 646, 669, 684, 715, 724 (page old).
- พระราชกฤษฎีกา ฉบับที่ 807 พ.ศ. 2569: RD PDF https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf (text layer garbled; only gazette header readable: "เล่ม ๑๔๓ ตอนที่ ๕๐ ก ราชกิจจานุเบกษา ๒๓ สิงหาคม ๒๕๖๙", pages ๒๐-๒๒); decree number and title confirmed through RD list https://www.rd.go.th/1603.html and https://www.rd.go.th/21221.html (fetched, paraphrase risk). Effective date 1 Oct 2569 and rate 6.3% come from the secondary summary https://lookuptax.com/tax-changes/thailand/vat-7pc-extended-decree-807-2026 (secondary; it printed "2017" for the start of the covered period, evidently a typo for the base-decree chain).
- พระราชกฤษฎีกา ฉบับที่ 799 พ.ศ. 2568, given 13 Sep 2568 (published in the Gazette; reported 15 Sep 2568), extends to 30 Sep 2569 - https://www.thebangkokinsight.com/news/stock-finance/finance/1550853/ (news, fetched) and RD list; https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc799.pdf (garbled, not read).
- พระราชกฤษฎีกา ฉบับที่ 646 พ.ศ.2560 base explanation: https://www.rd.go.th/59935.html (6.3% + 1/9 local = 7%; page updated 9 Jan 2021, fetched).
- Cabinet approval reports (secondary): https://www.bangkokbiznews.com/news/news-update/1244976 and https://www.prd.go.th/th/content/category/detail/id/33/iid/526275 (prd page appeared in search only; not opened).

### 3. Amendments (2020-2026)
Extensions in order: ฉบับที่ 715 (2563, to 30 Sep 2564), 724 (2564, to 2565), then decrees up to 780 (2566, to 30 Sep 2567), 790 (2567, to 30 Sep 2568), 799 (2568, to 30 Sep 2569), 807 (2569, to 30 Sep 2570). Decrees between 724 and 780 (the 2022 decree) are not named on the RD list I read beyond what is shown, so the 2565 decree number is unconfirmed (a 2022 decree, number not seen). None changed the 6.3%/7% rate. No decree after 807 found up to 2026-10-14.

### 4. Software implications
- Tax table with effective-dated rows: statutory rate 10%; reduced rate 7% (6.3 + 0.7) for supply/liability dates 1 Oct 2560 (2017) to 30 Sep 2570; row source = decree number, Gazette volume/date, effective-from/to. Date used is the tax-point date (ม.78, 78/1, 78/2), not the invoice print date.
- Rate for the "VAT-inclusive" back-out: 7/107; at 10% it is 10/110.
- Add an "expiry alert" 90 days before 30 Sep 2570; the system must allow adding a new row without code change; if no decree, default 10% from 1 Oct 2570 but require manual confirmation.
- Forms (ภ.พ.30) mention rate 7%; the 0.7 local share is not separately reported.

### 5. Confidence: High that the rate is 7% total through 30 Sep 2570; Medium on the operative text of decree 807 (number and Gazette header confirmed, body not read, effective date from a secondary source). Would change: reading the PDF body or finding a later decree.

### 6. Open points
Exact signing date of ฉบับที่ 807 not read (RD lists 24 Aug 2569; gazette 23 Aug 2569); the 2565 extension decree number; whether any scope carve-outs exist in 807; whether a different rate applies to 0% and 2.5% categories (ม.80/1, 80/2 not read in detail).
