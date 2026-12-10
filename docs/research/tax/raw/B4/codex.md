# B4 — Thai SME accounting and tax rules

Research cut-off: **14 October 2026**. Amounts are Thai baht. This report concerns ordinary Thai companies, including VAT-registered and non-registered SMEs; special industries, promoted businesses and special tax regimes require separate configuration. Primary legislation controls over administrative guidance. Dates marked **unverified** could not be established from the accessible primary text. “No amendment identified” describes this search, not a certification that no instrument exists. Software recommendations below are implementation conclusions, not additional statutory requirements.

## R-04 — Retention, electronic integrity and corrections

### 1. Answer

There is no single retention clock for all documents:

| Record | Minimum and starting event |
|---|---|
| Books and accounting supporting documents | Five years from closing the books; the Director-General, with ministerial approval, can prescribe up to seven years. Special handover provisions apply on cessation. |
| VAT reports, tax invoices and supporting documents | Five years from filing the return or making the report, as applicable; extension up to seven years is possible. Documents existing on cessation must also be kept for two years after cessation. Apply overlapping obligations together. |
| Receipt copies/counterfoils and prescribed small-receipt records | Five years from issue or preparation, respectively. |

Sources: [Accounting Act, sections 13–17](https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf), [Revenue Code, section 87/3](https://www.rd.go.th/5209.html), and [sections 105 bis–105 ter](https://www.rd.go.th/5203.html).

Expiry of a storage minimum does not necessarily end tax exposure: RD has explained that some non-filing/remittance cases permit action over ten years. Ten-year retention can therefore be a prudent policy, but is not the universal statutory minimum. Preserve documents subject to an investigation, dispute or continuing evidential need. [RD ruling กค 0706/4151](https://www.rd.go.th/28312.html).

For computerized VAT accounting within Notification 89, posted general-ledger entries must not be erased: corrections use adjusting entries preserving the original and corrected information and an audit report. This does not mean that every unposted draft must be immutable. Electronic retention must preserve integrity, readability, retrieval and the relevant origin/date information; scanning a paper document does not automatically authorize destruction of the legally required original. Modern authorized e-tax invoices must be distinguished from scans. [Notification 89](https://www.rd.go.th/3374.html); [Order ป.121/2545](https://www.rd.go.th/13489.html).

### 2. Legal basis

- **พระราชบัญญัติการบัญชี พ.ศ. 2543**, sections 13–17, 20–21; enacted by Parliament, administered by DBD/Ministry of Commerce; royal assent 4 May 2000; section 2 makes commencement 90 days after Gazette publication. Exact commencement calendar date was not independently verified. Establishes storage, retention, loss reporting and proper accounting obligations. [DBD primary text](https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf).
- **ประมวลรัษฎากร**, section 87/3; legislature, administered by RD. VAT provisions introduced by **พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534**, operative 1 January 1992. [Consolidated provision](https://www.rd.go.th/5209.html); [amending Act](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/p30.pdf).
- **ประมวลรัษฎากร**, sections 105 bis–105 ter; legislature/RD; section 105 bis's amendment by Emergency Decree No. 5 B.E. 2521 took effect 31 December 1978. Original commencement of every retained subparagraph is unverified. [Primary text](https://www.rd.go.th/5203.html).
- **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) เรื่อง กำหนดแบบ หลักเกณฑ์ วิธีการ และเงื่อนไข เกี่ยวกับการจัดทำรายงาน การลงรายการในรายงาน การเก็บใบกำกับภาษีและเอกสารหลักฐานอื่นที่ใช้ประกอบการลงรายงานภาษีซื้อ**; particularly clauses 11–12; RD Director-General; issued 29 April 1999, effective 1 May 1999. Clause 12 addresses posted-entry correction and automatic correction reports. [Consolidated notification](https://www.rd.go.th/3374.html).
- **คำสั่งกรมสรรพากร ที่ ป.121/2545 เรื่อง การจัดทำและการจัดเก็บเอกสารหลักฐานตามประมวลรัษฎากร ที่มีข้อความอยู่ในรูปแบบของข้อมูลอิเล็กทรอนิกส์**; electronic-document preparation/storage provisions; RD, 26 December 2002. A separate commencement date was not verified; this is administrative interpretive guidance. [Text](https://www.rd.go.th/13489.html).
- **ข้อหารือกรมสรรพากร กค 0706/4151 เรื่อง การเก็บรักษาเอกสารหลักฐานประกอบการลงบัญชี**; RD, 20 April 2007; case-specific interpretation, no general legislative commencement date. Explains the distinction between retention and assessment periods. [Ruling](https://www.rd.go.th/28312.html).

### 3. Amendments

The official consolidated provisions searched through the cut-off did not reveal a 2020–2026 replacement of these five-/seven-year retention periods or the posted-entry correction principle. DBD's law index reflects the **พระราชบัญญัติว่าด้วยการปรับเป็นพินัย พ.ศ. 2565** penalty framework; this should not be mistaken for a change in retention duration. The precise consequential penalty changes were not reviewed here. [DBD law index](https://www.dbd.go.th/law).

Later electronic-tax-document arrangements can authorize originals in electronic form. This review does **not** establish that every scanning workflow complies with those arrangements; the 2002 order alone is insufficient to certify a modern e-tax implementation.

### 4. Software implications

- Store document category, accounting close, issue date, VAT report/filing dates, cessation date, extended-retention order and legal-hold status. Compute disposal eligibility from all applicable clocks, not just upload date.
- Preserve original files and metadata, readable exports, access controls and recoverable backups. A hash assists integrity checking but does not by itself satisfy every legal requirement.
- Separate drafts from posted entries. Correct posted entries through linked reversals/adjustments; retain before/after values, document reference, user, timestamp and approval. Lock closed periods and record authorized reopening.
- Keep acquisition/title documents while an asset remains relevant, then apply the applicable post-disposal retention requirements. Do not delete an old invoice solely because five years elapsed while its tax basis remains material.
- Include a loss/damage reporting workflow: Accounting Act section 15 requires notice within 15 days of discovery.

### 5. Confidence

**High** for the basic retention periods and correction principle; **Medium** for a particular electronic-only archive. The document's legal category, a specific retention extension, investigation or approved e-document method can change the result.

### 6. Open points

The sources do not prescribe a universal database technology, cryptographic algorithm or cloud architecture. Offsite/overseas hosting, destruction of scanned originals and a particular e-tax channel require their own applicable approval and technical rules. Ten-year retention is a risk policy, not a substitute for identifying each statutory clock.

## R-11 — Accrual recognition and invoice-time revenue

### 1. Answer

An ordinary company calculating tax on net profits uses **เกณฑ์สิทธิ**: income attributable to the accounting period and associated expenses enter that period even if unpaid. The Director-General may approve another basis in prescribed circumstances. This is not a statement that every kind of juristic person is taxed on net profit. [Revenue Code, section 65](https://www.rd.go.th/5939.html).

Invoice issuance is evidence, not a universal revenue-recognition event. Under TFRS for NPAEs, sale recognition depends on the substantive sale conditions, including transfer of significant risks/rewards, absence of continuing control, reliable measurement and probable benefits. Service recognition follows the applicable service-performance requirements. Consequently, an advance invoice can create a liability, while completed performance can create accrued/unbilled revenue before invoicing. Expenses likewise require accruals and prepayment allocation. [TFAC standard, chapters 3 and 18](https://acpro-std.tfac.or.th/test_std/uploads/files/บทความ/TFRS%20for%20NPAEs_Revise%202565.pdf).

Tax methods can differ from financial reporting. RD's order addresses rentals, hire purchase, consignment and other special transactions; approval of a method does not authorize arbitrary switching. VAT also has separate tax points: an early tax invoice may trigger VAT before accounting revenue. [Order ท.ป.1/2528](https://www.rd.go.th/3480.html); [Revenue Code, sections 78–78/1](https://www.rd.go.th/5205.html).

### 2. Legal basis

- **ประมวลรัษฎากร**, section 65, paragraphs two and three; legislature/RD; consolidated provision as at the research date. Original enactment dates of those paragraphs were not independently verified. [Text](https://www.rd.go.th/5939.html).
- **คำสั่งกรมสรรพากร ที่ ท.ป.1/2528 เรื่อง การใช้เกณฑ์สิทธิในการคำนวณรายได้และรายจ่ายของบริษัทหรือห้างหุ้นส่วนนิติบุคคล**; clauses 2–3, including 3.3–3.5; RD Director-General; issued 28 August 1985. Original operative-period detail should be checked for a historical return; current consolidated special-method provisions apply as amended. [Text and amendment annotations](https://www.rd.go.th/3480.html).
- **ประกาศสภาวิชาชีพบัญชี ที่ 48/2565 เรื่อง มาตรฐานการรายงานทางการเงินสำหรับกิจการที่ไม่มีส่วนได้เสียสาธารณะ (ปรับปรุง 2565)**; TFAC; issued 14 November 2022, Gazette 30 November 2022; effective for periods beginning on/after 1 January 2023. Paragraphs 3.2–3.3 and chapter 18, particularly 18.6, support accrual and sales recognition. [Standard](https://acpro-std.tfac.or.th/test_std/uploads/files/บทความ/TFRS%20for%20NPAEs_Revise%202565.pdf); [current TFAC index](https://acpro-std.tfac.or.th/standard/2/NPAEs).
- **ประมวลรัษฎากร**, sections 78 and 78/1; legislature/RD; VAT framework effective 1 January 1992, subject to subsequent amendments. These govern VAT timing rather than general accounting recognition. [Text](https://www.rd.go.th/5205.html).

### 3. Amendments

The 2022 NPAE revision took effect in 2023; older accounting-policy defaults should be reviewed against it. TFAC's current index, updated in June 2026, continues to identify that revision and later explanatory material.

The consolidated ท.ป.1/2528 includes **ท.ป.318/2563**, adding the mutual-fund cash-basis exception for specified section 40(4)(a) income, operative from 20 August 2019, and **ท.ป.329/2563**, concerning specified financial businesses for periods beginning on/after 1 January 2020. Their exact signature dates were not independently verified. These are scoped exceptions, not a cash-basis election for ordinary SMEs. [RD consolidated order](https://www.rd.go.th/3480.html).

### 4. Software implications

Store contract, delivery/acceptance, service period, invoice, payment and VAT-tax-point dates separately. Permit invoicing without immediate revenue and recognition without an invoice. Generate deferred-revenue releases, accrued expenses and prepayment amortization. Keep financial-reporting and tax adjustments separately identifiable, with policy, effective date and any RD approval. Avoid a hard rule that every invoice credits revenue on its issue date.

### 5. Confidence

**High** for ordinary-company accrual and the rejection of invoice date as the sole trigger. A special business, a different reporting framework, contractual performance facts or approved tax method could change transaction-level recognition.

### 6. Open points

Contract-specific acceptance clauses, consignment arrangements, real-estate transactions, construction and financing components require separate analysis. This report does not establish one recognition algorithm for all those contracts.

## R-14 — Corporate income tax, ภ.ง.ด.51 and losses

### 1. Answer

The ordinary CIT rate is **20% of taxable net profit**. Qualifying SME companies/partnerships have paid-up capital no greater than **5 million at period end**, and sales/service income no greater than **30 million**, subject to the applicable historical/continuity conditions. Capital is paid-up capital, not merely authorized capital; the turnover test is not a test of profit. Do not assume an entity automatically re-enters the concession after previously breaching its conditions. [Rate schedule](https://www.rd.go.th/5938.html); [Royal Decree 530](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc530.pdf).

| Qualifying annual taxable profit band | Marginal rate |
|---|---:|
| Up to 300,000 | Exempt |
| Over 300,000 through 3,000,000 | 15% |
| Over 3,000,000 | 20% |

These are marginal brackets. Royal Decree 603's enduring rate arrangement applies to periods beginning on/after 1 January 2017; the exemption is read with Decree 530 as amended. [Decree 603](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc603.pdf); [RD ภ.ง.ด.51 instructions](https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf).

For an ordinary estimating company, ภ.ง.ด.51 is due within two months after the end of the first six months. Estimate full-year taxable net profit, account for eligible deductions/losses, take **one-half of the estimated taxable base**, then apply the applicable rates. First/last accounting periods shorter than 12 months are excepted; listed companies, banks and other specified entities use the actual-six-month method. [Revenue Code, section 67 bis](https://www.rd.go.th/5939.html).

For example, an SME's estimated taxable annual profit of 2,000,000 produces a half-year base of 1,000,000 and tax of **105,000**, before credits. Half of annual progressive tax would be 127,500 and is not the prescribed computation. [RD instructions, calculation items 1–2](https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf).

An estimate below actual annual net profit by **more than 25%**, without reasonable cause, attracts section 67 ter's **20% surcharge on the applicable tax shortfall**. Exactly 25% does not meet that trigger. Non-filing and the actual-profit method have their own statutory branches. The surcharge is not 20% of understated profit. [Section 67 ter](https://www.rd.go.th/5939.html).

RD recognizes specified reasonable-cause safe harbors, including calculated half-year tax at least half the preceding year's tax, and a qualifying prior-year-profit comparison where lower tax results from a rate reduction/exemption. The tax comparison is before withholding credits. [Order ป.50/2537](https://www.rd.go.th/3597.html); [ruling กค 0702/5319](https://www.rd.go.th/26173.html).

Tax losses from the **five preceding accounting periods** may be carried forward under section 65 ter(12); this is not an unlimited retained-accounting-deficit deduction. No ordinary carryback is provided by that rule. [Revenue Code](https://www.rd.go.th/5939.html).

### 2. Legal basis

- **ประมวลรัษฎากร และบัญชีอัตราภาษีเงินได้**, rate schedule (2)(a), sections 65 ter(12), 67 bis and 67 ter; legislature/RD. Ordinary 20% rate under **พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 42) พ.ศ. 2559**, applicable to periods beginning on/after 1 January 2016; signature/Gazette dates and original dates of the other sections are unverified here. [Rate schedule](https://www.rd.go.th/5938.html); [sections](https://www.rd.go.th/5939.html).
- **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราและยกเว้นรัษฎากร (ฉบับที่ 530) พ.ศ. 2554**, sections 5–8 as amended; Crown/executive, administered by RD; relevant SME regime from periods beginning on/after 1 January 2012. Exact original promulgation date unverified. [Text](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc530.pdf).
- **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราและยกเว้นรัษฎากร (ฉบับที่ 603) พ.ศ. 2559**, section 3 replacing Decree 530 section 6(3); Crown/executive; issued 18 April 2016, Gazette 21 April, effective 22 April 2016; permanent brackets apply from accounting periods starting 1 January 2017. [Text](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc603.pdf).
- **คำแนะนำการกรอกแบบ ภ.ง.ด.51**, RD, 2024 edition, calculation items 1–2 and taxpayer/rate guidance; administrative form instructions, not a new charging law. [Instructions](https://www.rd.go.th/fileadmin/tax_pdf/cit/2567/Ins51_240467.pdf).
- **คำสั่งกรมสรรพากร ที่ ป.50/2537 เรื่อง แนวทางการพิจารณาเหตุอันสมควร กรณีแสดงประมาณการกำไรสุทธิขาดไปตามมาตรา 67 ตรี**, clause 1; RD, 31 August 1994, effective that date; amended by **ป.152/2558** for periods beginning on/after 1 January 2012. [Consolidation](https://www.rd.go.th/3597.html). **ข้อหารือ กค 0702/5319**, RD, 3 June 2015, interprets the pre-credit comparison; case-specific, no legislative commencement. [Ruling](https://www.rd.go.th/26173.html).
- **คำสั่งกรมสรรพากร ที่ ท.ป.369/2569 เรื่อง หลักเกณฑ์การงดหรือลดเบี้ยปรับหรือเงินเพิ่มภาษีเงินได้ ภาษีมูลค่าเพิ่ม และภาษีธุรกิจเฉพาะ ตามมาตรา 22 มาตรา 26 มาตรา 67 ตรี มาตรา 89 และมาตรา 91/21 (6)**; clauses 4–5 amend ท.ป.81/2542 clauses 14–15 and 17; RD, issued 2 July 2026, effective 3 July 2026. [Primary amendment](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/tp369A.pdf).

### 3. Amendments

No 2020–2026 general replacement of the ordinary 20% rate, these enduring SME brackets or five-period loss rule was identified. Temporary incentives must not be inferred to change the general rates.

The **2026 ท.ป.369** amendment does matter for surcharge administration: it revises reduction requests, assessment/appeal handling, qualifying voluntary filing and conditions such as absence of evasion and cooperation. It does not replace the statutory 25% trigger or 20% surcharge. A reduction is not an unconditional entitlement.

**คำสั่งกรมสรรพากร ที่ ป.163/2567**, RD, 2024, amends the surcharge-period guidance in ป.117/2545. Its exact signature/operative dates and all extended-deadline cases were not reliably established from the accessible extraction. Accordingly, a reduced monthly-surcharge algorithm is **unverified** here. [Primary amendment](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dn163A.pdf).

### 4. Software implications

Maintain effective-dated rates and eligibility history, paid-up capital at closing, sales/service turnover, tax adjustments, accounting-period length and applicable method. Keep annual estimates versioned with supporting forecasts and approval.

Compute progressive tax on the half-year base for the estimation method; store withholding and other credits separately. At year end compare the estimate with actual taxable profit, handle zero/loss cases explicitly and evaluate reasonable-cause evidence before proposing a surcharge. Track statutory liability separately from requested/approved reductions.

Maintain a tax-loss ledger by originating period, available amount, expiry and actual annual utilization. A loss used in the half-year estimate must not be permanently consumed a second time when preparing the annual return. Preserve separate treatment for exempt/promoted operations where relevant. Deadline extensions must be specific to the filing method, taxpayer and period.

### 5. Confidence

**High** for ordinary rates, half-year base and five-period losses; **Medium** for a particular SME's continuity eligibility or surcharge reduction. Prior-period status, special incentives, approved relief and the actual reasons for underestimation can change the result.

### 6. Open points

The full current reduction calculation, unusual accounting periods, reorganizations and mixed promoted/non-promoted losses need case-specific review. Neither “estimate at least 75%” nor the prior-year safe harbor eliminates the need to prepare a supportable return.

## R-15 — DBD NPAE statements, ภ.ง.ด.50 and account classes

### 1. Answer

DBD prescribes **statement presentation**, not one mandatory numbered chart of accounts. A limited company applying NPAE standards ordinarily uses **แบบ 2**; entity type and reporting framework determine the correct form. The current 2023 notification applies from periods starting 1 January 2024. Its annex supplies the authoritative line labels and conditional items. [DBD notification and annex, แบบ 2, PDF pages 32–62](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf).

Principal presentation groups include:

| Group | Line families requiring mapping |
|---|---|
| Current assets | Cash, investments, receivables, unbilled work, loans, inventories, current tax, biological assets, other assets, held-for-sale assets. |
| Noncurrent assets | Restricted deposits; subsidiary/JV/associate/other investments; receivables; loans; unbilled work; investment property; PPE; goodwill; intangibles; biological/deferred-tax/other/held-for-sale assets. |
| Liabilities | Borrowings, payables, advances exceeding completed work, finance leases, tax, employee benefits and other provisions; current/noncurrent splits. |
| Equity | Capital, premiums, reserves, retained earnings and applicable other components. |

These are a grouped index, not a substitute for the annex's individual numbered fields. [Authoritative annex](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf).

The limited-company package includes financial position, profit/loss presentation, changes in equity and notes with comparative information. Nature/function presentation options and optional comprehensive-income presentations must be configured consistently. NPAEs are not universally required to provide cash-flow or consolidated statements; optional elections and their conditions matter. [DBD explanation, entity/form and statement tables](https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf); [TFAC current standard](https://acpro-std.tfac.or.th/standard/2/NPAEs).

ภ.ง.ด.50 is a distinct tax return: accounting profit requires tax reconciliation, while its schedules include revenue/expense, cost-of-sales and production/service-cost information. A DBD line is not automatically a tax deduction or a one-to-one return field. [RD ภ.ง.ด.50 instructions, 2568 edition](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf).

### 2. Legal basis

- **พระราชบัญญัติการบัญชี พ.ศ. 2543**, section 11; legislature/DBD; dated 4 May 2000, commencement formula described in R-04. Authorizes prescribed financial-statement particulars. [Act](https://www.dbd.go.th/storage/law/9718f7ee-dd9f-463e-aa79-c7157355cec5.pdf).
- **ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566**; clauses 2–9 and annex แบบ 2; DBD Director-General with ministerial approval; issued 27 October 2023, Gazette 17 November 2023, volume 140 special part 288 ง; clause 9 applies from periods beginning 1 January 2024. [Gazette text hosted by DBD](https://www.dbd.go.th/storage/law/63ed8d68-5f29-46c3-94e8-669f0cea5438.pdf).
- **คำชี้แจงประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566**; DBD explanatory tables and line descriptions, 2023. The accessible explanatory PDF retains draft markings; it is corroboration, not controlling law. Separate final issuance date unverified. [Explanation](https://www.dbd.go.th/storage/law/0fafe207-f3e1-4173-bca7-47c32219a932.pdf).
- **มาตรฐานการรายงานทางการเงินสำหรับกิจการที่ไม่มีส่วนได้เสียสาธารณะ (ปรับปรุง 2565)**, chapter 4; TFAC Notification 48/2565, issued 14 November 2022, effective periods from 1 January 2023. [Official index](https://acpro-std.tfac.or.th/standard/2/NPAEs).
- **คำแนะนำการกรอกแบบ ภ.ง.ด.50 รอบระยะเวลาบัญชี 2568**; RD, official file dated 30 January 2026; cost/revenue/expense and tax-computation schedules. Administrative instructions for that form edition, not independent substantive tax legislation. [Instructions](https://www.rd.go.th/fileadmin/tax_pdf/cit/2568/300169Ins50.pdf).

### 3. Amendments

The 2023 DBD notification replaces the 2011 notification and its 2016/2019 amendments; its 2024 applicability is a material format change. The revised 2022 NPAE standard already applies from 2023. Old DBD templates must not remain the default for later periods. No newer general replacement was identified through the cut-off. The 2026-posted ภ.ง.ด.50 instructions demonstrate that tax-return versions need separate maintenance.

### 4. Software implications

Use at least assets, liabilities, equity, income and expenses as internal classes, with contra accounts. This is a design recommendation, not prescribed numbering. Add dimensions for maturity, counterparty relationship, cost center, natural expense, functional expense, tax deductibility and asset/loss subledgers.

Maintain two versioned mappings: trial balance to DBD statement lines, and accounting/tax workpapers to ภ.ง.ด.50. Support one account splitting by attributes and many accounts aggregating to a line. Preserve original Thai labels and conditional presentation flags from the official annex; do not treat the grouped table above as a machine-readable schema.

Block unmapped material balances; reconcile assets to liabilities plus equity, profit to equity movements, and accounting profit through tax adjustments to taxable profit. Store comparative values and disclosures. A five-class ledger without subaccounts or dimensions cannot reliably populate all statements and tax schedules.

### 5. Confidence

**High** for the governing notification, applicability and separation from ภ.ง.ด.50; **Medium** for an implementation's complete line coverage until checked against the annex and the current DBD filing taxonomy. A PAE classification, different legal entity or optional reporting election changes the template.

### 6. Open points

This is not a transcription of every annex label or the live DBD XBRL taxonomy. The current electronic filing taxonomy, conditional note requirements and industry-specific presentation require implementation verification. Draft-marked explanatory material must not override the published notification.

## R-16 — Used fixed-asset sale, VAT and depreciation

### 1. Answer

A VAT-registered company selling an ordinary movable business asset normally makes a taxable supply even when the asset is used or fully depreciated. Output VAT is based on consideration, not the disposal gain; inadequate consideration without reasonable cause may invoke market-value rules. A tax invoice is due at the applicable tax point—normally delivery for goods, or earlier payment, transfer of ownership or invoice issuance to the relevant extent. A non-registered company must not issue a VAT tax invoice merely because it sells equipment. Exempt goods, real property and qualifying zero-rated transactions require separate treatment. [Revenue Code, sections 77/1, 77/2, 78, 79 and 79/3](https://www.rd.go.th/5205.html); [tax-invoice provisions](https://www.rd.go.th/5208.html).

The standard combined VAT burden at the cut-off is **7%**, with the reduction extended through **30 September 2027** by Royal Decree 807/2569. Prior denial of input VAT, including a passenger-car restriction, is not by itself an output-VAT exemption. [Decree 807](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf); [Notification 42](https://www.rd.go.th/3398.html). RD's asset-disposal ruling also distinguishes taxable equipment from real property. [Ruling กค 0811/พ.02174](https://www.rd.go.th/23456.html).

Tax depreciation must follow the prescribed method and caps, separately from book depreciation. Ordinary annual ceilings include permanent buildings **5%**, temporary buildings **100%**, exhaustible natural resources **5%**, and other depreciable property **20%**; land and inventory are excluded from that last category. Rights have separate fixed/indefinite-term rules. Ordinary passenger cars/buses with no more than ten seats generally have a **1 million** depreciable-cost ceiling, subject to specific exceptions. [Royal Decree 145](https://www.rd.go.th/2369.html); [RD depreciation guidance](https://www.rd.go.th/828.html).

There is no universal full first-month tax depreciation allowance. RD guidance prorates by days: its example of a 500,000 truck acquired on 1 December uses 31/365 × 20%, producing 8,493.15. Monthly accounting allocations must reconcile to the tax entitlement. Do not use the historical car-cost ceiling in that old order instead of the amended decree. [Order ป.3/2527](https://www.rd.go.th/3618.html).

### 2. Legal basis

- **ประมวลรัษฎากร**, sections 77/1(8)–(9), 77/2, 78(1), 79, 79/3, 86 and 86/4; legislature/RD; VAT framework effective 1 January 1992, read as amended. [Supply/value/timing](https://www.rd.go.th/5205.html); [invoices](https://www.rd.go.th/5208.html).
- **ข้อหารือกรมสรรพากร กค 0811/พ.02174**; RD, 8 March 1999; asset-sale VAT interpretation, case-specific rather than a new effective law. Its historical rate must not be copied into current software. [Ruling](https://www.rd.go.th/23456.html).
- **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราภาษีมูลค่าเพิ่ม (ฉบับที่ 807) พ.ศ. 2569**, sections 2–3, replacing Decree 646 section 4; Crown/executive; issued 20 August 2026, Gazette 23 August 2026, effective 1 October 2026. Extends the 6.3% national rate, giving 7% with local tax, through September 2027. [Gazette copy](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dc807.pdf).
- **ประมวลรัษฎากร**, section 65 bis(2); legislature/RD; consolidated current provision; original paragraph commencement unverified. [Text](https://www.rd.go.th/5939.html).
- **พระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการกำหนดหลักเกณฑ์ วิธีการ เงื่อนไข และอัตราการหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน (ฉบับที่ 145) พ.ศ. 2527**, sections 3–5 and asset-specific provisions as amended; Crown/executive; issued 15 January 1984, effective day after Gazette publication, with the specified computation provisions applying from periods beginning 1 January 1984. Exact Gazette date unverified. [Consolidation](https://www.rd.go.th/2369.html).
- **คำสั่งกรมสรรพากร ที่ ป.3/2527 เรื่อง การหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน**; clauses 3–4 and 8; RD, 1984, exact signature/commencement date unverified; provides daily-proration examples and residual-value treatment. [Text](https://www.rd.go.th/3618.html).
- **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 42)**; passenger-car input-tax restriction provisions; RD Director-General, 1992, exact signature and commencement dates unverified in this review. Its role here is to distinguish input-tax denial from output-tax exemption. [Text](https://www.rd.go.th/3398.html).

### 3. Amendments

VAT extensions during the review period include Decrees **780/2566, 790/2567, 799/2568 and 807/2569**; the last is decisive for a sale after 30 September 2026. This is not an exhaustive list of all extensions since 2020. [RD decree index](https://www.rd.go.th/1603.html).

No general 2020–2026 amendment replacing the ordinary depreciation ceilings above was identified. Temporary investment deductions and accelerated allowances are separate eligibility regimes. The depreciation concession's SME tests can differ from CIT's 5-million/30-million tests; RD guidance describes an assets-excluding-land and employee-count test for specified accelerated depreciation. Do not reuse the CIT eligibility flag. [RD SME guidance](https://www.rd.go.th/fileadmin/user_upload/kormor/SMEs-internet.pdf).

### 4. Software implications

Maintain book and tax asset registers, original cost, nonrecoverable taxes, tax cost ceiling, asset class, method/rate, residual, acquisition/readiness dates, disposal date and special-concession evidence. Require review for a depreciation-method change. Apply daily eligibility rather than rounding acquisition to the start of its month; document the year/day-count convention and reconcile annual totals.

For a normal 2026 asset with eligible cost 100,000 and a 20% straight-line rate, 12 eligible January days produce 100,000 × 20% × 12/365 = **657.53**. This illustrates day proration, assuming those 12 days are legally eligible; it does not decide when a not-yet-ready asset starts qualifying.

On disposal, separately calculate net sale proceeds, output VAT, accumulated book depreciation, book gain/loss and tax-basis adjustment. For a standard VAT-exclusive price of 100,000, output VAT is 7,000; for a VAT-inclusive price of 107,000 it is 107,000 × 7/107. Validate registration, tax point, invoice particulars and market-value exceptions. Fully depreciated assets still need disposal records.

### 5. Confidence

**High** for ordinary equipment-sale VAT, current standard rate and basic tax-depreciation caps; **Medium** for first/last eligible day, leap-year convention and asset-specific concessions. Asset type, readiness, contract terms, exempt activity or a special decree may change the calculation.

### 6. Open points

The accessible daily-proration example uses 365 even in its historical example year; it does not establish a universal 366-day denominator policy. Confirm the applicable convention and acquisition-versus-ready-for-use date before certifying the engine. Specialized vehicles, leases, used-asset acquisition incentives and real-property sales need separate analysis.

## R-18 — RD Prep, FORMAT กลาง and SSO uploads

### 1. Answer

**The sources do not establish one interchangeable “RD Prep Format กลาง” covering all four returns.** RD Prep's configurable import, RD's formal withholding FORMAT กลาง/SWC route, the VAT branch-import layout and SSO uploads must be treated as different interfaces.

| Interface | Verified position at the cut-off |
|---|---|
| ภ.ง.ด.3 / ภ.ง.ด.53 FORMAT กลาง | RD publishes Version 2.0 dated **16 June 2025** for its withholding/SWC workflow. This is not evidence that RD Prep accepts the same file unchanged. |
| RD Prep ภ.ง.ด.3 / ภ.ง.ด.53 | Official guidance supports text/CSV import with configured field mapping. The latest complete RD Prep import contract was not retrieved and is **unverified**. |
| ภ.พ.30 | RD guidance includes importing branch information for consolidated filing. The current linked DataTransfer specification could not be retrieved; exact current fields/bytes are **unverified**. |
| สปส.1-10 | SSO publishes the contribution form/dataset. A current authoritative upload specification was not accessible; record positions, encoding and currently accepted templates are **unverified**. |

Sources: [RD withholding format library](https://www.rd.go.th/63724.html), [RD Prep manual](https://efiling.rd.go.th/content/download/RDPrep.pdf), [RD e-Filing knowledge library](https://efiling.rd.go.th/rd-cms/knowledge), [SSO dataset](https://catalog.sso.go.th/dataset/dataset-31_01).

For verified **ภ.ง.ด.3 V2.0**, the header begins with H, sender code, 13-character sender tax ID, **six-character** sender branch, sender role, form type, taxpayer ID, six-character taxpayer branch and department. Statutory-section flags and tax-period fields follow. Mandatory/optional status depends on submission channel. Do not substitute a five-character branch merely because another tax interface uses five. The complete field order is in the six-page official specification. [ภ.ง.ด.3 V2.0](https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf).

For verified **ภ.ง.ด.53 V2.0**, use one header then detail records, UTF-8, pipe-delimited fields without outer pipes, and CR/LF records. Preserve empty fields; monetary blanks are 0.00. Branches are six characters and the tax year is four-digit Buddhist Era. The prescribed filename combines form, taxpayer ID, branch, year, month, filing type and submission sequence. The document also defines field lengths, rounding and prohibited characters; generic CSV escaping is not a replacement. [ภ.ง.ด.53 V2.0, requirements 1–15](https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf).

These verified excerpts identify the interface; they are not complete executable schemas. A “135-character SSO record” encountered outside an accessible current primary specification must remain **unverified**, and must not be promoted to a production requirement.

### 2. Legal basis

This rule is primarily about **administrative technical specifications**, not a statutory choice of delimiter. A return's legal duty does not establish the current upload layout.

- **รูปแบบการนำส่งข้อมูลภาษีเงินได้หัก ณ ที่จ่ายด้วยสื่อบันทึกข้อมูลในระบบคอมพิวเตอร์หรือรูปแบบอิเล็กทรอนิกส์ — รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.3 และ ภ.ง.ด.3ก**, Version 2.0; RD, revised 16 June 2025; header/detail tables and file requirements, no numbered legislative section. Separate mandatory migration/commencement date was not verified. [Specification](https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf).
- **รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.53**, Version 2.0; RD, revised 16 June 2025; tables and requirements 1–15; no separately verified mandatory commencement date. [Specification](https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf).
- **คู่มือการใช้งานโปรแกรม RD Prep**, RD; accessible manual Version 1.0, import/configuration and ภ.พ.30 workflow sections; publication date unverified. The current official knowledge library links a Version 1.1 manual through Dropbox, but its contents were inaccessible. This is operational guidance, not legislation. [Accessible manual](https://efiling.rd.go.th/content/download/RDPrep.pdf); [official current library](https://efiling.rd.go.th/rd-cms/knowledge).
- **RD-eFiling_DataTransfer_V01000001.pdf**, technical document linked by RD's knowledge library for VAT data transfer; issuing authority RD, date/effective version **unverified because download was inaccessible**. [Linked specification](https://www.dropbox.com/scl/fi/e4obs0st8zntwzxffblq9/RD-eFiling_DataTransfer_V01000001.pdf?dl=0&rlkey=te1t56efstz0nkjes5medrmr2&st=khzdkn5u).
- **แบบรายการแสดงการส่งเงินสมทบ สปส.1-10**, particularly part 2; SSO; official dataset created 6 May 2021, updated 13 May 2021. Those are publication metadata, not commencement of an electronic schema. [Dataset](https://catalog.sso.go.th/dataset/dataset-31_01); [official form](https://catalog.sso.go.th/dataset/cc980e7a-5b8c-43dc-90e4-5a2d95a14fc1/resource/43508f84-8dac-4a12-9046-acdedee508a6/download/.pdf).
- An SSO-hosted ZIP was located, but could not be read and its current applicability could not be authenticated. It supplies **no verified technical rule in this report**. [Unretrieved SSO resource](https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/949575a913c647db4f68facd08402585.zip). No section of the Social Security Act is asserted to prescribe its byte layout.

### 3. Amendments

The current RD withholding library distinguishes V2.0, updated June 2025, from older V1.0 materials. This is an important interface revision within 2020–2026. A legacy sample is not sufficient proof of current acceptance. [Official library](https://www.rd.go.th/63724.html).

The official e-Filing guidance reflects the newer filing system and RD Prep workflow, but this research did not verify a complete release history through 14 October 2026. The SSO dataset's 2021 timestamp likewise cannot establish absence of later schema changes. **No claim is made that current SSO contribution ceilings, temporary rates or upload validations remained unchanged during 2020–2026.** Payroll-law updates and upload-schema updates must be checked independently.

### 4. Software implications

- Build separate, versioned adapters for RD Prep, SWC FORMAT กลาง, VAT branch transfer and SSO. Store destination, schema version, retrieval date and acceptance-test evidence. Do not label an untested generic export “current compliant format.”
- Maintain semantic withholding data: payer/payee IDs, branches, names, payment dates, income type, taxable payment, rate, tax, payment condition and filing period. Map these only after confirming the destination's exact fields.
- Maintain VAT return/branch totals separately from invoice-line data. Do not assume ภ.พ.30 imports sales and purchase invoices directly.
- Maintain SSO employer account, branch, contribution month, employee identifiers, names, wages and contribution amounts independently from tax IDs/branch schemas. Exact export widths, rounding, wage ceilings and contribution rates need their own effective-dated specifications.
- Validate field counts, allowed characters, byte/character lengths, calendar conventions, decimal precision, branch padding, row counts and totals against the selected specification. Preserve the original Thai name when an export rejects a character; resolve the export issue without corrupting master data.
- Gate production release on a successful import into the current official program/service using representative Thai names, headquarters and branches, zero amounts, amendments and rounding boundaries. Import acceptance alone does not prove tax correctness; reconcile totals and preserve filing acknowledgments.

### 5. Confidence

**High** that the official cited withholding V2.0 documents exist and contain the stated rules; **Low** that they can be substituted for current RD Prep imports. **Low** for a complete current ภ.พ.30 or SSO upload schema. Retrieval of the current primary templates/manuals and successful official import tests would materially raise confidence.

### 6. Open points

Still unresolved are the full current RD Prep field contracts for ภ.ง.ด.3/53, the accessible current ภ.พ.30 DataTransfer layout, the SSO record/encoding specification and migration dates, and the live services' validation rules. The requested current-layout certification cannot honestly be completed from the primary material retrieved. No field positions, record widths or statutory section numbers have been invented to fill those gaps.
