# Thai Tax & Accounting Law Specification for SME Accounting Systems — Batch 4 (As of 2026-10-14)

**Scope**: Legal and system-specification analysis of Thai Accounting Act (`พระราชบัญญัติการบัญชี พ.ศ. 2543`), Corporate Income Tax (`ภาษีเงินได้นิติบุคคล`), Value Added Tax (`ภาษีมูลค่าเพิ่ม`), Fixed-Asset Depreciation (`ค่าสึกหรอและค่าเสื่อมราคา`), Department of Business Development Financial Statement Formats (`รายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566`), and Electronic Tax/Social Security Filing Formats (`RD Prep` & `SSO e-Service`) applicable to Thai SMEs (both VAT-registered and non-registered companies) across rules **R-04**, **R-11**, **R-14**, **R-15**, **R-16**, and **R-18** as of **14 October 2026**.

## R-04 — Retention Periods for Accounting and Tax Documents (พ.ร.บ.การบัญชี, ประมวลรัษฎากร), Immutability of Electronic Records, How Recorded Entries May Be Corrected

### 1. Answer

* **Statutory Retention Periods (`พ.ร.บ.การบัญชี พ.ศ. 2543` vs. `ประมวลรัษฎากร`)**:
  * **1. Under the Accounting Act ([พระราชบัญญัติการบัญชี พ.ศ. 2543 มาตรา 14–17](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Fdata-storage%2Fattachment%2F90abc1b16f286a88b4daae10d.pdf))**:
    * **Standard 5-Year Rule (`มาตรา 14 วรรคหนึ่ง`)**: Every person having a duty to keep accounts (`ผู้มีหน้าที่จัดทำบัญชี` — including all limited companies, public limited companies, registered ordinary partnerships, limited partnerships, and foreign branches) must retain its **accounts (`บัญชี`) and supporting accounting documents (`เอกสารที่ต้องใช้ประกอบการลงบัญชี`)** at its place of business (or approved electronic/off-site storage location under `มาตรา 13`) for **not less than 5 years from the date of closing the accounts (`เป็นเวลาไม่น้อยกว่าห้าปีนับแต่วันปิดบัญชี`)**.
    * **Extension up to 7 Years (`มาตรา 14 วรรคสอง`)**: For the purpose of auditing the accounts of any specific category of business, the Director-General of the Department of Business Development (`อธิบดีกรมพัฒนาธุรกิจการค้า`), with the approval of the Minister of Commerce, has the authority to prescribe a retention period of **more than 5 years, but not exceeding 7 years (`ให้เก็บรักษาบัญชีและเอกสารที่ต้องใช้ประกอบการลงบัญชีไว้เกินห้าปีแต่ต้องไม่เกินเจ็ดปีได้`)**.
    * **Cessation of Business (`มาตรา 17`)**: If an accounting-duty entity ceases doing business (`เลิกประกอบธุรกิจ`) for any reason other than dissolution with completed liquidation, the person responsible for keeping accounts must hand over the accounts and supporting documents to the Chief Accounts Inspector (`สารวัตรใหญ่บัญชี`) or Accounts Inspector within **90 days** from the date of cessation, and the inspector retains them for **not less than 5 years**.
    * **Loss or Damage (`มาตรา 15`)**: If accounts or supporting documents are lost or damaged (`สูญหายหรือเสียหาย`), the entity must notify the Chief Accounts Inspector or Accounts Inspector within **15 days** from the day it learned or should have learned of the loss or damage (`โทษปรับไม่เกิน 10,000 บาท` under `มาตรา 31` for failing to retain under `มาตรา 14`, or imprisonment up to 6 months / fine up to THB 10,000 under `มาตรา 33` for failing to report loss under `มาตรา 15`).
  * **2. Under the Revenue Code (`ประมวลรัษฎากร`)**:
    * **Value Added Tax Records ([ประมวลรัษฎากร มาตรา 87/3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html))**: Every VAT registrant (`ผู้ประกอบการจดทะเบียน`) must keep and preserve VAT reports (`รายงานภาษีขาย`, `รายงานภาษีซื้อ`, `รายงานสินค้าและวัตถุดิบ`), original incoming tax invoices, copies of outgoing tax invoices (`สำเนาใบกำกับภาษี`), credit/debit notes, import receipts, and supporting documents at the establishment that prepared them (or another place approved by the Director-General) for **not less than 5 years from the date the tax return (`แบบ ภ.พ.30`) was filed or the date the report was prepared, as the case may be (`เป็นเวลาไม่น้อยกว่าห้าปี นับแต่วันที่ได้ยื่นแบบแสดงรายการภาษีหรือวันทำรายงาน แล้วแต่กรณี`)**, subject to two special extensions:
      1. **Cessation of VAT Business (`มาตรา 87/3(2)`)**: If the registrant ceases carrying on business (`เลิกประกอบกิจการ`), the registrant or liquidator must continue retaining the documents that had not yet reached 5 years on the date of cessation for **2 more years from the date of cessation (`ให้เก็บต่อไปอีกสองปี`)**.
      2. **Director-General Order up to 7 Years (`มาตรา 87/3(3)`)**: Where the Director-General deems appropriate, the Director-General may require a specific registrant or category of registrants to retain VAT documents for **more than 5 years, but not exceeding 7 years (`ให้เก็บไว้เกินห้าปีก็ได้ แต่ต้องไม่เกินเจ็ดปี`)**.
    * **Stamp Duty Receipt Stubs / Copies ([ประมวลรัษฎากร มาตรา 105 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5203.html))**: A business issuing receipts (`ใบรับ`) for payments exceeding THB 100 (or THB 1,000 for retail VAT registrants) must retain the receipt stub or copy (`ต้นขั้วหรือสำเนาใบรับ`) for **not less than 5 years from the date of issuing the receipt (`ไม่น้อยกว่าห้าปีนับแต่วันที่ออกใบรับ`)**.
    * **Corporate Income Tax (`ภ.ง.ด.50 / 51`) & Withholding Tax (`ภ.ง.ด.1 / 2 / 3 / 53 / 54`) Audit Prescription Windows**:
      * While the Revenue Code relies on `พ.ร.บ.การบัญชี พ.ศ. 2543 มาตรา 14` (5 years from closing date) for general ledger retention, tax assessment and audit summons prescription periods under [มาตรา 19](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5936.html) (income tax summons), [มาตรา 21](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5936.html) (failure to file), and [มาตรา 88/6](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html) (VAT assessment) run for **2 years** from the filing date (extendable to **5 years** where there is reason to believe a return was inaccurate or incomplete, and **10 years** under Civil and Commercial Code `มาตรา 193/31` and `ประมวลรัษฎากร มาตรา 88/6(1)(ค)` if no return was filed or if the VAT base was understated by $> 25\%$).
      * Furthermore, if a company carries forward a tax net loss for up to **5 accounting periods** under [มาตรา 65 ตรี (12)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), the Revenue Department may audit the loss-originating year's books when auditing the year in which the loss is deducted (`Year 0 + 5 carry-forward years + 2-to-5 audit years = 7 to 10 years`).

| Document / Record Category | Statutory Retention Period | Starting Trigger Date | Maximum Statutory Extension | Primary Legal Authority |
|---|---|---|---|---|
| **Books of Account (`สมุดบัญชี`) & Accounting Vouchers (`เอกสารประกอบการลงบัญชี`)** | **$\ge 5\text{ years}$** | Date of closing accounts (`นับแต่วันปิดบัญชี`) | Up to **7 years** by DBD order (`ม.14 วรรคสอง`); **5 years** with inspector if business ceases (`ม.17`) | [พ.ร.บ.การบัญชี พ.ศ. 2543 มาตรา 14, 17](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Fdata-storage%2Fattachment%2F90abc1b16f286a88b4daae10d.pdf) |
| **VAT Reports (`รายงานภาษีซื้อ/ขาย/สินค้า`), Tax Invoices, Copies (`สำเนาใบกำกับภาษี`)** | **$\ge 5\text{ years}$** | Date `ภ.พ.30` was filed OR date report was prepared (`นับแต่วันที่ได้ยื่นแบบฯ หรือวันทำรายงาน`) | Up to **7 years** by RD Director-General (`ม.87/3(3)`); **+2 years** after business cessation (`ม.87/3(2)`) | [ประมวลรัษฎากร มาตรา 87/3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html) |
| **Receipt Stubs / Copies (`ต้นขั้วหรือสำเนาใบรับ`)** | **$\ge 5\text{ years}$** | Date of issuing the receipt (`นับแต่วันที่ออกใบรับ`) | N/A | [ประมวลรัษฎากร มาตรา 105 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5203.html) |
| **Records Supporting 5-Year Tax Loss Carry-Forward (`ผลขาดทุนสุทธิยกมา`)** | **7 to 10 years** *(Practical Audit Window)* | Closing/filing date of loss-originating period | 5 carry-forward periods (`ม.65 ตรี (12)`) + 2-to-5-year audit window (`ม.19`) | [ประมวลรัษฎากร มาตรา 19](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5936.html), [มาตรา 65 ตรี (12)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) |

* **Immutability of Electronic Records (`ความไม่เปลี่ยนแปลงของข้อมูลอิเล็กทรอนิกส์`)**:
  * **1. Software Standards under VAT & Revenue Code Regulations ([ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 10–14](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3374.html) & [คำสั่งกรมสรรพากร ที่ ป. 121/2545 ข้อ 5–6](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F13489.html))**:
    * Under `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 12(ข)–(ง)` and `ข้อ 14` (and `คำสั่งกรมสรรพากร ที่ ป. 121/2545 ข้อ 6(1)(ค)–(จ)`), any computer software used to record accounting transactions and prepare tax reports must enforce strict **post-posting immutability**:
      1. **No Trace-Free Modification or Deletion After Posting (`แก้ไขรายการนั้น ๆ โดยไร้ร่องรอยไม่ได้`)**: Once a transaction is recorded and posted to the General Ledger (`เมื่อบันทึกข้อมูลและโอนเข้าบัญชีแยกประเภทแล้ว`), the software **must prohibit modifying that entry without a trace and must strictly prohibit deleting or wiping out the entry (`การแก้ไขรายการไม่ให้ใช้วิธีลบทิ้ง หรือล้างรายการออก`)**.
      2. **Mandatory Audit Trail & Refusal to Hide Adjustments (`ปฏิเสธการทำรายการปกปิดหรือซ่อนรายการรายงานการแก้ไขปรับปรุงรายการ`)**: The software must automatically maintain an unalterable audit trail (`ร่องรอยการตรวจสอบ` / `Audit Trail`) recording the user ID (`รหัสประจำตัวของผู้ทำรายการ`), date and time of entry (`วันที่ เวลาที่เกิดรายการ`), source document reference (`เลขที่หรือที่มาของเอกสารอ้างอิง`), record count, and monetary amount, and must refuse any command to suppress or hide the adjustment report.
      3. **Simultaneous Sub-Ledger & VAT Posting (`ข้อ 14(ฉ)`)**: For integrated software, sales/purchase entries cannot be posted to the General Ledger without simultaneously posting the corresponding VAT entry.
  * **2. Electronic Document Integrity ([คำสั่งกรมสรรพากร ที่ ป. 121/2545 ข้อ 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F13489.html) & [ประกาศอธิบดีกรมสรรพากร (ฉบับที่ 15) ข้อ 7 และข้อ 26](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Fuser_upload%2Fkormor%2Fnewlaw%2Fdgg15.pdf))**:
    * Electronic tax documents and accounting vouchers must be stored in an electronic format that **can be accessed and reproduced without any change in meaning (`สามารถเข้าถึงและนำกลับมาใช้ได้โดยความหมายไม่เปลี่ยนแปลง`)**, preserving the origin, destination, and date/time of creation or transmission (`ข้อ 5(1)–(3)` of `ป. 121/2545`; `ข้อ 7(1)(ข)` and `ข้อ 26` of `ประกาศอธิบดีฯ (ฉบับที่ 15)`). For e-Tax Invoices and e-Receipts (`มาตรา 3 โสฬส`), immutability is cryptographically enforced via an electronic certificate/digital signature (`ใบรับรองอิเล็กทรอนิกส์`) or e-Tax Invoice by Time Stamp (`ข้อ 7(2)`).

* **How Recorded Entries May Be Corrected**:
  * **1. In Electronic Accounting Software (`ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 12(ข)` & `ป. 121/2545 ข้อ 6(1)(ค)`)**:
    * **Adjusting / Reversing Journal Entries Only**: Once a journal entry or sub-ledger transaction is posted (`Posted`), it **cannot** be edited in place (`UPDATE`) or deleted (`DELETE`). To correct an error in a posted entry, the accountant **must record an adjusting or reversing entry (`ให้ใช้วิธีบันทึกรายการปรับปรุงเพิ่มเข้าไป เพื่อแสดงให้เห็นรายการก่อนปรับปรุงและหลังปรับปรุง`)** according to double-entry bookkeeping principles (`ระบบบัญชีคู่`), so that the original entry, the adjusting/reversing entry, and the corrected balance all remain permanently visible in the ledger and adjustment report.
  * **2. In Manual / Paper Ledgers (`พ.ร.บ.การบัญชี พ.ศ. 2543 มาตรา 20, 39` & `ประกาศกรมพัฒนาธุรกิจการค้า พ.ศ. 2544`)**:
    * Scraping, erasing, or using correction fluid (`ห้ามขูด ลบ หรือใช้น้ำยาลบคำผิด`) on manual books of account is prohibited. If an error occurs before closing a manual ledger line, it must be corrected either by a reversing/adjusting journal entry or by drawing a single straight line through the incorrect figure/text so the original remains legible (`ขีดฆ่าด้วยเส้นตรงเพียงเส้นเดียวให้ยังอ่านข้อความเดิมได้`), writing the correct figure/text above it, and having the bookkeeper/authorized person sign and date beside the correction. (Intentionally damaging, destroying, hiding, or falsifying accounting entries or documents is a criminal offense punishable by up to 2–3 years imprisonment under `พ.ร.บ.การบัญชี พ.ศ. 2543 มาตรา 38–39`).
  * **3. Correction of Issued Tax Documents (`ใบกำกับภาษี`, `ใบเสร็จรับเงิน`, `50 ทวิ`)**:
    * A wrong issued tax invoice (`ใบกำกับภาษี`) **cannot** be corrected merely by a journal entry or by crossing out and initialing (`ป. 86/2542 ข้อ 12`); it must be corrected either via the **Cancel and Reissue (`ยกเลิกและออกฉบับใหม่แทน`)** workflow (`ป. 86/2542 ข้อ 25`) or via a **Debit Note (`ใบเพิ่มหนี้`) / Credit Note (`ใบลดหนี้`)** (`มาตรา 86/9–86/10`), and its corresponding GL posting is adjusted via linked reversing/adjusting journal entries.

### 2. Legal basis

* [พระราชบัญญัติการบัญชี พ.ศ. 2543](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Fdata-storage%2Fattachment%2F90abc1b16f286a88b4daae10d.pdf), `มาตรา 7`, `มาตรา 13`, `มาตรา 14`, `มาตรา 15`, `มาตรา 17`, `มาตรา 20`, `มาตรา 31`, `มาตรา 38`, `มาตรา 39`, enacted by the National Assembly (`รัฐสภา`), given on 4 May 2000 (`4 พฤษภาคม พ.ศ. 2543`), published in the Royal Gazette (`ราชกิจจานุเบกษา เล่ม 117 ตอนที่ 41 ก`) on 12 May 2000, effective **10 August 2000 (`10 สิงหาคม พ.ศ. 2543`)**.
  > "ต้องเก็บรักษาบัญชีและเอกสารที่ต้องใช้ประกอบการลงบัญชีไว้เป็นเวลาไม่น้อยกว่าห้าปีนับแต่วันปิดบัญชี"

* [ประกาศกรมทะเบียนการค้า เรื่อง กำหนดชนิดของบัญชีที่ต้องจัดทำ ข้อความและรายการที่ต้องมีในบัญชี ระยะเวลาที่ต้องลงรายการในบัญชี และเอกสารที่ต้องใช้ประกอบการลงบัญชี พ.ศ. 2544](https://www.google.com/search?q=https%3A%2F%2Flawplayer.com%2Fth%2Fact%2Fpythainlp_8dda9015a3be8b1c), `ข้อ 1–13`, issued by the Department of Commercial Registration / Department of Business Development (`กรมทะเบียนการค้า / กรมพัฒนาธุรกิจการค้า`), dated 19 June 2001 (`19 มิถุนายน พ.ศ. 2544`), effective **10 August 2001 (`10 สิงหาคม พ.ศ. 2544`)**.

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5209.html), `มาตรา 87/3`, `มาตรา 88/6` (and [มาตรา 19, 21](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5936.html), [มาตรา 105 วรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5203.html)), enacted by the National Legislative Assembly (`สภานิติบัญญัติแห่งชาติ`) via `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 30) พ.ศ. 2534`, effective 1 January 1992 (`1 มกราคม พ.ศ. 2535`).
  > "ต้องเก็บและรักษารายงานพร้อมทั้งใบกำกับภาษี สำเนาใบกำกับภาษี และเอกสารประกอบการลงรายงานดังกล่าวไว้ ณ สถานประกอบการที่จัดทำรายงานนั้นเป็นเวลาไม่น้อยกว่าห้าปี"

* [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) เรื่อง กำหนดแบบหลักเกณฑ์วิธีการและเงื่อนไข เกี่ยวกับการจัดทำรายงาน การลงรายการในรายงาน การเก็บใบกำกับภาษีและเอกสารหลักฐานอื่นที่ใช้ประกอบการลงรายงานภาษีซื้อตามมาตรา 87 และมาตรา 87/3 วรรคสอง แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3374.html), `ข้อ 10`, `ข้อ 11`, `ข้อ 12(ก)–(ง)`, `ข้อ 14(ก)–(ช)`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 29 April 1999 (`29 เมษายน พ.ศ. 2542`), effective 1 May 1999 (`1 พฤษภาคม พ.ศ. 2542`).
  > "การแก้ไขรายการไม่ให้ใช้วิธีลบทิ้ง หรือล้างรายการออก แต่ให้ใช้วิธีบันทึกรายการปรับปรุงเพิ่มเข้าไป เพื่อแสดงให้เห็นรายการก่อนปรับปรุงและหลังปรับปรุง"

* [คำสั่งกรมสรรพากร ที่ ป. 121/2545 เรื่อง การจัดทำและการจัดเก็บเอกสารหลักฐานตามประมวลรัษฎากร ที่มีข้อความอยู่ในรูปแบบของข้อมูลอิเล็กทรอนิกส์](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F13489.html), `ข้อ 1–9`, issued by the Revenue Department (`กรมสรรพากร`), dated 26 December 2002 (`26 ธันวาคม พ.ศ. 2545`).
  > "เมื่อบันทึกข้อมูลและโอนเข้าบัญชีแยกประเภทแล้ว จะแก้ไขรายการนั้น ๆ โดยไร้ร่องรอยไม่ได้"

* [ประกาศอธิบดีกรมสรรพากร (ฉบับที่ 15) เรื่อง กำหนดหลักเกณฑ์ วิธีการ และเงื่อนไขในการจัดทำ ส่งมอบ และเก็บรักษาใบกำกับภาษีอิเล็กทรอนิกส์ และใบรับอิเล็กทรอนิกส์](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Fuser_upload%2Fkormor%2Fnewlaw%2Fdgg15.pdf), `ข้อ 7(1)–(2)`, `ข้อ 26`, issued by the Director-General of the Revenue Department (`อธิบดีกรมสรรพากร`), dated 18 October 2019 (`18 ตุลาคม พ.ศ. 2562`), published in the Royal Gazette on 6 December 2019 (`6 ธันวาคม พ.ศ. 2562`).
  > "ข้อมูลอิเล็กทรอนิกส์นั้นสามารถเข้าถึงและนำกลับมาใช้ได้โดยความหมายไม่เปลี่ยนแปลง"

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory amendments** to the 5-year / 7-year retention periods in `พระราชบัญญัติการบัญชี พ.ศ. 2543 มาตรา 14`, `ประมวลรัษฎากร มาตรา 87/3`, or `มาตรา 105 วรรคสาม`, nor to the electronic immutability and adjustment rules in `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 12, 14` and `คำสั่งกรมสรรพากร ที่ ป. 121/2545`.
* However, `พระราชบัญญัติว่าด้วยธุรกรรมทางอิเล็กทรอนิกส์ (ฉบับที่ 4) พ.ศ. 2562` and subsequent Revenue Department e-Tax / e-Withholding regulations (`ประกาศอธิบดีกรมสรรพากร (ฉบับที่ 15)` et seq., 2020–2026) expanded electronic storage options so SMEs may store electronic invoices, receipts, and tax certificates purely in electronic form (`มาตรา 3 โสฬส`) without printing paper copies, provided the storage system preserves cryptographic/timestamp integrity for the full statutory retention period.

