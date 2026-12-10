# R-18: RD "Format กลาง" / RD Prep layouts for ภ.ง.ด.3, ภ.ง.ด.53, ภ.พ.30 and the SSO e-Service upload (สปส.1-10)

| Status | Spec refs | Effective date checked |
|---|---|---|
| Ham ruling (interim); carried: 80, 81, 82, 83, ผ.76, ผ.77 | SP0 §6.7 | 2026-10-14 |

## Question
What are the current machine-readable layouts TEAS 2 must export for ภ.ง.ด.3, ภ.ง.ด.53 and ภ.พ.30 (RD "Format กลาง" / RD Prep
import) and for the SSO contribution upload (สปส.1-10)? These are file formats: record exact field lists and versions, or say
the spec could not be retrieved. Answers: `raw/B4/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | RD Prep (v1.3.x) imports .txt/.csv, saves .rdx; new e-Filing uploads only .rdx or .xml (xml spec "ยังไม่ได้ประกาศ"); .txt not uploadable. **ภ.ง.ด.3/3ก Format กลาง V2.0 (16/06/2568)**: UTF-8, pipe, no outer pipes, CR/LF, one H row + D rows, 0.00 for empty money, forbidden `* + / \ ! $ % # & @` comma and quotes, ≤ 3 income items per SEQ_NO, filename pattern; full header (25) and detail (38) field lists; branch **6** digits; PAID_DATE ddmmyyyy BE. **ภ.ง.ด.53 V2.0**: same with SECTION3/65/69 flags, NID = payee TIN. **ภ.พ.30: no published Format กลาง**; RD Prep imports only the ยื่นรวม case via column mapping; new ภ.พ.30 from 1 Mar 2569 (box list not obtained). **SSO: manual lists .txt/.dat/.csv/.xls/.xlsx and GPG; no column layout published/found.** | RD 63724 page; FormatPND3V2_0.pdf; FormatPND53V2_0.pdf; RD Prep manual v1.0; e-Filing FAQ; SSO E-Services manual | High (ภ.ง.ด.3/53); Medium-Low (ภ.พ.30); Low (SSO) |
| Codex | **No single interchangeable "RD Prep Format กลาง"**: SWC Format กลาง V2.0 (16 Jun 2025), RD Prep configurable import, VAT branch import and SSO upload are different interfaces. Verified excerpts of ภ.ง.ด.3/53 V2.0 (6-char branch, UTF-8, pipe, CR/LF, BE year, filename) — "not proof RD Prep accepts it unchanged". ภ.พ.30 DataTransfer spec (Dropbox) unretrieved. SSO dataset (2021) and an SSO ZIP found but unread; a "135-character SSO record" stays **unverified**. No field positions invented. | RD 63724; FormatPND3V2_0 / 53V2_0; RD Prep manual; RD e-Filing library; SSO catalog dataset 31_01; SSO ZIP | High (V2.0 exists); Low (RD Prep, ภ.พ.30, SSO) |
| Gemini (Ham, Gemini app) | RD Prep "Format กลาง": `.txt`/`.csv`, UTF-8 or TIS-620, pipe, **no header row**, **dd/mm/yyyy BE**. **ภ.ง.ด.3: 15-/12-column layout** (seq, TIN, title, name, middle, surname, address, postcode, date, income type, rate, amount, tax, condition) and **ภ.ง.ด.53: 11-/13-column layout with a 5-digit payee branch** — sourced from Leceipt / BusinessSoft KB articles. **ภ.พ.30 ยื่นรวม: 7-column per-branch file** (branch, 7% sales, 0% sales, exempt, output VAT, purchases, input VAT). **SSO 135-byte fixed-width**, TIS-620, header/detail offsets, prefix codes 001 นาย / 002 นาง / 003 นางสาว / 004 other, from panyame.com; new สปส.1-10 form under "ประกาศ สปส. (ฉบับที่ 2) พ.ศ. 2568, RG 142 พิเศษ 405 ง, 30 Dec 2568" from simplebalance.co.th; +7 working days for e-Payment. | RD Prep manual; vendor KBs; panyame.com; simplebalance.co.th; ประกาศอธิบดี ฉบับ 451 | High |

## Agreement
**Disagree.** All three agree only that: RD Prep imports delimited .txt/.csv and produces .rdx for e-Filing; RD publishes
withholding "Format กลาง" files; branch numbers and Buddhist-Era dates matter; a single-establishment ภ.พ.30 is not filed by
invoice-level upload; SSO accepts file uploads. On the layouts themselves they conflict:

