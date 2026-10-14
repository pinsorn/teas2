# B4 research: Claude run (as of 2026-10-14)

Scope: R-04, R-11, R-14, R-15, R-16, R-18. Method: primary texts downloaded and read (rd.go.th law pages, DBD gazette PDFs, RD Format กลาง PDFs, SSO manual). Search-engine summaries were used only to find pages; nothing is cited below unless I opened it. Marks used: **[opened]** = I read the text; **[paraphrase]** = my summary of an RD explanatory page, not statutory wording; **[not opened]** = named in a source I read, text itself not read.

Local copies of everything read: `Z:\temp\claude\Y--ClaudePlayground-TEAS2\6ad176e9-1538-44ec-9fb6-a66b6dce0ea6\scratchpad\research-b4\`.

Environment notes: krisdika.go.th failed TLS on this box and ratchakitcha.soc.go.th was not reached, so statute text comes from RD's own law pages (rd.go.th, "ปรับปรุงล่าสุด" dates shown) and from DBD's published compilation of the Accounting Act. RD's page for ประมวลรัษฎากร ม.65-76 was last updated **14-07-2026**, which is the best available evidence that no later amendment to those sections exists.

---

## R-04 Retention periods; electronic records; corrections

### 1. Answer

**Accounting records (พ.ร.บ.การบัญชี).** Every ผู้มีหน้าที่จัดทำบัญชี (incl. บริษัทจำกัด, หจก. จดทะเบียน, นิติบุคคลต่างประเทศ, กิจการร่วมค้า) must keep the books and the supporting documents for **not less than 5 years from the closing date (วันปิดบัญชี)**, or until they are handed over under ม.17 (handover on cessation without liquidation), whichever the Act applies. The อธิบดี, with the Minister's consent, may require **more than 5 but not more than 7 years** for a given type of business "to facilitate audit" (ม.14 วรรคสอง). I found no DBD announcement actually exercising the 7-year power: the DBD compilation of the Act and its announcements lists none (see Legal basis).

**VAT records (ประมวลรัษฎากร ม.87/3).** A VAT-registered operator must keep the VAT reports, tax invoices, copies of tax invoices and supporting documents at the establishment (or another place the DG fixes) for **not less than 5 years from the date the return was filed or the report was made**, whichever applies. The DG may extend to **no more than 7 years** where he thinks fit. Special sub-rules exist for temporary registrants (ม.85/3) and for operators that deregister (ม.87/3 (1), (2)).

**Interplay.** The two clocks start at different events (closing date vs. filing/report date), so the effective VAT-document period normally ends later than the accounting period for the same month. The RD itself answered a company asking "is 5 years enough" with: accounting records 5 years from closing (ม.14), VAT documents 5-7 years from filing (ม.87/3) (ruling 0811(กม.04)/พ.17).

**Assessment horizon (why 5 is a floor, not a safe harbour).** RD rulings state: for a filed but incorrect/incomplete return, the assessment officer may summon within 2 years of filing, extendable to 5 years where evasion is suspected (ประมวลรัษฎากร ม.19); for a return never filed, the general limitation of **10 years** applies (ป.พ.พ. ม.193/31). Software retention defaults should therefore be configurable above 5 years; the legal minimum is 5.

**Place of keeping / electronic records.** Books and documents are kept at the place of business (ม.13). Where books are kept by computer at another location in Thailand that is **networked** to the place of business, they are deemed kept at the place of business (ม.13 วรรคสาม). Loss or damage must be reported to the สารวัตรบัญชี within **15 days** of knowing (ม.15), and if an inspector finds essential records lost, destroyed or not kept safely, **intent to damage/conceal is presumed** unless the preparer proves reasonable care (ม.16). That presumption is the only statutory "integrity" hook in the Act text I read.

**Immutability of electronic records.** I found **no provision in the Accounting Act or in the DBD announcement on books (ประกาศกรมทะเบียนการค้า 19 มิ.ย. 2544) that forbids editing or requires write-once storage**. What the sources do require:
- every journal/inventory entry must be supported by a source document that proves the entry is complete, accurate and reliable (ข้อ 13(1) of the 2544 announcement);
- every entry shows account name, date, document number or page/reference code, description, amount, and each ledger entry references the book type and page/code (ข้อ 5, 6);
- the preparer must keep at least one copy of any document issued to outsiders (ข้อ 12);
- internal documents carry the approver's signature (ข้อ 11(3)); the signature requirement for receipts is waived for documents produced and delivered by computer (ข้อ 10(1)(จ)).
For **e-Tax invoices** RD requires XML data in ขมธอ. 3-2560 format with a digital signature or time-stamp (RD announcements; I saw them only as titles/summaries, **[not opened]**).

**Corrections.** I found **no statutory text** in the Act or the 2544 announcement prescribing how a recorded accounting entry is corrected (no strike-through/initial rule, no reversal rule). Therefore I cannot state a legally mandated method. What is statutory is the **tax-document correction regime**: a registered operator who must recompute VAT because value increased (ม.82/9 events) issues a **ใบเพิ่มหนี้** in the tax month the event occurs, and must show the original invoice number, original value, correct value, difference, extra tax and a short reason (ม.86/9 [opened]); ม.86/10 provides the matching **ใบลดหนี้** (section heading seen, **text not opened**). A tax invoice itself is not edited; it is corrected by these notes.

### 2. Legal basis

| Source | Provision | Issuer / date | URL |
|---|---|---|---|
| พระราชบัญญัติการบัญชี พ.ศ. 2543 [opened, DBD compilation "รวมล่าสุด"] | ม.13 (place; networked computer), ม.14 (5 yrs / ≤7 yrs), ม.15 (loss notice 15 days), ม.16 (presumption), ม.17 (handover), ม.2 (effective 90 days after RG publication) | Given 4 พ.ค. 2543; compilation by กรมพัฒนาธุรกิจการค้า | https://www.dip.go.th/uploadcontent/boom_LAW/GNB_022.pdf |
| ประกาศกรมทะเบียนการค้า เรื่อง กำหนดชนิดของบัญชีที่ต้องจัดทำ ข้อความและรายการที่ต้องมีในบัญชี ระยะเวลาที่ต้องลงรายการในบัญชี และเอกสารที่ต้องใช้ประกอบการลงบัญชี พ.ศ. 2544 (as amended ฉบับ 2 พ.ศ. 2552, ฉบับ 3 พ.ศ. 2560) [opened] | ข้อ 3 (books required), 4-6 (content), 7 (posting deadlines), 8-13 (documents) | อธิบดีกรมทะเบียนการค้า, ประกาศ 19 มิ.ย. 2544; effective day after RG publication (ข้อ 2) | same compilation PDF as above (announcement item 16) |
| ประมวลรัษฎากร ม.87/3 [opened] | VAT docs ≥5 yrs from filing/report date; ≤7 yrs by DG | RD law page (RD page content last checked 2026) | https://www.rd.go.th/5209.html |
| ประมวลรัษฎากร ม.86, ม.86/4, ม.86/9 [opened] | issue invoice "ทุกครั้ง" immediately on VAT liability; invoice contents; ใบเพิ่มหนี้ contents | RD | https://www.rd.go.th/5208.html |
| หนังสือกรมสรรพากร กค 0811(กม.04)/พ.17, 17 ม.ค. 2544 [opened] | ม.14 and ม.87/3 together | RD | https://rd.go.th/25480.html |
| กค 0811/8629, 4 ก.ย. 2544 [opened] | 5 yrs from closing; ม.19 2/5 yrs; 10 yrs ป.พ.พ. 193/31 | RD | https://rd.go.th/25306.html |
| กค 0706/4151, 20 เม.ย. 2550 [opened] | VAT docs 5-7 yrs | RD | https://rd.go.th/28312.html |

Short quote (≤15 words) where wording matters: ม.14: "ไม่น้อยกว่าห้าปีนับแต่วันปิดบัญชี".

### 3. Amendments 2020-2026

- ม.14 and ม.87/3: **no change found**; both retrieved texts contain the same 5/7-year wording the 2544-2550 RD rulings quote. RD's page for ม.77-ม.91 is not stamped with a post-2020 amendment for ม.87/3.
- The compilation lists the books announcement with ฉบับ 3 พ.ศ. 2560 as the latest amendment (adds ข้อ 2/1, e-payment device reporting).
- The DBD compilation shows DBD's electronic-permit announcement (e-Permit, พ.ศ. 2561) and DBD e-Filing announcement (พ.ศ. 2561); neither changes the 5-year rule.
- RD's e-Tax Invoice by Time Stamp regime post-dates 19 ส.ค. 2565 (ประมวลรัษฎากร ฉบับ 53 พ.ศ. 2564, กฎกระทรวง ฉบับ 384, per search summary; **[not opened]**). It affects how electronic tax documents are issued/kept, not the 5-year period.

### 4. Software implications

- Retention engine: per document, store `closing_date` (accounting docs) and `filing_date`/`report_date` (VAT docs). Default retention = max(closing+5y, filing+5y) with a configurable ceiling of +7y flag; never allow hard-delete before the later date; a "legal hold" flag to extend beyond 7 when an assessment/audit is open (assessment horizon up to 10 years if no return was filed).
- Books/ledgers must carry the fields in ข้อ 5-6 (date, doc reference, description, amount, book type + page/code cross-references) and every journal line must link to a source document (ข้อ 13(1)).
- Keep an immutable audit trail as a **design choice**, not a cited legal mandate: posted entries are corrected by reversal/adjusting entries with reason and user, not by overwrite. Tax invoices are never edited after issue; corrections only via ใบเพิ่มหนี้/ใบลดหนี้ (with the 7 mandatory elements of ม.86/9), dated in the tax month of the triggering event.
- Provide a loss/damage incident log with a 15-day countdown from awareness (ม.15).
- Support exporting retained records in readable form to an inspector (ม.16 presumption makes inability to produce records costly).
- Multi-location / cloud: the ม.13 วรรคสาม deeming rule covers a computer at another place **"ในราชอาณาจักร"** (within the Kingdom) that is networked to the establishment. Hosting the books/DB outside Thailand is **not** covered by that text; for offshore hosting keep a Thailand-resident replica/export at the establishment, or obtain the สารวัตรบัญชี permission route under ม.13 วรรคสอง (location approval; I did not find whether it covers offshore). Document the hosting location in the system.
- Cessation: on ceasing business without liquidation the books must be handed to the สารวัตรบัญชี within 90 days (extendable to 180 days total), and are then kept by the inspector for at least 5 years (ม.17); provide a "closing export" function.

### 5. Confidence

- Retention periods (ม.14, ม.87/3): **High** (statute text read).
- Immutability/correction rules: **Low** (no statute found; software guidance is design advice). Would change if I find a DBD announcement on computerised accounting systems or a TFAC guidance that sets a mandatory correction method.
- Overall for R-04: **Medium**.

### 6. Open points

- Whether DBD ever announced the 5-7-year extension for any business type (compilation shows none; the full RG index was not searched).
- Statutory correction method for ledger entries; the 2544 announcement is silent. Check TFAC/สภาวิชาชีพบัญชี guidance on bookkeeping (not opened) and the ใบลดหนี้ text of ม.86/10.
- Electronic-document retention rules for non-e-Tax documents (พ.ร.บ.ธุรกรรมทางอิเล็กทรอนิกส์ ม.12-13 on originality/retention) were not opened.
- Applicability of ม.14 to documents after liquidation/dissolution (ม.17 handover) not analysed.

---

## R-11 Accrual basis for juristic persons; revenue at invoice time

### 1. Answer

**Yes.** For corporate income tax, a บริษัทหรือห้างหุ้นส่วนนิติบุคคล must compute revenue and expense on the **accrual basis (เกณฑ์สิทธิ)**: revenue that arises in the accounting period is included even if not yet collected, and all expenses relating to that revenue are included even if not yet paid (ประมวลรัษฎากร ม.65 วรรคสอง). Net profit = revenue from or in connection with the business in the period less deductible expenses (ม.65 วรรคหนึ่ง); the accounting period is 12 months except for a first period, a last period, or a DG-approved change (ม.65 (ก),(ข)). A company may not use cash basis. Change of accrual method or accounting method needs the DG's approval and applies from the period he sets (ม.65 วรรคสาม); once an approved/permitted method is chosen it must be used consistently (ท.ป.1/2528 ข้อ 3).

**What "revenue arises" means.** The Code does not say "recognise at invoice". The RD's ruling on sale of goods says recognition occurs when the seller **transfers the significant risks and rewards of ownership, i.e. on delivery** (กค 0706/10573, 19 ต.ค. 2550). Specific industries are fixed by ท.ป.1/2528 ข้อ 3: hire-purchase/instalment sales with title retained (gross profit from sale in the contract period, finance income per instalment, 3.5), construction (percentage of work completed per generally accepted accounting method, 3.6), real estate (3.7, on registered transfer in the cases stated), lessees (rent over lease term, 3.4), banks/finance (effective interest, 3.1, as amended ท.ป.329/2563 for periods from 1 ม.ค. 2563).

**Consequence for invoice-time revenue.** Issuing an invoice does **not** by itself create taxable CIT revenue if delivery/performance has not occurred. But VAT liability can arise earlier: for sales of goods the VAT liability arises on delivery, **unless before delivery the title is transferred, the price is received, or a tax invoice is issued**, in which case liability arises to that extent (ม.78(1)(ก)-(ค)); a registered operator must issue the tax invoice immediately when VAT liability arises (ม.86). So an advance invoice can trigger output VAT in the month of the invoice while CIT revenue is recognised on delivery. Conversely, for services the VAT point is governed by ม.78/1 (not read in full here).
Advance payments: RD ruling ป.73/2541 (search summary only, **[not opened]**) is said to require contractors to include advances as revenue, but that is construction-specific; do not generalise.

### 2. Legal basis

| Source | Provision | Issuer/date | URL |
|---|---|---|---|
| ประมวลรัษฎากร ม.65 วรรคหนึ่ง-สาม [opened] | accrual; 12-month period; approval for change | RD law page, updated 14-07-2026; ม.65 amended by พ.ร.ก. ฉบับ 13 พ.ศ. 2527 (effective 1 ม.ค. 2528) | https://www.rd.go.th/5939.html |
| คำสั่งกรมสรรพากร ที่ ท.ป.1/2528 เรื่อง การใช้เกณฑ์สิทธิ... [opened] | ข้อ 2 (accrual), ข้อ 3 (industry rules 3.1-3.9, deemed-approved methods), ท.ป.299/2561 (periods from 1 ม.ค. 2561), ท.ป.329/2563 (from 1 ม.ค. 2563) | อธิบดีกรมสรรพากร (original 1985; amended as shown) | https://www.rd.go.th/3480.html |
| หนังสือ กค 0706/10573, 19 ต.ค. 2550 [opened] | goods revenue on delivery (transfer of risks and rewards) | RD | https://www.rd.go.th/36183.html |
| ประมวลรัษฎากร ม.77/1(8)-(9), ม.78(1), ม.86 [opened] | VAT sale; tax point; invoice timing | RD | https://www.rd.go.th/5205.html ; https://www.rd.go.th/5208.html |

Quote (≤15 words) from ม.65: "ให้ใช้เกณฑ์สิทธิ" ; from กค 0706/10573: "วันที่บริษัทฯ ส่งมอบสินค้าให้แก่ผู้ซื้อ".

### 3. Amendments 2020-2026

- ท.ป.329/2563 amended ท.ป.1/2528 ข้อ 3.1 (banks and finance businesses: effective interest method) for periods starting on/after 1 ม.ค. 2563; this does not touch ordinary companies.
- ม.65 itself: no amendment after the 2527 version appears on RD's page (updated 14-07-2026).
- TFRS 15 / TFRS for NPAE revenue changes (not RD law) alter accounting revenue but RD's ruling keeps delivery/transfer-of-risks as the tax test; I did not find an RD ruling expressly mapping TFRS 15 to ม.65.

### 4. Software implications

- Two separate "dates" per sale: `vat_tax_point` (earliest of delivery/title transfer/payment/tax invoice for goods, ม.78(1)) and `revenue_recognition_date` (delivery/performance, risks-and-rewards test). Never derive CIT revenue from the invoice date. Advance invoice/receipt: output VAT in the VAT month, revenue as contract liability/deferred until delivery.
- Accrual postings for non-cash items: revenue earned but uncollected (receivable) and expenses incurred but unpaid (payable) must hit the period; period-end cut-off checks are required.
- Method lock: store approved industry-specific method (hire purchase, construction %-complete, real estate) per entity and block silent changes (needs a DG-approval record).
- Periods: allow first/last periods <12 months and approved changes of year-end (ม.65 (ก),(ข)).
- Cash-basis mode must not be offered to juristic persons for tax computations.

### 5. Confidence

**High** for "accrual mandatory" and for goods = delivery (primary text + ruling). **Medium** for services and mixed contracts (not examined). Would change if a later RD ruling ties recognition to TFRS 15 performance obligations or to invoice date.

### 6. Open points

- Service revenue recognition rule for CIT (no ruling read); ม.78/1 not read in full.
- Treatment of customer deposits/advances outside construction (ป.36/2536, ป.73/2541 seen only as titles).
- Whether NPAE accounting (TFRS for NPAEs) revenue timing differs from the RD delivery test in edge cases.

---

## R-14 Corporate income tax: rates, SME brackets, ภ.ง.ด.51, loss carry-forward

### 1. Answer

**General rate.** 20% of net profit, permanent, for accounting periods beginning on/after **1 ม.ค. 2559** (ประมวลรัษฎากร amended by พ.ร.บ. ฉบับ 42 พ.ศ. 2559, as described by RD's "Doing Business" brochure and RD's ภ.ง.ด.51 instruction **[paraphrase: Act text not opened]**).

**SME (reduced) rates.** Under พ.ร.ฎ. (ฉบับที่ 530) พ.ศ. 2554 ม.6-8 as amended (ฉบับ 555/2555, 564/2556, 603/2559) [opened]:
- Eligibility: บริษัทหรือห้างหุ้นส่วนนิติบุคคล with **paid-up capital at the last day of the period ≤ 5,000,000 baht** and **revenue from sales of goods and services in the period ≤ 30,000,000 baht** (ม.6 lead-in; "ขาย" = จำหน่าย/จ่าย/โอนสินค้า, "สินค้า" = property held for sale, "บริการ" excludes sales, per ม.4).
- ม.8: to get the rates the company must **not have exceeded** 5M paid-up capital or 30M revenue **in any accounting period** since periods starting 1 ม.ค. 2555 (text: "ไม่มีทุนที่ชำระแล้ว...ในรอบระยะเวลาบัญชีใดเกินห้าล้านบาท และต้องไม่มีรายได้...ใดเกินสามสิบล้านบาท"). The RD form instruction phrases it "ต่อเนื่องกัน ตั้งแต่ ... 1 มกราคม พ.ศ. 2555". One breach loses the status for later periods under the statutory wording; RD's current practice on re-qualification is not stated in the texts I read.
- Brackets for periods beginning on/after **1 ม.ค. 2560**, with no end date ("เป็นต้นไป"): net profit **≤ 300,000: exempt** (ม.7 (2)); **300,001-3,000,000: 15%** on that portion; **> 3,000,000: 20%** (ม.6 (3)(ข), as amended by พ.ร.ฎ. 603/2559, effective 22 เม.ย. 2559). Earlier schedule for 2558-2559: exempt ≤300,000, 10% above (ม.6(3)(ก); confirmed in RD's ภ.ง.ด.51 instruction for 2559).
- Revenue test uses sales of goods and services only; other income (interest, gains, etc.) is outside the 30M test (per ม.4 definitions) [my reading].

**ภ.ง.ด.51 (half-year).** ประมวลรัษฎากร ม.67 ทวิ(1): within **2 months from the last day of the first 6 months** of the accounting period, the company files ภ.ง.ด.51 and pays tax on **one half of the estimated full-year net profit** (or loss). Listed companies, banks, finance/securities/credit-foncier companies, and companies approved by the DG may instead compute on actual 6-month profit (ม.67 ทวิ(2)). Not required where the first or last accounting period is shorter than 12 months (ม.67 ทวิ ว.3 as printed) — RD FAQ Q9 confirms a first period <12 months need not file. Estimate must use **tax** profit, not accounting profit (FAQ A8). Foundations/associations need not file (A15); joint ventures must (A16). The tax paid is a credit against the annual ม.68 tax. Annual ภ.ง.ด.50 is due within **150 days** after the last day of the period (ม.68), with auditor-certified balance sheet and P&L attached (ม.68 ทวิ).

**Under-estimate penalty (ม.67 ตรี).** If the company does not file/pay or files with an estimate that is **short by more than 25% of actual net profit** "โดยไม่มีเหตุอันสมควร", it owes **an additional 20%** of the tax payable under ม.67 ทวิ(1), or of half the year's tax, or of the tax under-paid, as applicable. The surcharge is treated as tax and may be reduced under DG rules (ท.ป.81/2542 etc., [not opened]). RD FAQ worked example: estimate 70,000, actual 100,000 → shortfall 30% → penalty applies. Over-estimating has no surcharge (FAQ A14). Reduced-surcharge ladder when filed voluntarily with payment (FAQ A13): paid within 2 days of due date 0.10% of tax; 3-7 days 0.50% (ladder continues in the order, not read further). Late/unfiled ภ.ง.ด.51: fine up to 2,000 baht plus 20% surcharge per FAQ A18 [opened, partly truncated].

**Loss carry-forward.** ม.65 ตรี (12): net losses of **previous accounting periods are non-deductible except losses carried forward not exceeding five years before the current period** — i.e. a loss can be used in the following 5 periods, oldest first (RD ภ.ง.ด.50 guidance; search summary). Losses must first be adjusted under ม.65 ทวิ/ตรี.

### 2. Legal basis

| Source | Provision | Issuer/date | URL |
|---|---|---|---|
| ประมวลรัษฎากร ม.65, 65 ทวิ, 65 ตรี(12), 67, 67 ทวิ, 67 ตรี, 68, 68 ทวิ [opened] | as above | RD page "หมวด 3 ภาษีเงินได้ ม.65_76", updated 14-07-2026; ม.67 ทวิ/ตรี from พ.ร.บ. ฉบับ 31 พ.ศ. 2534 (effective 26 พ.ย. 2534) | https://www.rd.go.th/5939.html |
| พ.ร.ฎ. ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราและยกเว้นรัษฎากร (ฉบับที่ 530) พ.ศ. 2554 [opened, consolidated by RD] | ม.4, 5, 6, 7, 8 | RG เล่ม 128 ตอน 93 ก, 21 ธ.ค. 2554; effective the day after publication (ม.2) | https://www.rd.go.th/28271.html |
| Amending decrees shown in that page: ฉบับ 555/2555 (26 ธ.ค. 2555), 564/2556 (9 พ.ค. 2556), 603/2559 (22 เม.ย. 2559) | ม.6(3), ม.7 | พ.ร.ฎ. | same page |
| RD ภ.ง.ด.51 instruction (periods from 1 ม.ค. 2559) [opened] | rate selection (20% under ฉบับ 42; SME schedule) | RD | https://www.rd.go.th/fileadmin/tax_pdf/cit/Ins51_210759.pdf |
| RD FAQ ภ.ง.ด.51 [opened] | Q8-Q18 | RD | https://www.rd.go.th/60577.html |
| RD brochure "Doing Business" [opened] | 20% permanent (ฉบับ 42/2559); SME summary (superseded for 2558-59, see below) | RD, 2016 | https://rd.go.th/fileadmin/download/Doing_Business.pdf |
| RD law-list page "กฎหมายออกใหม่" [opened] | laws issued ก.ย. 2568-ก.ย. 2569 | RD | https://www.rd.go.th/21221.html |

Quote (≤15 words) from ม.67 ตรี: "ประมาณการกำไรสุทธิขาดไปเกินร้อยละ 25".

### 3. Amendments 2020-2026

- RD's list of newly issued tax laws from Sept 2568 to 7 Sept 2569 (opened) contains **no change to CIT rates or SME brackets**. The relevant entries are: พ.ร.ฎ. (ฉบับที่ 802) พ.ศ. 2569 (digital-transformation measure for SMEs: per a non-primary summary, 100% deduction/exemption up to 300,000 baht for qualifying digital spend between 24 มิ.ย. 2568 and 31 ธ.ค. 2570 for companies meeting the same 5M/30M test) — **a deduction, not a rate change**, and I read it only through a secondary summary [not primary]; ประกาศอธิบดี ภาษีส่วนเพิ่ม (Top-up tax) ฉบับ 1-8 พ.ศ. 2568-2569 (global minimum tax, applies to large MNE groups, not SMEs); ประกาศอธิบดี ภาษีเงินได้ ฉบับ 468 (SEZ rate reduction) — none changes the answer for ordinary Thai SMEs.
- Earlier page inspections show the SME schedule fixed since พ.ร.ฎ. 603/2559; ม.65 ตรี(12) and ม.67 ตรี remain as in RD's page (updated 14-07-2026).
- Inconsistency to note: RD's 2016 "Doing Business" brochure says the 15% bracket applies from 2558 (citing พ.ร.ฎ. 583/2558). The consolidated ฉบับ 530 text and RD's ภ.ง.ด.51 instruction show **10% over 300,000 for 2558-2559** and 15%/20% from 2560. Use the decree text.
- ภ.ง.ด.51 instruction in hand is the 2559 edition; later form editions were not opened.

### 4. Software implications

- Determine per period: `paid_up_capital_at_period_end`, `sales_and_service_revenue` (exclude other income), and a **history flag** "ever exceeded 5M/30M since 2555". Apply SME brackets only if the flag is clear. Present rule choice to the user with the reason.
- Tax calc: if SME: 0 on first 300,000; 15% on 300,001-3,000,000; 20% above; else flat 20%. Make rates/thresholds data-driven (effective-dated), because the decree is open-ended but could be amended.
- ภ.ง.ด.51: compute estimate from tax profit; tax on 50% of estimate; deadline = last day of month 6 + 2 months; skip when period <12 months; allow alternative "actual 6-month" method only for flagged entity types. Warn (soft) when estimate < 75% of the best current projection (the 25% test), and at year-end compute `shortfall% = (actual − estimate)/actual` and the 20% surcharge exposure (base = tax shortfall, not offset by WHT per RD training note [search summary, not opened]).
- ภ.ง.ด.50: due 150 days after period end; auditor attachments. 
- Losses: ledger of tax losses by origin period; use FIFO within 5 subsequent periods; losses expire after the fifth period; require losses to be post-adjustment (ม.65 ทวิ/ตรี) tax losses, not book losses.
- Credit ภ.ง.ด.51 payments against annual tax.

### 5. Confidence

**High** for 20% and SME brackets/conditions (decree text read), ภ.ง.ด.51 mechanics and 25%/20% rule (statute text read), 5-year loss rule (statute text read). **Medium** for the status "once exceeded, lost permanently" (my reading of ม.8 wording) and for how the SME brackets apply inside ภ.ง.ด.51. Would change if a later decree (not in RD's list through 7 ก.ย. 2569) amends ฉบับ 530, or an RD practice note allows re-qualification.

### 6. Open points

- Whether the SME brackets are applied to the half-year estimate in the same way (tax on half of the estimate computed at annual rates vs. half of annual tax). The 2559 instruction I opened gives the rate-choice checkbox but not the arithmetic for SME; verify with a current ภ.ง.ด.51 form/e-Filing behaviour.
- Primary text of พ.ร.บ.ฉบับ 42/2559 (not opened) and ท.ป.81/2542 surcharge-reduction table; ป.50/2537 ("เหตุอันสมควร" guidance) was named only in a search summary [not opened].
- RD list of laws before Sept 2568 for 2020-2025 amendments was not scanned beyond what RD's ม.65-76 page and the 530 page show.

---

## R-15 DBD prescribed financial-statement format for NPAEs

### 1. Answer

**Governing notice.** ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน **พ.ศ. 2566**, dated **27 ต.ค. 2566**, published ราชกิจจานุเบกษา เล่ม 140 ตอนพิเศษ 288 ง, **17 พ.ย. 2566**, issued under ม.11 วรรคสาม of the Accounting Act; applies to financial statements for **accounting periods beginning on or after 1 ม.ค. 2567** (ข้อ 9). It repeals the 2554, 2559 (ฉบับ 2) and 2562 (ฉบับ 3) notices (ข้อ 1).

**Which form.** บริษัทจำกัด uses **แบบ 2** (หจก. จดทะเบียน แบบ 1; บมจ. แบบ 3; foreign juristic persons แบบ 4; joint ventures แบบ 5) (ข้อ 2). An entity that is NOT an NPAE uses แบบ 3 (ข้อ 3); an NPAE that voluntarily applies TFRS for PAEs also uses แบบ 3 (ข้อ 4). The DBD explanatory note says แบบ 1, 2, 4, 5 are built on TFRS for NPAEs and แบบ 3 on TFRS for PAEs.

**Statements required for บริษัทจำกัด (DBD explanatory note table).** งบฐานะการเงิน (balance sheet), งบกำไรขาดทุน, งบการเปลี่ยนแปลงส่วนของเจ้าของ, comparative prior-year data, and notes. The งบกระแสเงินสด and consolidated/equity-method statements are not shown as required for บริษัทจำกัด in the table (the legend's glyphs for "not required" vs "optional for NPAE" did not extract, so I cannot say which; TFRS for NPAEs treats cash flow statement and consolidation as optional).

**P&L presentation options (ข้อ 5-6).** A บริษัทจำกัด chooses one of nine presentations (ข้อ 6 / form note): by nature (งบกำไรขาดทุน / เบ็ดเสร็จ, one or two statements) or by function single-step or multi-step. Items not applicable may be omitted (ข้อ 7); where a TFRS requires different or extra lines, follow the TFRS and aggregate into the nearest group, with details in notes (ข้อ 8).

**แบบ 2 line items I read (as printed, pages 2-1 to 2-6, 2-10 of the gazette annex):**

Statement of financial position (งบฐานะการเงิน), columns: หมายเหตุ / งบการเงินรวม / งบการเงินเฉพาะกิจการ, years 25X1/25X0:
- สินทรัพย์หมุนเวียน 1.1 เงินสดและรายการเทียบเท่าเงินสด; 1.2 เงินลงทุนชั่วคราว; 1.3 ลูกหนี้การค้าและลูกหนี้หมุนเวียนอื่น; 1.4 มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน - หมุนเวียน; 1.5 เงินให้กู้ยืมระยะสั้น; 1.6 สินค้าคงเหลือ; 1.7 สินทรัพย์ภาษีเงินได้ของงวดปัจจุบัน; 1.8 สินทรัพย์ชีวภาพหมุนเวียน; 1.9 สินทรัพย์หมุนเวียนอื่น; 1.10 สินทรัพย์ไม่หมุนเวียนที่ถือไว้เพื่อขาย - หมุนเวียน; รวม.
- สินทรัพย์ไม่หมุนเวียน 2.1 เงินฝากธนาคารที่มีภาระค้ำประกัน; 2.2 เงินลงทุนในบริษัทย่อย; 2.3 ในการร่วมค้า; 2.4 ในบริษัทร่วม; 2.5 เงินลงทุนระยะยาวอื่น; 2.6 ลูกหนี้การค้าและลูกหนี้ไม่หมุนเวียนอื่น; 2.7 เงินให้กู้ยืมระยะยาว; 2.8 มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน - ไม่หมุนเวียน; 2.9 อสังหาริมทรัพย์เพื่อการลงทุน; 2.10 ที่ดิน อาคารและอุปกรณ์; 2.11 ค่าความนิยม; 2.12 สินทรัพย์ไม่มีตัวตน; 2.13 สินทรัพย์ชีวภาพไม่หมุนเวียน; 2.14 สินทรัพย์ภาษีเงินได้รอการตัดบัญชี (footnote *2: optional under TFRS for NPAEs); 2.15 สินทรัพย์ไม่หมุนเวียนอื่น; 2.16 สินทรัพย์ไม่หมุนเวียนที่ถือไว้เพื่อขาย - ไม่หมุนเวียน; รวม.
- หนี้สินหมุนเวียน 3.1 เงินเบิกเกินบัญชีและเงินกู้ยืมระยะสั้นจากสถาบันการเงิน; 3.2 เจ้าหนี้การค้าและเจ้าหนี้หมุนเวียนอื่น; 3.3 เงินรับล่วงหน้าส่วนที่เกินกว่างานส่วนที่เสร็จ - หมุนเวียน; 3.4 ส่วนของหนี้สินระยะยาวที่ถึงกำหนดชำระภายในหนึ่งปี; 3.5 ส่วนของหนี้สินตามสัญญาเช่าเงินทุนที่ถึงกำหนดชำระภายในหนึ่งปี; 3.6 เงินกู้ยืมระยะสั้น; 3.7 ภาษีเงินได้นิติบุคคลค้างจ่าย; 3.8 ประมาณการหนี้สินหมุนเวียนสำหรับผลประโยชน์พนักงาน; 3.9 ประมาณการหนี้สินระยะสั้นอื่น; 3.10 หนี้สินหมุนเวียนอื่น; รวม.
- หนี้สินไม่หมุนเวียน 4.1 เงินกู้ยืมระยะยาว; 4.2 หนี้สินตามสัญญาเช่าเงินทุน; 4.3 เจ้าหนี้การค้าและเจ้าหนี้ไม่หมุนเวียนอื่น; 4.4 เงินรับล่วงหน้าส่วนที่เกินกว่างานส่วนที่เสร็จ - ไม่หมุนเวียน; 4.5 หนี้สินภาษีเงินได้รอการตัดบัญชี (*2); 4.6 ประมาณการหนี้สินไม่หมุนเวียนสำหรับผลประโยชน์พนักงาน; 4.7 ประมาณการหนี้สินระยะยาวอื่น; 4.8 หนี้สินไม่หมุนเวียนอื่น; รวม; รวมหนี้สิน.
- ส่วนของผู้ถือหุ้น 5.1 ทุนเรือนหุ้น (5.1.1 ทุนจดทะเบียน [หุ้นบุริมสิทธิ/สามัญ]; 5.1.2 ทุนที่ชำระแล้ว [หุ้นบุริมสิทธิ/สามัญ]); 5.2 ส่วนเกินมูลค่าหุ้น (บุริมสิทธิ/สามัญ); 5.3 ส่วนเกิน (ต่ำกว่า) ทุนอื่น; 5.4 กำไร (ขาดทุน) สะสม (5.4.1 จัดสรรแล้ว: ทุนสำรองตามกฎหมาย, อื่นๆ; 5.4.2 ยังไม่ได้จัดสรร); 5.5 ส่วนได้เสีย - ทุนอื่น; 5.6 องค์ประกอบอื่นของส่วนของผู้ถือหุ้น; รวมส่วนของบริษัทใหญ่; 5.7 ส่วนได้เสียที่ไม่มีอำนาจควบคุม; รวมส่วนของผู้ถือหุ้น; รวมหนี้สินและส่วนของผู้ถือหุ้น.

Profit or loss, by nature (2.1) lines 1-15: 1 รายได้จากการขายหรือการให้บริการ; 2 รายได้อื่น; รวมรายได้; 3 การเปลี่ยนแปลงในสินค้าสำเร็จรูปและงานระหว่างทำ; 4 งานที่ทำโดยกิจการและบันทึกเป็นรายจ่ายฝ่ายทุน; 5 วัตถุดิบและวัสดุสิ้นเปลืองใช้ไป; 6 ค่าใช้จ่ายผลประโยชน์พนักงาน; 7 ค่าเสื่อมราคาและค่าตัดจำหน่าย; 8 ผลขาดทุน (กลับรายการ) จากการลดลงของมูลค่าสินทรัพย์; 9 ค่าใช้จ่ายอื่น; รวมค่าใช้จ่าย; 10 ส่วนแบ่งกำไร (ขาดทุน) ของบริษัทย่อย การร่วมค้า และบริษัทร่วม ที่ใช้วิธีส่วนได้เสีย; 11 กำไร (ขาดทุน) ก่อนต้นทุนทางการเงินและภาษีเงินได้; 12 ต้นทุนทางการเงิน; 13 กำไร (ขาดทุน) ก่อนภาษีเงินได้; 14 ภาษีเงินได้; 15 กำไร (ขาดทุน) สุทธิ; plus attribution to parent/non-controlling interest when consolidated. The comprehensive-income variant (2.2) adds 16 กำไร (ขาดทุน) เบ็ดเสร็จอื่น with sub-lines 16.1.1-16.1.7 (items that may be reclassified: FVOCI gains on available-for-sale, FX translation, cash-flow hedge, OCI of associates, other, tax, total).
By function, single-step (2.4) lines 1-12: 1 รายได้จากการขายหรือการให้บริการ; 2 รายได้อื่น; รวมรายได้; 3 ต้นทุนขายหรือต้นทุนการให้บริการ; 4 ค่าใช้จ่ายในการขาย; 5 ค่าใช้จ่ายในการบริหาร; 6 ค่าใช้จ่ายอื่น; รวมค่าใช้จ่าย; 7 ส่วนแบ่งกำไร (ขาดทุน) ... วิธีส่วนได้เสีย; 8 กำไร (ขาดทุน) ก่อนต้นทุนทางการเงินและภาษีเงินได้; 9 ต้นทุนทางการเงิน; 10 กำไร (ขาดทุน) ก่อนภาษีเงินได้; 11 ภาษีเงินได้; 12 กำไร (ขาดทุน) สุทธิ. The multi-step variant (2.7-2.9) and the equity-change, cash-flow (3.1 direct / 3.2 indirect) and notes (4.1-4.4: general information, accounting basis, significant accounting policies, estimates) pages were seen only as headings; I did not transcribe their line items.

**Relation to ภ.ง.ด.50.** The ภ.ง.ด.50 return is not the DBD form, but it carries its own fixed schedule (RD instruction for periods from 1 ม.ค. 2562; **older edition**): รายการที่ 1 เงินได้ที่ต้องเสียภาษีและการคำนวณภาษี; 2 รายได้ รายจ่าย และกำไร/ขาดทุนสุทธิ; 3 ต้นทุนขาย (or รายจ่ายเพื่อคำนวณ...); 4 ต้นทุนผลิต/ต้นทุนการให้บริการ; 5 รายได้อื่น; 6 รายจ่ายอื่น; 7 รายจ่ายในการขายและบริหาร; 8 รายจ่ายที่ไม่ให้ถือเป็นรายจ่ายตาม ม.65 ตรี (add-backs); 9 รายละเอียดสินทรัพย์ หนี้สิน และส่วนของผู้ถือหุ้น. Schedule 9 instruction: **"แยกประเภทตามรายการที่ปรากฏในแบบฯ ... ห้ามแก้ไขหรือเพิ่มเติมรายการขึ้นใหม่"**; its buckets are: current assets (cash & equivalents; trade receivables net; inventory; other), non-current (long-term loans to related persons/directors/shareholders/employees; land and buildings net of depreciation; other assets net of depreciation; right-of-use/lease rights; other), current liabilities (overdrafts and short-term bank loans; trade payables; loans; other), non-current liabilities (long-term loans; other incl. HQ payable for foreign branches), equity (issued and paid-up capital; other: warrants, share premium, other capital surplus; retained earnings or accumulated deficit). The ภ.ง.ด.50 must be filed with the balance sheet, working account and P&L, plus cash-flow statement and other documents listed under "รายละเอียดเอกสารแนบ" (instruction: ใบแนบ, บัญชีงบดุล, บัญชีทำการและบัญชีกำไรขาดทุนพร้อมรายละเอียด, งบกระแสเงินสด, annual report where applicable); ม.68 ทวิ requires the auditor-certified (ม.3 สัตต) balance sheet etc. Accounting profit from the DBD-format P&L → ภ.ง.ด.50 schedule 2-7 → add-backs in 8 → taxable profit in 1.

**Account classes needed.** (a) The DBD แบบ 2 lines above (so every GL account maps to exactly one แบบ 2 line, with current/non-current split and comparatives); (b) the ภ.ง.ด.50 schedule-9 buckets (a coarser roll-up of the same accounts, plus the "loans to related persons/directors/shareholders/employees" and "land & buildings" distinction); (c) tax-attribute classes for schedule 8 (non-deductible items per ม.65 ตรี), exempt income, and depreciation base/rate class; (d) VAT/WHT accounts.

### 2. Legal basis

| Source | Provision | Issuer/date | URL |
|---|---|---|---|
| ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566 [opened; annex rendered and read as images] | ข้อ 1-9; แบบ 1-5 | อธิบดีกรมพัฒนาธุรกิจการค้า (rep. รองอธิบดี จิตรกร ว่องเขตกร, รักษาราชการแทน), signed 27 ต.ค. 2566; RG เล่ม 140 ตอนพิเศษ 288 ง, 17 พ.ย. 2566, หน้า 24-26; effective for periods from 1 ม.ค. 2567 | https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf |
| คำชี้แจงประกาศ... พ.ศ. 2566 [opened] | form-to-statement table; NPAE vs PAE basis | DBD, internal date 26-09-66 | https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf |
| พ.ร.บ.การบัญชี ม.11 วรรคสาม [opened] | DG announces sub-items with Minister's approval | see R-04 | https://www.dip.go.th/uploadcontent/boom_LAW/GNB_022.pdf |
| RD ภ.ง.ด.50 วิธีกรอก (periods from 1 ม.ค. 2562) [opened] | schedules 1-9, attachments | RD | https://www.rd.go.th/fileadmin/tax_pdf/cit/231262Ins50.pdf |
| ประมวลรัษฎากร ม.68, 68 ทวิ [opened] | filing 150 days; attachments | RD | https://www.rd.go.th/5939.html |

### 3. Amendments 2020-2026

- The 2566 notice replaced the 2554/2559/2562 notices; it applies from periods beginning 1 ม.ค. 2567. The DBD explanatory note says it aligns the layout with TFRS for NPAEs (2565 revision) vs TFRS for PAEs. I found no amendment after 17 พ.ย. 2566 in the DBD law file "ชุดล่าสุด" (note dated 26-09-66) — I did not search the DBD site for 2567-2569 additions.
- ภ.ง.ด.50 instruction in hand is the 2562 edition; RD may have issued later editions/attachments; **verify against the current e-Filing form**.

### 4. Software implications

- Maintain a chart-of-accounts-to-DBD-line mapping table (แบบ 2 line ids, e.g. 1.1-1.10, 2.1-2.16, 3.1-3.10, 4.1-4.8, 5.x; P&L by-nature 1-15 or by-function 1-12), with current/non-current flag, comparative-year columns and a column for "งบการเงินรวม / เฉพาะกิจการ" (NPAEs may omit consolidated). Block closing if any posting account is unmapped.
- Statement selection: บริษัทจำกัด NPAE → แบบ 2 with a user-chosen P&L presentation (nine options); require equity-change statement and notes; cash-flow optional. Entity flag "uses TFRS for PAEs" switches to แบบ 3.
- Export the same trial balance into (i) the DBD e-Filing statement set and (ii) the ภ.ง.ด.50 schedule 2-9 values, with a reconciliation report (accounting profit → schedule 8 add-backs → taxable profit). Schedule 9 totals must tie to DBD balance sheet totals.
- Do not allow ad-hoc line additions to ภ.ง.ด.50 schedule 9 (the form forbids it); roll extra accounts into "other".

### 5. Confidence

**Medium-High.** The notice and the balance-sheet and by-nature/by-function-single-step lines were read directly; multi-step P&L, cash-flow and equity-change line items and the glyph legend of the statement table were not fully read. Would change if a post-2566 DBD notice exists or if the current ภ.ง.ด.50 schedule 9 changed.

### 6. Open points

- Exact required/optional status of the cash-flow statement for บริษัทจำกัด (table glyphs lost).
- Line items of multi-step P&L (2.7-2.9), equity-change statement and note requirements.
- Whether RD now requires the DBD-format statements as ภ.ง.ด.50 attachments in structured form; current ภ.ง.ด.50 edition.
- DBD e-Filing technical file format (XBRL or otherwise) was not examined.

---

## R-16 Selling a used fixed asset: VAT, tax invoice, depreciation, proration

### 1. Answer

**VAT on the sale.** A VAT-registered company that sells a fixed asset it held for business use makes a **taxable sale of goods (ขายสินค้า)**: "สินค้า" includes property "ไม่ว่าจะมีไว้เพื่อขาย เพื่อใช้ หรือเพื่อการใด ๆ" (ม.77/1(9)), and the sale is a sale "โดยผู้ประกอบการ" subject to VAT under ม.77/2 (1). RD ruling กค 0811/พ.2710 (4 เม.ย. 2543) applies this to a vehicle disposed of by an operator with taxable and exempt activities: VAT applies and the seller may charge it when liability arises (ม.82/4). Rate 7% (the reduced rate under the VAT-rate decree, extended to 30 ก.ย. 2570 by พ.ร.ฎ. ฉบับ 807 พ.ศ. 2569 per RD's law list, **decree text not opened**).
Exceptions: (a) if the asset was used **only** in an activity exempt from VAT, its sale is not subject to VAT (กค 0706/พ./0114, 23 ม.ค. 2546, transport business, ม.81(1)(ณ)); mixed-use assets are taxable (0811/พ.2710). (b) Sale of the whole business/transfer of all assets on cessation to another registered operator is not a "sale" in some situations (กค 0811/พ./2977 and 0811/พ.02174, **seen only through search summaries**, only 0811/พ.02174 opened as header).
Input tax on the asset: if the original purchase carried **prohibited input tax** (e.g. passenger car ≤10 seats, ประกาศอธิบดี VAT ฉบับ 42, ม.82/5(6)), the later **sale is still taxable** (a search summary says ฉบับ 42 itself carves out the sale of such cars, **[not opened]**; ruling 0702/2479 [opened] confirms ฉบับ 42 ข้อ 2(1) + ม.82/5(6) are the legal basis of the prohibition and that classification follows excise law). No input-tax recapture mechanism for fixed assets sold was found in the texts read.

**Tax invoice duty.** The registered seller must issue a **tax invoice (ใบกำกับภาษี) and keep a copy "ทุกครั้ง"**, **immediately** when VAT liability arises, and deliver it to the buyer (ม.86). Liability for goods arises on delivery, earlier if title passes, price is received or an invoice is issued first (ม.78(1)). Content: ม.86/4 items (1)-(8) incl. the words "ใบกำกับภาษี", seller name/address/TIN, buyer name/address, running number, description/quantity/value, VAT separately, date, other items the DG prescribes (e.g. vehicle registration number for vehicles - **named in a search summary, not verified**). RD order ป.86/2542 (opened; title: หลักเกณฑ์การจัดทำใบกำกับภาษีตามมาตรา 86/4 และ 86/5 เฉพาะที่มีลักษณะเป็นแบบเต็มรูป) ข้อ 1 (as amended by ป.155/2560, effective 26 ม.ค. 2560) requires a full-form tax invoice "ทุกครั้งที่ความรับผิดในการเสียภาษีมูลค่าเพิ่มเกิดขึ้น" (same-day same-buyer same-type sales may be combined into one daily invoice); ข้อ 2 lists **deemed sales** (self-use, free transfer, holding stock/business assets at deregistration or cessation, etc.) where VAT is due when liability arises "โดยไม่จำต้องจัดทำใบกำกับภาษี". It does not exempt a real sale to a customer, and I found no exception for passenger cars on a real sale. Practical consequence: selling a used asset to a third party = invoice required; **writing the asset off to self-use or holding it at deregistration = VAT due, no invoice** (list items (4)-(6), (10) read; items beyond not enumerated here).

**Depreciation (ม.65 ทวิ(2)).** Wear and tear/depreciation is deductible under the rules, method and **maximum rates** set by พ.ร.ฎ. ฉบับ 145 พ.ศ. 2527 (RG เล่ม 101 ตอน 24 (พิเศษ), 24 ก.พ. 2527; effective for periods from 1 ม.ค. 2527) as amended. Maximum % of cost per year (ม.4): permanent building 5%; temporary building 100%; natural-resource acquisition cost 5%; leasehold right 10% (no/renewable lease) or 100÷years of lease; know-how/goodwill/trademark/licence/patent/copyright 10% (unlimited life) or 100÷years of life; **other depreciable assets 20%**. Key rules: company chooses a generally accepted method and rate and must keep it (ม.3); **cannot depreciate to zero** (ม.8; RD's summary says leave at least 1 baht **[paraphrase]**); passenger cars (≤10 seats or "รถยนต์นั่ง") depreciation only on cost up to **1,000,000 baht** (ม.5 as amended by พ.ร.ฎ. 620/2559 for assets acquired from 1 ม.ค. 2559; exceptions for car-rental businesses and prototype test cars); hire-purchase assets at total price payable but annual deduction capped at instalments due (ม.7); special accelerated rules (computers 3 periods; 40% initial allowance for R&D machinery, tills, qualifying SME machinery/buildings; 100% for cash registers etc.) in ม.4 ทวิ-4 ทศ.
**First-month/period proration.** ม.4 says the deduction is computed "ตามระยะเวลาที่ได้ทรัพย์สินนั้นมา" in each period and prorated for a period shorter than 12 months. RD's own summary page gives a **day-based** example: asset of 500,000 acquired 1 Dec, rate 20% → 500,000 × 20/100 × 31/365 = 8,493.15 **[paraphrase, RD explanatory page]**. So "first-month proration" is by days owned, not a whole-month convention, in RD's example; the statute does not say "month" or "day".
**Gain/loss on sale.** Proceeds less remaining tax-basis cost is revenue/expense of the period. For a car above 1M baht, only the remaining cost computed on the 1,000,000 baht cap may be treated as cost of sale (กค 0706/5270, 22 มิ.ย. 2549) [opened]. Depreciation deduction in the year of sale is not addressed in the texts read.

### 2. Legal basis

| Source | Provision | Issuer/date | URL |
|---|---|---|---|
| ประมวลรัษฎากร ม.77/1(8),(9), ม.77/2, ม.78(1) [opened] | sale of goods incl. assets; tax point | RD | https://www.rd.go.th/5205.html |
| ประมวลรัษฎากร ม.82/5 [opened] | prohibited input tax | RD | https://www.rd.go.th/5206.html |
| ประมวลรัษฎากร ม.86, 86/4, 86/9 [opened] | invoice duty/content | RD | https://www.rd.go.th/5208.html |
| กค 0811/พ.2710, 4 เม.ย. 2543 [opened] | sale of company vehicle taxable | RD | https://www.rd.go.th/23883.html |
| กค 0706/พ./0114, 23 ม.ค. 2546 [opened] | exempt-only asset sale not taxable | RD | https://www.rd.go.th/24826.html |
| กค 0706/5270, 22 มิ.ย. 2549 [opened] | cost of car sold, 1M cap | RD | https://www.rd.go.th/31905.html |
| กค 0702/2479, 8 พ.ค. 2566 [opened] | ฉบับ 42 ข้อ 2(1)/ม.82/5(6) basis; pickup vs passenger-car classification | RD | https://www.rd.go.th/65127.html |
| คำสั่งกรมสรรพากร ที่ ป.86/2542 [opened] | ข้อ 1 (invoice every liability event, ป.155/2560), ข้อ 2 (deemed sales: VAT due, no invoice) | RD | https://www.rd.go.th/3568.html |
| ประมวลรัษฎากร ม.65 ทวิ(2) and list of decrees [opened] | delegation; list of amending decrees up to ฉบับ 620/2559 | RD page updated 14-07-2026 | https://www.rd.go.th/5939.html |
| พ.ร.ฎ. ฉบับที่ 145 พ.ศ. 2527 [opened, RD consolidation updated 10-02-2022] | ม.3-5, 7, 8, 4 ทวิ-4 ทศ | RG เล่ม 101 ตอน 24, 24 ก.พ. 2527 | https://www.rd.go.th/2369.html |
| RD summary of depreciation conditions [opened; paraphrase] | day-count example; 1 baht residual | RD, updated 14-11-2020 | https://www.rd.go.th/828.html |

Quote (≤15 words) ม.77/1(9): "ไม่ว่าจะมีไว้เพื่อขาย เพื่อใช้ หรือเพื่อการใด ๆ".

### 3. Amendments 2020-2026

- Depreciation decrees: RD's ม.65 ทวิ(2) listing ends at ฉบับ 620 (พ.ศ. 2559) on a page updated 14-07-2026, and RD's list of laws issued ก.ย. 2568-ก.ย. 2569 shows no depreciation decree: **no change to rate caps or the 1M car cap found for 2020-2026**. Temporary SME/digital deduction (ฉบับ 802/2569) is an exemption measure, not a depreciation rate.
- VAT: the reduced 7% rate continues to 30 ก.ย. 2570 (per ฉบับ 807/2569, title only). ม.77-78, ม.86 text on RD pages carry no 2020-2026 amendment marks I could see. RD's revised ภ.พ.30 from 1 มี.ค. 2569 changes the return, not the sale rules.
- RD rulings on the car cost cap: 2549 (0706/5270) and 2566 (กค 0702/2479, 8 พ.ค. 2566, opened): for double-cab pickups that qualify as "รถยนต์กระบะ" under the Excise Act B.E. 2560 and the 16 ก.ย. 2560 excise notice, cost and rent arising from 16 ก.ย. 2560 are **not** barred under ม.65 ตรี (20) / พ.ร.ฎ. 315 ม.4, and their input VAT is **not** prohibited under ม.82/5(6) / ประกาศ VAT ฉบับ 42 ข้อ 2(1). So the 1,000,000 cap and the prohibited-input-tax rule depend on the vehicle's **excise classification**, not on the number of doors. Note the cap exists twice: พ.ร.ฎ. 145 ม.5 (depreciation base) and พ.ร.ฎ. 315 ม.4 (ม.65 ตรี (20) disallowance; **315 not opened**).

### 4. Software implications

- Asset register: cost, acquisition date, in-service date, tax class and max rate (5/100/10/…/20%), chosen method and rate (locked once chosen), accumulated depreciation, cost cap for passenger cars (min(cost, 1,000,000) for the depreciation base), hire-purchase flag, special-allowance flags.
- Depreciation per period = base × rate × (days owned / days in period or 365 — **choose one convention and document**; RD's example uses days/365; periods <12 months prorated), never below the 1 baht residual; stop when fully depreciated.
- Disposal workflow: (1) post VAT on the sale at the effective rate with a tax invoice created at the VAT tax point (earliest of delivery/title/payment/invoice), with buyer details and, for vehicles, registration number; (2) tax-invoice numbering and copy retention (ม.87/3); (3) exempt-only-asset check; (4) gain/loss = price (ex VAT) − remaining tax-basis (for cars on the 1M-capped basis); (5) include gain in revenue/loss in expense of the period.
- Validation: warn if the asset's prior input VAT was disallowed (passenger car) — the sale is still VAT-able; warn when the asset class is flagged exempt-only.

### 5. Confidence

**Medium-High.** Statute and decree text read; rulings read; first-month proration and in-year-of-sale depreciation rest on RD's explanatory page and are not stated in the decree text. Would change on: an RD ruling that denies VAT on certain disposals, or a depreciation decree after 2559.

### 6. Open points

- Whether depreciation is deductible for the month/days of the sale year (no rule found).
- Exact RD rule for the day-count basis (365 vs actual days in leap years) and whether "first month" means calendar month; only the day-based example found.
- ม.86/4(8)/DG-prescribed extra items for vehicles (ประกาศ ฉบับ 39/247) were not opened.
- Accounting vs tax-basis differences on disposal for non-car assets (e.g., revalued assets: decree text bars including revaluation increases in net profit, per ม.65 ทวิ(3) as summarised by RD page 828).

---

## R-18 RD Prep "Format กลาง" for ภ.ง.ด.3 / ภ.ง.ด.53 / ภ.พ.30, and SSO e-Service upload (สปส.1-10)

### 1. Answer

**RD Prep / e-Filing basics (RD e-Filing FAQ, opened).** RD Prep (current: **v1.3.1**; "current" 1.3.0 on the same page) prepares attachment data for ภ.ง.ด.1/2/3/53, ภ.พ.30 (combined filing) and ภ.ธ.40. It imports **.txt and .csv**, saves **.rdx** (do not rename). New e-Filing accepts uploads of only **.rdx** and **.xml**; **.txt cannot be uploaded directly**. The .xml route (from accounting software) requires technical specs "ขณะนี้ยังไม่ได้ประกาศ" (not yet announced) per the FAQ. From **24 ก.ค. 2569** e-Filing accepts additional (ยื่นเพิ่มเติม) returns for ภ.ง.ด.1, 2, 3, 53 (not ก-variants), which requires re-installing RD Prep.

**ภ.ง.ด.3 / ภ.ง.ด.3ก Format กลาง Version 2.0, updated 16/06/2568** (RD page "รูปแบบข้อมูล (ฟอร์แมตกลาง)", last updated 16-06-2025). Rules (ข้อกำหนด, items 1-17):
- File name: `TAX_TYPE_NID_BRANCH_NO(6)_TAX_YEAR(4)_TAX_MONTH(2)_FORM_TYPE(2)_sendcount(00-99).txt`.
- UTF-8; fields separated by pipe `|`, **no leading/trailing pipe**; each record ends CR/LF; empty field = adjacent pipes; empty money = `0.00`; text empty = null; numeric(15,2) = up to 18 chars including the dot; rounding conventional (third decimal ≥5 rounds up).
- Forbidden characters: `* + / \ ! $ % # & @`, reserved words, comma, single and double quotes.
- Two sections: **Header (1 row)** then **Detail rows**. Up to **3 income items per Detail row** (SEQ_NO groups one payee's items; a 4th/5th item goes to SEQ_NO 2, etc.). For ภ.ง.ด.3ก the payee address and postal code must be given.
- Header fields (25): HEADER=`H`; SENDER_ID (4; `0000` for media filing); SENDER_NID (13); SENDER_BRANCH (6); SENDER_ROLE (1: 1 payer, 2 agent, 3 intermediary, 4 consolidated); TAX_TYPE (`PND3` or `PND3A`); NID (13); BRANCH_NO (6; 000000 = HQ; VAT branch takes precedence over SBT); DEPT_NAME (80); SECTION3 (ม.3 เตรส 0/1); SECTION48 (ม.48 ทวิ 0/1); SECTION50 (ม.50(3)(4)(5) 0/1); LTO (0/1); TAX_MONTH (01-12; **00 for ภ.ง.ด.3ก**); TAX_YEAR (BE, 4); BRANCH_TYPE (V/S); FORM_TYPE (00 normal, 01-99 additional filing number); TOT_NUM (7); TOT_AMT (15,2); TOT_TAX (15,2); SUR_AMT (15,2); GTOT_TAX (15,2); TRANS_AMT (15,2); USER_ID (20); FORM_FLAG (1: 1 media filing, 2 internet).
- Detail fields (38): DETAIL=`D`; SEQ_NO (10); BRANCH_NO (6); PIN (13, national ID of payee); TIN (10, "0000000000" if none); TITLE_NAME; FNAME; SNAME (O); PAID_DATE1 (8, **ddmmyyyy in BE**; for ภ.ง.ด.3ก the tax-year end date); TAX_RATE1 (4,2); PAID_AMT1; TAX_AMT1; INC_TYPE_PND1 (100, text description of income type); PAY_CON1 (1: 1 withhold, 2 pay-for-always, 3 pay-for-once); same group for items 2 and 3 (PAID_DATE2/3 `00000000` when none; optional); BUILD_NAME, ROOM_NO, FLOOR_NO, VILLAGE_NAME, ADD_NO, MOO_NO, SOI, STREET_NAME, TAMBON, AMPHUR, PROVINCE, POSTAL_CODE (5). In the ภ.ง.ด.3 file AMPHUR, PROVINCE and POSTAL_CODE are **mandatory**.

**ภ.ง.ด.53 Format กลาง Version 2.0.** The RD page links `FormatPND53V2_0.pdf` (header text says updated **16/06/2568**) and a second file `FormatPND53V2_10022568.pdf` (updated **10/02/2568**); the page's own list dates both as Version 2, 16/06/2025. Same general rules and file name as above with `TAX_TYPE=PND53`. Header differences: section flags SECTION3 (ม.3 เตรส), **SECTION65** (ม.65 จัตวา), **SECTION69** (ม.69 ทวิ); no SECTION48/50. Detail differs: **NID (13) is the payee's tax ID (mandatory)**; TITLE_NAME 100 and FNAME 100 (organisation name); SNAME optional; address fields are optional (AMPHUR/PROVINCE/POSTAL_CODE are mandatory in the ภ.ง.ด.3 file, optional here). (PAID_DATE3 is marked M in both files' tables.) TOT_NUM is 0 if none.
Older Format 1.0 CSV/Excel layouts (14/2/2023) are still on the page for different import paths (RD Prep column mapping).

**ภ.พ.30.** **I found no published pipe-delimited "Format กลาง" for ภ.พ.30.** The RD Prep manual (v1.0, opened) shows ภ.พ.30 import only for the **combined-filing (ยื่นรวม)** case "ภ.พ.30 ยื่นแบบรวมกันแบบแสดงรายการภาษีมูลค่าเพิ่มตามประมวลรัษฎากร", via a 5-step wizard in which the user picks the file, the delimiter (a symbol or fixed character positions) and a "first row is column header" switch, then **maps columns by hand** ("กำหนดตำแหน่งข้อมูล"); RD FAQ says v1.2.3+ prepares ภ.พ.30 data by entry or import. The returns of single establishments are filed on-line by keying. **New ภ.พ.30 and attachment (ใบแนบ) from 1 มี.ค. 2569** (RD infographic opened): adds address details, adds a calculation block and amount boxes for **additional filings**, refund via PromptPay as main channel, and an amended attachment for additional filings; RD Prep states support for the new form from that date. I could not obtain the new form's box list: the opened `pp30_010968.pdf` (Sept 2568 edition) shows the **old** layout: 1 ยอดขายในเดือนนี้; 2 ลบ ยอดขาย 0%; 3 ลบ ยอดขายได้รับยกเว้น; 4 ยอดขายที่ต้องเสียภาษี; 5 ภาษีขาย; 6 ยอดซื้อที่มีสิทธินำภาษีซื้อ; 7 ภาษีซื้อ; 8 ภาษีที่ต้องชำระ; 9 ชำระเกิน; 10 ชำระเกินยกมา; 11 ต้องชำระ; 12 ชำระเกิน; plus surcharge/penalty lines.

**SSO e-Service (สปส.1-10 ส่วนที่ 2).** The SSO e-Services manual (opened; PDF produced 2026-08-21) states that contribution remittance can be done by "แนบไฟล์" with file types **.txt, .dat, .csv, .xls, .xlsx**, or an **encrypted .gpg/.enc** file (GPG public key .asc to be downloaded; encrypt with Kleopatra). After upload the system shows a contribution summary and per-insured detail, then confirm, then pay (QR, e-Payment, or counter with a generated สปส.1-10/1-10/1). The system can also download a **"ไฟล์อัพโหลดสปส.1-10"** from the transaction list (the system-generated template) and re-use data from a previous submission. **The manual does not publish a column layout** (field order, widths, delimiters, encoding, ID format), and I found no other primary SSO document that does.

### 2. Legal basis

| Source | Provision | Issuer/date | URL |
|---|---|---|---|
| รูปแบบข้อมูล (ฟอร์แมตกลาง) page [opened] | list of formats and versions | RD, updated 16-06-2025 | https://www.rd.go.th/63724.html |
| รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.3 และ ภ.ง.ด.3ก, Version 2.0, 16/06/2568 [opened] | header/detail spec, rules 1-17 | RD | https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf |
| รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.53, Version 2.0 (16/06/2568; earlier file 10/02/2568) [opened] | same | RD | https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf ; https://www.rd.go.th/fileadmin/user_upload/WHT/Download/format/FormatPND53V2_10022568.pdf |
| New e-Filing FAQ and home page [opened] | .rdx/.xml only; RD Prep versions; additional filing from 24 ก.ค. 2569; PP30 support from 1 มี.ค. 2569 | RD | https://efiling.rd.go.th/rd-cms/ask ; https://efiling.rd.go.th/rd-cms/ |
| คู่มือการจัดเตรียมข้อมูลแบบผ่านโปรแกรม RD Prep v1.0 [opened] | ภ.พ.30 import wizard | RD | https://efiling.rd.go.th/content/download/RDPrep.pdf |
| กรมสรรพากรปรับปรุงแบบ ภ.พ.30 และใบแนบ... เริ่ม 1 มี.ค. 2569 [opened infographic, RD Saraburi, 31 ต.ค. 2568] | form revision | RD | https://www.rd.go.th/region/04/saraburi/85/7738.html ; https://www.rd.go.th/fileadmin/user_upload/lorkhor/newsbanner/2025/10/info_new_PP30_and_Attach_PP3031102568f.pdf |
| ภ.พ.30 form, Sept 2568 edition (old layout) [opened] | boxes 1-12 | RD | https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf |
| คู่มือการใช้งาน E-Services ของสำนักงานประกันสังคม สำหรับสถานประกอบการ [opened] | §3.2 file attach; GPG | SSO | https://www.sso.go.th/eservices/web/UserManual.pdf |

The announcement that legally prescribes the revised ภ.พ.30 (number/date) was **not found**; only RD's press/infographic.

### 3. Amendments 2020-2026

- Format กลาง versions: Version 1.0 (14/2/2023 PDF, 27/3/2023 Excel/CSV) → **Version 2.0 (10/02/2568 and 16/06/2568)**; the ภ.ง.ด.1/2/3/53 formats on the page were last touched 16-06-2025. Rule changes between 1.0 and 2.0 were not diffed.
- New e-Filing (.rdx / .xml only) replaced the older .txt-upload channel; additional-filing support for ภ.ง.ด.1/2/3/53 started 24 ก.ค. 2569.
- ภ.พ.30 and attachment revised from 1 มี.ค. 2569.
- RD Prep: 1.2.3 (ภ.พ.30 import), 1.3.0/1.3.1 current.
- SSO: manual is current to 2026 by file metadata (not by document content).

### 4. Software implications

- ภ.ง.ด.3/53 exporter: produce UTF-8, pipe-delimited, CR/LF text with exactly one H row then D rows; field order and optionality per the Version 2.0 tables; strip forbidden characters from names/descriptions (a company name containing `&` or `/` must be sanitised, with a warning); amounts with two decimals; dates ddmmyyyy in Buddhist Era; file name per the pattern; header totals (TOT_NUM, TOT_AMT, TOT_TAX, SUR_AMT, GTOT_TAX, TRANS_AMT) must equal the sum of details; max 3 income lines per SEQ_NO; branch codes 6 digits; tax month 00 for ภ.ง.ด.3ก.
- Because .txt cannot be uploaded, the workflow is: export .txt → user imports to RD Prep → .rdx → upload in e-Filing; also keep an optional direct path (RD Prep CSV mapping) and leave a hook for the future .xml spec ("ยังไม่ได้ประกาศ"). Add a version stamp "RD Format กลาง v2.0 (16/06/2568)" and a check against future version bumps.
- ภ.พ.30: compute the return and the ภ.พ.30 attachment values internally (and print/keying aid); do not promise a machine-readable RD import for ordinary filings. For combined filers, export a CSV with a stable header row so RD Prep column mapping can be reused.
- SSO: build a generic CSV/XLSX per-employee export (national ID, name, wage, contribution) plus optional GPG encryption support, but treat the exact layout as **unconfirmed** and verify by downloading the SSO system's own "ไฟล์อัพโหลด" template.

### 5. Confidence

- ภ.ง.ด.3/53 Format กลาง: **High** (spec documents read) — but verify the PND53 detail details against the 16/06/2568 file once more in implementation.
- ภ.พ.30 file format: **Medium-Low** (no public format; new layout box list not read).
- SSO layout: **Low** (only accepted extensions and process known).

### 6. Open points

- Box list/legal basis (ประกาศอธิบดี VAT ฉบับ ?) of the 1 มี.ค. 2569 ภ.พ.30 and attachment; whether RD Prep requires a specific attachment column order for ใบแนบ ภ.พ.30.
- Whether RD will publish the .xml spec and when.
- SSO file column layout, encoding, and validation rules; SSO contribution cap/rate changes in 2026 were not examined.
- Difference between FormatPND53V2_0.pdf (links on RD page) and the 10/02/2568 file: both headers differ only by date in what I compared; no field-level diff done.