### 4. Software implications

* **Append-Only General Ledger & Sub-Ledger Architecture (`ฉบับที่ 89 ข้อ 12(ข)` & `ป. 121/2545 ข้อ 6(1)(ค)`)**:
  * Design the `journal_entries` and `journal_entry_lines` database tables as **immutable append-only ledgers** once `status == 'POSTED'`.
  * Enforce at both the application layer and database trigger/permission layer that **no `DELETE` or `UPDATE` of financial columns** (`account_id`, `debit_amount`, `credit_amount`, `entry_date`, `branch_id`, `tax_period`) is permitted on any `POSTED` row.
  * Provide a **"Reverse / Adjust Entry (`กลับรายการ / ปรับปรุงรายการ`)"** action that generates a new `POSTED` journal entry (`adjustment_of_entry_id = original_entry.id`), leaving both the original entry and the reversing/adjusting entry permanently visible on the General Ledger and in the dedicated **`รายงานการแก้ไขปรับปรุงรายการ` (Adjustment Audit Trail Report)**.
* **Mandatory Audit Log Metadata (`ฉบับที่ 89 ข้อ 12(ง), ข้อ 14(ก)`)**:
  * Every posted transaction and adjustment must permanently log: `created_by_user_id` (`รหัสประจำตัวของผู้ทำรายการ`), `created_at_utc` (`วัน เดือน ปี และเวลาที่เกิดรายการ`), `source_ip`, `source_document_type`, `source_document_no`, and a SHA-256 content hash of attached electronic vouchers/PDFs.
* **Retention Policy Engine & Deletion Lock (`มาตรา 14` & `มาตรา 87/3`)**:
  * Compute `minimum_retention_until_date` for every accounting period and its underlying vouchers/VAT reports as:
    $$\text{RetentionUntil} = \max\!\Big(\text{AccountingPeriodCloseDate} + 5\text{ years},\; \text{PP30FilingDate} + 5\text{ years},\; \text{PND50FilingDate} + 5\text{ years}\Big)$$
  * If `has_tax_loss_carried_forward == true` (`มาตรา 65 ตรี (12)`) or `is_under_tax_audit_or_extension == true` (`มาตรา 14 วรรคสอง` / `มาตรา 87/3(3)`), automatically extend `minimum_retention_until_date` to **10 years** (or **+7 years**) and hard-block any data purging or tenant archival deletion prior to that date.
  * If a tenant marks its company status as `CEASED_OPERATIONS` (`เลิกประกอบกิจการ`), automatically extend retention on all active records by at least **+2 years from cessation date (`มาตรา 87/3(2)`)** and display a compliance reminder for the **90-day DBD hand-over rule (`พ.ร.บ.การบัญชี มาตรา 17`)**.

### 5. Confidence

* **High**. Verified directly from `พระราชบัญญัติการบัญชี พ.ศ. 2543 มาตรา 14–17, 20, 31, 38–39`, `ประกาศกรมทะเบียนการค้า พ.ศ. 2544`, `ประมวลรัษฎากร มาตรา 19, 87/3, 88/6, 105`, `ประกาศอธิบดีฯ เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 89) ข้อ 10–14`, `คำสั่งกรมสรรพากร ที่ ป. 121/2545`, and `ประกาศอธิบดีกรมสรรพากร (ฉบับที่ 15)`.

### 6. Open points

* **Cloud Storage Outside Thailand (`พ.ร.บ.การบัญชี มาตรา 13` vs. `ป. 121/2545 ข้อ 7`)**: Under `พ.ร.บ.การบัญชี พ.ศ. 2543 มาตรา 13` and `คำสั่งกรมสรรพากร ที่ ป. 121/2545 ข้อ 7`, keeping accounts or electronic tax documents at a place other than the registered place of business—or on cloud servers—historically spoke in terms of obtaining permission from the Accounts Inspector / Director-General of the Revenue Department, though modern DBD and RD practice accepts cloud accounting systems when the taxpayer can immediately access, view, and print the records in Thailand at the place of business upon an inspector's request (`สามารถเรียกดูและพิมพ์ออกทางเครื่องพิมพ์ได้ทันที ณ สถานประกอบการ`). Cloud SaaS providers should ensure instant local export/print capability at the SME's office to satisfy on-site inspection rules.

## R-11 — Must a Juristic Person Recognise Revenue and Expenses on an Accrual Basis (ม.65 and Related Rules)? Consequences for Invoice-Time Revenue

### 1. Answer

* **Mandatory Accrual Basis (`เกณฑ์สิทธิ์`) for All Juristic Persons ([ประมวลรัษฎากร มาตรา 65 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) & [คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528 ข้อ 2](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))**:
  * **General Statutory Rule**: **Yes.** Under [ประมวลรัษฎากร มาตรา 65 วรรคสอง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) and [คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528 ข้อ 2](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html), every company or juristic partnership (`บริษัทหรือห้างหุ้นส่วนนิติบุคคล`, whether VAT-registered or non-VAT-registered) **must** compute net profit (`กำไรสุทธิ`) for Corporate Income Tax (`ภาษีเงินได้นิติบุคคล`) on the **accrual basis (`เกณฑ์สิทธิ์`)**:
    1. **Revenue (`รายได้`)**: Every item of revenue arising in an accounting period (`รายได้ที่เกิดขึ้นในรอบระยะเวลาบัญชีใด`) **must be included as revenue of that accounting period, even if payment has not yet been received in that period (`แม้ว่าจะยังไม่ได้รับชำระในรอบระยะเวลาบัญชีนั้น`)**.
    2. **Expenses (`รายจ่าย`)**: All expenses relating to that revenue (`รายจ่ายทั้งสิ้นที่เกี่ยวกับรายได้นั้น`) **must be included as expenses of that same accounting period, even if payment has not yet been made in that period (`แม้จะยังมิได้จ่ายในรอบระยะเวลาบัญชีนั้น`)** (statutory matching principle).
    * Similarly, for financial reporting under `พระราชบัญญัติการบัญชี พ.ศ. 2543`, **TFRS for NPAEs (`มาตรฐานการรายงานทางการเงินสำหรับกิจการที่ไม่มีส่วนได้เสียสาธารณะ` บทที่ 2 และบทที่ 18)** mandates the accrual basis (`เกณฑ์คงค้าง`).
  * **Statutory & Regulatory Modifications to `เกณฑ์สิทธิ์` under [คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528 ข้อ 3–4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html)**:
    * Under the authority of `มาตรา 65 วรรคสอง ตอนท้าย` and `วรรคสาม`, the Revenue Department prescribes specific recognition rules in `ท.ป. 1/2528` for certain industries and transaction types:

| Business / Transaction Category (`คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528`) | Prescribed Tax Accrual Rule (`เกณฑ์การรับรู้รายได้และรายจ่ายทางภาษี`) | Alignment with Accounting (`TFRS for NPAEs`) |
|---|---|---|
| **1. General Sale of Goods (`การขายสินค้าทั่วไป`)** | Recognize revenue when goods are **delivered / risks and rewards of ownership transfer** to the buyer (`เมื่อส่งมอบสินค้าหรือโอนกรรมสิทธิ์`) | Aligned with `TFRS for NPAEs บทที่ 18` |
| **2. General Provision of Services (`การให้บริการทั่วไป`)** | Recognize revenue as services are **performed / according to stage of completion (`ตามขั้นความสำเร็จของงาน`)** | Aligned with `TFRS for NPAEs บทที่ 18` |
| **3. Property Leasing / Rental (`กิจการให้เช่าทรัพย์สิน` — [ท.ป. 1/2528 ข้อ 3.4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html) as amended by `ท.ป. 299/2561`)** | Recognize rental revenue and related expenses **ratably by time over the lease period (`ตามส่วนแห่งระยะเวลาการให้เช่าทรัพย์สิน`)** or other appropriate accounting method | Aligned |
| **4. Hire-Purchase & Instalment Sales $> 1$ Accounting Period where Ownership Has Not Transferred (`กิจการให้เช่าซื้อหรือขายผ่อนชำระ` — [ท.ป. 1/2528 ข้อ 3.5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))** | • **Gross profit on sale (`กำไรที่เกิดจากการขาย` = Cash Price − Cost)**: Must be recognized **100% upfront in the accounting period the contract is entered into**!<br>• **Hire-purchase interest (`ดอกผลเช่าซื้อ`)**: Recognized per instalment period under generally accepted accounting principles (effective interest / sum-of-digits). *(If ownership transfers immediately on sale, 100% of revenue is recognized in the period of sale)* | Aligned with `TFRS for NPAEs` finance lease / HP accounting |
| **5. Construction Contracting (`กิจการก่อสร้าง` — [ท.ป. 1/2528 ข้อ 3.6](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))** | Recognize revenue and related costs using **percentage of completion (`ตามอัตราส่วนของงานที่ทำเสร็จ`)** under GAAP | Aligned with `TFRS for NPAEs บทที่ 19` |
| **6. Sale of Immovable Property / Real Estate (`กิจการขายอสังหาริมทรัพย์` — [ท.ป. 1/2528 ข้อ 3.7](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html) as amended by `ท.ป. 228/2557` & `ท.ป. 262/2559`)** | Company may elect (and apply consistently): **(1)** 100% in the period of land-office ownership transfer registration (if contract & transfer occur in the same period), **(2)** percentage of completion (`ตามอัตราส่วนของงานที่ทำเสร็จ`), or **(3)** instalments falling due multiplied by the gross profit percentage (`ตามงวดที่ถึงกำหนดชำระโดยใช้อัตรากำไรขั้นต้น`) | Aligned with the 3 options in `TFRS for NPAEs บทที่ 20` |
| **7. Consignment Sales (`กิจการฝากขายสินค้า` — [ท.ป. 1/2528 ข้อ 3.3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))** | Recognized when goods are consigned out, **UNLESS** there is a written consignment agency contract specifying agent commission (`ตั้งตัวแทนผู้รับฝากสินค้าเพื่อขายเป็นหนังสือ`), in which case revenue is recognized **when the consignee sells the goods to the third-party buyer** | Requires written agency contract for tax deferral |
| **8. Golf Course & Long-Term Membership Fees (`กิจการสนามกอล์ฟและสมาชิกภาพ` — [ท.ป. 1/2528 ข้อ 3.8](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))** | Either **(1)** 100% in the period members begin using the service, or **(2)** amortized over the membership term up to a **maximum of 10 years** (subject to strict conditions) | Tax caps amortization at $\le 10\text{ years}$ |
| **9. Interest Income (`ดอกเบี้ยรับ`) & Dividend Income (`เงินปันผลรับ`) ([ท.ป. 1/2528 ข้อ 4.3, 4.9](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html))** | • **Interest**: Accrues daily by time (`ตามส่วนแห่งระยะเวลาการให้กู้ยืม`); for non-financial SMEs, even if a borrower defaults, interest must still be accrued unless debt is restructured/written off per tax rules.<br>• **Dividends**: Recognized when the **right to receive the dividend arises (`เมื่อมีสิทธิได้รับเงินปันผล` — shareholder resolution / record date)** | Aligned |

* **Consequences for Invoice-Time Revenue (Accounting/CIT Accrual vs. Billing vs. VAT Tax Point)**:
  * **1. Invoicing (`การออกใบแจ้งหนี้`) Does NOT By Itself Create or Defer CIT Accrual Revenue**:
    * **Delaying an Invoice Cannot Defer CIT Revenue**: If an SME delivers goods on 28 December 2026 or completes a consulting milestone on 30 December 2026, but waits until 10 January 2027 to issue the invoice (`ใบแจ้งหนี้`), `มาตรา 65 วรรคสอง` (`เกณฑ์สิทธิ์`) requires the company to **accrue and recognize that revenue in the 2026 accounting period** (`Dr. Accrued Revenue / Unbilled Receivable` (`มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน` / `รายได้ค้างรับ`), `Cr. Sales / Service Revenue`). Failing to accrue completed December work into 2026 understates 2026 net profit and triggers CIT penalties under `มาตรา 22 / 27`.
    * **Issuing an Advance Invoice (`ใบแจ้งหนี้เรียกเก็บเงินล่วงหน้า`) Before Delivery/Performance Does NOT Create CIT Revenue**: Conversely, if an SME issues an advance billing note (`ใบแจ้งหนี้เงินมัดจำ / ค่าบริการล่วงหน้า`)—or even collects cash/deposit—in December 2026 for goods to be delivered or services to be performed in 2027, **no CIT revenue arises in 2026** under `เกณฑ์สิทธิ์`! On the Balance Sheet, collected cash is recorded as a liability (`เงินมัดจำรับ / รายได้รับล่วงหน้า`), and if only an unpaid advance `ใบแจ้งหนี้` was sent before any performance or payment, no revenue is recognized until performance occurs.
  * **2. The Critical Split Between Invoice-Time Service Revenue (`มาตรา 65`) and Service VAT (`มาตรา 78/1`)**:
    * For a **VAT-registered SME**, the biggest operational consequence of `มาตรา 65` (`เกณฑ์สิทธิ์`) is how **invoice-time revenue recognition interacts with the VAT tax point**:
      * **For Sale of Goods (`การขายสินค้า`)**: When goods are delivered on credit and an invoice is issued at delivery, **both CIT revenue (`มาตรา 65`) and Output VAT (`มาตรา 78(1)`) arise simultaneously at delivery**. Thus, the seller issues a combined `ใบส่งของ/ใบแจ้งหนี้/ใบกำกับภาษี` at delivery:
        $$\text{Dr. Accounts Receivable } 107 \quad / \quad \text{Cr. Sales Revenue } 100,\; \text{Cr. Output VAT (`ภาษีขาย`) } 7$$
      * **For Provision of Services on Credit (`การให้บริการเป็นเงินเชื่อ`)**: When a service is completed and invoiced on credit (`ออกใบแจ้งหนี้` in Month $M$, paid by customer in Month $M+1$), **CIT revenue and VAT decouple completely**:
        1. **At Invoice Time (Month $M$ — Service Completed)**:
           * **CIT / Accounting (`มาตรา 65`)**: Must recognize **100% of the service revenue** in Month $M$.
           * **VAT (`มาตรา 78/1(1)`)**: Because the VAT tax point for services is **receipt of payment (`เมื่อได้รับชำระราคาค่าบริการ`)**, Output VAT is **NOT yet due** in Month $M$—**PROVIDED the seller issues only a `ใบแจ้งหนี้` (Billing Note) and does NOT issue a `ใบกำกับภาษี`!** The accounting entry at invoice time in Month $M$ is:
             $$\text{Dr. Accounts Receivable } 107 \quad / \quad \text{Cr. Service Revenue } 100,\; \text{Cr. Deferred Output VAT (`ภาษีขายยังไม่ถึงกำหนด`) } 7$$
        2. **At Payment Time (Month $M+1$ — Cash Received & `ใบเสร็จรับเงิน/ใบกำกับภาษี` Issued)**:
           * **CIT / Accounting (`มาตรา 65`)**: Zero new revenue (revenue was already recognized in Month $M$).
           * **VAT (`มาตรา 78/1(1)`)**: Output VAT now triggers and goes into Month $M+1$'s `รายงานภาษีขาย` and `ภ.พ.30`:
             $$\text{Dr. Cash/Bank } 107 \quad / \quad \text{Cr. Accounts Receivable } 107$$
             $$\text{Dr. Deferred Output VAT (`ภาษีขายยังไม่ถึงกำหนด`) } 7 \quad / \quad \text{Cr. Output VAT (`ภาษีขาย`) } 7$$
      * **Fatal Mistake if Seller Issues a `"ใบกำกับภาษี"` at Service Invoice Time**: If an SME's software prints `"ใบกำกับภาษี"` on a credit-term service invoice at Month $M$ (before payment), [มาตรา 78/1(1)(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) **accelerates the VAT tax point to Month $M$**, forcing the SME to remit 7% Output VAT to the Revenue Department in Month $M$ out of its own pocket before the customer has paid!
  * **3. Mandatory Year-End Reconciliation Between `ภ.ง.ด.50` Accrual Revenue and `ภ.พ.30` VAT Sales (`งบกระทบยอดรายได้ตาม ภ.ง.ด.50 กับยอดขายตาม ภ.พ.30`)**:
    * Because `ภ.ง.ด.50` reports revenue on the **accrual basis (`เกณฑ์สิทธิ์` under `มาตรา 65`)** while the 12 monthly `ภ.พ.30` returns report sales on the **VAT tax-point basis (`มาตรา 78, 78/1`)**, the two annual totals will legitimately differ whenever the company has: (a) beginning/ending unpaid service invoices or unbilled receivables, (b) beginning/ending unearned service deposits/advances (`เงินมัดจำ/รายได้รับล่วงหน้า`), (c) fixed-asset sales (where `ภ.พ.30` reports gross selling price while `ภ.ง.ด.50` reports only net gain/loss), or (d) out-of-scope/SBT income (interest, dividends, FX gains). Revenue Department auditors routinely inspect the reconciliation schedule between `ภ.ง.ด.50` and `ภ.พ.30`.

### 2. Legal basis

* [ประมวลรัษฎากร หมวด 3 ส่วน 3 การเก็บภาษีจากบริษัทและห้างหุ้นส่วนนิติบุคคล มาตรา 65 วรรคสองและวรรคสาม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), enacted by the National Legislative Assembly (`สภานิติบัญญัติแห่งชาติ`) (as amended by `พระราชกำหนดแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 13) พ.ศ. 2527`, effective for accounting periods starting on or after 1 January 1985 / `1 มกราคม พ.ศ. 2528`).
  > "การคำนวณรายได้และรายจ่ายตามวรรคหนึ่งให้ใช้เกณฑ์สิทธิ์ โดยให้นำรายได้ที่เกิดขึ้นในรอบระยะเวลาบัญชีใด แม้ว่าจะยังไม่ได้รับชำระในรอบระยะเวลาบัญชีนั้น มารวมคำนวณเป็นรายได้ในรอบระยะเวลาบัญชีนั้น"

* [คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528 เรื่อง การใช้เกณฑ์สิทธิในการคำนวณรายได้และรายจ่ายของบริษัทหรือห้างหุ้นส่วนนิติบุคคล](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3480.html), `ข้อ 1`, `ข้อ 2`, `ข้อ 3.1–3.13`, `ข้อ 4.1–4.12`, issued by the Revenue Department (`กรมสรรพากร`), dated 28 August 1985 (`28 สิงหาคม พ.ศ. 2528`), effective for accounting periods starting on or after 1 January 1985 (`1 มกราคม พ.ศ. 2528`) (consolidated with amendments through `คำสั่งกรมสรรพากร ที่ ท.ป. 228/2557`, `ท.ป. 262/2559`, `ท.ป. 299/2561`, `ท.ป. 318/2563`, and `ท.ป. 329/2563`).
  > "ให้บริษัทหรือห้างหุ้นส่วนนิติบุคคลคำนวณรายได้และรายจ่ายในการคำนวณกำไรสุทธิเพื่อเสียภาษีเงินได้โดยใช้เกณฑ์สิทธิ"