1. **What "Format กลาง" V2.0 is for (scope).** Claude treats the V2.0 files as the RD Prep import layout; Codex says they are
   the SWC / media-filing interface, not proven for RD Prep; Gemini describes a different, vendor-sourced RD Prep column order.
   Spot check: RD page 63724 heads the V2.0 files "รูปแบบข้อมูล (Format กลาง) ยื่นแบบด้วยสื่อฝากไฟล์ออนไลน์ Version 2.0" for "WHT
   Software Component : SWC" by API or SWC-UI; spec rule 1 "ใช้เพื่อยื่นแบบยื่นรายการด้วยสื่อบันทึกในระบบคอมพิวเตอร์ หรืออินเทอร์เน็ต".
   The RD Prep manual instead has the user map any delimited file's columns to target fields ("กำหนดตำแหน่งข้อมูล"). **Codex's
   distinction is right**; both statements can hold — a V2.0 file is a well-defined source that RD Prep's mapper can read, but
   RD publishes no fixed "RD Prep layout".
2. **ภ.ง.ด.3 / ภ.ง.ด.53 field layout (field list + formats).** Claude's field lists match the V2.0 PDFs (spot-checked header
   fields 1-10, detail BRANCH_NO/NID/TIN, PAID_DATE, file rules 1-17). Gemini's 15/12/11/13-column layouts come from software
   vendors (Leceipt, BusinessSoft), not RD; they conflict with V2.0 on: **branch length** (V2.0: 6 digits, "ถ้าไม่ครบ 6 หลัก ใส่ 0
   ข้างหน้า"; Gemini: 5), **date format** (V2.0: "ววดดปปปป เป็นปี พ.ศ." = ddmmyyyy BE; Gemini: dd/mm/yyyy), **header row** (V2.0: a
   mandatory H record; Gemini: none), and **payee branch** (V2.0 ภ.ง.ด.53 detail carries the **payer's** BRANCH_NO, payee NID 13 and
   TIN 10; no payee-branch field; Gemini: mandatory 5-digit payee branch). **Gemini's layouts are non-primary and contradicted.**
3. **ภ.พ.30 import (field list).** Claude: no fixed format, mapping wizard, ยื่นรวม only. Codex: DataTransfer spec unretrieved.
   Gemini: fixed 7-column per-branch file. Spot check: RD Prep manual v1.0 ch. 9 — ภ.พ.30 transfer only for "ภ.พ.30 ยื่นแบบรวมกัน";
   step 1 asks TIN, branch type, branch, file, normal/additional filing, month/year (ดด/ปปปป พ.ศ.), delimiter or fixed positions,
   "first row is header"; step 2 example file `PP30_TRN_ยื่นรวม_ยื่นปกติ.csv`, comma-separated, whose first target fields are
   **ลำดับที่, สาขาที่, เลขที่, รหัสไปรษณีย์ …** (the rest scroll out of the screenshot). **Gemini's 7-column layout does not
   match the RD target list** (no sequence, address or postcode fields); the full target list could not be retrieved.
4. **SSO สปส.1-10 upload (field list).** Claude: no layout found. Codex: ZIP located, unread; 135-char record unverified.
   Gemini: 135-byte layout from panyame.com. Spot check: Codex's SSO-hosted ZIP contains "Format 1-10" (Excel, last saved
   4 Feb 2553 [2010]) — header record 135 chars: type "1" (1), ACC NO (2-11), BRANCH NO 6 (12-17), PAID DATE DDMMYY (18-23),
   PAID PERIOD MMYY (24-27), COMPANY NAME 45 (28-72), RATE 4 (73-76), TOTAL EMPLOYEE 6 (77-82), TOTAL WAGES 15,2 (83-97),
   TOTAL PAID 14,2 (**98-111**), TOTAL PAID BY EMPLOYEE 12,2 (**112-123**), TOTAL PAID BY EMPLOYER 12,2 (**124-135**); detail:
   type "2", NID 13 (2-14), PREFIX 3 (15-17), FNAME 30 (18-47), LNAME 35 (48-82), WAGES 14,2 (83-96), PAID AMOUNT 12,2 (97-108),
   blank (109-135); amounts right-aligned, zero-filled, no decimal point; prefix examples "003=นาย, 004=นางสาว, 005=นาง". Gemini's
   detail offsets match, but its **header totals (98-109 / 110-119 / 120-129 + 6-char filler) and prefix codes (001 นาย, 002 นาง,
   003 นางสาว) are wrong**. Encoding is not stated in the file (workbook code page 874). Whether SSO still accepts this 2010
   layout is not confirmed: the SSO E-Services manual (PDF dated 21 Aug 2026) lists accepted extensions .txt/.dat/.csv/.xls/
   .xlsx and GPG-encrypted .gpg/.enc, and a system-generated "ไฟล์อัพโหลดสปส.1-10" template, but no layout.
