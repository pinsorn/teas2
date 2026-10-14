# B1 — Thai tax-invoice, receipt and VAT timing rules

Research cut-off: **2026-10-14**. English explanations retain Thai legal terms. The discussion concerns ordinary Thai SME transactions unless an exception is identified. A VAT-exempt or non-registered seller must not be treated as a VAT registrant merely because it uses accounting software.

Sources below were located through web search and retrieved from the Revenue Department, including Gazette documents hosted there. Statutes and delegated legislation control; คำสั่งกรมสรรพากร and ข้อหารือ provide administrative interpretation, with rulings dependent on their facts. “No amendment found” means none was identified in the retrieved texts and targeted 2020–2026 searches, not a certified exhaustive Gazette search. Website update dates are not enactment dates. Dates not established by the retrieved primary text are explicitly left unverified.

Software recommendations describe a proposed implementation. Where the sources do not prescribe that exact control, it is identified as a design recommendation or inference.

## R-02 — Full tax-invoice contents, buyer identification, entitlement and copies

### 1. Answer

A full ใบกำกับภาษี must show: the prominent tax-invoice heading; issuer name, address and TIN, plus applicable agent particulars; buyer name and address; invoice serial and book number if any; goods/services description, type, quantity and value; VAT separately from value; issue date; and prescribed additional particulars. The statutory default is Thai language and Thai currency, subject to approval. Registered sellers and other specifically entitled issuers may issue tax invoices; an ordinary non-registered company may not. Unauthorized issuance can itself create liability for the stated VAT. Deliver the invoice to the buyer and retain its copy. [ประมวลรัษฎากร, ม.86, 86/4 and 86/13](https://www.rd.go.th/5208.html).

Buyer identification is conditional, not universal:

| Buyer | Additional ordinary full-invoice requirement |
|---|---|
| VAT-registered buyer | Buyer TIN and สำนักงานใหญ่/สาขา identification matching the buyer establishment address and ภ.พ.20 |
| Non-VAT-registered company, individual or other buyer | Name/address remain required; these provisions do not universally require buyer TIN or VAT branch identification |

The seller establishment must also be identified. Head office may be expressed as สำนักงานใหญ่, an intelligible abbreviation such as HO/HQ, or 00000. A branch may use its registered branch number or corresponding five-digit code. Do not invent a VAT branch for a non-registered buyer. Special deduction schemes may separately require buyer identification. [ประกาศอธิบดีฯ ฉบับที่ 39, ข้อ 7–9](https://www.rd.go.th/3400.html).

Conditional template requirements also exist: document sets, branches using head-office forms, petrol stations and gold businesses need the additional particulars applicable to them. In the specified multi-document-set case, the set and copy labels are mandatory; they are not evidence that every invoice must have three copies. [ฉบับที่ 39, ข้อ 1–6](https://www.rd.go.th/3400.html).

English particulars with Thai currency have standing approval; other language/currency combinations require the applicable approval route. [ประกาศอธิบดีฯ ฉบับที่ 92, ข้อ 2–5](https://www.rd.go.th/3371.html).

### 2. Legal basis

| Document and provisions | Issuer; date and effectiveness | Primary URL |
|---|---|---|
| ประมวลรัษฎากร, ม.86, 86/1–86/4, 86/13 | Thai legislature; administered by กรมสรรพากร. VAT framework introduced by พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ.2534, operative from 1 January 1992. Original signing/publication dates were not independently established from the retrieved consolidated page. | [Current Thai text](https://www.rd.go.th/5208.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 39) เรื่อง กำหนดข้อความอื่นในใบกำกับภาษีตามมาตรา 86/4(8), ข้อ 1–9 | อธิบดีกรมสรรพากร; 24 August 1992; effective 1 September 1992. Consolidation records ฉบับที่ 199 effective 26 December 2013, with buyer/seller identification requirements applying to invoices prepared from 1 January 2015. | [Consolidated notification](https://www.rd.go.th/3400.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 92) เรื่อง กำหนดหลักเกณฑ์การขออนุมัติจัดทำรายการในใบกำกับภาษีเป็นภาษาต่างประเทศ หรือเป็นหน่วยเงินตราต่างประเทศ, ข้อ 2–5 | อธิบดีกรมสรรพากร; 21 May 1999; operation from 1 June 1999, subject to transitional provisions. | [Notification](https://www.rd.go.th/3371.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 247) เรื่อง กำหนดข้อความอื่นในใบกำกับภาษีตามมาตรา 86/4(8), ข้อ 1–2 | อธิบดีกรมสรรพากร; dated/effective 6 January 2023; Gazette publication 17 February 2023. Adds ข้อ 10–11 to ฉบับที่ 39. | [Gazette text](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat247A.pdf) |
| กฎกระทรวง ฉบับที่ 384 (พ.ศ.2565) ออกตามความในประมวลรัษฎากร ว่าด้วยการดำเนินการเกี่ยวกับเอกสารหลักฐานหรือหนังสือด้วยกระบวนการทางอิเล็กทรอนิกส์, ข้อ 12–18 | รัฐมนตรีว่าการกระทรวงการคลัง; 8 July 2022; published 20 July 2022; effective 19 August 2022, as expressly identified in the preamble to the 2023 implementing notification. | [Gazette text](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr384.pdf) |

### 3. Amendments

The material 2020–2026 developments retrieved are the 2022 electronic-document framework and ฉบับที่ 247 in 2023. The latter requires an electronic abbreviated-to-full replacement to identify the cancelled invoice and its date, and a qualifying certificate-signed invoice delivered as a printout to state that it was prepared and submitted electronically to RD. These are conditional additions; they do not replace the ordinary buyer-registration distinction. [ฉบับที่ 247, ข้อ 1](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat247A.pdf).

No further general change to the listed full-invoice fields was identified through the cut-off. The retrieved [RD notification register](https://www.rd.go.th/28331.html) is corroboration, not proof that every sector-specific requirement has been exhausted.

### 4. Software implications

Recommended implementation:

- Keep effective-dated seller VAT registration, establishment records and any agent authority. Select the lawful document type before rendering its heading.
- Store buyer VAT status separately from entity type. A company is not automatically VAT-registered. Preserve a transaction-time snapshot of identity and address rather than regenerating old documents from current master data.
- Make buyer TIN and VAT establishment selection conditional on registered status; distinguish unknown status from confirmed non-registration. Never silently populate 00000 for an unknown branch.
- Validate serial, date, descriptions, quantities, values and separately displayed VAT before issue. Retain the authoritative issued representation and an auditable delivery/copy record.
- Use configurable document profiles for ordinary paper, document sets, industry additions and authorized electronic channels. A PDF attached to an email is not automatically proof of compliance with an electronic-tax-document regime.
- Store amounts in decimal arithmetic and retain calculation inputs. Keep VAT rates effective-dated; this rule does not establish a permanent rate.

These are implementation choices for satisfying the cited requirements, not a claim that legislation specifies a database schema.

### 5. Confidence

**High** on core contents and the registered/non-registered buyer distinction. **Medium** on a completely generic template covering every industry and electronic channel, and on historical enactment metadata not independently retrieved. A later notification, a specific permission or a special consumer-deduction programme could add fields or change the applicable profile.

### 6. Open points

The retrieved general rules do not settle every foreign-buyer identifier, industry template or promotional deduction requirement. Electronic certificate and Time Stamp channels must not be assumed interchangeable. Verify the applicable channel before releasing electronic issuance. The original enactment dates of the consolidated statutory provisions remain a bibliographic gap.

## R-03 — Serial numbers, gaps, cancellation, monthly and branch series

### 1. Answer

Tax invoices need a serial number and a book number **if any**. Receipts subject to ม.105 ทวิ use different wording: the serial of the book and receipt; the invoice qualification must not simply be imported into receipt law. [ม.86/4(4)](https://www.rd.go.th/5208.html), [ม.105 ทวิ(3)](https://www.rd.go.th/5203.html).

Monthly tax-invoice sequences and sequences by customer category are expressly accepted in an RD ruling, provided the invoice is otherwise complete. Thus a single uninterrupted lifetime counter is not mandatory. The ruling gives month-prefixed and customer-prefixed examples; it does not expressly decide every receipt or branch-numbering arrangement. [ข้อหารือ กค 0811/พ./11941](https://www.rd.go.th/25210.html).

**Gaps:** no retrieved primary provision establishes that every unexplained missing integer automatically invalidates all later invoices. Equally, no general permission to destroy or conceal numbered records was found. A properly cancelled invoice remains retained evidence; cancellation is not deletion. [คำสั่ง ป.86/2542, ข้อ 25](https://www.rd.go.th/3568.html).

**Per-branch series:** branch-prefixed sequences are a reasonable design inference from the permitted categorized series, but a directly matching primary ruling was not retrieved. Treat this as an **inference**, not an express statutory permission. A branch's legal identification and its numbering namespace are separate issues. The same caution applies to monthly receipt resets and omission of a receipt book identifier.

### 2. Legal basis

| Document and provisions | Issuer; date and effectiveness | Primary URL |
|---|---|---|
| ประมวลรัษฎากร, ม.86/4(4) | Thai legislature; กรมสรรพากร consolidation. VAT-era commencement and historical metadata limitation as stated in R-02. | [Invoice serial requirement](https://www.rd.go.th/5208.html) |
| ประมวลรัษฎากร, ม.105 and 105 ทวิ, especially 105 ทวิ(3) | Thai legislature; กรมสรรพากร consolidation. Page records relevant amendments by พระราชกำหนดแก้ไขเพิ่มเติมฯ (ฉบับที่ 5) พ.ศ.2521 effective 31 December 1978 and พระราชบัญญัติแก้ไขเพิ่มเติมฯ (ฉบับที่ 30) พ.ศ.2534 effective 1 January 1992. Original enactment date specifically for paragraph (3) not verified. | [Receipt provisions](https://www.rd.go.th/5203.html) |
| ข้อหารือ กค 0811/พ./11941 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการจัดทำใบกำกับภาษี, แนววินิจฉัย | กรมสรรพากร; 27 December 2001. Interpretive ruling; no separate legislative commencement. | [Ruling](https://www.rd.go.th/25210.html) |
| คำสั่งกรมสรรพากร ที่ ป.86/2542 เรื่อง หลักเกณฑ์การจัดทำใบกำกับภาษีตามมาตรา 86/4 และมาตรา 86/5 แห่งประมวลรัษฎากร เฉพาะที่มีลักษณะเป็นแบบเต็มรูป, ข้อ 25 | กรมสรรพากร; 19 July 1999; administrative instruction, no separate commencement clause identified. | [Order](https://www.rd.go.th/3568.html) |

### 3. Amendments

No 2020–2026 amendment was identified requiring lifetime continuous numbering or repealing the monthly/category ruling. Its webpage's 2020 update does not make it a 2020 ruling. Electronic replacement requirements do require a fresh number in their applicable workflow; see R-08. This does not establish a general no-gap integer rule.

### 4. Software implications

Recommended controls, beyond the literal serial-number fields:

- Allocate numbers atomically at final issuance. Keep drafts outside the final number sequence where possible.
- Define uniqueness over issuer, document type, series/book and serial. Prefer a printed identifier containing year, period and branch/category where those counters reset, so a human can identify the document without hidden database keys.
- Freeze a number after issuance. Preserve voided/cancelled numbers, reason, user, timestamp and replacement link; never recycle them for another transaction.
- Reconcile every allocated number to an issued, voided or failed-allocation record. A gap should prompt investigation, not automatic renumbering of existing documents.
- Support monthly and continuous invoice series. Treat branch-specific sequences as a configurable, reviewed policy. Do not describe arbitrary resets for receipts as already confirmed by the invoice ruling.
- Keep ใบรับ book identifiers available, including a logical electronic series pending confirmation of an acceptable receipt format.

### 5. Confidence

**High** for tax-invoice serial/book wording and monthly/category sequences. **Medium** for general gap treatment; **Low** for an express legal authorization covering all branch series or receipt resets, because a directly applicable primary text was not found. An RD ruling on the exact numbering layout would resolve those limitations.

### 6. Open points

The sources leave the permissible receipt representation without a physical book, universal branch reset rules and consequences of particular unexplained gaps unresolved. A gap caused by a retained cancellation is factually different from a missing sale or missing copy. No claim is made that all such cases have identical tax consequences.

## R-08 — Correcting documents, replacement dates and VAT credit/debit notes

### 1. Answer

Choose the process according to what happened:

| Situation | Applicable treatment |
|---|---|
| Material mistake in an issued paper full tax invoice | Cancellation/replacement procedure below |
| Subsequent qualifying increase/decrease in transaction value | ใบเพิ่มหนี้ / ใบลดหนี้, with a statutory reason |
| Correct paper invoice lost/destroyed/materially damaged | ใบแทน procedure, not a new sale |
| Incorrect certificate-based electronic invoice or receipt | Electronic replacement procedure with its own date rule |
| Ordinary paper receipt correction | No universal equivalent of the paper VAT replacement-date rule was established |

For a materially incorrect paper full invoice, retrieve and mark/cross out the original, retain it with its copy, issue a **new number with the original invoice date**, and annotate the sales-tax report in the replacement-preparation month. The buyer keeps a photocopy of the returned original. The prescribed reference is: “เป็นการยกเลิกและออกใบกำกับภาษีฉบับใหม่แทนฉบับเดิมเลขที่ ... เล่มที่ ...”. ข้อ 26 provides a preparation workaround where automatically posting software cannot reproduce the original date; it is not permission simply to substitute today's date. [ป.86/2542, ข้อ 25–26](https://www.rd.go.th/3568.html).

This corrects the actual transaction's particulars. It does not authorize inventing a different buyer or sale. For example, RD requires cancellation/replacement where the registered buyer's name is materially wrong following a name change. [ข้อหารือ กค 0702/พ.7642](https://rd.go.th/39880.html). A price/quantity correction that falls within the CN/DN provisions should follow those provisions rather than be disguised as a header correction.

For the **certificate-based electronic** procedure, the replacement has a **new number and actual new preparation date**; identify the cancelled document and its date, retain the reason, and annotate the relevant tax report. Recalling the original electronic document is unnecessary. These rules also cover electronic ใบรับ. [2023 electronic-document notification, ข้อ 6](https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf), [กฎกระทรวง 384, ข้อ 17](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr384.pdf).

For lost paper documents, the ใบแทน uses a photocopy of the retained copy, with replacement occurrence, replacement date, reason and issuer signature, plus corresponding retained-copy/report entries. It preserves the underlying invoice identity. [ประกาศอธิบดีฯ ฉบับที่ 36, ข้อ 1–4](https://www.rd.go.th/3401.html).

**CN/DN reasons:** excess quantities/services or an undercalculated price can support a DN; defective/nonconforming/short goods or services, overcalculation and qualifying returns/cancellations can support a CN. There must be a taxable transaction and applicable adjustment, not merely a wish to reduce tax. Seller output tax follows issuance month; the registered recipient's corresponding input adjustment follows receipt month. [ม.82/9–82/10](https://www.rd.go.th/5206.html).

Additional CN grounds include legally required compensation, refund of advances/deposits under commercial agreements, agreed returns/exchanges, and service cancellation for defective/nonconforming or unperformed services. Consumer returns under the specified commercial-agreement ground must occur within a reasonable time. Merely leaving an invoice unpaid is not one of these grounds. [ฉบับที่ 82, ข้อ 2](https://www.rd.go.th/3380.html).

**Contents and timing:** show the CN/DN heading, issuer identity/TIN and applicable agent identity, buyer name/address, issue date, original invoice number/book, original total, correct total, difference, VAT on the difference and brief reason identifying affected goods/services. Issue in the event month; necessity permits the following month. One note may reference several invoices with invoice-by-invoice supporting detail. [ป.80/2542, ข้อ 3–4](https://www.rd.go.th/3574.html). Additional registered-buyer TIN and seller/buyer establishment particulars apply under [ฉบับที่ 194](https://www.rd.go.th/48272.html) and [ฉบับที่ 195](https://www.rd.go.th/48267.html).

**Caps:** no general rule was found capping a DN at the original invoice amount. The difference must represent a genuine qualifying increase. For a CN, the defensible inference is that tax reduction cannot exceed the taxable value/VAT actually being reversed after earlier adjustments; this is not an express universal “one CN ≤ one original invoice” formula. Consolidated notes may cover multiple originals. Damages or commercial credits outside the taxable-price adjustment require separate treatment. [ม.82/9–82/10](https://www.rd.go.th/5206.html), [ป.80/2542, ข้อ 3–4](https://www.rd.go.th/3574.html).

### 2. Legal basis

| Document and provisions | Issuer; date and effectiveness | Primary URL |
|---|---|---|
| ประมวลรัษฎากร, ม.82/9–82/10 and 86/9–86/12 | Thai legislature; RD consolidation; VAT framework operative 1 January 1992; original promulgation metadata not independently verified here. | [Adjustment grounds](https://www.rd.go.th/5206.html), [Document provisions](https://www.rd.go.th/5208.html) |
| คำสั่งกรมสรรพากร ที่ ป.86/2542, ข้อ 25–26 | กรมสรรพากร; 19 July 1999; separate commencement not stated. Full Thai title is given in R-03. | [Order](https://www.rd.go.th/3568.html) |
| ข้อหารือ กค 0702/พ.7642 เรื่อง ภาษีมูลค่าเพิ่ม กรณีขออนุโลมให้ใช้ใบกำกับภาษีซื้อที่ระบุชื่อเดิมในการคำนวณภาษีมูลค่าเพิ่ม, แนววินิจฉัย 1–2 | กรมสรรพากร; 10 November 2008. Interpretive ruling; no legislative effective date. | [Ruling](https://www.rd.go.th/39880.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 36) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไขเกี่ยวกับการออกใบแทนใบกำกับภาษี ใบแทนใบเพิ่มหนี้ ใบแทนใบลดหนี้ตามมาตรา 86/12, ข้อ 1–5 | อธิบดีกรมสรรพากร; 7 July 1992; effective 1 January 1992. | [Notification](https://www.rd.go.th/3401.html) |
| คำสั่งกรมสรรพากร ที่ ป.80/2542 เรื่อง แนวทางปฏิบัติเกี่ยวกับการออกใบเพิ่มหนี้ตามมาตรา 86/9 และใบลดหนี้ตามมาตรา 86/10, ข้อ 1–6 | กรมสรรพากร; 21 January 1999; no separate commencement identified. | [Order](https://www.rd.go.th/3574.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 82) เรื่อง กำหนดเหตุอื่นตามมาตรา 82/10(1)(2)(3) และ (4), ข้อ 2 | อธิบดีกรมสรรพากร; 21 January 1999; effective 1 January 1998. | [Notification](https://www.rd.go.th/3380.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 194) เรื่อง กำหนดข้อความอื่นในใบเพิ่มหนี้ตามมาตรา 86/9(7); (ฉบับที่ 195) เรื่อง กำหนดข้อความอื่นในใบลดหนี้ตามมาตรา 86/10(7), ข้อ 1 | อธิบดีกรมสรรพากร; both 28 May 2013, effective on announcement. Amended by ฉบับที่ 200/201 effective 26 December 2013; current identification rules attach to underlying invoices prepared from 1 January 2015. | [194](https://www.rd.go.th/48272.html), [195](https://www.rd.go.th/48267.html) |
| กฎกระทรวง ฉบับที่ 384 (พ.ศ.2565), ข้อ 17 | Ministry of Finance; 8 July 2022; published 20 July; effective 19 August 2022 (confirmed by the 2023 implementing notification preamble). Full Thai title in R-02. | [Regulation](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr384.pdf) |
| ประกาศกรมสรรพากร เรื่อง การจัดทำ ส่ง หรือเก็บรักษา ใบกำกับภาษี หรือใบรับ โดยใช้ใบรับรองอิเล็กทรอนิกส์ในการลงลายมือชื่อ, ข้อ 3, 6–7, 15 | อธิบดีกรมสรรพากร; dated/effective 7 June 2023; Gazette 12 July 2023. | [Gazette text](https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 248) เรื่อง กำหนดข้อความอื่นในใบเพิ่มหนี้ตามมาตรา 86/9(7); (ฉบับที่ 249) เรื่อง กำหนดข้อความอื่นในใบลดหนี้ตามมาตรา 86/10(7), ข้อ 1–2 | อธิบดีกรมสรรพากร; both dated/effective 6 January 2023; Gazette 17 February 2023. | [248](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat248A.pdf), [249](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat249A.pdf) |

### 3. Amendments

The 2022/2023 electronic framework materially changes the answer for covered electronic replacements: the paper original-date instruction must not become a universal software rule. The 2023 notification also requires traceable system corrections rather than deletion; electronic loss is handled by resending the same document. [Electronic notification, ข้อ 3, 6–7](https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf).

Notifications 248 and 249 add an electronic-preparation/submission statement to qualifying printed electronic DN/CN documents. They do not create new commercial grounds for VAT adjustments. [248](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat248A.pdf), [249](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dgvat249A.pdf). No later substantive change to the general CN/DN grounds was identified.

### 4. Software implications

Recommended implementation:

- Separate correction, price adjustment, return/refund and lost-document workflows. Require a reason and evidence before selecting one.
- Preserve original number/date, replacement number/date, actual creation timestamp, affected establishment and predecessor/successor links. Apply date policy by document regime.
- A replacement must not book a second sale or a second tax amount. Keep its report annotation separate from the original liability and from any necessary return correction.
- For ordinary paper receipts, preserve the original payment event and show actual replacement preparation separately. This is a conservative design proposal; do not assert an unverified statutory right to use an earlier receipt issue date.
- For each CN/DN, store event date, issue date, delivery/receipt date, statutory reason, original and corrected taxable totals, VAT difference and allocation across referenced invoices. A next-month issue requires a recorded necessity; later cases require review rather than fabricated dates.
- Use a cumulative adjustment ledger. Reject duplicate reversals and flag a CN that would drive the supported taxable balance below zero. Do not impose an arbitrary original-value ceiling on DNs.
- Distinguish VAT-adjusting notes from commercial-only credits and non-registered-seller documents. Require review for changing the buyer to another legal person.

### 5. Confidence

**High** for the paper/electronic replacement-date distinction, primary CN/DN contents and timing. **Medium** for cumulative-cap implementation, which is an inference rather than an express formula. **Low** for a universal paper-receipt correction procedure: no equivalent primary rule was established. A specific receipt ruling, electronic channel or multi-adjustment fact pattern could change the implementation.

### 6. Open points

“Reasonable time” for consumer returns and “necessity” for next-month notes remain fact-sensitive. The sources do not provide a general algorithm for every cumulative CN/DN chain, nor authorize substitution of an unrelated buyer. Time Stamp replacements require their own channel rules. The paper receipt replacement-date question remains unresolved; the electronic answer must not be generalized to paper.

## R-09 — Tax points, advances, deposits and instalments

### 1. Answer

For ordinary goods, VAT arises on delivery, or earlier transfer of ownership, payment or tax-invoice issuance, to the corresponding extent. Qualifying hire-purchase/instalment sales retaining ownership after delivery are taxed when each instalment falls due, or earlier payment/invoicing for that portion. Ordinary credit sales do not become eligible merely because payment is split. [ม.78(1)–(2)](https://www.rd.go.th/5205.html).

For ordinary services, receipt of payment is the normal trigger, with earlier tax-invoice issuance or statutory use triggering the relevant portion. Contracts pricing completed portions fall under ม.78/1(2). An ordinary payment due date is not automatically the service tax point. Special agency/export/import and other statutory cases require their own rules. [ม.78/1 and 78/3](https://www.rd.go.th/5205.html).

Do not treat every handover of contracted work as an automatic “use” trigger: RD has held that a made-to-order manufacturing/service supplier's delivery note and billing notice, without payment, did not yet trigger VAT on those facts. Classification and transaction substance matter. [ข้อหารือ กค 0706/พ./6743](https://www.rd.go.th/32686.html).

Advances, reservation money and deposits connected with taxable consideration generally enter the VAT base when received under the applicable trigger. Calling money refundable or a security deposit does not by itself exclude it. ป.73/2541 contains specific exceptions, including customary returnable-container deposits repayable immediately and unconditionally when containers are returned. It also distinguishes immovable-property rental and specified rental deposits; those conditions cannot be generalized to all service security deposits. [ป.73/2541, ข้อ 2–4](https://www.rd.go.th/3580.html).

Issue and deliver the tax invoice at the tax point, subject to the statutory exceptions. [ม.86](https://www.rd.go.th/5208.html). Administrative guidance permits limited same-day aggregation of repeated supplies of the same kind to the same buyer; that is not month-end aggregation. [RD explanation of ป.155/2560 amending ป.86/2542](https://www.rd.go.th/fileadmin/eMagazines/RD_Mar_Online_Single.pdf).

### 2. Legal basis

| Document and provisions | Issuer; date and effectiveness | Primary URL |
|---|---|---|
| ประมวลรัษฎากร, ม.78, 78/1, 78/3 and 86 | Thai legislature; กรมสรรพากร consolidation. VAT framework operative 1 January 1992; original signing/publication metadata not independently verified here. | [Tax points](https://www.rd.go.th/5205.html), [Issuance](https://www.rd.go.th/5208.html) |
| คำสั่งกรมสรรพากร ที่ ป.73/2541 เรื่อง การเสียภาษีเงินได้นิติบุคคลและภาษีมูลค่าเพิ่ม สำหรับการเรียกเก็บเงินจ่ายล่วงหน้า เงินประกัน เงินมัดจำ เงินจอง หรือเงินอื่นที่เรียกเก็บในลักษณะทำนองเดียวกัน, ข้อ 2–4 and 6 | อธิบดีกรมสรรพากร; dated/effective 30 June 1998. ข้อ 3(2) amended by ป.74/2541 dated 28 July 1998. | [Consolidated order](https://www.rd.go.th/3580.html) |
| ข้อหารือ กค 0706/พ./6743 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการรับจ้างผลิตสินค้า, แนววินิจฉัย | กรมสรรพากร; 10 August 2006; fact-specific interpretation, no legislative commencement. | [Ruling](https://www.rd.go.th/32686.html) |
| คำสั่งกรมสรรพากร ที่ ป.155/2560, amendment of ป.86/2542 ข้อ 1 | กรมสรรพากร; 26 January 2017. Same-day aggregation confirmed in an RD publication; standalone order and separate effective-date clause not independently retrieved. | [RD explanatory publication](https://www.rd.go.th/fileadmin/eMagazines/RD_Mar_Online_Single.pdf) |

### 3. Amendments

No 2020–2026 amendment was identified changing these ordinary domestic goods/service triggers. The 2022 electronic framework changes document administration, not permission to move a domestic tax point. Its later data-submission deadline must not be mistaken for an extension of invoice issuance. [กฎกระทรวง 384, ข้อ 12–16; metadata in R-02](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/mr384.pdf).

The 2017 same-day aggregation guidance predates the requested amendment window. Broader electronic-services, exemption and rate changes should be handled in their own transaction modules; this answer does not imply all VAT law was unchanged during 2020–2026.

### 4. Software implications

Recommended event-based implementation:

- Classify each supply as ordinary goods, qualifying retained-title instalment sale, ordinary service, staged service or a reviewed special case. Store the contract evidence supporting that classification.
- Capture delivery, title transfer, payment allocation, invoice issuance, instalment due dates and relevant deemed-use events separately. Use the first applicable trigger for each taxable portion, not a single generic invoice date.
- Maintain already-taxed value so an advance is not taxed again at final delivery or settlement. Example: if 30% has already triggered VAT, subsequent full performance should address the remaining 70%, assuming unchanged consideration and no special rule.
- Separate a billing request/pro-forma from an actual tax invoice. Issuing the latter early can itself create the tax point.
- Require a documented legal basis for a deposit exclusion. A ledger account named “deposit liability” is insufficient evidence of VAT treatment.
- Preserve the VAT amount before withholding-tax settlement deductions; payment allocation must represent consideration, not blindly equate net bank cash with the taxable base.
- Allow same-day aggregation only through a reviewed profile. Do not batch ordinary tax-invoice issuance until payment, month-end or the return-filing deadline when an earlier trigger exists.

The event model, allocations and example are design recommendations derived from the cited timing principles, not additional legal categories.

### 5. Confidence

**High** for ordinary goods and qualifying retained-title instalments. **Medium** for services, deemed use and deposits without reviewing the contract; their classification can change the trigger. Exact historical metadata and special-case coverage are incomplete. An export, government contract, special business regime or different deposit arrangement could change the answer.

### 6. Open points

The statutes do not classify a particular SME contract without its facts. “Deposit,” “instalment” and “service completed” are commercial descriptions, not conclusive legal tests. Special rules under ม.78/3 and sector-specific permissions need additional research before being enabled. The standalone 2017 aggregation order should be checked before relying on its precise scope.

## R-17 — Earlier document dates, late issuance and consequences

### 1. Answer

There is no general permission to create an ordinary first tax invoice today and falsely represent it as issued earlier. The issue-date requirement and immediate-issuance obligation must be read together with the tax-point rules. A late document does not move the underlying taxable event to the later month. This is an **interpretive conclusion** from [ม.86/4(7) and 86](https://www.rd.go.th/5208.html), read with [ม.78–78/1](https://www.rd.go.th/5205.html).

There are genuine exceptions to a blanket “document date can never precede preparation” validation: the paper correction process in R-08 preserves the original date; a ใบแทน preserves the copied original while recording its own replacement date. Those exceptions require an existing original and their supporting procedures. [ป.86/2542, ข้อ 25–26](https://www.rd.go.th/3568.html), [ฉบับที่ 36, ข้อ 2–4](https://www.rd.go.th/3401.html). The certificate-based electronic replacement instead uses the actual new preparation date. [2023 electronic notification, ข้อ 6](https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf).

For genuinely late first issuance, preserve the true creation/issue event and correct the tax accounting for the original tax point; do not invent an earlier original to invoke replacement rules. This is a recommended compliance implementation, not a retrieved universal RD ruling prescribing the exact late-first-invoice template.

Potential consequences include:

- Failure to prepare/deliver as required: เบี้ยปรับ of twice the invoice VAT under ม.89(5), subject to applicable reduction/waiver rules; ม.90/2(3) provides imprisonment up to one month, a fine up to THB 5,000, or both.
- Underpayment or inaccurate returns can engage separate grounds in ม.89(2)–(4). Late unpaid tax attracts เงินเพิ่ม under ม.89/1, normally 1.5% per month or fraction, capped at the unpaid tax; applicable extensions affect the calculation.
- Materially incomplete documents can engage ม.90(12). Fraudulent conduct is a different, fact-dependent question; ordinary delay should not automatically be labelled criminal tax fraud.

These are distinct statutory grounds, not an instruction to mechanically add every penalty together. [ประมวลรัษฎากร, ม.89–90/4](https://www.rd.go.th/5209.html).

### 2. Legal basis

| Document and provisions | Issuer; date and effectiveness | Primary URL |
|---|---|---|
| ประมวลรัษฎากร, ม.78–78/1, 86, 86/4(7), 89(2)–(5), 89/1, 90(12), 90/2(3) | Thai legislature; RD consolidation. VAT framework operative 1 January 1992; individual original promulgation dates not independently verified in this research. | [Tax point](https://www.rd.go.th/5205.html), [Invoice date](https://www.rd.go.th/5208.html), [Consequences](https://www.rd.go.th/5209.html) |
| คำสั่งกรมสรรพากร ที่ ป.86/2542, ข้อ 25–26 | กรมสรรพากร; 19 July 1999; no separate commencement identified. Full Thai title in R-03. | [Order](https://www.rd.go.th/3568.html) |
| ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 36), ข้อ 2–4 | อธิบดีกรมสรรพากร; 7 July 1992; effective 1 January 1992. Full title in R-08. | [Notification](https://www.rd.go.th/3401.html) |
| ประกาศกรมสรรพากร เรื่อง การจัดทำ ส่ง หรือเก็บรักษา ใบกำกับภาษี หรือใบรับ โดยใช้ใบรับรองอิเล็กทรอนิกส์ในการลงลายมือชื่อ, ข้อ 6 | อธิบดีกรมสรรพากร; dated/effective 7 June 2023; Gazette 12 July 2023. | [Notification](https://rd.go.th/fileadmin/user_upload/kormor/newlaw/pae_TaxInvoiceA.pdf) |
| คำสั่งกรมสรรพากร ที่ ป.163/2567 เรื่อง การนับระยะเวลาเพื่อคำนวณเบี้ยปรับหรือเงินเพิ่ม ภาษีเงินได้ ภาษีมูลค่าเพิ่ม และภาษีธุรกิจเฉพาะ | กรมสรรพากร; 2024; Gazette 14 June 2024. Exact signature/commencement and detailed clauses could not be reliably read from the fetched PDF's corrupted text; not asserted here. RD's consolidated code expressly identifies it as replacing ป.117/2545. | [Gazette PDF](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dn163A.pdf), [RD cross-reference](https://www.rd.go.th/5209.html) |

### 3. Amendments

The 2023 electronic replacement-date rule is a material change relevant to this question. It prevents applying the paper original-date rule indiscriminately across channels. No 2020–2026 general authorization for ordinary invoice backdating was identified.

For consequences, the current RD consolidation points to ป.163/2567 in place of ป.117/2545 for counting penalty/surcharge periods. Its existence is established, but its detailed calculation rules are **not verified here** because the fetched Gazette PDF text is corrupted. Do not implement a historical penalty calculator from this research alone. [Current statutory cross-reference](https://www.rd.go.th/5209.html), [2024 order](https://www.rd.go.th/fileadmin/user_upload/kormor/newlaw/dn163A.pdf).

### 4. Software implications

Recommended implementation:

- Keep separate immutable fields for taxable-event date, legal document date, actual preparation timestamp, transmission timestamp and reporting period.
- Default an ordinary new document to its actual issue date. An earlier date requires a recognized workflow with linked evidence; a generic “backdate” permission is insufficient.
- Do not reject every earlier date: paper correction and ใบแทน workflows need the distinctions above. Do not rewrite their creation timestamps to match the printed original date.
- For late issuance, create an exception task referencing the original taxable event and affected return. A closed period should trigger an amendment workflow, not automatic reassignment to the current period.
- Preserve both the invoice deadline and tax-payment deadline. A late invoice can exist even where tax was paid on time; a surcharge calculation depends on unpaid tax and the applicable payment deadline.
- Make penalty estimates reviewable, with the legal ground, original/extended due date, payment date, unpaid amount and any approved reduction. Do not silently sum overlapping grounds or assume relief.

### 5. Confidence

**High** for the specific paper and certificate-based electronic replacement-date rules and statutory penalty grounds. **Medium** for the generalized late-first-invoice treatment, since no universally applicable primary ruling on its exact printed date was retrieved. **Low** for implementation details of ป.163/2567 until its legible primary text is verified. A channel-specific rule, approved extension or directly applicable ruling could change the operational treatment.

### 6. Open points

The retrieved sources do not provide a universal cure or grace period for late first issuance, nor settle every cross-period buyer input-credit consequence. Those questions require the actual facts and separate input-tax timing analysis. The 2024 counting order needs legible verification. This answer therefore supports detecting and escalating late issuance, but does not claim that writing an earlier date cures it.