* [ประมวลรัษฎากร หมวด 4 ภาษีมูลค่าเพิ่ม มาตรา 78(1) และมาตรา 78/1(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html) and [คำสั่งกรมสรรพากร ที่ ป. 73/2541](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3580.html), issued by the Revenue Department (`กรมสรรพากร`), dated 30 June 1998 (`30 มิถุนายน พ.ศ. 2541`).

### 3. Amendments

* **คำสั่งกรมสรรพากร ที่ ท.ป. 318/2563** (dated 16 January 2020) and **ที่ ท.ป. 329/2563** (dated 23 September 2020): Amended `คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528 ข้อ 4.1` and `ข้อ 4.2` regarding financial institutions (`กิจการธนาคารพาณิชย์ บริษัทเงินทุนฯ`) and credit card / personal loan lenders (`กิจการบัตรเครดิต/สินเชื่อส่วนบุคคล`), aligning tax accrual cut-offs for non-performing loans with TFRS 9 / Bank of Thailand Stage 3 credit-impaired rules (allowing banks/financial institutions to stop accruing interest on defaulted loans after 3 consecutive months of default).
  * *Does it change the answer for general SMEs?* **No.** That relief applies only to regulated financial institutions/credit-card operators under `ข้อ 4.1–4.2`. General commercial SMEs remain bound by `ท.ป. 1/2528 ข้อ 2` and `ข้อ 4.3` (must accrue revenue and interest on the accrual basis under `เกณฑ์สิทธิ์`).

### 4. Software implications

* **Dual-State Document & Ledger Engine for Goods vs. Services**:
  * On every Sales / Billing item, require `item_type` (`GOODS`, `SERVICE`, `RENTAL`, `CONSTRUCTION_MILESTONE`):
    1. **When Invoicing `GOODS` on Credit (at Delivery)**:
       * Default document type = `ใบส่งของ/ใบแจ้งหนี้/ใบกำกับภาษี` (Combined Delivery Note / Invoice / Tax Invoice).
       * Post immediately on `delivery_date`: `Dr. Accounts Receivable`, `Cr. Sales Revenue (CIT Accrual)`, `Cr. Output VAT (ภาษีขาย — due in current month's ภ.พ.30)`.
    2. **When Invoicing `SERVICE` on Credit (upon Service Completion / Milestone)**:
       * Default document type = `ใบแจ้งหนี้` (Billing Note — **NOT** a Tax Invoice).
       * Post immediately on `service_completion_date / invoice_date`: `Dr. Accounts Receivable`, `Cr. Service Revenue (CIT Accrual under มาตรา 65)`, `Cr. Deferred Output VAT (ภาษีขายยังไม่ถึงกำหนด)`.
       * Upon recording customer payment (`receipt_date`): Automatically generate `ใบเสร็จรับเงิน/ใบกำกับภาษี` and reclassify VAT: `Dr. Deferred Output VAT (ภาษีขายยังไม่ถึงกำหนด)`, `Cr. Output VAT (ภาษีขาย — due in receipt_date month's ภ.พ.30)`.
    3. **When Collecting an Advance Deposit (`เงินมัดจำ / เงินรับล่วงหน้า`) Before Delivery or Service Performance**:
       * Generate `ใบเสร็จรับเงิน/ใบกำกับภาษี` on `deposit_receipt_date`.
       * Post: `Dr. Cash/Bank`, `Cr. Unearned Revenue / Customer Deposit Liability (รายได้รับล่วงหน้า / เงินมัดจำรับ — NOT CIT revenue yet!)`, `Cr. Output VAT (ภาษีขาย — due immediately in deposit month's ภ.พ.30)`.
       * Only reclassify `Dr. Unearned Revenue / Cr. Sales or Service Revenue` when the goods are delivered or the service is performed (`มาตรา 65`).
* **Period-End Accrual Cut-Off & Automated `ภ.ง.ด.50` vs. `ภ.พ.30` Reconciliation Report**:
  * Provide a year-end closing checklist prompting the accountant to record unbilled completed services (`มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน`), accrued interest income (`ดอกเบี้ยค้างรับ`), and accrued expenses (`ค่าใช้จ่ายค้างจ่าย` matching current-year revenue under `มาตรา 65 วรรคสอง`).
  * Automatically generate the **`งบกระทบยอดรายได้ตามแบบ ภ.ง.ด.50 กับยอดขายตามแบบ ภ.พ.30` (Annual CIT vs. VAT Revenue Reconciliation Schedule)**:
    $$\begin{aligned}
    \text{Total Sales per 12 Monthly ภ.พ.30 Returns} &+ \text{Ending Unbilled/Unpaid Service AR (Excl. VAT)} \\
    &- \text{Beginning Unbilled/Unpaid Service AR (Excl. VAT)} \\
    &+ \text{Beginning Unearned Deposits Recognized in Current Year} \\
    &- \text{Ending Unearned Deposits Collected in Current Year} \\
    &- \text{Gross Proceeds from Sale of Fixed Assets (in ภ.พ.30)} + \text{Net Gain on Asset Disposal (in ภ.ง.ด.50)} \\
    &+ \text{Non-VAT / Out-of-Scope Income (Interest, Dividends, FX Gains)} \\
    &= \text{Total Revenue per ภ.ง.ด.50 (`รายการที่ 1 + รายการที่ 5`)}
    \end{aligned}$$

### 5. Confidence

* **High**. Verified directly from `ประมวลรัษฎากร มาตรา 65 วรรคสองและวรรคสาม`, `คำสั่งกรมสรรพากร ที่ ท.ป. 1/2528` (consolidated through `ท.ป. 329/2563`), `มาตรา 78`, `มาตรา 78/1`, and `คำสั่งกรมสรรพากร ที่ ป. 73/2541`.

### 6. Open points

* **Advance Billing Notes (`ใบแจ้งหนี้ล่วงหน้า`) Sent Before Performance and Before Payment**: In commercial practice, many SaaS, maintenance, and property-rental SMEs send out a `ใบแจ้งหนี้` 15–30 days *before* the service period starts so the customer can process payment approval. If that `ใบแจ้งหนี้` crosses the fiscal year-end (e.g., dated 20 December 2026 for a 2027 annual maintenance contract, and unpaid on 31 December 2026), neither a CIT earning event (`มาตรา 65`) nor a VAT tax point (`มาตรา 78/1`) has occurred in 2026. The accounting software must either keep unpaid pre-period billing notes as non-posting commercial pro-forma documents until the service period starts or payment is received, or post them against `Unearned Revenue (รายได้รับล่วงหน้า)` (and net off unpaid AR vs. Unearned Revenue at year-end) so they never inflate 2026 `มาตรา 65` revenue!

## R-14 — CIT: Rates, SME Criteria and Brackets, ภ.ง.ด.51 Half-Year Estimate and the Under-Estimate Penalty, 5-Year Loss Carry-Forward

### 1. Answer

* **Standard Corporate Income Tax Rate vs. SME CIT Criteria and Brackets (`บัญชีอัตราภาษีเงินได้ (2)(ก)` & `พระราชกฤษฎีกา (ฉบับที่ 530) พ.ศ. 2554`)**:
  * **1. Standard Corporate Income Tax Rate (`20%`)**: Under [บัญชีอัตราภาษีเงินได้ (2)(ก) ท้ายหมวด 3 แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5938.html) (as permanently reduced by `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 42) พ.ศ. 2559`, effective for accounting periods starting on or after 1 January 2016 / `1 มกราคม พ.ศ. 2559`), the standard Corporate Income Tax rate for companies and juristic partnerships computing tax on net profit (`กำไรสุทธิ`) is a flat **20%** from the first Baht of net profit.
  * **2. Qualifying SME Criteria ([พระราชกฤษฎีกา (ฉบับที่ 530) พ.ศ. 2554 มาตรา 6, 7, และ 8](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F28271.html), as amended by `ฉบับที่ 564`, `583`, and `603`)**:
    * A company or juristic partnership qualifies for the reduced SME progressive CIT brackets in an accounting period **only if it satisfies ALL THREE statutory conditions**:
      1. **Paid-Up Capital Ceiling (`ทุนที่ชำระแล้วในวันสุดท้ายของรอบระยะเวลาบัญชี`)**: Paid-up capital on the **last day of the accounting period** must **not exceed THB 5,000,000 (`ไม่เกินห้าล้านบาท`)**. *(Note: Measured by paid-up capital `ทุนที่ชำระแล้ว`, NOT registered capital `ทุนจดทะเบียน`, on the final day of the accounting period).*
      2. **Gross Revenue Ceiling (`รายได้จากการขายสินค้าและการให้บริการในรอบระยะเวลาบัญชี`)**: Revenue from the **sale of goods and provision of services** in the accounting period must **not exceed THB 30,000,000 (`ไม่เกินสามสิบล้านบาท`)**. *(Under `มาตรา 4` of `พ.ร.ฎ. (ฉบับที่ 530)`, `"สินค้า"` means tangible or intangible property held for sale only `ที่มีไว้เพื่อขายเท่านั้น`, and `"บริการ"` means any act for valuable consideration that is not a sale of goods; even if an accounting period is shorter than 12 months, the THB 30,000,000 cap is not pro-rated downward).*
      3. **Continuous Eligibility Rule — "Once Disqualified, Permanently Disqualified" ([พระราชกฤษฎีกา (ฉบับที่ 530) มาตรา 8](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F28271.html) & [วิธีกรอกแบบ ภ.ง.ด.50 รอบฯ ปี 2568 หน้า 5](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Ftax_pdf%2Fcit%2F2568%2F300169Ins50.pdf))**: Under `มาตรา 8` of `พ.ร.ฎ. (ฉบับที่ 530)` (as amended by `พ.ร.ฎ. (ฉบับที่ 564) พ.ศ. 2556`), the company **"must not have paid-up capital on the last day of ANY accounting period exceeding THB 5,000,000 AND must not have revenue from the sale of goods and provision of services in ANY accounting period exceeding THB 30,000,000, continuously from the accounting period starting on or after 1 January 2012 (`พ.ศ. 2555`) onwards (`ต่อเนื่องกันตั้งแต่รอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่ 1 มกราคม พ.ศ. 2555 เป็นต้นมา`)"**!
         * *Crucial Consequence*: If an SME's revenue reaches THB 30,000,001 (or its year-end paid-up capital reaches THB 5,000,001) in **any single accounting period**, it not only loses SME rates for that year, it is **permanently disqualified from SME CIT rates in all subsequent accounting periods forever**, even if its revenue later drops back below THB 30,000,000 or it reduces its capital!
  * **3. 2026 SME Progressive CIT Brackets ([พ.ร.ฎ. (ฉบับที่ 530) มาตรา 6(3)(ข) และมาตรา 7(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F28271.html), as amended by `พ.ร.ฎ. (ฉบับที่ 603) พ.ศ. 2559` for accounting periods starting on or after 1 January 2017 onwards)**:

| Net Profit Tier (`กำไรสุทธิสุทธิทางภาษี`) | Qualifying SME CIT Rate (`พ.ร.ฎ. 530` as amended by `พ.ร.ฎ. 603`) | Maximum Tax in Tier (SME) | Cumulative Tax at Top of Tier (SME) | Non-SME / Disqualified Company CIT Rate (`บัญชีอัตราภาษี (2)(ก)`) |
|---|---|---|---|---|
| **`THB 0 – 300,000.00`** | **Exempt (`0%`)** (`มาตรา 7(2)`) | THB 0.00 | THB 0.00 | **20%** |
| **`THB 300,000.01 – 3,000,000.00`** *(Next THB 2,700,000)* | **15%** (`มาตรา 6(3)(ข)`) | THB 405,000.00 | THB 405,000.00 | **20%** |
| **`Over THB 3,000,000.00`** | **20%** (`มาตรา 6(3)(ข)`) | Unlimited ($20\%$ of excess) | $\text{THB } 405,000 + 20\% \times (\text{NetProfit} - 3,000,000)$ | **20%** |

* **`ภ.ง.ด.51` Half-Year CIT Estimate (`มาตรา 67 ทวิ`) and the Under-Estimate Penalty (`มาตรา 67 ตรี` & `คำสั่งกรมสรรพากร ที่ ป. 50/2537`)**:
  * **1. Who Must File & Filing Deadline ([ประมวลรัษฎากร มาตรา 67 ทวิ](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html))**:
    * **Deadline**: Every company or juristic partnership must file `แบบ ภ.ง.ด.51` and pay half-year CIT **within 2 months from the last day of the first 6 months of the accounting period (`ภายในสองเดือนนับแต่วันสุดท้ายของรอบระยะเวลาหกเดือนนับแต่วันแรกของรอบระยะเวลาบัญชี`)**—e.g., for a calendar-year company (`1 Jan – 31 Dec`), the first 6 months end `30 June`, so paper filing is due **31 August**, and RD e-Filing is extended by 8 days to **8 September** (`ประกาศกระทรวงการคลัง ฉบับที่ 9`).
    * **Exemption for Short First or Final Accounting Period (`มาตรา 67 ทวิ วรรคสอง`)**: A newly incorporated company whose first accounting period is **less than 12 months**, or a dissolving company whose final accounting period is **less than 12 months**, is **exempt from filing `ภ.ง.ด.51`**! (Wait: if a company changes its accounting period end date with RD approval and has a short period $< 12$ months that is neither its first nor its final accounting period, it is exempted if total period $< 6$ months, or follows RD conditions).
  * **2. How `ภ.ง.ด.51` Is Calculated (`มาตรา 67 ทวิ (1)` vs. `(2)`)**:
    * **`มาตรา 67 ทวิ (1)` — Half of Estimated Annual Net Profit (`กึ่งหนึ่งของประมาณการกำไรสุทธิ`)**: Mandatory for **all general SMEs** (unless they voluntarily have their 6-month accounts audited/reviewed by an approved auditor under `ประกาศอธิบดีฯ เกี่ยวกับภาษีเงินได้ (ฉบับที่ 43)`).
      * The company estimates its full-year gross revenues and full-year deductible expenses (including any 5-year brought-forward tax losses under `มาตรา 65 ตรี (12)`) to arrive at **Estimated Full-Year Net Profit (`ประมาณการกำไรสุทธิทั้งปี`)** $\hat{P}_{\text{year}}$.
      * The taxable half-year base is **half of the estimated annual net profit (`กึ่งหนึ่งของประมาณการกำไรสุทธิ`)**: $\hat{P}_{\text{half}} = \frac{\hat{P}_{\text{year}}}{2}$.
      * For a qualifying SME, the SME brackets (`0%` on the first THB 300,000; `15%` on THB 300,000.01 – 3,000,000; `20%` above THB 3,000,000) are applied to $\hat{P}_{\text{half}}$ on `แบบ ภ.ง.ด.51`, and domestic Withholding Tax (`ภาษีถูกหัก ณ ที่จ่าย`) suffered during the first 6 months is credited against the resulting half-year tax.
    * **`มาตรา 67 ทวิ (2)` — Actual 6-Month Net Profit (`กำไรสุทธิของรอบระยะเวลาหกเดือนแรก`)**: Mandatory for SET-listed companies, commercial banks, finance/securities/credit foncier companies, and optional for companies that engage an approved auditor (`ผู้ตรวจสอบและรับรองบัญชี`) to review and certify their 6-month financial statements.
  * **3. The `มาตรา 67 ตรี` Under-Estimate Penalty (`เงินเพิ่มอีกร้อยละ 20`) and Safe Harbors (`คำสั่งกรมสรรพากร ที่ ป. 50/2537`)**:
    * **Statutory Penalty Trigger ([ประมวลรัษฎากร มาตรา 67 ตรี วรรคหนึ่ง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html))**: If a company filing under `มาตรา 67 ทวิ (1)` **underestimates its full-year net profit (`แสดงประมาณการกำไรสุทธิขาดไป`) by more than 25% of the actual annual net profit (`เกินร้อยละ 25 ของกำไรสุทธิซึ่งได้จากกิจการ...ในรอบระยะเวลาบัญชีนั้น`) without a reasonable excuse (`โดยไม่มีเหตุอันสมควร`)**, the company is liable for a **surcharge of 20% of the underpaid tax (`ต้องเสียเงินเพิ่มอีกร้อยละ 20 ของจำนวนภาษีที่ต้องชำระขาดไป`)**!
      * Mathematical trigger condition:
        $$\frac{P_{\text{actual (PND50)}} - \hat{P}_{\text{estimated (PND51)}}}{P_{\text{actual (PND50)}}} > 0.25 \quad \Longleftrightarrow \quad \hat{P}_{\text{estimated (PND51)}} < 0.75 \times P_{\text{actual (PND50)}}$$
      * Where triggered (without a reasonable excuse), the 20% surcharge is calculated on the difference between **(a) the half-year tax that should have been paid on 50% of actual annual net profit** (or on 50% of $0.75 \times P_{\text{actual}}$ per RD assessment practice: specifically under `มาตรา 67 ตรี`, `"จำนวนภาษีที่ต้องชำระขาดไป"` is the shortfall between half of actual annual CIT and the `ภ.ง.ด.51` tax paid).
    * **Statutory Safe Harbors Constituting `"เหตุอันสมควร"` ([คำสั่งกรมสรรพากร ที่ ป. 50/2537 ข้อ 1(1)–(2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3597.html), as amended by `คำสั่งกรมสรรพากร ที่ ป. 152/2558`)**:
      * Even if actual net profit at year-end turns out to be much higher than estimated ($> 25\%$ shortfall), the company is **legally deemed to have a reasonable excuse (`ถือว่าเป็นกรณีมีเหตุอันสมควร`) and is 100% exempt from the `มาตรา 67 ตรี` 20% surcharge** in any of the following cases:
        1. **Safe Harbor 1 — Tax Paid $\ge 50\%$ of Prior Year's CIT (`ป. 50/2537 ข้อ 1(1)`)**: The company prepared a net profit estimate and **filed `ภ.ง.ด.51` paying half-year tax (before deducting WHT credits) of not less than one-half (`ไม่น้อยกว่ากึ่งหนึ่ง` / $\ge 50\%$) of the annual Corporate Income Tax reported in the immediately preceding accounting period's `ภ.ง.ด.50` (`ภาษีเงินได้นิติบุคคลที่ได้ยื่นแบบแสดงรายการเสียภาษีเงินได้นิติบุคคลในรอบระยะเวลาบัญชีที่แล้ว`)**! *(Note: Requires that the prior accounting period was a full 12-month period with tax payable $> 0$; if the prior period had a net loss or THB 0 tax, Safe Harbor 1 cannot be satisfied merely by paying THB 0!)*
        2. **Safe Harbor 2 — Estimated Net Profit $\ge 100\%$ of Prior Year's Net Profit (`ป. 50/2537 ข้อ 1(2)`, added by `ป. 152/2558`)**: The company prepared a net profit estimate on `ภ.ง.ด.51` that was **not less than the actual net profit reported in the preceding accounting period's `ภ.ง.ด.50` (`ไม่น้อยกว่ากำไรสุทธิที่ได้ยื่นแบบแสดงรายการเสียภาษีเงินได้นิติบุคคลในรอบระยะเวลาบัญชีที่แล้ว`)**, but the resulting half-year tax was less than 50% of prior year's tax because of a tax rate reduction or tax exemption.
        3. **Factual Reasonable Excuses**: E.g., actual performance in the first 6 months matched the estimate, and an unforeseen extraordinary event in the second 6 months (such as an unexpected asset sale, sudden windfall order, or FX swing) caused the second-half profit surge.
    * **Reduction of Surcharge upon Voluntary Amendment (`มาตรา 67 ตรี วรรคสาม` & `คำสั่งกรมสรรพากร ที่ ท.ป. 81/2542 ข้อ 6`)**: If a company realizes after filing `ภ.ง.ด.51` that it underestimated profit by $> 25\%$ and voluntarily files an additional `ภ.ง.ด.51` (`ยื่นเพิ่มเติม`) and pays the shortfall **before receiving any audit notice**, the 20% surcharge is reduced to the standard monthly interest ladder (**0.75% to 1.5% per month** of the shortfall, capped at 20%).

* **5-Year Net Loss Carry-Forward ([ประมวลรัษฎากร มาตรา 65 ตรี (12)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), [ข้อหารือ กค 0702/2531](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F26854.html), & [ข้อหารือ กค 0702/6605](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F48579.html))**:
  * **Statutory Rule**: Under [ประมวลรัษฎากร มาตรา 65 ตรี (12)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), net losses of prior periods are prohibited as a deductible expense **EXCEPT for net losses carried forward from not more than 5 accounting periods preceding the current accounting period (`เว้นแต่ผลขาดทุนสุทธิยกมาไม่เกินห้ารอบระยะเวลาบัญชี ก่อนรอบระยะเวลาบัญชีปีปัจจุบัน`)**.
  * **Four Key Rules for Accounting Systems**:
    1. **Tax Net Loss, Not Accounting Loss**: Only the **tax-adjusted net loss (`ผลขาดทุนสุทธิทางภาษีตามแบบ ภ.ง.ด.50`)**—computed after adding back all `มาตรา 65 ตรี` non-deductible expenses and deducting tax-exempt income / double deductions—may be carried forward.
    2. **Measured in "Accounting Periods (`รอบระยะเวลาบัญชี`)", Not Calendar Years**: If a company changes its fiscal year-end and has a short 3-month or 6-month accounting period, that short period counts as **1 full accounting period** toward the 5-period limit!
    3. **FIFO Offset Order**: Losses from the oldest eligible accounting period ($T-5$) must be deducted first against current-year positive tax profit before consuming losses from $T-4, T-3, T-2, T-1$.
    4. **Deductible BeforeDonations (`กค 0702/6605` & `แบบ ภ.ง.ด.50 รายการที่ 2 ข้อ 9`)**: On `แบบ ภ.ง.ด.50` (`รายการที่ 2 ข้อ 9`), eligible 5-year brought-forward tax losses are deducted **before** computing the 2% / 10% cap on public charity and education/sports donations (`ข้อ 11, ข้อ 12`).

### 2. Legal basis

* [ประมวลรัษฎากร หมวด 3 ภาษีเงินได้ มาตรา 65 ตรี (12), มาตรา 67 ทวิ, มาตรา 67 ตรี](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html) and [บัญชีอัตราภาษีเงินได้ (2)(ก)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5938.html), enacted by the National Legislative Assembly (`สภานิติบัญญัติแห่งชาติ`) (with the 20% CIT rate enacted by `พระราชบัญญัติแก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 42) พ.ศ. 2559`, published 3 March 2016, effective for accounting periods starting on or after 1 January 2016 / `1 มกราคม พ.ศ. 2559`).
  > "(12) ผลขาดทุนสุทธิในรอบระยะเวลาบัญชีก่อนๆ เว้นแต่ผลขาดทุนสุทธิยกมาไม่เกินห้ารอบระยะเวลาบัญชี ก่อนรอบระยะเวลาบัญชีปีปัจจุบัน"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการลดอัตราและยกเว้นรัษฎากร (ฉบับที่ 530) พ.ศ. 2554](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F28271.html), `มาตรา 4`, `มาตรา 6`, `มาตรา 7`, `มาตรา 8`, given on 14 December 2011 (`14 ธันวาคม พ.ศ. 2554`), published 21 December 2011 (consolidated with amendments by `พ.ร.ฎ. (ฉบับที่ 555) พ.ศ. 2555`, `พ.ร.ฎ. (ฉบับที่ 564) พ.ศ. 2556`, `พ.ร.ฎ. (ฉบับที่ 583) พ.ศ. 2558`, and `พ.ร.ฎ. (ฉบับที่ 603) พ.ศ. 2559` effective for accounting periods starting on or after 1 January 2017 / `1 มกราคม พ.ศ. 2560`).
  > "ซึ่งมีทุนที่ชำระแล้วในวันสุดท้ายของรอบระยะเวลาบัญชีไม่เกินห้าล้านบาทและมีรายได้จากการขายสินค้าและการให้บริการในรอบระยะเวลาบัญชีไม่เกินสามสิบล้านบาท"

* [คำสั่งกรมสรรพากร ที่ ป. 50/2537 เรื่อง แนวทางการพิจารณา "เหตุอันสมควร" กรณีแสดงประมาณการกำไรสุทธิขาดไป ตามมาตรา 67 ตรี แห่งประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3597.html), `ข้อ 1(1)–(2)`, issued by the Revenue Department (`กรมสรรพากร`), dated 31 August 1994 (`31 สิงหาคม พ.ศ. 2537`) (as amended by `คำสั่งกรมสรรพากร ที่ ป. 152/2558`, dated 17 September 2015 / `17 กันยายน พ.ศ. 2558`).
  > "ได้จัดทำประมาณการกำไรสุทธิและได้ยื่นแบบแสดงรายการเสียภาษีครึ่งปีไว้ไม่น้อยกว่ากึ่งหนึ่งของภาษีเงินได้นิติบุคคลที่ได้ยื่นแบบแสดงรายการเสียภาษีเงินได้นิติบุคคลในรอบระยะเวลาบัญชีที่แล้ว"

* [ข้อหารือกรมสรรพากร ที่ กค 0702/2531 เรื่อง ภาษีเงินได้นิติบุคคล กรณีการนำผลขาดทุนสุทธิยกมาไม่เกินห้ารอบระยะเวลาบัญชีมาใช้](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F26854.html) (dated 27 March 2018 / `27 มีนาคม พ.ศ. 2561`) and [ข้อหารือกรมสรรพากร ที่ กค 0702/6605](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F48579.html) (dated 24 July 2013 / `24 กรกฎาคม พ.ศ. 2556`), issued by the Revenue Department (`กรมสรรพากร`).

* [วิธีกรอกแบบแสดงรายการภาษีเงินได้บริษัทหรือห้างหุ้นส่วนนิติบุคคล (ภ.ง.ด.50) สำหรับรอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่ 1 มกราคม พ.ศ. 2568](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Ftax_pdf%2Fcit%2F2568%2F300169Ins50.pdf), pages 4–6, issued by the Revenue Department (`กรมสรรพากร`).

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory or Royal Decree amendments** changing the 20% standard CIT rate (`บัญชีอัตราภาษีเงินได้ (2)(ก)`), the SME criteria (`ทุนชำระแล้ว <= 5 ล้านบาท` and `รายได้จากการขายสินค้าและให้บริการ <= 30 ล้านบาท` continuously since 2012 under `พ.ร.ฎ. (ฉบับที่ 530)`), the SME CIT brackets (`0% / 15% / 20%` under `พ.ร.ฎ. (ฉบับที่ 603)`), the `ภ.ง.ด.51` 25% under-estimate surcharge (`มาตรา 67 ตรี` and `ป. 50/2537`), or the 5-year loss carry-forward rule (`มาตรา 65 ตรี (12)`).
* *(Note: While Thailand enacted the Top-Up Tax Royal Decree `พ.ร.ก.ภาษีส่วนเพิ่ม พ.ศ. 2567` effective 1 January 2025 implementing the OECD Pillar Two 15% Global Minimum Tax for multinational enterprise groups with consolidated revenue $\ge \text{EUR } 750\text{ million}$, that law has zero impact on Thai SMEs).*

### 4. Software implications

* **SME Eligibility & Permanent-Disqualification State Machine (`พ.ร.ฎ. 530 มาตรา 6–8`)**:
  * Store on the Company Tax Profile:
    * `paid_up_capital_end_of_year` (`DECIMAL(15,2)`)
    * `annual_goods_and_services_revenue` (`DECIMAL(15,2)`)
    * `has_ever_exceeded_sme_threshold_since_2012` (`BOOLEAN` — irreversible flag per `มาตรา 8`!)
  * At the end of each accounting period (and during `ภ.ง.ด.51` projection), evaluate:
    * If `paid_up_capital_end_of_year > 5000000.00 OR annual_goods_and_services_revenue > 30000000.00`: set `has_ever_exceeded_sme_threshold_since_2012 = true` for the current and all future accounting periods, and apply the flat **20%** CIT rate (`บัญชีอัตราภาษี (2)(ก)`).
    * Only if `has_ever_exceeded_sme_threshold_since_2012 == false` and both current-year caps are $\le \text{THB } 5\text{M}$ and $\le \text{THB } 30\text{M}$, apply the SME progressive schedule (`0%` up to `300,000`; `15%` on `300,000.01–3,000,000`; `20%` above `3,000,000`).
* **`ภ.ง.ด.51` Safe-Harbor Optimizer & Q3/Q4 Drift Monitor (`มาตรา 67 ทวิ, 67 ตรี` & `ป. 50/2537`)**:
  * When preparing `ภ.ง.ด.51` at Mid-Year (Month 6 + 2 months):
    1. Compute the company's actual 6-month annualized net profit projection $\hat{P}_{\text{run-rate}}$.
    2. Retrieve `prior_year_pnd50_net_profit` and `prior_year_pnd50_gross_cit_before_wht` (from the prior 12-month `ภ.ง.ด.50`).
    3. Display a **"Safe Harbor Recommendation (`ป. 50/2537 ข้อ 1`)"** badge showing the exact minimum `ประมาณการกำไรสุทธิ` needed so that either `half_year_gross_tax >= 0.50 * prior_year_pnd50_gross_cit_before_wht` (`ข้อ 1(1)`) or `estimated_net_profit >= prior_year_pnd50_net_profit` (`ข้อ 1(2)`), protecting the SME against the 20% `มาตรา 67 ตรี` penalty regardless of how high Q3–Q4 profits climb!
  * During Months 7–12 (especially when `prior_year_pnd50_gross_cit_before_wht == 0` so the prior-year safe harbor was unavailable): continuously compare YTD actual tax profit against $\hat{P}_{\text{PND51}}$. If `estimated_pnd51_profit < 0.75 * projected_actual_profit` (meaning the $>25\%$ underestimate threshold is breached), alert the user to file an **additional `ภ.ง.ด.51` (`ยื่นเพิ่มเติม`)** before year-end to reduce the 20% penalty to 0.75%–1.5%/month interest under `ท.ป. 81/2542 ข้อ 6`.
* **5-Period Tax Loss Vintage Ledger (`มาตรา 65 ตรี (12)`)**:
  * Maintain a dedicated `tax_loss_vintages` table keyed by `accounting_period_id` (ordered by `period_sequence_no`, NOT calendar years):
    * Store `initial_tax_net_loss` (from `ภ.ง.ด.50 รายการที่ 2 ข้อ 21`), `amount_utilized`, `amount_expired`, and `remaining_available_loss`.
    * Automatically expire any `remaining_available_loss` when `current_period_sequence_no - loss_period_sequence_no > 5`.
    * Apply available losses in strict **FIFO order** (oldest vintage first) on `ภ.ง.ด.51` and `ภ.ง.ด.50 รายการที่ 2 ข้อ 9` before computing the 2% donation caps (`ข้อ 11–12`).

### 5. Confidence

* **High**. Verified directly from `ประมวลรัษฎากร มาตรา 65 ตรี (12), 67 ทวิ, 67 ตรี`, `บัญชีอัตราภาษีเงินได้ (2)(ก)`, `พระราชกฤษฎีกา (ฉบับที่ 530) พ.ศ. 2554` (as amended through `ฉบับที่ 603`), `คำสั่งกรมสรรพากร ที่ ป. 50/2537` (as amended by `ป. 152/2558`), `ข้อหารือ กค 0702/2531`, and the official 2025/2026 `ภ.ง.ด.50` filing instructions.

### 6. Open points

* **Whether Interest Income, FX Gains, or Gain on Disposal of Fixed Assets Counts Toward the THB 30,000,000 SME Cap**: While the text of `พระราชกฤษฎีกา (ฉบับที่ 530) มาตรา 6` and `มาตรา 7` specifies `"มีรายได้จากการขายสินค้าและการให้บริการในรอบระยะเวลาบัญชีไม่เกินสามสิบล้านบาท"` and `มาตรา 4` defines `"สินค้า"` as property held for sale (`ที่มีไว้เพื่อขายเท่านั้น`), Supreme Court decisions and Revenue Department audit manuals occasionally scrutinize whether recurring other operating income incidental to services counts as `"รายได้จากการให้บริการ"`. To protect SMEs near the THB 30M cliff (given the permanent disqualification penalty in `มาตรา 8`), the software should warn the user both when `Sales + Service Revenue` approaches THB 30M AND when `Total Gross Revenue (Sales + Services + Other Income)` approaches THB 30M.

## R-15 — DBD Prescribed Financial-Statement Format for NPAEs (Line Items) and Its Relation to the ภ.ง.ด.50 Schedules; Account Classes Needed

### 1. Answer

* **Governing DBD Financial-Statement Format for NPAEs as of `2026-10-14` (`ประกาศกรมพัฒนาธุรกิจการค้า พ.ศ. 2566`)**:
  * **Primary Regulation**: [ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Flaw%2F2128) (dated 27 October 2023 / `27 ตุลาคม พ.ศ. 2566`, effective for accounting periods beginning on or after **1 January 2024 / `1 มกราคม พ.ศ. 2567`**) and [คำชี้แจงประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Fstorage%2Flaw%2F0fafe207-f3e1-4173-bca7-47c32219a932.pdf) (updated 17 March 2025).
  * **Form Applicable to Thai SME Limited Companies**: **`แบบ 2 บริษัทจำกัด` (`Form 2 — Private Limited Company`)** applying **TFRS for NPAEs (`มาตรฐานการรายงานทางการเงินสำหรับกิจการที่ไม่มีส่วนได้เสียสาธารณะ (ปรับปรุง 2565)`)**. (Registered partnerships use `แบบ 1 ห้างหุ้นส่วนจดทะเบียน`, which has the same asset/liability/income lines except equity is `ส่วนของผู้เป็นหุ้นส่วน`).
  * **Mandatory Component Statements for `แบบ 2 บริษัทจำกัด`**:
    1. **Statement of Financial Position (`งบฐานะการเงิน`)** — Mandatory;
    2. **Income Statement (`งบกำไรขาดทุน`)** — Mandatory, prepared using **either** the **Function of Expense method (`แบบจำแนกค่าใช้จ่ายตามหน้าที่`)** OR the **Nature of Expense method (`แบบจำแนกค่าใช้จ่ายตามธรรมชาติ`)** *(or optionally a Statement of Comprehensive Income `งบกำไรขาดทุนเบ็ดเสร็จ`)*;
    3. **Statement of Changes in Shareholders' Equity (`งบแสดงการเปลี่ยนแปลงส่วนของผู้ถือหุ้น`)** — Mandatory;
    4. **Notes to Financial Statements (`หมายเหตุประกอบงบการเงิน`)** and **Comparative Prior-Period Figures (`ข้อมูลเปรียบเทียบกับปีก่อน`)** — Mandatory. *(Statement of Cash Flows `งบกระแสเงินสด` is optional for NPAEs).*
    * Under `ข้อ 5` of the 2023 Notification, if an entity has no balance or transaction for a prescribed line item, that line item may be omitted from the printed statement (`ให้ตัดรายการย่อนั้นออกได้`).

* **Complete DBD Prescribed Line Items for `แบบ 2 บริษัทจำกัด` (`พ.ศ. 2566`) and Exact Mapping to `แบบ ภ.ง.ด.50` (`รอบระยะเวลาบัญชี 2568/2569`)**:

#### A. Statement of Financial Position (`งบฐานะการเงิน` — DBD `แบบ 2`) vs. `ภ.ง.ด.50 รายการที่ 9`

| DBD `แบบ 2` Line No. & Prescribed Thai Line Item (`ประกาศ กพธ. พ.ศ. 2566`) | English Translation | Maps to `ภ.ง.ด.50 รายการที่ 9` (`ข้อมูลสินทรัพย์ หนี้สิน และส่วนของผู้ถือหุ้น`) | Crucial Split / Granularity Required in Chart of Accounts |
|---|---|---|---|
| **สินทรัพย์ (`ASSETS`)** | | | |
| **1. สินทรัพย์หมุนเวียน (`Current Assets`)** | | **สินทรัพย์หมุนเวียน (`ข้อ 1`)** | |
| `1.1 เงินสดและรายการเทียบเท่าเงินสด` | Cash and cash equivalents | `ข้อ 1(1) เงินสดและเงินฝากธนาคาร` | Direct 1:1 |
| `1.2 เงินลงทุนชั่วคราว` | Temporary investments | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| `1.3 ลูกหนี้การค้าและลูกหนี้หมุนเวียนอื่น` | Trade and other current receivables | **SPLIT REQUIRED!**<br>• Trade AR Net $\rightarrow$ `ข้อ 1(2) ลูกหนี้การค้า - สุทธิ`<br>• Other Current AR (Prepaid expenses, Input VAT, Advances, Accrued income) $\rightarrow$ `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | **Must separate `ลูกหนี้การค้า - สุทธิ` from `ลูกหนี้หมุนเวียนอื่น` in GL!** DBD combines them on line `1.3`, but `ภ.ง.ด.50` isolates Trade AR on `ข้อ 1(2)`. |
| `1.4 มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน - หมุนเวียน` | Current unbilled completed work (Contract assets) | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| `1.5 เงินให้กู้ยืมระยะสั้น` | Short-term loans | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` *(or `ข้อ 2(1)` if to related parties/directors)* | Track related-party/director loans separately |
| `1.6 สินค้าคงเหลือ` | Inventories | `ข้อ 1(3) สินค้าคงเหลือ` *(Must also break down into Finished Goods `รายการที่ 3 ข้อ 1, 8`, Raw Materials `รายการที่ 4 ข้อ 1, 5`, and WIP `รายการที่ 4 ข้อ 7, 16`)* | **Must separate Finished Goods, Raw Materials, WIP, and Allowance for Diminution in Value (`มูลค่าสุทธิที่จะได้รับ`)!** |
| `1.7 สินทรัพย์ภาษีเงินได้ของงวดปัจจุบัน` | Current income tax assets (e.g., WHT / prepaid `ภ.ง.ด.51` refund) | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| `1.8 สินทรัพย์ชีวภาพหมุนเวียน` | Current biological assets *(New in 2023/2024)* | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| `1.9 สินทรัพย์หมุนเวียนอื่น` | Other current assets | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| `1.10 สินทรัพย์ไม่หมุนเวียนที่ถือไว้เพื่อขาย - หมุนเวียน` | Non-current assets held for sale (current) | `ข้อ 1(4) สินทรัพย์หมุนเวียนอื่น` | Direct |
| **2. สินทรัพย์ไม่หมุนเวียน (`Non-Current Assets`)** | | **สินทรัพย์ไม่หมุนเวียน (`ข้อ 2`)** | |
| `2.1 เงินฝากธนาคารที่มีภาระค้ำประกัน` | Pledged bank deposits | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| `2.2–2.5 เงินลงทุนในบริษัทย่อย / การร่วมค้า / บริษัทร่วม / ระยะยาวอื่น` | Investments in subsidiaries, JVs, associates, other long-term investments | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| `2.6 ลูกหนี้การค้าและลูกหนี้ไม่หมุนเวียนอื่น` | Non-current trade and other receivables | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| `2.7 เงินให้กู้ยืมระยะยาว` | Long-term loans | **SPLIT REQUIRED!**<br>• To related parties, directors, shareholders, or employees $\rightarrow$ `ข้อ 2(1) เงินให้กู้ยืมระยะยาวแก่บุคคลหรือกิจการที่เกี่ยวข้องกันหรือกรรมการหรือผู้ถือหุ้นและพนักงาน`<br>• To unrelated third parties $\rightarrow$ `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | **Must separate loans to related parties/directors/shareholders/employees (`ข้อ 2(1)`) from third-party loans!** |
| `2.8 มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน - ไม่หมุนเวียน` | Non-current unbilled completed work | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| `2.9 อสังหาริมทรัพย์เพื่อการลงทุน` | Investment property | `ข้อ 2(2)` (if Land/Building) or `ข้อ 2(5)` | Track Land/Building vs. Other |
| `2.10 ที่ดิน อาคารและอุปกรณ์` | Property, plant and equipment (Net) | **SPLIT REQUIRED!**<br>• Land & Buildings Net $\rightarrow$ `ข้อ 2(2) ที่ดิน และอาคารซึ่งหักค่าสึกหรอและค่าเสื่อมราคาแล้ว`<br>• Machinery, Vehicles, Equipment Net $\rightarrow$ `ข้อ 2(3) ทรัพย์สินอื่นซึ่งหักค่าสึกหรอและค่าเสื่อมราคาแล้ว`<br>• Right-of-use assets $\rightarrow$ `ข้อ 2(4) สิทธิการเช่าและหรือสิทธิการใช้ทรัพย์สิน` | **DBD combines all PP&E on line `2.10`, whereas `ภ.ง.ด.50` splits Land & Buildings (`ข้อ 2(2)`), Other Fixed Assets (`ข้อ 2(3)`), and Leasehold/ROU Assets (`ข้อ 2(4)`)!** |
| `2.11 ค่าความนิยม` & `2.12 สินทรัพย์ไม่มีตัวตน` | Goodwill & Intangible assets | `ข้อ 2(3)` or `ข้อ 2(4)` / `ข้อ 2(5)` | Separate Leasehold Rights (`ข้อ 2(4)`) from Software/Patents (`ข้อ 2(3)`) |
| `2.13 สินทรัพย์ชีวภาพไม่หมุนเวียน` | Non-current biological assets *(New in 2023/2024)* | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| `2.14 สินทรัพย์ภาษีเงินได้รอการตัดบัญชี` | Deferred tax assets | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Optional under `TFRS for NPAEs` |
| `2.15 สินทรัพย์ไม่หมุนเวียนอื่น` & `2.16 สินทรัพย์ไม่หมุนเวียนที่ถือไว้เพื่อขาย` | Other non-current assets | `ข้อ 2(5) สินทรัพย์ไม่หมุนเวียนอื่น` | Direct |
| **หนี้สิน (`LIABILITIES`)** | | | |
| **3. หนี้สินหมุนเวียน (`Current Liabilities`)** | | **หนี้สินหมุนเวียน (`ข้อ 1`)** | |
| `3.1 เงินเบิกเกินบัญชีและเงินกู้ยืมระยะสั้นจากสถาบันการเงิน` | Bank overdrafts and short-term borrowings from financial institutions | `ข้อ 1(1) เงินเบิกเกินบัญชีและเงินกู้ยืมระยะสั้นจากสถาบันการเงิน` | Direct 1:1 |
| `3.2 เจ้าหนี้การค้าและเจ้าหนี้หมุนเวียนอื่น` | Trade and other current payables | **SPLIT REQUIRED!**<br>• Trade AP $\rightarrow$ `ข้อ 1(2) เจ้าหนี้การค้า`<br>• Other Current Payables (Accrued expenses, Output VAT, WHT payable) $\rightarrow$ `ข้อ 1(4) หนี้สินหมุนเวียนอื่น` | **Must separate `เจ้าหนี้การค้า` (`ข้อ 1(2)`) from `เจ้าหนี้หมุนเวียนอื่น / ค่าใช้จ่ายค้างจ่าย` (`ข้อ 1(4)`)!** |
| `3.3 เงินรับล่วงหน้าจากลูกค้าส่วนที่เกินกว่างานส่วนที่เสร็จ - หมุนเวียน` | Current advances received from customers in excess of work completed | `ข้อ 1(4) หนี้สินหมุนเวียนอื่น` | Direct |
| `3.4 ส่วนของหนี้สินระยะยาวที่ถึงกำหนดชำระภายในหนึ่งปี` & `3.5 สัญญาเช่าเงินทุนฯ` & `3.6 เงินกู้ยืมระยะสั้น` | Current portion of long-term debt, finance lease liabilities, and short-term borrowings | `ข้อ 1(3) เงินกู้ยืมระยะสั้นอื่น และส่วนของเงินกู้ยืมระยะยาวที่ถึงกำหนดชำระภายในหนึ่งปี` | Direct |
| `3.7 ภาษีเงินได้นิติบุคคลค้างจ่าย` | Corporate income tax payable | `ข้อ 1(4) หนี้สินหมุนเวียนอื่น` | Direct |
| `3.8 ประมาณการหนี้สินหมุนเวียนสำหรับผลประโยชน์พนักงาน` & `3.9 ประมาณการหนี้สินระยะสั้นอื่น` | Current provisions for employee benefits & other short-term provisions | `ข้อ 1(4) หนี้สินหมุนเวียนอื่น` *(Additions are non-deductible provisions under `มาตรา 65 ตรี (1)` in `รายการที่ 8 ข้อ 4`!)* | Flag provisions for `มาตรา 65 ตรี (1)` tax add-back |
| `3.10 หนี้สินหมุนเวียนอื่น` | Other current liabilities | `ข้อ 1(4) หนี้สินหมุนเวียนอื่น` | Direct |
| **4. หนี้สินไม่หมุนเวียน (`Non-Current Liabilities`)** | | **หนี้สินไม่หมุนเวียน (`ข้อ 2`)** | |
| `4.1 เงินกู้ยืมระยะยาว` | Long-term borrowings | `ข้อ 2(1) เงินกู้ยืมระยะยาว` | Direct 1:1 |
| `4.2–4.8 หนี้สินตามสัญญาเช่าเงินทุน / เจ้าหนี้ไม่หมุนเวียน / เงินรับล่วงหน้า / หนี้สินภาษีรอตัดบัญชี / ประมาณการหนี้สินไม่หมุนเวียน / อื่น` | Finance lease liabilities, non-current payables, provisions, other non-current liabilities | `ข้อ 2(2) หนี้สินไม่หมุนเวียนอื่น` | Direct |
| **5. ส่วนของผู้ถือหุ้น (`SHAREHOLDERS' EQUITY`)** | | **ส่วนของผู้ถือหุ้น (`รายการที่ 9`)** | |
| `5.1 ทุนเรือนหุ้น` (`5.1.1 ทุนจดทะเบียน`, `5.1.2 ทุนที่ชำระแล้ว` — `หุ้นบุริมสิทธิ` & `หุ้นสามัญ`) | Share capital (Registered & Paid-up — Preferred & Ordinary) | `ข้อ 1 ทุนจดทะเบียน` & `ข้อ 2 ทุนที่ชำระแล้ว` | Direct 1:1 |
| `5.2 ส่วนเกินมูลค่าหุ้น`, `5.3 ส่วนเกิน (ต่ำกว่า) ทุนอื่น`, `5.5–5.7 องค์ประกอบอื่น` | Share premium, other capital surplus/deficit, other equity components | `ข้อ 4 อื่น ๆ` | Direct |
| `5.4 กำไร (ขาดทุน) สะสม` (`5.4.1 จัดสรรแล้ว - ทุนสำรองตามกฎหมาย / อื่น ๆ`, `5.4.2 ยังไม่ได้จัดสรร`) | Retained earnings (Appropriated — Legal Reserve / Other; Unappropriated) | `ข้อ 3 กำไร (ขาดทุน) สะสม` (`(1) จัดสรรแล้ว`, `(2) ยังไม่ได้จัดสรร`) | Direct 1:1 |

#### B. Income Statement (`งบกำไรขาดทุน` — DBD `แบบ 2`) vs. `ภ.ง.ด.50 รายการที่ 1, 3, 4, 5, 6, 7, 8`

| DBD `แบบ 2` Income Statement Line (By Function `2.2` / By Nature `2.1`) | How `แบบ ภ.ง.ด.50` Breaks This Down (`รายการที่ 1` and `รายการที่ 3–8`) | Account Sub-Classes Required in Chart of Accounts |
|---|---|---|
| **1. `รายได้จากการขายหรือการให้บริการ`** *(Revenue from sales or services)* | **`รายการที่ 1 ข้อ 1`**: `รายได้โดยตรงจากการประกอบกิจการ` | • `4110` Revenue from Sale of Goods (`VAT 7% / 0% / Exempt`)<br>• `4120` Revenue from Provision of Services |
| **2. `รายได้อื่น`** *(Other income)* | **`รายการที่ 1 ข้อ 2`** (`รายได้อื่น`) derived from **`รายการที่ 5` (`รายละเอียดรายได้อื่น` — 7 lines)**:<br>• `ข้อ 1` `กำไรจากการจำหน่ายทรัพย์สิน` (Gain on asset disposal)<br>• `ข้อ 2` `กำไรจากอัตราแลกเปลี่ยนเงินตราต่างประเทศ` (FX gain)<br>• `ข้อ 3` `ดอกเบี้ยรับ` (Interest income)<br>• `ข้อ 4` `เงินปันผลรับ` (Dividend income — and exempt portion in `รายการที่ 2 ข้อ 5`)<br>• `ข้อ 5` `เงินชดเชยภาษีอากร` (Tax compensation)<br>• `ข้อ 6` `รายได้อื่น` (Other income) | Must maintain at least **6 distinct `Other Income` sub-classes** matching `รายการที่ 5 ข้อ 1–6`! |
| **3. `ต้นทุนขายหรือต้นทุนการให้บริการ`** *(Cost of sales or cost of services)* | **`รายการที่ 1 ข้อ 4`** (`ต้นทุนขายหรือต้นทุนการให้บริการ`) derived from:<br>• **`รายการที่ 3` (Trading / Finished Goods COGS — 10 lines)**: `1. สินค้าสำเร็จรูปต้นงวด`, `2. ซื้อสินค้า`, `3. ต้นทุนการผลิต/บริการจากรายการที่ 4`, `4. ค่าสิทธิ์/กู๊ดวิลล์`, `5. ค่าใช้จ่ายในการซื้ออื่น`, `8. หัก สินค้าสำเร็จรูปปลายงวด`<br>• **`รายการที่ 4` (Manufacturing / Service Cost — 17 lines)**: `1–6. วัตถุดิบใช้ไป (ต้นงวด + ซื้อ + ค่าขนส่งเข้า − ปลายงวด)`, `7 & 16. งานระหว่างทำต้นงวด/ปลายงวด`, `8. เงินเดือนและค่าแรงงานทางตรง`, `9. ค่าสิทธิ์`, `10. ค่าเชื้อเพลิง`, `11. ค่าภาชนะบรรจุ`, `12. ค่าสึกหรอและค่าเสื่อมราคา`, `13. ค่าใช้จ่ายในการผลิตหรือบริการอื่น` | Even if the SME presents its DBD Income Statement "By Function", the GL **must** classify manufacturing/service costs by nature (`Direct Materials`, `Freight-In`, `Direct Labor`, `Royalties`, `Fuel`, `Packaging`, `Cost Depreciation`, `Other Overhead`) to populate `ภ.ง.ด.50 รายการที่ 3–4`! |
| **4. `ค่าใช้จ่ายในการขาย`** & **5. `ค่าใช้จ่ายในการบริหาร`** *(Selling & Administrative expenses)* | **`รายการที่ 1 ข้อ 5`** (`ค่าใช้จ่ายในการขายและบริหาร`) derived from **`รายการที่ 7` (24 lines!)**:<br>`1. ค่าใช้จ่ายเกี่ยวกับพนักงาน`, `2. ค่าตอบแทนกรรมการ`, `3. ค่าไฟฟ้า น้ำประปา และโทรศัพท์`, `4. ค่ายานพาหนะและค่าเดินทาง ค่าที่พัก`, `5. ค่าขนส่ง`, `6. ค่าเช่า`, `7. ค่าซ่อมแซม`, `8. ค่ารับรอง`, `9. ค่านายหน้า ค่าโฆษณา และค่าส่งเสริมการขาย`, `10. ค่าภาษีธุรกิจเฉพาะ`, `11. ค่าภาษีอากรอื่น`, `12. ต้นทุนทางการเงิน (ดอกเบี้ยดำเนินงาน)`, `13. ค่าทำบัญชี`, `14. ค่าสอบบัญชี`, `15. เงินบริจาคพรรคการเมือง`, `16. เงินกุศลสาธารณะ`, `17. เงินสนับสนุนการศึกษา/กีฬา`, `18. ค่าที่ปรึกษา`, `19. ค่าธรรมเนียมอื่น`, `20. หนี้สูญ`, `21. ค่าสึกหรอและค่าเสื่อมราคา`, `22. ค่าใช้จ่ายในการขายและบริหารอื่น`, `23. รายจ่ายที่มีสิทธิหักได้เพิ่มขึ้น` | The default SME Chart of Accounts **must provide at least 23 distinct SG&A expense sub-classes** mapped 1-to-1 to `ภ.ง.ด.50 รายการที่ 7 ข้อ 1–23`! |
| **6. `ค่าใช้จ่ายอื่น`** & **9. `ต้นทุนทางการเงิน`** *(Other expenses & Finance costs)* | **`รายการที่ 1 ข้อ 6`** (`รายจ่ายอื่น`) derived from **`รายการที่ 6` (5 lines)**:<br>• `ข้อ 1` `ขาดทุนจากการจำหน่ายทรัพย์สิน` (Loss on asset disposal)<br>• `ข้อ 2` `ขาดทุนจากอัตราแลกเปลี่ยนเงินตราต่างประเทศ` (FX loss)<br>• `ข้อ 3` `ต้นทุนทางการเงิน` (Non-operating finance costs — note operating finance costs go to `รายการที่ 7 ข้อ 12`)<br>• `ข้อ 4` `รายจ่ายอื่น` | Maintain separate sub-classes for `Loss on Disposal`, `FX Loss`, `Operating Interest (รายการที่ 7 ข้อ 12)`, and `Non-Operating Finance Cost (รายการที่ 6 ข้อ 3)`. |
| **11. `ภาษีเงินได้`** *(Corporate Income Tax expense)* | Added back on **`รายการที่ 8 ข้อ 1 (`ค่าภาษีเงินได้`)`** (`มาตรา 65 ตรี (6)`) | Map to `รายการที่ 8 ข้อ 1`. |

### 2. Legal basis

* [ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Flaw%2F2128) (and [คำชี้แจงประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Fstorage%2Flaw%2F0fafe207-f3e1-4173-bca7-47c32219a932.pdf), `แบบ 2 บริษัทจำกัด`), issued by the Director-General of the Department of Business Development (`อธิบดีกรมพัฒนาธุรกิจการค้า`) under `พระราชบัญญัติการบัญชี พ.ศ. 2543 มาตรา 11 วรรคสาม`, dated 27 October 2023 (`27 ตุลาคม พ.ศ. 2566`), published in the Royal Gazette on 14 November 2023 (`14 พฤศจิกายน พ.ศ. 2566`), effective for accounting periods beginning on or after **1 January 2024 (`1 มกราคม พ.ศ. 2567`)**.
  > "ให้ใช้บังคับสำหรับการจัดทำงบการเงินที่มีรอบปีบัญชีเริ่มต้นในหรือหลังวันที่ 1 มกราคม พ.ศ. 2567 เป็นต้นไป"

* [วิธีกรอกแบบแสดงรายการภาษีเงินได้บริษัทหรือห้างหุ้นส่วนนิติบุคคล (ภ.ง.ด.50) สำหรับรอบระยะเวลาบัญชีที่เริ่มในหรือหลังวันที่ 1 มกราคม พ.ศ. 2568](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2Ffileadmin%2Ftax_pdf%2Fcit%2F2568%2F300169Ins50.pdf), `รายการที่ 1` through `รายการที่ 9`, issued by the Revenue Department (`กรมสรรพากร`).

### 3. Amendments

* **[ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566](https://www.google.com/search?q=https%3A%2F%2Fwww.dbd.go.th%2Flaw%2F2128) (Effective for accounting periods starting on or after 1 January 2024 / `1 มกราคม พ.ศ. 2567`)**: **Directly changes the answer!** This notification repealed and replaced `ประกาศกรมพัฒนาธุรกิจการค้า พ.ศ. 2554`, `(ฉบับที่ 2) พ.ศ. 2559`, and `(ฉบับที่ 3) พ.ศ. 2562`. Key changes enacted by the 2023 (`พ.ศ. 2566`) notification for `แบบ 2 บริษัทจำกัด` (NPAEs) in response to **TFRS for NPAEs (Revised 2022)**:
  1. Added **`1.8 สินทรัพย์ชีวภาพหมุนเวียน` (Current biological assets)** and **`2.13 สินทรัพย์ชีวภาพไม่หมุนเวียน` (Non-current biological assets)** to accommodate the new Agriculture chapter (`บทที่ 22 เกษตรกรรม`) in TFRS for NPAEs.
  2. Combined Trade and Other Receivables into **`1.3 ลูกหนี้การค้าและลูกหนี้หมุนเวียนอื่น`** (and `2.6` non-current) and Trade and Other Payables into **`3.2 เจ้าหนี้การค้าและเจ้าหนี้หมุนเวียนอื่น`** (and `4.3` non-current) on the face of the Balance Sheet (with breakdown in the Notes).
  3. Standardized construction/service contract balances into **`1.4 / 2.8 มูลค่าของงานส่วนที่เสร็จแต่ยังไม่ถึงกำหนดเรียกชำระเงิน`** (Asset) and **`3.3 / 4.4 เงินรับล่วงหน้าจากลูกค้าส่วนที่เกินกว่างานส่วนที่เสร็จ`** (Liability).
  4. Added optional support for presenting a Statement of Comprehensive Income (`งบกำไรขาดทุนเบ็ดเสร็จ`) and added `5.6 องค์ประกอบอื่นของส่วนของผู้ถือหุ้น` (Other components of equity, e.g., land revaluation surplus or foreign branch translation differences).

### 4. Software implications

* **Multi-Dimensional Account Tagging Architecture (`COA Mapping Schema`)**:
  * Do **not** rely on account numbers alone (e.g., `1xxx–5xxx`) to generate both DBD financial statements and `ภ.ง.ด.50`. Every General Ledger account in the software must store **four explicit classification attributes**:
    1. `account_class`: `ASSET`, `LIABILITY`, `EQUITY`, `REVENUE`, `EXPENSE`
    2. `dbd_form2_line_code`: Maps to the exact `ประกาศ กพธ. พ.ศ. 2566 แบบ 2` Balance Sheet code (`BS_1_1` through `BS_5_7`), Income Statement by Function code (`IS_FUNC_1` through `IS_FUNC_12`), and Income Statement by Nature code (`IS_NAT_1` through `IS_NAT_15`), plus the corresponding **DBD e-Filing XBRL taxonomy element** (`DBD e-Filing`).
    3. `pnd50_line_code`: Maps to the exact `แบบ ภ.ง.ด.50` schedule and line (`PND50_SCH3_1..10`, `PND50_SCH4_1..17`, `PND50_SCH5_1..6`, `PND50_SCH6_1..4`, `PND50_SCH7_1..23`, `PND50_SCH8_1..6`, `PND50_SCH9_BS_...`).
    4. `cit_tax_treatment`:
       * `DEDUCTIBLE_100` (Standard deductible expense)
       * `ADD_BACK_65_TRI_CIT` (`รายการที่ 8 ข้อ 1` — CIT expense)
       * `CAPPED_ENTERTAINMENT_65_TRI_4` (`รายการที่ 7 ข้อ 8` & `รายการที่ 8 ข้อ 2` — auto-compute 0.3% of max(Gross Revenue, Paid-up Capital) capped at THB 10M, and auto-add back excess!)
       * `ADD_BACK_BAD_DEBT_65_TRI_9` (`รายการที่ 8 ข้อ 3` — bad debt not meeting `กฎกระทรวง ฉบับที่ 186 / 374`)
       * `ADD_BACK_PROVISION_65_TRI_1` (`รายการที่ 8 ข้อ 4` — employee benefit provision, warranty provision, inventory/AR allowance)
       * `ADD_BACK_OTHER_65_TRI` (`รายการที่ 8 ข้อ 6` — fines/penalties `ม.65 ตรี (6)`, forbidden input VAT `ม.65 ตรี (6 ทวิ)`, unsubstantiated expenses `ม.65 ตรี (18)`, excess depreciation `ม.65 ทวิ (2)`)
       * `CHARITY_DONATION_2PCT` (`รายการที่ 7 ข้อ 16` — auto-add back on `รายการที่ 2 ข้อ 3` and deduct up to 2% of net profit on `ข้อ 11`)
       * `EDU_SPORT_DONATION_2PCT` (`รายการที่ 7 ข้อ 17` — 2x deduction capped at 2% of net profit on `ข้อ 12`)
* **Granular Default Chart of Accounts (Out-of-the-Box Seed Data)**:
  * Seed the default SME Chart of Accounts with separate accounts for:
    * `Trade Receivables` vs. `Other Current Receivables` (so DBD combines them into `1.3` while `ภ.ง.ด.50` splits them into `1(2)` and `1(4)`).
    * `Trade Payables` vs. `Other Current Payables / Accrued Expenses` (so DBD combines them into `3.2` while `ภ.ง.ด.50` splits them into `1(2)` and `1(4)`).
    * `Land & Buildings` vs. `Machinery, Vehicles & Office Equipment` vs. `Leasehold Rights / ROU Assets` (so DBD combines them into `2.10 / 2.12` while `ภ.ง.ด.50` splits them into `2(2)`, `2(3)`, and `2(4)`).
    * All **23 SG&A lines** of `ภ.ง.ด.50 รายการที่ 7` (specifically isolating `ค่าตอบแทนกรรมการ`, `ค่ารับรอง`, `ค่าทำบัญชี`, and `ค่าสอบบัญชี`, which are mandatory standalone rows on `ภ.ง.ด.50`).

### 5. Confidence

* **High**. Verified word-for-word against the official `ประกาศกรมพัฒนาธุรกิจการค้า เรื่อง กำหนดรายการย่อที่ต้องมีในงบการเงิน พ.ศ. 2566` (`แบบ 2 บริษัทจำกัด`), `คำชี้แจงประกาศกรมพัฒนาธุรกิจการค้า พ.ศ. 2566` (updated 17 March 2025), and the official Revenue Department `วิธีกรอกแบบ ภ.ง.ด.50` (`รายการที่ 1–9`).

### 6. Open points

* **Function vs. Nature Dual-Tracking for Cost of Sales (`รายการที่ 4`) and SG&A (`รายการที่ 7`)**: If an SME uses a pure "By Function" Chart of Accounts without cost-center / department tags, or a pure "By Nature" Chart of Accounts without functional tags (`COST_OF_PRODUCTION`, `SELLING`, `ADMIN`), it cannot simultaneously render DBD `แบบ 2.2 (ตามหน้าที่)` and `ภ.ง.ด.50 รายการที่ 4 & รายการที่ 7` (which require both functional separation between Cost vs. SG&A AND nature breakdown within each). Therefore, the software should either maintain separate natural accounts under `51xx Cost of Sales/Services` and `52xx/53xx Selling & Admin` OR attach a mandatory `function_department_tag` (`COST`, `SELLING`, `ADMIN`) to every expense journal line.

## R-16 — Selling a Used Fixed Asset: VAT and Tax-Invoice Duty for a VAT-Registered Company; Depreciation Rules (ม.65 ทวิ(2), Rate Caps) and First-Month Proration

### 1. Answer

* **Part A — Selling a Used Fixed Asset: VAT and Tax-Invoice Duty for a VAT-Registered Company**:
  * **1. General Rule — Subject to 7% Output VAT & Full Tax Invoice Duty ([ประมวลรัษฎากร มาตรา 77/1(8)–(9), มาตรา 77/2(1)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), [มาตรา 86](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), & [ข้อหารือ กค 0706/พ./9916](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25567.html))**:
    * Under [ประมวลรัษฎากร มาตรา 77/1(9)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), `"สินค้า"` (Goods) is defined broadly as **"all tangible and intangible property capable of having a value and being appropriated, whether held for sale, for use, or for any other purpose (`ไม่ว่าจะมีไว้เพื่อขาย เพื่อใช้ หรือเพื่อการใด ๆ`)"**.
    * Consequently, when a VAT-registered company sells **any used fixed asset (`การขายทรัพย์สินที่ใช้ในการประกอบกิจการ`)**—such as used computers, office furniture, machinery, tools, delivery trucks, or scrap—that was used in its VAT-taxable business, the disposal is a **sale of goods under `มาตรา 77/2(1)`**.
    * The VAT-registered company **MUST**:
      1. Charge **7% Output VAT (`ภาษีขาย`)** on the actual selling price (`ราคาที่ขายจริง ณ วันที่ขาย`, provided it is not below market value without justifiable cause under `มาตรา 79/3`—e.g., selling damaged/obsolete equipment at fair second-hand market value is accepted under [ข้อหารือ กค 0706/พ./9916](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25567.html) even if below Net Book Value);
      2. Issue a **full tax invoice (`ใบกำกับภาษี`)** to the buyer immediately when the tax point arises (delivery or earlier payment under `มาตรา 78(1)` and `มาตรา 86`); and
      3. Report the **full selling price (excluding VAT)** in `รายงานภาษีขาย` and `แบบ ภ.พ.30 Line 1` (`ยอดขายที่ต้องเสียภาษี`).
  * **2. The Used Passenger Car Trap (`การขายรถยนต์นั่งที่ใช้แล้ว`)**:
    * Even though a VAT-registered SME was **barred from claiming Input VAT** when it purchased a passenger car with $\le 10$ seats (`มาตรา 82/5(6)` & `ประกาศอธิบดีฯ VAT (ฉบับที่ 42) ข้อ 2(1)`), the Revenue Code provides **NO Output VAT exemption** when that VAT-registered company later sells the used passenger car! Because the car was used in its VAT-registered business and is `"สินค้าที่มีไว้เพื่อใช้"` under `มาตรา 77/1(9)`, the company **must still charge 7% Output VAT on the selling price of the used passenger car and issue a `ใบกำกับภาษี`**!
  * **3. Statutory Exceptions Where Selling a Used Fixed Asset Is NOT Subject to VAT**:
    1. **Fixed Asset Used Exclusively in a VAT-Exempt Business ([ข้อหารือ กค 0702/พ./4939](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F43190.html))**: If a company operates a VAT-exempt business (e.g., domestic land transport under `มาตรา 81(1)(ณ)`) alongside a VAT-taxable business, and sells a fixed asset (e.g., a tractor-trailer truck) that was **used 100% exclusively in the VAT-exempt business**, the sale is exempt from VAT and no tax invoice may be issued.
    2. **Sale of Land (`ที่ดิน`) or Immovable Property (`อสังหาริมทรัพย์`)**: Selling land or buildings is subject to Specific Business Tax (`ภาษีธุรกิจเฉพาะ มาตรา 91/2(6)` if sold within 5 years or in a commercial manner) and is **exempt from VAT under `มาตรา 77/3`**.
    3. **Non-VAT-Registered Company**: A non-VAT SME selling a used fixed asset does not charge VAT and issues only a `ใบเสร็จรับเงิน` (and note: revenue from selling a used fixed asset held *for use* `มีไว้เพื่อใช้` does not count as goods held *for sale* `มีไว้เพื่อขาย` under CIT SME rules, though in VAT `มาตรา 77/1(9)` includes property held for use).

* **Part B — Tax Depreciation Rules (`มาตรา 65 ทวิ (2)`, [พระราชกฤษฎีกา (ฉบับที่ 145) พ.ศ. 2527](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2369.html), & [คำสั่งกรมสรรพากร ที่ ป. 3/2527](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3618.html)) and First-Month Proration**:
  * **1. Core Statutory Principles (`มาตรา 65 ทวิ (2)`, `พ.ร.ฎ. (ฉบับที่ 145) มาตรา 3, 4, 5, 7, 8`, & `ป. 3/2527`)**:
    * **Accounting Rate Ceiling (`พ.ร.ฎ. (ฉบับที่ 145) มาตรา 3` & `ป. 3/2527 ข้อ 2`)**: A company may deduct tax depreciation **no higher than the rate it actually charges in its financial accounting books (`ต้องไม่เกินอัตราที่ผู้มีเงินได้ใช้อยู่ในทางบัญชี`)**, and **no higher than the statutory maximum rate caps in `พ.ร.ฎ. (ฉบับที่ 145)`**. If a company's accounting depreciation rate is *higher* than the tax cap (e.g., depreciating office equipment at 25% in accounting vs. 20% tax cap), the 5% excess must be added back on `ภ.ง.ด.50 รายการที่ 8 ข้อ 6`. Conversely, if its accounting rate is *lower* than the tax cap (e.g., 10% in accounting vs. 20% tax cap), tax depreciation is capped at the lower 10% accounting rate (`ให้หักเพียงเท่าอัตราตามวิธีการทางบัญชี`) unless using a specific statutory incentive!
    * **Minimum Residual Value of THB 1.00 (`พ.ร.ฎ. (ฉบับที่ 145) มาตรา 8` & `ป. 3/2527 ข้อ 8`)**: In the final year of depreciation, a company must leave a residual value of **at least THB 1.00 (`อย่างน้อยหนึ่งบาท`)** on its books until the asset is physically disposed of or written off (except for assets transferred into a Petrochemical Book Value account).
    * **Passenger Car Cost Cap of THB 1,000,000 (`พ.ร.ฎ. (ฉบับที่ 145) มาตรา 5` & `ป. 3/2527 ข้อ 8`)**: For a passenger car or bus with **$\le 10$ seats (`รถยนต์นั่งหรือรถยนต์โดยสารที่มีที่นั่งไม่เกินสิบคน`)** (unless operated by a car-rental/car-sales business), the depreciable tax cost base (including non-creditable 7% Input VAT under `พ.ร.ฎ. 243`) is **capped at THB 1,000,000 (`ไม่เกินหนึ่งล้านบาท`)**. Any acquisition cost above THB 1,000,000 cannot be depreciated for tax purposes, and when the car is eventually sold, the tax Net Book Value deducted against the selling price is `Actual Total Acquisition Cost − Cumulative Tax Depreciation Claimed on the THB 1,000,000 Base` (`ป. 3/2527 ข้อ 8`)!
    * **Hire-Purchase Instalment Limit (`พ.ร.ฎ. (ฉบับที่ 145) มาตรา 7` & `ป. 3/2527 ข้อ 7`)**: For an asset acquired under a hire-purchase or instalment contract, annual depreciation is computed on the total contract cost (cash price + HP interest), **but cumulative depreciation deducted from Period 1 through Period $k$ cannot exceed the cumulative hire-purchase instalments payable from Period 1 through Period $k$**!
  * **2. Statutory Maximum Depreciation Rate Caps (`พ.ร.ฎ. (ฉบับที่ 145) มาตรา 4, มาตรา 4 จัตวา, 4 เบญจ, 4 ฉ`)**:

| Asset Category (`ประเภททรัพย์สินตาม พ.ร.ฎ. (ฉบับที่ 145) พ.ศ. 2527`) | Max Annual Tax Depreciation Rate (`ร้อยละต่อปี`) | Minimum Tax Useful Life | Special SME Accelerated / Initial Allowance (`พ.ร.ฎ. 145 มาตรา 4 จัตวา, 4 เบญจ, 4 ฉ` — SME with Fixed Assets Excl. Land $\le \text{THB } 200\text{M}$ & Employees $\le 200$) |
|---|---|---|---|
| **1. Permanent Buildings (`อาคารถาวร` — `มาตรา 4(1)`)** | **5%** | 20 years | For **Factory Buildings (`อาคารโรงงาน` — `มาตรา 4 เบญจ`)**: **25% initial depreciation on acquisition date**, remaining 75% at $\le 5\%$/year |
| **2. Temporary Buildings (`อาคารชั่วคราว` — `มาตรา 4(1)`)** | **100%** | 1 year | 100% |
| **3. Depletable Natural Resources (`แหล่งทรัพยากรธรรมชาติที่สูญสิ้นไปได้` — `มาตรา 4(2)`)** | **5%** | 20 years | N/A |
| **4. Leasehold Rights (`สิทธิการเช่า` — `มาตรา 4(3)`)**:<br>• No written contract, or contract allows unlimited renewals<br>• Written contract with no renewal or limited renewals | <br>**10%**<br>**$\frac{100}{\text{Initial Term} + \text{Renewal Years}}\%$** | <br>10 years<br>Contract + Renewal years | N/A |
| **5. Intangible Rights: Formulas, Goodwill, Trademarks, Licenses, Patents, Copyrights (`มาตรา 4(4)`)**:<br>• Unlimited usage period<br>• Limited usage period | <br>**10%**<br>**$\frac{100}{\text{Usage Years}}\%$** | <br>10 years<br>Usage years | N/A |
| **6. Computer Hardware, Peripherals & Computer Software (`ทรัพย์สินประเภทคอมพิวเตอร์และโปรแกรมคอมพิวเตอร์` — `มาตรา 4 จัตวา`)** | **Within 3 accounting periods ($\approx 33.\overline{3}\%$/year)** (`มาตรา 4 จัตวา (1)`) | 3 accounting periods | **40% initial depreciation on acquisition date**, remaining 60% depreciated over **3 accounting periods** (`มาตรา 4 จัตวา (2)`) |
| **7. All Other Depreciable Assets Excluding Land & Inventory (`ทรัพย์สินอย่างอื่นนอกจากที่ดินและสินค้า` — Machinery, Vehicles, Furniture, Office Equipment — `มาตรา 4(5)`)** | **20%** *(Passenger cars $\le 10$ seats capped on THB 1,000,000 cost base per `มาตรา 5`)* | 5 years | For **Machinery & Machinery Accessories (`เครื่องจักรและอุปกรณ์ของเครื่องจักร` — `มาตรา 4 ฉ`)**: **40% initial depreciation on acquisition date**, remaining 60% at $\le 20\%$/year |

  * **3. First-Month / Acquisition-Year Proration — Mandatory Exact Daily Proration (`เฉลี่ยเป็นรายวัน` — [พ.ร.ฎ. (ฉบับที่ 145) มาตรา 4 วรรคหนึ่ง](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2369.html) & [คำสั่งกรมสรรพากร ที่ ป. 3/2527 ข้อ 3–4](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3618.html))**:
    * **No Full-Month or Half-Year Convention Allowed for Tax**: Under `พระราชกฤษฎีกา (ฉบับที่ 145) มาตรา 4 วรรคหนึ่ง` (`"ให้คำนวณหักตามระยะเวลาที่ได้ทรัพย์สินนั้นมาในแต่ละรอบระยะเวลาบัญชี"`) and **[คำสั่งกรมสรรพากร ที่ ป. 3/2527 ข้อ 3](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3618.html)**, if an asset is acquired (and ready for its intended use `พร้อมใช้งานได้ตามประสงค์`) part-way through an accounting period—or disposed of part-way through an accounting period—tax depreciation for that period **MUST be prorated by the exact number of calendar days held in that accounting period (`คำนวณเป็นรายวัน`)**:
      $$\text{First-Period Tax Depreciation} = \text{DepreciableCost} \times \text{AnnualRate} \times \frac{\text{DaysHeldInPeriod}}{\text{DaysInYear } (365 \text{ or } 366)}$$
      where $\text{DaysHeldInPeriod} = (\text{PeriodEndDate} - \text{ReadyForUseDate}) + 1$ (inclusive of both the ready-for-use date and the last day of the period).
    * *Official Example from `คำสั่งกรมสรรพากร ที่ ป. 3/2527 ข้อ 3`*: A calendar-year company (`1 Jan – 31 Dec`) buys a truck on **1 December** for THB 500,000 and depreciates it at 20% per year. Because the company held the truck for **31 days** in that accounting period (`1 Dec – 31 Dec`), the maximum tax depreciation for the first year is:
      $$\frac{31 \times 500,000 \times 20}{365 \times 100} = \text{THB } 8,493.15$$
    * **Short Accounting Period Proration (`ป. 3/2527 ข้อ 4`)**: Similarly, if a company's accounting period itself is shorter than 12 months (e.g., 184 days in its first year of incorporation), annual depreciation on all assets is prorated by $\frac{\text{Days in Accounting Period}}{365 \text{ (or } 366)}$.

### 2. Legal basis

* [ประมวลรัษฎากร](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5205.html), `มาตรา 77/1(8)–(9)`, `มาตรา 77/2(1)`, `มาตรา 77/3`, [มาตรา 86](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5208.html), and [มาตรา 65 ทวิ (2)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F5939.html), enacted by the National Legislative Assembly (`สภานิติบัญญัติแห่งชาติ`).
  > "(9) สินค้า หมายความว่า ทรัพย์สินที่มีรูปร่างและไม่มีรูปร่างที่อาจมีราคาและถือเอาได้ ไม่ว่าจะมีไว้เพื่อขาย เพื่อใช้ หรือเพื่อการใด ๆ"

* [พระราชกฤษฎีกา ออกตามความในประมวลรัษฎากร ว่าด้วยการหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน (ฉบับที่ 145) พ.ศ. 2527](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F2369.html), `มาตรา 3`, `มาตรา 4`, `มาตรา 4 จัตวา`, `มาตรา 4 เบญจ`, `มาตรา 4 ฉ`, `มาตรา 5`, `มาตรา 7`, `มาตรา 8`, issued under `มาตรา 65 ทวิ (2)`, given on 27 December 1983 (`27 ธันวาคม พ.ศ. 2526`), published 31 December 1983, effective for accounting periods ending on or after 31 December 1984 (`31 ธันวาคม พ.ศ. 2527`) (consolidated with amendments through `พ.ร.ฎ. (ฉบับที่ 473) พ.ศ. 2551`, `พ.ร.ฎ. (ฉบับที่ 505) พ.ศ. 2553`, and `พ.ร.ฎ. (ฉบับที่ 620) พ.ศ. 2559`).
  > "ในกรณีที่รอบระยะเวลาบัญชีใดไม่เต็มสิบสองเดือน ให้เฉลี่ยตามส่วนสำหรับรอบระยะเวลาบัญชีนั้น ทั้งนี้ ไม่เกินอัตราร้อยละของมูลค่าต้นทุนตามประเภทของทรัพย์สินดังต่อไปนี้ โดยให้คำนวณหักตามระยะเวลาที่ได้ทรัพย์สินนั้นมาในแต่ละรอบระยะเวลาบัญชี"

* [คำสั่งกรมสรรพากร ที่ ป. 3/2527 เรื่อง การหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน ตามพระราชกฤษฎีกาออกตามความในประมวลรัษฎากร ว่าด้วยการหักค่าสึกหรอและค่าเสื่อมราคาของทรัพย์สิน (ฉบับที่ 145) พ.ศ. 2527](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F3618.html), `ข้อ 1–9`, issued by the Revenue Department (`กรมสรรพากร`), dated 6 June 1984 (`6 มิถุนายน พ.ศ. 2527`).
  > "ในการคำนวณหักค่าสึกหรอและค่าเสื่อมราคา ในรอบระยะเวลาบัญชีที่ทรัพย์สินนั้นได้มา ต้องคำนวณหักตามระยะเวลาที่ได้ทรัพย์สินนั้นมาในแต่ละรอบระยะเวลาบัญชีเป็นรายวัน"

* [ข้อหารือกรมสรรพากร ที่ กค 0706/พ./9916 เรื่อง ภาษีมูลค่าเพิ่ม และภาษีเงินได้นิติบุคคล กรณีการขายทรัพย์สินต่ำกว่าราคาตลาด](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F25567.html) (dated 7 November 2003 / `7 พฤศจิกายน พ.ศ. 2546`) and [ข้อหารือกรมสรรพากร ที่ กค 0702/พ./4939 เรื่อง ภาษีมูลค่าเพิ่ม กรณีการขายทรัพย์สินที่ใช้ในกิจการที่ไม่อยู่ในบังคับต้องเสียภาษีมูลค่าเพิ่ม](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F43190.html) (dated 29 June 2010 / `29 มิถุนายน พ.ศ. 2553`), issued by the Revenue Department (`กรมสรรพากร`).

### 3. Amendments

* Between 2020 and 2026, there have been **no statutory or Royal Decree amendments** to the permanent baseline depreciation rules in `พระราชกฤษฎีกา (ฉบับที่ 145) พ.ศ. 2527` (`มาตรา 4`, `4 จัตวา`, `4 เบญจ`, `4 ฉ`, `5`, `7`, `8`), `คำสั่งกรมสรรพากร ที่ ป. 3/2527`, or the VAT treatment of selling used fixed assets (`มาตรา 77/1(9)`).
* However, temporary Royal Decrees enacted between 2020 and 2026 granted time-limited **additional CIT deductions (`หักรายจ่ายได้ 1.5 เท่า หรือ 2 เท่า` — recorded on `ภ.ง.ด.50 รายการที่ 7 ข้อ 23 / รายการที่ 2 ข้อ 7`)** on top of normal `พ.ร.ฎ. (ฉบับที่ 145)` depreciation for specific qualifying capital investments (such as `พ.ร.ฎ. (ฉบับที่ 695) พ.ศ. 2563` for machinery, `พ.ร.ฎ. (ฉบับที่ 779) พ.ศ. 2566` for e-Tax/e-Withholding systems, and 2025–2026 SME digital software/cloud/commercial EV investment decrees), without altering how baseline asset book value or `พ.ร.ฎ. (ฉบับที่ 145)` depreciation is calculated.

### 4. Software implications

* **Fixed-Asset Register (`ทะเบียนทรัพย์สินถาวร`) Schema & Daily Proration Engine**:
  * Every fixed asset record must store:
    * `asset_category` (`LAND_NON_DEPRECIABLE`, `BUILDING_PERMANENT_5PCT`, `BUILDING_TEMP_100PCT`, `LEASEHOLD_RIGHT`, `INTANGIBLE_PATENT_COPYRIGHT`, `COMPUTER_HARDWARE_SOFTWARE_3YR`, `PASSENGER_CAR_LE_10_SEATS`, `MACHINERY_EQUIPMENT_VEHICLE_20PCT`)
    * `vat_business_usage` (`VAT_TAXABLE_OR_MIXED`, `VAT_EXEMPT_EXCLUSIVE`)
    * `acquisition_date` and `ready_for_use_date` (`วันที่พร้อมใช้งาน` — depreciation starts on `ready_for_use_date`!)
    * `accounting_cost` (`มูลค่าต้นทุนทางบัญชี` — for a passenger car $\le 10$ seats bought by a VAT registrant, automatically include the non-creditable 7% Input VAT in `accounting_cost` per `พ.ร.ฎ. 243`!)
    * `tax_depreciable_cost_cap`: If `asset_category == PASSENGER_CAR_LE_10_SEATS`, lock `tax_depreciable_base = MIN(accounting_cost, 1000000.00)` (`พ.ร.ฎ. 145 มาตรา 5`).
    * `residual_value_floor`: Default to **`THB 1.00`** (`พ.ร.ฎ. 145 มาตรา 8`).
  * **Exact Daily Proration Formula (`ป. 3/2527 ข้อ 3`)**:
    * Compute depreciation per period (and per month) by exact day count:
      $$\text{Depr}_{\text{period}} = \min\!\left(\text{NBV}_{\text{start}} - 1.00,\;\; \text{round\_half\_up}\!\left(\text{DepreciableBase} \times \text{AnnualRate} \times \frac{\text{DaysHeldInPeriod}}{\text{DaysInYear (365 or 366)}},\; 2\right)\right)$$
    * If `accounting_depreciation > tax_depreciation` (e.g., because `accounting_cost > 1,000,000` on a passenger car, or because `accounting_rate > tax_rate_cap`), automatically post the difference `(accounting_depreciation - tax_depreciation)` to the `ภ.ง.ด.50 รายการที่ 8 ข้อ 6` tax add-back schedule!
* **Fixed-Asset Disposal (`การจำหน่ายทรัพย์สิน`) Workflow**:
  * When a user records the sale of a fixed asset (`disposal_date`, `selling_price_excl_vat`):
    1. **Prorate Final-Period Depreciation up to `disposal_date`**: Calculate and post depreciation from the start of the period/month through `disposal_date` (`ป. 3/2527 ข้อ 3`).
    2. **Evaluate Output VAT & Tax Invoice Duty (`มาตรา 77/1(9)` & `86`)**:
       * If `company.is_vat_registered == true` AND `asset.vat_business_usage == VAT_TAXABLE_OR_MIXED` AND `asset_category != LAND_OR_IMMOVABLE_PROPERTY`:
         * **Mandate 7% Output VAT** (`output_vat = round_3rd_half_up(selling_price_excl_vat * 7 / 100)`) — **including on `PASSENGER_CAR_LE_10_SEATS`!**
         * Generate a full `ใบกำกับภาษี/ใบเสร็จรับเงิน` and include `selling_price_excl_vat` and `output_vat` in `รายงานภาษีขาย` and `ภ.พ.30 Line 1`.
    3. **Derecognize Asset & Compute Accounting vs. Tax Gain/Loss**:
       * Accounting Gain/Loss: $\text{Gain/Loss}_{\text{acct}} = \text{selling\_price\_excl\_vat} - (\text{accounting\_cost} - \text{accum\_accounting\_depr})$. Post to `Gain on Disposal of Assets (กำไรจากการจำหน่ายทรัพย์สิน — ภ.ง.ด.50 รายการที่ 5 ข้อ 1)` or `Loss on Disposal of Assets (ขาดทุนจากการจำหน่ายทรัพย์สิน — ภ.ง.ด.50 รายการที่ 6 ข้อ 1)`.
       * Tax Gain/Loss (if `tax_accum_depr != accum_accounting_depr`, e.g., for a passenger car costing $> \text{THB } 1\text{M}$ per `ป. 3/2527 ข้อ 8`): Compute $\text{TaxNBV} = \text{accounting\_cost} - \text{accum\_tax\_depr}$, and automatically adjust `ภ.ง.ด.50` for the difference between $\text{Gain/Loss}_{\text{tax}}$ and $\text{Gain/Loss}_{\text{acct}}$.

### 5. Confidence

* **High**. Verified directly from `ประมวลรัษฎากร มาตรา 65 ทวิ (2), 77/1(9), 77/2(1), 86`, `พระราชกฤษฎีกา (ฉบับที่ 145) พ.ศ. 2527`, `คำสั่งกรมสรรพากร ที่ ป. 3/2527`, `ข้อหารือ กค 0706/พ./9916`, and `ข้อหารือ กค 0702/พ./4939`.

### 6. Open points

* **Leap-Year Denominator (`365` vs. `366` Days) in Daily Proration**: In `คำสั่งกรมสรรพากร ที่ ป. 3/2527 ข้อ 3–4`, the Revenue Department's worked examples use `365` days for a standard year. In leap years (such as 2024 or 2028, which have 366 days), Thai accounting software either uses the actual days in that calendar year (`366` in a leap year so a full year of 366 days equals $\frac{366}{366} = 100\%$ of the annual rate) or uses `365` days for partial years capped at `AnnualCost * Rate` for a full 12-month year. Using `ActualDaysHeld / ActualDaysInAccountingYear (365 or 366)` guarantees that an asset held from 1 January to 31 December always equals exactly `Cost × Rate` without exceeding the statutory annual cap.

## R-18 — Current RD Prep "Format กลาง" Layouts for ภ.ง.ด.3, ภ.ง.ด.53, ภ.พ.30 and the SSO e-Service Upload Format (สปส.1-10)

### 1. Answer

* **Overview of Revenue Department `RD Prep` ("Format กลาง") Architecture ([คู่มือการจัดเตรียมข้อมูลแบบ ผ่านโปรแกรม RD Prep](https://www.google.com/search?q=https%3A%2F%2Fefiling.rd.go.th%2Fcontent%2Fdownload%2FRDPrep.pdf))**:
  * To submit batch attachment data to the Revenue Department's **New e-Filing system (`https://efiling.rd.go.th`)**, accounting software exports a plain-text file (`.txt` or `.csv`) that the user imports into the Revenue Department's desktop/offline preparation utility **`โปรแกรมใบแนบ RD Prep`** (`โอนย้ายข้อมูล`), which validates the records and compiles them into an encrypted **`.rdx`** file for upload to RD e-Filing.
  * **Common Technical Specification for RD Prep Input Files (`ภ.ง.ด.3`, `ภ.ง.ด.53`, `ภ.พ.30`)**:
    * **File Extension & Encoding**: `.txt` or `.csv`, encoded in **UTF-8** (or **TIS-620 / Windows-874**; modern RD Prep v1.x/v2.x supports UTF-8).
    * **Delimiter (`รูปแบบการแบ่งข้อมูล`)**: RD Prep allows selecting **delimited (`แบ่งแยกข้อมูลด้วยสัญลักษณ์`)** with **`|` (Pipe — the universal Thai accounting software "Format กลาง" standard)**, `,` (Comma), `;` (Semicolon), or `Tab`, OR **fixed-length (`ความยาวคงที่`)**.
    * **Row Structure**: **1 line per record (`1 บรรทัดต่อ 1 รายการ`)**, terminated by `CRLF` (`\r\n`) or `LF` (`\n`). Header rows are either omitted (`เริ่มโอนย้ายตั้งแต่บรรทัดที่ 1`) or skipped by setting `เริ่มโอนย้ายตั้งแต่บรรทัดที่ 2`.
    * **Number & Date Formatting**: Monetary amounts (`จำนวนเงินที่จ่าย`, `จำนวนเงินภาษี`) and tax rates (`อัตราภาษี`) are formatted to **2 decimal places using `.` without thousands commas** (e.g., `10000.00`, `300.00`, `3.00`). Dates (`วันเดือนปีที่จ่าย`) are formatted as **`dd/mm/yyyy`** (or `ddmmyyyy`) in **Buddhist Era (`พ.ศ.`, e.g., `14/10/2569`)** (RD Prep also provides a toggle for `ค.ศ.`).

* **1. `RD Prep` "Format กลาง" Layout for `ใบแนบ ภ.ง.ด.3` (Individual Payees — [คู่มือ RD Prep](https://www.google.com/search?q=https%3A%2F%2Fefiling.rd.go.th%2Fcontent%2Fdownload%2FRDPrep.pdf), [Leceipt ภ.ง.ด.3 RD Prep Spec](https://www.google.com/search?q=https%3A%2F%2Fwww.leceipt.com%2Fdocs%2Fetax%2F%25E0%25B8%25A0%25E0%25B8%2587%25E0%25B8%25943-rd-prep), & [BusinessSoft KB AA-01834](https://www.google.com/search?q=https%3A%2F%2Fwww.businesssoft.com%2Fsupport%2Fkb%2Farticle%2FAA-01834%2F69%2F))**:
  * In RD Prep Step 2 (`กำหนดตำแหน่งข้อมูล`), the user maps the pipe-delimited columns of `PND3.TXT` to the RD Prep target fields. Two standard column layouts are used across Thai accounting software: **(A) the 15-Column Full-Address Format กลาง** (where street address and 5-digit postal code are included) and **(B) the 12-Column Compact Format** (where address fields are left unmapped or combined because RD Prep marks address sub-fields optional when 13-digit TIN and Name are provided):

| Field Order (15-Col / 12-Col) | RD Prep Target Section & Field Name (`ชื่อฟิลด์ในโปรแกรม RD Prep`) | Data Type & Constraints | Example Value | Notes / Validation Rules |
|---|---|---|---|---|
| **Col 1** (`1`) | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`ลำดับที่`** | Integer (`1..99999`) | `1` | Must match `"ลำดับที่ ... ในแบบ ภ.ง.ด.3"` on `50 ทวิ` |
| **Col 2** (`2`) | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`เลขประจำตัวผู้เสียภาษีอากร *`** | Numeric (`13 digits`) | `1100400123456` | Mandatory 13-digit Thai National ID / TIN (Mod-11 checked) |
| **Col 3** (`3`) | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`คำนำหน้าชื่อ *`** | Text | `นาย` | E.g., `นาย`, `นาง`, `นางสาว`, `ห้างหุ้นส่วนสามัญ`, `คณะบุคคล` |
| **Col 4** (`4`) | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`ชื่อ *`** | Text (max 100 chars) | `สมชาย` | First name of individual payee (Mandatory) |
| **Col 5** *(Optional)* | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`ชื่อกลาง`** | Text | *(empty)* | Middle name (optional) |
| **Col 6** (`5`) | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`นามสกุล *`** | Text (max 100 chars) | `ใจดี` | Last name of individual payee (Mandatory for individuals) |
| **Col 7** (`6`) | `ที่อยู่ผู้มีเงินได้` $\rightarrow$ **`เลขที่` / `ที่อยู่`** *(or sub-fields `อาคาร..จังหวัด`)* | Text | `99/1 ถนนสีลม บางรัก กทม.` | Payee address (RD Prep allows mapping granular sub-fields or `เลขที่`) |
| **Col 8** *(15-Col)* | `ที่อยู่ผู้มีเงินได้` $\rightarrow$ **`รหัสไปรษณีย์`** | Numeric (`5 digits`) | `10500` | 5-digit postal code |
| **Col 9** (`7`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`วันเดือนปีที่จ่าย *`** | Date (`dd/mm/yyyy` `พ.ศ.`) | `14/10/2569` | Must fall within the filing tax month/year |
| **Col 10** (`8`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`ประเภทเงินได้ *`** | Text (max 100 chars) | `ค่าบริการ` | Free-text description of income (e.g., `ค่าเช่า`, `ค่าบริการ`, `ค่าขนส่ง`, `ค่าโฆษณา`, `ค่าวิชาชีพอิสระ`) |
| **Col 11** (`9`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`อัตราภาษีร้อยละ *`** | Decimal (`##.##`) | `3.00` (or `3`) | E.g., `1`, `2`, `3`, `5`, `15` |
| **Col 12** (`10`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`จำนวนเงินที่จ่าย *`** | Decimal (`15,2` no comma) | `10000.00` | Gross assessable income paid (excluding VAT) |
| **Col 13** (`11`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`จำนวนเงินภาษีที่หักและนำส่ง *`** | Decimal (`15,2` no comma) | `300.00` | Withholding tax amount |
| **Col 14** (`12`) | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`เงื่อนไขการหักภาษี *`** | Code (`1`, `2`, or `3`) | `1` | `1` = หัก ณ ที่จ่าย, `2` = ออกให้ตลอดไป, `3` = ออกให้ครั้งเดียว |

  * *(Note: RD Prep also supports mapping `รายละเอียดการจ่ายเงิน รายการที่ 2` and `รายการที่ 3` on the same row if a single payee received up to 3 income types on the same certificate, or exporting 1 row per payment line).*
  * **Example Pipe-Delimited `PND3.TXT` Row**:
    `1|1100400123456|นาย|สมชาย||ใจดี|99/1 ถนนสีลม บางรัก กทม.|10500|14/10/2569|ค่าบริการ|3.00|10000.00|300.00|1`

* **2. `RD Prep` "Format กลาง" Layout for `ใบแนบ ภ.ง.ด.53` (Juristic Person Payees — [คู่มือ RD Prep](https://www.google.com/search?q=https%3A%2F%2Fefiling.rd.go.th%2Fcontent%2Fdownload%2FRDPrep.pdf) & [BusinessSoft KB AA-01835](https://www.google.com/search?q=https%3A%2F%2Fwww.businesssoft.com%2Fsupport%2Fkb%2Farticle%2FAA-01835%2F69%2F))**:
  * For `ภ.ง.ด.53`, the corporate payee has **no first/middle/last name split**, and instead requires a mandatory **5-digit Branch Number (`สาขาที่`)** in Column 3:

| Field Order (Standard 11-Col / 13-Col with Address) | RD Prep Target Section & Field Name (`ชื่อฟิลด์ในโปรแกรม RD Prep`) | Data Type & Constraints | Example Value | Notes / Validation Rules |
|---|---|---|---|---|
| **Col 1** | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`ลำดับที่`** | Integer (`1..99999`) | `1` | Matches `"ลำดับที่ ... ในแบบ ภ.ง.ด.53"` on `50 ทวิ` |
| **Col 2** | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`เลขประจำตัวผู้เสียภาษีอากร *`** | Numeric (`13 digits`) | `0105560012345` | 13-digit Juristic TIN of payee (Mandatory) |
| **Col 3** | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`สาขาที่ *`** | Numeric (`5 digits`) | `00000` | **`00000` for Head Office**, `00001` for Branch 1, etc. (Mandatory in `ภ.ง.ด.53`!) |
| **Col 4** | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`คำนำหน้าชื่อ *`** | Text | `บริษัท` | E.g., `บริษัท`, `บจก.`, `ห้างหุ้นส่วนจำกัด`, `หจก.`, `มูลนิธิ`, `สมาคม` |
| **Col 5** | `ข้อมูลผู้มีเงินได้` $\rightarrow$ **`ชื่อ *`** | Text (max 160 chars) | `เอบีซี จำกัด` | Registered corporate name (without repeating prefix if in Col 4) |
| *(Optional Cols)* | `ที่อยู่ผู้มีเงินได้` $\rightarrow$ **`เลขที่/ที่อยู่`** & **`รหัสไปรษณีย์`** | Text & Numeric (`5 digits`) | `123 สาทร กทม.|10120` | Optional in 11-col export; included in 13-col export |
| **Col 6** *(or 8)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`วันเดือนปีที่จ่าย *`** | Date (`dd/mm/yyyy` `พ.ศ.`) | `14/10/2569` | Payment date within filing month/year |
| **Col 7** *(or 9)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`ประเภทเงินได้ *`** | Text | `ค่าจ้างทำของ` | E.g., `ค่าบริการ`, `ค่าจ้างทำของ`, `ค่าเช่า`, `ค่าโฆษณา`, `ค่าขนส่ง`, `ค่าเบี้ยประกันวินาศภัย` |
| **Col 8** *(or 10)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`อัตราภาษีร้อยละ *`** | Decimal (`##.##`) | `3.00` | E.g., `1.00`, `2.00`, `3.00`, `5.00`, `0.75`, `0.50` |
| **Col 9** *(or 11)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`จำนวนเงินที่จ่าย *`** | Decimal (`15,2` no comma) | `50000.00` | Gross tax base excluding VAT |
| **Col 10** *(or 12)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`จำนวนเงินภาษีที่หักและนำส่ง *`** | Decimal (`15,2` no comma) | `1500.00` | Withholding tax amount |
| **Col 11** *(or 13)* | `รายละเอียดการจ่ายเงิน (รายการที่ 1)` $\rightarrow$ **`เงื่อนไขการหักภาษี *`** | Code (`1`, `2`, or `3`) | `1` | `1` = หัก ณ ที่จ่าย, `2` = ออกให้ตลอดไป, `3` = ออกให้ครั้งเดียว |

  * **Example Pipe-Delimited `PND53.TXT` Row (11-Column Standard)**:
    `1|0105560012345|00000|บริษัท|เอบีซี จำกัด|14/10/2569|ค่าจ้างทำของ|3.00|50000.00|1500.00|1`

* **3. `RD Prep` "Format กลาง" Layout for `ภ.พ.30` (`โอนย้ายแบบแสดงรายการภาษี ภ.พ.30 ยื่นแบบรวมกัน` — [คู่มือ RD Prep บทที่ 7 หน้า 33–39](https://www.google.com/search?q=https%3A%2F%2Fefiling.rd.go.th%2Fcontent%2Fdownload%2FRDPrep.pdf))**:
  * **Crucial Architectural Distinction**:
    * **Single-Establishment SMEs (Head Office `00000` Only)**: Do **NOT** upload invoice-by-invoice `รายงานภาษีขาย` or `รายงานภาษีซื้อ` to RD Prep or RD e-Filing! For a single-location SME, `ภ.พ.30` consists solely of the 12 summary figures (`ยอดขาย`, `ภาษีขาย`, `ยอดซื้อ`, `ภาษีซื้อ`, `ภาษียกมา`) keyed directly on the `ภ.พ.30` e-Filing web form (while detailed `รายงานภาษีขาย` and `รายงานภาษีซื้อ` are kept on-site under `มาตรา 87` / `87/3`).
    * **Multi-Branch SMEs Approved for Consolidated Filing (`ยื่นรวมตามมาตรา 83 วรรคสอง`)**: Must attach **`ใบแนบ ภ.พ.30`** breaking down Output VAT and Input VAT **per branch (`เป็นรายสถานประกอบการ`)**. RD Prep Section 7 (`การโอนย้ายข้อมูล ภ.พ.30`) imports a pipe-delimited file (`PP30.TXT`) where **each row is 1 branch (`00000`, `00001`, `00002`, ...)** with **7 columns**:

| Column Order | RD Prep `ภ.พ.30 (ยื่นรวม)` Field Name (`ชื่อฟิลด์ในใบแนบ ภ.พ.30`) | Data Type & Format | Example Value | Description |
|---|---|---|---|---|
| **Col 1** | **`สาขาที่ *`** | Numeric (`5 digits`) | `00000` | `00000` for Head Office; `00001`, `00002`... for branches |
| **Col 2** | **`ยอดขายที่ต้องเสียภาษีในอัตราร้อยละ 7 *`** | Decimal (`15,2` no comma) | `1000000.00` | Branch's taxable sales base at standard 7% rate (`ภ.พ.30 ข้อ 1` minus `ข้อ 2, 3`) |
| **Col 3** | **`ยอดขายที่เสียภาษีในอัตราร้อยละ 0 *`** | Decimal (`15,2` no comma) | `0.00` | Branch's zero-rated export sales base (`ภ.พ.30 ข้อ 2`) |
| **Col 4** | **`ยอดขายที่ได้รับยกเว้น *`** | Decimal (`15,2` no comma) | `0.00` | Branch's VAT-exempt sales base (`ภ.พ.30 ข้อ 3`) |
| **Col 5** | **`ภาษีขาย *`** | Decimal (`15,2` no comma) | `70000.00` | Branch's Output VAT (`ภ.พ.30 ข้อ 5`) |
| **Col 6** | **`ยอดซื้อที่มีสิทธินำภาษีซื้อมาหักในการคำนวณภาษีได้ *`** | Decimal (`15,2` no comma) | `600000.00` | Branch's deductible purchase base (`ภ.พ.30 ข้อ 6`) |
| **Col 7** | **`ภาษีซื้อ *`** | Decimal (`15,2` no comma) | `42000.00` | Branch's deductible Input VAT (`ภ.พ.30 ข้อ 7`) |

  * **Example Pipe-Delimited `PP30.TXT` Rows (Head Office + Branch 1)**:
    `00000|1000000.00|0.00|0.00|70000.00|600000.00|42000.00`
    `00001|500000.00|0.00|0.00|35000.00|200000.00|14000.00`

* **4. Social Security Office (`สำนักงานประกันสังคม`) e-Service Upload Format (`แบบ สปส. 1-10` — [SSO 135-Byte Text Spec](https://www.google.com/search?q=https%3A%2F%2Fwww.panyame.com%2Fblog%2Fdocs%2Fothers%2Fe-filing%2Fsso110txt%2F) & [ประกาศสำนักงานประกันสังคม (ฉบับที่ 2) พ.ศ. 2568](https://www.google.com/search?q=https%3A%2F%2Fsimplebalance.co.th%2Fsocial-security-contribution-generator%2F))**:
  * **Two Upload Formats Supported on SSO e-Service (`https://www.sso.go.th`)**:
    * **Format A — Standard 135-Byte Fixed-Width Text File (`SSO110.TXT` / `.DAT` — `รูปแบบสื่อข้อมูลความยาว 135 ตัวอักษรต่อบรรทัด`)**:
      * **Encoding**: **TIS-620 / Windows-874** (single-byte Thai encoding so each Thai character/vowel/tone mark is 1 byte, padded to exactly **135 bytes per line** + `CRLF`).
      * **Monetary Formatting**: Integer and Satang digits are **concatenated without a decimal point (`.`) or comma (`,`)**, right-aligned and zero-padded (`'0'`). Crucially, because per-employee SSO contributions (`เงินสมทบ`) are rounded to whole Baht under `มาตรา 46 วรรคสาม`, the last 2 digits (Satang) of every employee contribution field are always **`00`** (e.g., 2026 max contribution of **THB 875.00** is encoded as **`000000087500`** in a 12-digit field).

| Record Type & Position (1-Indexed Byte Offset) | Length (Bytes) | Field Name (`ชื่อรายการข้อมูล สปส. 1-10`) | Alignment & Padding | Format / Value Rules (2026 Wage Ceiling = THB 17,500; Max SSO = THB 875) |
|---|---|---|---|---|
| **HEADER RECORD (Line 1 — Employer Summary)** | **135** | | | |
| Pos `1` | `1` | `Record Type` (`ประเภทรายการ`) | Fixed | Always `'1'` |
| Pos `2–11` | `10` | `Employer Account No.` (`เลขที่บัญชีนายจ้าง`) | Numeric (`0`-padded) | 10-digit SSO Employer Registration Number |
| Pos `12–17` | `6` | `Branch Sequence No.` (`ลำดับที่สาขา`) | Numeric (`0`-padded) | **6 digits** (`'000000'` for Head Office; `'000001'` for Branch 1 — note SSO uses **6 digits**, whereas RD uses 5 digits!) |
| Pos `18–23` | `6` | `Payment Date` (`วันที่ชำระเงิน`) | `DDMMYY` (`พ.ศ.`) or Spaces | E.g., `'151169'` (or 6 spaces `'      '` when uploading via e-Service prior to e-Payment) |
| Pos `24–27` | `4` | `Contribution Period` (`งวดค่าจ้างเดือน/ปี`) | `MMYY` (`พ.ศ.`) | E.g., `'1069'` for October B.E. 2569 (2026) |
| Pos `28–72` | `45` | `Company / Establishment Name` (`ชื่อสถานประกอบการ`) | Left-aligned, Space-padded | Employer name in TIS-620 |
| Pos `73–76` | `4` | `Contribution Rate` (`อัตราเงินสมทบ`) | Numeric (`2 int + 2 dec`) | `'0500'` for the standard `5.00%` rate |
| Pos `77–82` | `6` | `Total Insured Employees` (`จำนวนผู้ประกันตน`) | Right-aligned, `'0'`-padded | Count of Detail (`Type 2`) records |
| Pos `83–97` | `15` | `Total Wages` (`รวมเงินค่าจ้าง`) | Right-aligned, `'0'`-padded (`13 int + 2 dec`) | Sum of wages across all employees (no decimal point) |
| Pos `98–109` | `12` | `Total Contributions` (`รวมเงินสมทบทั้งสิ้น`) | Right-aligned, `'0'`-padded (`10 int + 2 dec`) | `Total Employee SSO + Total Employer SSO` (ends in `'00'`) |
| Pos `110–119` | `10` | `Total Employee Contributions` (`รวมเงินสมทบผู้ประกันตน`) | Right-aligned, `'0'`-padded (`8 int + 2 dec`) | Sum of Pos `97–108` across all Detail records (ends in `'00'`) |
| Pos `120–129` | `10` | `Total Employer Contributions` (`รวมเงินสมทบนายจ้าง`) | Right-aligned, `'0'`-padded (`8 int + 2 dec`) | Equals Total Employee Contributions (`5%`, ends in `'00'`) |
| Pos `130–135` | `6` | `Filler / Blank` (`ช่องว่าง`) | Spaces | 6 spaces (`'      '`) |
| **DETAIL RECORD (Lines 2..N+1 — Per Employee)** | **135** | | | |
| Pos `1` | `1` | `Record Type` (`ประเภทรายการ`) | Fixed | Always `'2'` |
| Pos `2–14` | `13` | `National ID / SSO Card No.` (`เลขประจำตัวประชาชน`) | Numeric (`13 digits`) | 13-digit Thai National ID (or 13-digit SSO Card No. for foreign employees) |
| Pos `15–17` | `3` | `Title Prefix Code` (`รหัสคำนำหน้านาม`) | Numeric (`3 digits`) | **`'001'`** = `นาย`, **`'002'`** = `นาง`, **`'003'`** = `นางสาว`, **`'004'`** = `อื่นๆ` |
| Pos `18–47` | `30` | `Employee First Name` (`ชื่อผู้ประกันตน`) | Left-aligned, Space-padded | First name only (without title prefix) |
| Pos `48–82` | `35` | `Employee Last Name` (`ชื่อสกุลผู้ประกันตน`) | Left-aligned, Space-padded | Last name |
| Pos `83–96` | `14` | `Actual Monthly Wages` (`ค่าจ้างที่จ่ายจริง`) | Right-aligned, `'0'`-padded (`12 int + 2 dec`) | Actual qualifying wage paid (or clamped wage per SSO setting; e.g., THB `18,500.00` $\rightarrow$ `'0000001850000'`; if unpaid leave all month $\rightarrow$ `'0000000000000'`) |
| Pos `97–108` | `12` | `Employee Contribution` (`เงินสมทบผู้ประกันตน`) | Right-aligned, `'0'`-padded (`10 int + 2 dec`) | Whole-Baht SSO deduction $\times 100$ (e.g., in 2026, wage $\ge \text{THB } 17,500 \rightarrow \text{THB } 875 \rightarrow$ **`'000000087500'`**; wage $< \text{THB } 1,650$ (but $>0$) $\rightarrow \text{THB } 83 \rightarrow$ **`'000000008300'`**; wage $= 0 \rightarrow$ **`'000000000000'`**) |
| Pos `109–135` | `27` | `Filler / Blank` (`ช่องว่าง`) | Spaces | 27 spaces |

    * **Format B — SSO e-Service Excel (`.xls` / `.xlsx`) / CSV Upload & New 2026 `แบบ สปส. 1-10` Form (`ประกาศสำนักงานประกันสังคม (ฉบับที่ 2) พ.ศ. 2568`)**:
      * Effective **1 January 2026 (`1 มกราคม พ.ศ. 2569`)**, [ประกาศสำนักงานประกันสังคม เรื่อง กำหนดแบบรายการแสดงการส่งเงินสมทบ (ฉบับที่ 2) พ.ศ. 2568](https://simplebalance.co.th/social-security-contribution-generator/) (published in the Royal Gazette `เล่ม 142 ตอนพิเศษ 405 ง` on **30 December 2025 / `30 ธันวาคม พ.ศ. 2568`**) repealed the 2018 (`พ.ศ. 2561`) `สปส. 1-10` form and enacted a new `สปส. 1-10` form (`ส่วนที่ 1` summary + `ส่วนที่ 2` 10 employees per sheet):
        1. **`ส่วนที่ 2` (Employee Detail Sheet)**: Requires reporting each active employee's **actual wages paid (`ค่าจ้างที่จ่ายจริง`)** (even if $> \text{THB } 17,500$ or $< \text{THB } 1,650$), and requires **retaining active employees who had THB 0.00 wages in that month** (e.g., unpaid leave for the whole month) on the form with `ค่าจ้าง = 0.00` and `เงินสมทบ = 0`!
        2. **`ส่วนที่ 1` (Employer Summary Sheet)**: Line 1 (`เงินค่าจ้างของผู้ประกันตนที่ใช้ในการคำนวณเงินสมทบ`) must state the **sum of clamped calculation bases** ($\sum \min(\max(\text{Wage}_i, 1650), 17500)$ for employees with $\text{Wage}_i > 0$), **NOT** the sum of actual uncapped wages from `ส่วนที่ 2`!

### 2. Legal basis

* [คู่มือการจัดเตรียมข้อมูลแบบ ผ่านโปรแกรม RD Prep](https://www.google.com/search?q=https%3A%2F%2Fefiling.rd.go.th%2Fcontent%2Fdownload%2FRDPrep.pdf), `บทที่ 1–7` (including `การโอนย้ายข้อมูล ภ.ง.ด.1, 1ก, 2, 2ก, 3, 53` and `บทที่ 7 การโอนย้ายข้อมูล ภ.พ.30 ยื่นแบบรวมกัน`), issued by the Revenue Department (`กรมสรรพากร`), together with [ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีเงินได้ (ฉบับที่ 451)](https://www.google.com/search?q=https%3A%2F%2Fwww.rd.go.th%2F62977.html), dated 3 December 2024 (`3 ธันวาคม พ.ศ. 2567`), effective 1 January 2025 (`1 มกราคม พ.ศ. 2568`).

* **พระราชบัญญัติประกันสังคม พ.ศ. 2533** (`มาตรา 46`, `มาตรา 47` as amended by `พ.ร.บ.ประกันสังคม (ฉบับที่ 4) พ.ศ. 2558`), **ประกาศสำนักงานประกันสังคม เรื่อง กำหนดแบบรายการแสดงการส่งเงินสมทบ (ฉบับที่ 2) พ.ศ. 2568** (published in the Royal Gazette `ราชกิจจานุเบกษา เล่ม 142 ตอนพิเศษ 405 ง` on 30 December 2025 / `30 ธันวาคม พ.ศ. 2568`, effective **1 January 2026 / `1 มกราคม พ.ศ. 2569`**), and **ประกาศกระทรวงแรงงาน เรื่อง ขยายกำหนดเวลาการยื่นแบบรายการแสดงการส่งเงินสมทบและการนำส่งเงินสมทบผ่านระบบอิเล็กทรอนิกส์ (e-Payment)** (granting +7 business days beyond the 15th of the following month for e-Service + e-Payment filings in 2026), as documented in [รูปแบบไฟล์ข้อมูลประกันสังคม สปส. 1-10 (135 ตัวอักษร)](https://www.google.com/search?q=https%3A%2F%2Fwww.panyame.com%2Fblog%2Fdocs%2Fothers%2Fe-filing%2Fsso110txt%2F) and [Simple Balance SSO 1-10 Regulatory Reference](https://www.google.com/search?q=https%3A%2F%2Fsimplebalance.co.th%2Fsocial-security-contribution-generator%2F).

### 3. Amendments

* **New `แบบ สปส. 1-10` Form Effective 1 January 2026 (`ประกาศสำนักงานประกันสังคม เรื่อง กำหนดแบบรายการแสดงการส่งเงินสมทบ (ฉบับที่ 2) พ.ศ. 2568`, published 30 Dec 2025)**: **Directly changes the 2026 answer for `สปส. 1-10`!** Repealed the 2018 (`พ.ศ. 2561`) form effective from the January 2026 (`มกราคม 2569`) wage period onwards, aligning with the new **THB 17,500** wage ceiling (`กฎกระทรวงกำหนดค่าจ้างขั้นต่ำและขั้นสูงฯ พ.ศ. 2568`) and clarifying the separation between actual wages in `ส่วนที่ 2` (`ค่าจ้างที่จ่ายจริง`) and clamped calculation wages in `ส่วนที่ 1` (`เงินค่าจ้างที่ใช้ในการคำนวณ`).
* **Migration to New RD e-Filing & `RD Prep` (`.rdx`) Format (2021–2026)**: The Revenue Department retired the legacy Form-specific offline programs (`โปรแกรมใบแนบ ภ.ง.ด.3 / 53` `.txt` direct upload) and consolidated all offline return/attachment preparation into the unified **`RD Prep`** utility (which imports pipe-delimited `.txt`/`.csv` files via user-saved column mapping templates and exports `.rdx` files for upload to `https://efiling.rd.go.th`), while also launching Open API / Software House Connect (`SWC`) direct submission under `ประกาศอธิบดีฯ เกี่ยวกับภาษีเงินได้ (ฉบับที่ 438)` and `(ฉบับที่ 451)`.

### 4. Software implications

* **Export Generators for `RD Prep` (`PND3.TXT`, `PND53.TXT`, `PP30_BRANCH.TXT`)**:
  * **1. `PND3.TXT` & `PND53.TXT` Export Specifications**:
    * Generate UTF-8 pipe-delimited (`|`) `.txt` files with `CRLF` line endings and **no header row** (or provide a checkbox `Include Header Row`).
    * Validate before export:
      * Payee TIN is exactly 13 digits (`^[0-9]{13}$`) passing the Thai Mod-11 check digit algorithm.
      * For `PND53.TXT`, Payee Branch Code (`สาขาที่`) is exactly 5 digits (`00000` for Head Office).
      * All monetary amounts and rates use `.` with 2 decimal places and zero commas (`10000.00`).
      * No pipe character (`|`) or newline appears inside any name, address, or income description string.
      * Payment dates (`วันเดือนปีที่จ่าย`) are formatted as `dd/mm/yyyy` in Buddhist Era (`Year + 543`) and all fall within the selected filing month and year.
    * Bundle a printable/visual **"RD Prep Drag-and-Drop Column Mapping Guide"** screen right next to the Download button showing the exact column numbers (`1..14` for `ภ.ง.ด.3`, `1..11` for `ภ.ง.ด.53`) so the user can save the mapping profile (`บันทึกค่ากำหนดตำแหน่งข้อมูล`) once in RD Prep.
  * **2. `PP30_BRANCH.TXT` Export Specification (for Multi-Branch Consolidated VAT Registrants)**:
    * When `company.has_multiple_branches == true` and `vat_filing_mode == CONSOLIDATED`, export the 7-column pipe-delimited branch summary (`สาขาที่|ยอดขาย7%|ยอดขาย0%|ยอดขายยกเว้น|ภาษีขาย|ยอดซื้อ|ภาษีซื้อ`) for import into RD Prep's `ภ.พ.30 ยื่นรวม` module.
* **SSO `สปส. 1-10` Export & PDF Generator (2026 Compliant)**:
  * **1. 135-Byte Fixed-Width Exporter (`SSO110.TXT`)**:
    * Encode output in **TIS-620 / Windows-874**, padding every line to exactly **135 bytes** (`Header = '1'`, `Detail = '2'`).
    * Format Employer Branch Number as **6 digits (`000000`)** (converting from the 5-digit RD branch code `00000` by prepending `'0'`).
    * Map employee title prefixes to SSO 3-digit codes (`'001'` = `นาย`, `'002'` = `นาง`, `'003'` = `นางสาว`, `'004'` = `อื่นๆ`).
    * Compute each employee's SSO contribution **individually** on `clamp(wage, 1650, 17500) * 5%` rounded half-up to the nearest integer Baht (`.50` rounds up to `1 Baht`), and set Header `Total Employee Contributions` (Pos `110–119`) and `Total Employer Contributions` (Pos `120–129`) equal to the **sum of the individually rounded employee contributions** (never `round(SUM(clamped_wages) * 5%)`!).
  * **2. Excel/CSV Upload & Official 2026 `แบบ สปส. 1-10` PDF Generator**:
    * Also support exporting the SSO e-Service `.xlsx` / `.csv` upload template and rendering the **new 2026 `แบบ สปส. 1-10` PDF (`ประกาศสำนักงานประกันสังคม (ฉบับที่ 2) พ.ศ. 2568`)** with `ส่วนที่ 2` (10 employees per page, showing actual wages `ค่าจ้างที่จ่ายจริง` and including active employees with `0.00` wages) and `ส่วนที่ 1` (showing the sum of clamped calculation bases `เงินค่าจ้างที่ใช้ในการคำนวณ`).
    * Track both the statutory deadline (**15th of the following month**) and the **+7 business days e-Service / e-Payment extension** (`ประกาศกระทรวงแรงงาน`), warning the user that late filing of the `สปส. 1-10` form carries a criminal fine up to THB 20,000 (`มาตรา 97`) while late payment carries a 2% per month surcharge (`มาตรา 49`).

### 5. Confidence

* **High**. Verified directly against the Revenue Department's `คู่มือการจัดเตรียมข้อมูลแบบ ผ่านโปรแกรม RD Prep` (`https://efiling.rd.go.th/content/download/RDPrep.pdf`), RD Prep software integration guides for `ภ.ง.ด.3` and `ภ.ง.ด.53`, the SSO 135-byte media file layout specification, and `ประกาศสำนักงานประกันสังคม เรื่อง กำหนดแบบรายการแสดงการส่งเงินสมทบ (ฉบับที่ 2) พ.ศ. 2568` (published 30 December 2025, effective 1 January 2026).

### 6. Open points

* **TIS-620 Combining Vowel / Tone Mark Width in Legacy Fixed-Width Parsers (`SSO110.TXT`)**: When exporting the 135-byte fixed-width `SSO110.TXT` file in TIS-620 encoding, every Thai character—including upper/lower vowels (`ิ ี ึ ื ุ ู ั`) and tone marks (`่ ้ ๊ ๋ ์`)—consumes **1 byte** in the byte stream (`len(name.encode('tis-620'))`). Software engineers must pad `First Name` (30 bytes) and `Last Name` (35 bytes) based on **TIS-620 byte length (`len(s.encode('tis-620'))`)**, NOT visual grapheme cluster width or UTF-8 byte length (where 1 Thai character is 3 bytes), or else records containing Thai vowels/tone marks will shift the byte offset of `Wages` (Pos `83–96`) and fail SSO e-Service validation!