5. **New สปส.1-10 form 2026 (legal basis).** Gemini only: ประกาศสำนักงานประกันสังคม ... (ฉบับที่ 2) พ.ศ. 2568, RG 142 พิเศษ 405 ง,
   30 Dec 2568, in force 1 Jan 2569, cited via simplebalance.co.th. Not found on a search on 2026-10-14; **unverified**. Its
   e-Payment +7 working days matches a 2567 Labour Ministry notice reported in news (secondary).
6. **e-Filing upload channel (timing).** Claude: new e-Filing accepts only .rdx / .xml; .txt cannot be uploaded; the .xml spec
   is not yet announced. Spot check: e-Filing FAQ Q11 lists .rdx (RD Prep) and .xml "(ขณะนี้ยังไม่ได้ประกาศ)" and "ไฟล์ .txt จะไม่
   สามารถนำมา upload ได้". **Confirmed**; Gemini/Codex do not contradict it.

## Primary-source spot check
Method: RD/SSO files downloaded with curl; RD spec PDFs extracted as text; RD Prep manual pages rendered to images; the SSO ZIP
unzipped into its own folder and its .xls read with xlrd (code page 874). Law and formats stated as of 2026-10-14. gemini.md
URLs unwrapped from `google.com/search?q=`; its vendor/blog sources (leceipt.com, businesssoft.com, panyame.com,
simplebalance.co.th) are not primary and were not relied on.

- **RD "รูปแบบข้อมูล (ฟอร์แมตกลาง)" page**, https://www.rd.go.th/63724.html — V2.0 files for ภ.ง.ด.1/1ก, 2/2ก, 3/3ก, 53 dated
  16/06/2025 (SWC, online file deposit); Version 1.0 PDF/XLS/CSV (14/2/2023, 27/3/2023) for SWC-UI conversion.
- **รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.3 และ ภ.ง.ด.3ก, Version 2.0, ปรับปรุง ณ วันที่ 16/06/2568**, RD,
  https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf — header: HEADER "H", SENDER_ID 4 ("0000" media),
  SENDER_NID 13, SENDER_BRANCH 6, SENDER_ROLE 1 (1-4), TAX_TYPE (PND3/PND3A), NID 13, BRANCH_NO 6, DEPT_NAME 80, SECTION3 …
  (rest as listed by Claude); rules 3 (filename), 6 "UNICODE จะต้องกำหนดเป็น UTF8", 7 pipe + CR/LF, 8 (15,2) = 18 chars, 9 round
  half up, 10 forbidden characters, 13-14 empties, 16 three income types per sequence, 17 address mandatory for ภ.ง.ด.3ก;
  PAID_DATE1 "ววดดปปปป เป็นปี พ.ศ.". Branch is M for media filing, O for internet. Confirms Claude.
- **รูปแบบข้อมูล (FORMAT กลาง) ภ.ง.ด.53, Version 2.0, 16/06/2568**,
  https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf — header SECTION3, SECTION65, SECTION69; detail
  BRANCH_NO 6 "ระบุสาขาของผู้จ่ายเงินได้", NID 13 of the payee, TIN 10 ("0000000000" if none), TITLE_NAME 100, FNAME, SNAME.
  Confirms Claude; contradicts Gemini's payee branch.
- **คู่มือการจัดเตรียมข้อมูลแบบผ่านโปรแกรม RD Prep เวอร์ชัน 1.0**, RD, https://efiling.rd.go.th/content/download/RDPrep.pdf — ch. 9
  ภ.พ.30 ยื่นรวม transfer as in Agreement 3.
- **RD e-Filing ถามตอบ**, https://efiling.rd.go.th/rd-cms/ask — as in Agreement 6; RD Prep imports ".txt และ .csv".
- **SSO "Format 1-10" (FORMAT เงินสมทบของสำนักงานประกันสังคม (135))**, SSO-hosted ZIP (file dated 2010),
  https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/949575a913c647db4f68facd08402585.zip — as in Agreement 4.
- **คู่มือการใช้งาน E-Services ของสำนักงานประกันสังคม สำหรับสถานประกอบการ**, SSO (PDF created 21 Aug 2026),
  https://www.sso.go.th/eservices/web/UserManual.pdf — §3.2 / §5.1 "แนบไฟล์": .gpg/.enc encrypted with the SSO public key, or
  .txt, .dat, .csv, .xls, .xlsx; no column layout.

Could not be retrieved: the full RD Prep ภ.พ.30 target-field list; any RD Prep fixed import layout for ภ.ง.ด.3/53; the RD .xml
upload spec (not announced); the new ภ.พ.30 form box list (from 1 Mar 2569) and its legal notice; the claimed 2568 SSO notice;
any current SSO statement that the 135-character layout is still accepted.

## Outcome
**Ham ruling (interim) 2026-12-10** (HAM-RULINGS §11, second batch). Settled by the sources:

- ภ.ง.ด.3/3ก and ภ.ง.ด.53 have an RD-published, versioned layout: Format กลาง V2.0 (16/06/2568) — UTF-8, pipe-delimited, no
  outer pipes, CR/LF, one H record + D records, (15,2) amounts with 0.00 for empty, BE ddmmyyyy dates, 6-digit branches,
  forbidden characters, ≤ 3 income items per sequence, filename `TAXTYPE_NID_BRANCH6_YYYY_MM_FT_NN.txt`. It is the SWC/media
  interface; RD Prep can import it through user column mapping, and e-Filing accepts only the resulting .rdx.
- ภ.พ.30: no RD-published fixed import layout; RD Prep import exists only for consolidated (ยื่นรวม) filers via column mapping. Corrected 2026-12-09 (Rev 3, spec opened): RD publishes the RD Prep ภ.พ.30 DataTransfer format V01.00.0001 (24 ก.พ. 2569) for ยื่นรวม filers.
- SSO: an SSO-hosted 135-character fixed-width layout (2010) exists; the 2026 e-Service accepts .txt/.dat/.csv/.xls/.xlsx/GPG,
  with its own downloadable template; current acceptance of the 135-char layout is unconfirmed.

Ham ruling (interim) 2026-12-10 (HAM-RULINGS §11), verbatim:
"Q3 R-18 รับ D-18-1 A, D-18-2 A, D-18-3 B, D-18-4 A เป็นค่าชั่วคราว ต้องยืนยันกับแม่แบบจริงก่อนทำฟีเจอร์ส่งออก / ปิด SP-R ให้ครบ 20 ข้อ"

- D-18-1 A: WHT export = RD Format กลาง V2.0 files, used via RD Prep mapping.
- D-18-2 A: ภ.พ.30 = in-app return + printable worksheet only for v1.
- D-18-3 B: SSO = export the e-Service's own downloaded template (.xlsx).
- D-18-4 A: chase the 2568 SSO form notice and the 2569 ภ.พ.30 form notice before §6.7 is frozen.
- Precondition: confirm against the real templates and an upload test before the export feature is built (items 80-83, ผ.76, ผ.77 stay carried).

## Implementation consequences
- WHT exporter per V2.0: one H row then D rows; header totals = sums of details; sanitise forbidden characters (with a warning,
  master data unchanged); 6-digit payer branch; BE ddmmyyyy; TAX_MONTH 00 for ภ.ง.ด.3ก; version stamp "RD Format กลาง V2.0
  (16/06/2568)". Golden fixtures: one ภ.ง.ด.3 and one ภ.ง.ด.53 file checked field-by-field against the PDFs and imported into
  RD Prep before release.
- SSO exporter: fixed 135 chars per record (byte length per the chosen encoding — to be confirmed), header totals 98-111 /
  112-123 / 124-135, detail as listed, prefix codes from SSO (003/004/005 …), clamped wages and per-employee contributions from
  R-13.
- No hard-coded layouts: store layout definitions as versioned data with source URL and retrieval date.
- Spec §6.7: replace "RD Prep Format กลาง for ภ.พ.30" with the findings above; mark SSO and ภ.พ.30 items as pending live tests.

### Accountant research 2026-12

Research of 2026-12-07/08 on the accountant questions (`คำถามถึงนักบัญชี-TEAS.docx`), mapped on 2026-12-08.
Files: FR = `TEAS2\codex-out\TEAS2-ACCOUNTANT-FINAL-REVIEW.md` (primary, Ham 2026-12-08) · CS = `TEAS2\agy-out\CLOSURE-SUMMARY-9-GROUPS.md` ·
RC = `TEAS2\codex-out\TEAS2-ACCOUNTANT-REFERENCE-CHECK.md` · CR = `TEAS2\codex-out\TEAS2-GEMINI-RESEARCH-CORRECTIONS-45-53-60-65-75.md` ·
MA = `TEAS2\agy-out\TEAS2-ACCOUNTANT-FINAL-MASTER.md` · HB = `TEAS2\sana-out\SP-R-ACCOUNTANT-HANDOFF.md` (Sana's review).
Every row: [ACCOUNTANT-CROSSWALK.md](ACCOUNTANT-CROSSWALK.md). Ham's open list: [HAM-RULINGS-2026-12.md](HAM-RULINGS-2026-12.md).
Recorded Ham outcomes in this note are unchanged. In the item blocks, a "Ham:" line names the Ham decision point the item touches;
"D-xx answered" means the research answers it, not that Ham has decided. Ham decides in HAM-RULINGS-2026-12.md.

| Item | Maps to | Status |
|---|---|---|
| 80 | D-18-1 · R-18 | pending evidence |
| 81 | D-18-2 · R-18 | pending evidence |
| 82 | D-18-3 · R-18 | pending evidence |
| 83 | D-18-4 · R-18 | pending evidence |
| ผ.74 | S-18-1 · R-18 | settled |
| ผ.75 | S-18-2 · R-18 | settled |
| ผ.76 | S-18-3 · R-18 | pending evidence |
| ผ.77 | S-18-4 · R-18 | pending evidence |

#### 80 — ยื่น ภ.ง.ด.3/53 ออนไลน์ ไฟล์ใด
- Finding: ไฟล์รูปแบบกลาง V2.0 (ส่วนต่อ SWC) ผ่าน RD Prep mapping; ต้องมีเทมเพลตจริงและทดสอบอัปโหลด.
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf; https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf; https://efiling.rd.go.th/content/download/RDPrep.pdf
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/index.ts:121 — today ตัวอย่าง H/D/T export → research: V2.0 + RD Prep mapping
- Ham: D-18-1 answered: matches Rec A

#### 81 — ไฟล์ของ ภ.พ.30
- Finding: มีสองช่องทาง (กรอกเอง; ผู้ยื่นรวมนำเข้า). แก้ 2026-12-09 (Rev 3 ข้อ 80–81; spec opened): กรมประกาศรูปแบบข้อมูล ภ.พ.30 สำหรับผู้ได้อนุมัติให้ยื่นรวม ผ่าน RD Prep แบบโอนย้ายข้อมูล, Version 01.00.0001 (24 ก.พ. 2569), ใช้ตั้งแต่ 1 มี.ค. 2569; ยังต้องมีเทมเพลตจริงและทดสอบอัปโหลด.
- Primary sources: https://efiling.rd.go.th/rd-cms/ask; https://efiling.rd.go.th/rd-cms/askresult?iDisplay=15&question=53; RD-eFiling_DataTransfer_V01000001.pdf (see REV3-EVIDENCE-2026-12.md)
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/pp30.ts
- Ham: D-18-2 answered: matches Rec A

#### 82 — ส่ง สปส.1-10 ด้วยไฟล์ใด
- Finding: 135 ตัวอักษร (2553) เทียบกับเทมเพลต .xlsx ของ e-Service; ยังไม่ยืนยัน; ต้องมีเทมเพลตจริงและทดสอบอัปโหลด.
- Primary sources: https://www.sso.go.th/eservices/web/UserManual.pdf; https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/949575a913c647db4f68facd08402585.zip; https://www.sso.go.th/wpr/main/downloads/%E0%B9%82%E0%B8%9B%E0%B8%A3%E0%B9%81%E0%B8%81%E0%B8%A3%E0%B8%A1%E0%B8%95%E0%B9%88%E0%B8%B2%E0%B8%87%E0%B9%86_category_table-list_1_154_0
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/sso.ts:53 — today 135 คอลัมน์ TIS-620 (เดา) → research: ยังไม่ยืนยัน
- Ham: D-18-3 answered: partial (Rec B stands with caveat that neither format is confirmed)

#### 83 — แบบฟอร์มใหม่ปี 2568-2569
- Finding: Form dates settled: สปส.1-10 ฉบับ 2 พ.ศ. 2568 from 1 Jan 2569; new ภ.พ.30 from 1 Mar 2569. Field-level differences between old and new forms come from MA only, not verified. Open: RD Prep minimum version for the new forms has no release note or official notice — verify before go-live. 2026-12-09 (Rev 3 ข้อ 83): the RD e-Filing banner (Rimi's screenshot) says RD Prep V.1.3.2 supports the new ภ.พ.30 from 1 มี.ค. 69; it does not say 1.3.2 is the minimum.
- Primary sources: https://rd.go.th/fileadmin/user_upload/lorkhor/newsbanner/2025/10/info_new_PP30_and_Attach_PP3031102568f.pdf; https://www.rd.go.th/fileadmin/tax_pdf/vat/2568/pp30_010968.pdf; https://www.rd.go.th/7049.html
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/pp30.ts — today เลขช่อง 1–12 ตามแบบทางการ → research: ตรง
- Ham: D-18-4 answered: matches Rec A on dates; version open

#### ผ.74 — รูปแบบไฟล์กลาง V2.0
- Finding: ปรับปรุง 16 มิ.ย. 2568; UTF-8 คั่นด้วยเส้นตั้ง; มีบรรทัดหัวและรายการ; ทศนิยม 2 ตำแหน่ง; วันที่ พ.ศ. ววดดปปปป; รหัสสาขา 6 หลัก. Caveats: Format กลาง 2.0 is the SWC / SWC-UI format, separate from the RD Prep import (MA); the ภ.ง.ด.3 spec mentions "record ไม่เกิน 3 รายการ" and the 3 and 53 column definitions must be read separately (RC).
- Primary sources: https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND3V2_0.pdf; https://www.rd.go.th/fileadmin/user_upload/WHT/Download/FormatPND53V2_0.pdf
- Status: settled
- Mock: frontend/src/mocks/engine/filings/index.ts
- Ham: none

#### ผ.75 — RD Prep นำเข้าไฟล์และ .rdx
- Finding: RD Prep นำเข้าไฟล์คั่นตัวคั่นโดยจับคู่คอลัมน์ แล้วสร้าง .rdx; ระบบยื่นแบบใหม่รับเฉพาะ .rdx.
- Primary sources: https://efiling.rd.go.th/content/download/RDPrep.pdf
- Status: settled
- Mock: frontend/src/mocks/engine/filings/index.ts
- Ham: none

#### ผ.76 — นำเข้า ภ.พ.30 ผู้ยื่นรวม
- Finding: แก้ 2026-12-09 (Rev 3; spec opened): กรมประกาศรูปแบบนำเข้า ภ.พ.30 ผู้ยื่นรวม (RD Prep DataTransfer Version 01.00.0001, 24 ก.พ. 2569); ต้องมีเทมเพลตจริงและทดสอบ.
- Primary sources: https://efiling.rd.go.th/rd-cms/ask; RD-eFiling_DataTransfer_V01000001.pdf (see REV3-EVIDENCE-2026-12.md)
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/pp30.ts
- Ham: none

#### ผ.77 — ไฟล์ สปส. 135 ตัวอักษร
- Finding: ตัวอย่างปี 2553 มีอยู่ แต่ยังไม่ยืนยันว่ารับปัจจุบัน; ต้องมีเทมเพลต สปส. และทดสอบอัปโหลด.
- Primary sources: https://www.sso.go.th/wpr/assets/upload/files_storage/sso_th/949575a913c647db4f68facd08402585.zip
- Status: pending evidence
- Mock: frontend/src/mocks/engine/filings/sso.ts
- Ham: none

**Implementation consequences (mock not changed in this session):**
- `frontend/src/mocks/engine/filings/index.ts` — today a sample H/D/T export → research: central format V2.0 text via RD Prep mapping to .rdx; real templates and an upload test needed (items 80, ผ.74-75).
- `frontend/src/mocks/engine/filings/sso.ts` — today a guessed 135-column TIS-620 layout → research: 135-char (2010) vs e-Service .xlsx unconfirmed; pending live tests (items 82, ผ.77).
- `frontend/src/mocks/engine/filings/pp30.ts` — today boxes 1-12 numbered per the official form → research: matches; no RD-published ภ.พ.30 import layout (items 81, 83, ผ.76; corrected 2026-12-09: RD publishes the DataTransfer format V01.00.0001).
