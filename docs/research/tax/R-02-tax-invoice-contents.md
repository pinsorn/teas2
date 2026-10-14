# R-02: Required contents of a full tax invoice (ม.86/4), buyer TIN and head-office/branch, who may use the label "ใบกำกับภาษี", copies

| Status | Spec refs | Effective date checked |
|---|---|---|
| Partial → Ham | SP0 §6.2 I3 | 2026-10-14 |

## Question
What must a full tax invoice (ใบกำกับภาษีแบบเต็มรูป) contain under ม.86/4? When must the buyer TIN and the buyer's
สำนักงานใหญ่/สาขา be shown (VAT-registered vs other buyers)? Who may issue a document labelled "ใบกำกับภาษี"?
What copies are required? Source prompt: `raw/B1/prompt.md`; answers: `raw/B1/claude.md`, `codex.md`, `gemini.md`.

## Verdicts
| Model | Answer (summary) | Key primary sources | Confidence |
|---|---|---|---|
| Claude | Eight ม.86/4 items. Seller states สำนักงานใหญ่/สาขาที่. Buyer TIN only when buyer "must have and use a TIN" (in practice VAT-registered); buyer branch only if VAT-registered. Applies to invoices from 1 Jan 2557 or 2558 (unsure). Thai language/THB; **any foreign language needs DG approval** (cites ฉบับ 39 ข้อ 5, ฉบับ 77). Only VAT registrants may issue (ม.86/13); lists ม.86/1 barred registrants. Original to buyer, copy kept; ฉบับ 247 (2023) adds e-signature print sentence. | ประมวลรัษฎากร ม.86, 86/1, 86/4, 86/13; ประกาศอธิบดี ฉบับ 39 ข้อ 1, 3, 7-11; ฉบับ 196/199; ฉบับ 77; ป.86/2542 | High (items); Medium (effective date) |
| Codex | Same eight items. Buyer TIN + branch **only for VAT-registered buyer**; non-registered buyer: name/address only. Seller branch may be สำนักงานใหญ่/HO/HQ/00000 or 5-digit code. Buyer-ID rules apply to invoices from 1 Jan 2015 (2558). **English + THB has standing approval** (ฉบับ 92 ข้อ 2); other language/currency needs approval. Non-registered company may not issue; ม.86/13 liability. ฉบับ 247 (6 Jan 2023) adds ข้อ 10-11; กฎกระทรวง 384 (2022). | ม.86, 86/1-86/4, 86/13; ฉบับ 39 ข้อ 1-9; ฉบับ 92; ฉบับ 247; กฎกระทรวง 384 | High |
| AGY (Gemini) | Same eight items. Seller indicator always mandatory (สำนักงานใหญ่/สนญ/HO/HQ/00000; สาขาที่/Branch No./00001). Buyer TIN + branch **only when buyer is VAT registrant**; missing → buyer's input tax barred (ม.82/5(2)). Effective 1 Jan 2015. **English + THB blanket permission under ป.86/2542 ข้อ 8 "วรรคสอง"**. Non-registrant issuing: ม.86/13 liability, ม.89(6) 2x penalty, ม.89/1 surcharge, ม.90/4(3) criminal; also says ม.82/16 gross-turnover registrants barred. Copy kept 5 years (ม.87/3). Document-set legends must be pre-printed/computer-generated, rubber stamp "invalidates input tax deduction". ฉบับ 247 adds ข้อ 10-11. | ม.86, 86/1, 86/4, 86/12, 86/13, 82/5, 82/16, 89(6), 90/4(3); ฉบับ 39 ข้อ 1, 3, 7-11; ฉบับ 199; ป.86/2542 ข้อ 6, 8, 21-23 | High |

## Agreement
**Partial.** All three agree on the eight ม.86/4 items, that buyer TIN and buyer branch are conditional on the buyer
being VAT-registered, that the seller's establishment must be shown, that only entitled VAT registrants may issue
(ม.86/13), and on the 2023 ฉบับ 247 additions. Concrete differences for Ham:

1. **Language (legal basis and condition differ).** Claude: any foreign language needs DG approval. Codex: English +
   THB is pre-approved under ฉบับ 92 ข้อ 2. Gemini: English + THB permitted under ป.86/2542 ข้อ 8 วรรคสอง. Spot check
   supports Codex and Gemini on substance (both sources confirmed); Gemini's paragraph number is wrong (it is ข้อ 8
   วรรคหนึ่ง). Claude is wrong on this point.
2. **Buyer-TIN condition wording.** Claude frames it as "a person who must have and use a TIN" and leaves open
   non-registered TIN holders. Codex and Gemini: VAT-registered buyers only. Spot check: ฉบับ 39 ข้อ 7 text is limited
   to buyers "ซึ่งเป็นผู้ประกอบการจดทะเบียน" (supports Codex/Gemini).
3. **Effective date of ข้อ 7-9.** Claude: 1 Jan 2557 or 2558 (unsure). Codex and Gemini: 1 Jan 2558 (2015). Spot check:
   2558.
4. **Scope of barred issuers.** Claude lists ม.86/1 categories (ม.86/2 principals, ม.86/1(1/1) foreign e-service, ม.83/5,
   ม.83/6(3)). Gemini adds ม.82/16 gross-turnover registrants as barred, and lists ม.86/11 deregistered operators
   (DG-permitted) as an additional *authorised* issuer; Codex does not list. Neither Gemini point was checked here.
5. **Consequences of unauthorised issue.** Gemini adds ม.89(6) 2x penalty and ม.90/4(3) criminal offence; Claude cites
   ม.86/13 and ม.90/4(3); Codex cites ม.86/13 only. Spot check confirms ม.89(6) and ม.90/4(3) (below).
6. **Gemini-only claims not verified:** document-set legends applied by rubber stamp "invalidate input tax deduction";
   copy retention 5 years under ม.87/3 (retention belongs to R-04). Treat as unverified.

## Primary-source spot check
Consolidator opened these on 2026-10-14 (state of the law as of 2026-10-14). gemini.md wraps every URL in
`https://www.google.com/search?q=`; they were unwrapped to the rd.go.th addresses below.

- **ประมวลรัษฎากร ม.86/4** (รัฐสภา/Revenue Code, VAT chapter in force 1 Jan 2535; RD consolidation, page updated
  16-09-2025), https://www.rd.go.th/5208.html — item (1): "คำว่า “ใบกำกับภาษี” ในที่ที่เห็นได้เด่นชัด"; วรรคสอง:
  "ให้ทำเป็นภาษาไทย เป็นหน่วยเงินตราไทย". Items (1)-(8) match all three models. Only 2020-2026 amendment note on the
  page: พ.ร.บ.แก้ไขเพิ่มเติมประมวลรัษฎากร (ฉบับที่ 53) พ.ศ. 2564, effective 11 Feb 2021, touching ม.86/1(1/1). Says what the
  models claim.
- **ม.86/13**, same URL — "ห้ามมิให้บุคคลซึ่งมิใช่ผู้ประกอบการจดทะเบียนหรือมิใช่ผู้มีสิทธิออกใบกำกับภาษี". Confirms all three.
- **ม.89(6), ม.90/4(3)** (https://www.rd.go.th/5209.html, page updated 08-07-2026) — ม.89(6): "ให้เสียเบี้ยปรับอีกสองเท่าของจำนวนภาษีตามใบกำกับภาษี";
  ม.90/4(3) covers issuing without right under ม.86/13 (3 months-7 years, 2,000-200,000 baht). Confirms Gemini's added consequences.
- **ประกาศอธิบดีกรมสรรพากร เกี่ยวกับภาษีมูลค่าเพิ่ม (ฉบับที่ 39)**, กรมสรรพากร, signed 24 Aug 2535, effective 1 Sep 2535,
  https://www.rd.go.th/3400.html —
  ข้อ 7: buyer TIN "ซึ่งเป็นผู้ประกอบการจดทะเบียน", applying "ตั้งแต่วันที่ 1 มกราคม พ.ศ. 2558 เป็นต้นไป";
  ข้อ 8: seller head office may be "สำนักงานใหญ่", "สนญ", "HO", "HQ" or "00000"; branch "สาขาที่ ..", "Branch No. ..", "00001";
  ข้อ 9: buyer branch for registered buyers, same 2558 start; amended by ฉบับ 199 effective 26 Dec 2556;
  ข้อ 11 (added by ฉบับ 247, effective 6 Jan 2566): "เอกสารนี้ได้จัดทำและส่งข้อมูลให้แก่กรมสรรพากรด้วยวิธีการทางอิเล็กทรอนิกส์".
  Confirms Codex and Gemini on condition and date; resolves Claude's 2557/2558 doubt to **2558**.
- **คำสั่งกรมสรรพากร ที่ ป.86/2542**, กรมสรรพากร, 19 Jul 2542, https://www.rd.go.th/3568.html — ข้อ 8 วรรคหนึ่ง:
  "จะจัดทำเป็นภาษาไทยหรือภาษาอังกฤษก็ได้" (THB required; other language/currency needs DG approval). ข้อ 8 วรรคสอง is
  about abbreviations "บจ."/"หจก.", **not** English — Gemini's paragraph citation is wrong, substance right.
- **ประกาศอธิบดี (ฉบับที่ 92)**, กรมสรรพากร, signed 21 May 2542, effective 1 Jun 2542, https://www.rd.go.th/3371.html — ข้อ 2:
  English + THB "ให้ถือว่าได้รับอนุมัติจากอธิบดีกรมสรรพากรตามประกาศฉบับนี้". Confirms Codex; contradicts Claude's
  "foreign language needs approval" for English.

No 2024-2026 amendment to ม.86/4 or ฉบับ 39 ข้อ 7-9 was found on the pages opened.

## Outcome
**Provisional pending Ham** (the substance below is what the primary sources opened say; Ham rules on the open items).

- Full tax invoice must show: "ใบกำกับภาษี" prominently; seller name, address, 13-digit TIN (+ agent/auctioneer where
  ม.86/2-86/3 applies); seller establishment (สำนักงานใหญ่/สนญ/HO/HQ/00000, or สาขาที่ NNNNN/00001); buyer name and
  address; serial number (+ book number if any); description, kind, quantity, value; VAT shown separately; issue date.
- Buyer is VAT-registered → buyer 13-digit TIN and buyer สำนักงานใหญ่/สาขา per its ภ.พ.20 are mandatory (ฉบับ 39 ข้อ 7, 9;
  invoices from 1 Jan 2558). Buyer not VAT-registered → name and address only.
- Language: Thai or English, THB, Thai or Arabic numerals. Other languages or foreign currency need DG approval (ฉบับ 92;
  ป.86/2542 ข้อ 8).
- Only an entitled VAT registrant may issue a document labelled ใบกำกับภาษี/ใบเพิ่มหนี้/ใบลดหนี้ (ม.86/13); unauthorised
  issue → liability for the VAT shown, 2x penalty (ม.89(6)), criminal offence (ม.90/4(3)).
- Original to buyer, copy retained (ม.86). e-signed invoice printed on paper carries the ฉบับ 39 ข้อ 11 sentence.

Ham to rule: (a) accept Codex/Gemini on English (recommended, source-confirmed); (b) whether ม.82/16 gross-turnover
registrants are in scope for TEAS 2 at all; (c) whether to adopt Gemini's unverified "no rubber stamp for document-set
legends" rule.

## Implementation consequences
- Seller establishment field mandatory; accepted renderings per ฉบับ 39 ข้อ 8.
- Buyer record: VAT-registered yes/no/unknown. Yes → require 13-digit TIN (checksum) and branch code; unknown must not
  silently default to 00000.
- Allow English template with THB without an approval flag; foreign currency or other languages require an approval flag.
- Non-VAT tenant: hard-block "ใบกำกับภาษี", "ใบเพิ่มหนี้", "ใบลดหนี้" labels.
- e-Tax printout: emit ข้อ 11 sentence.
- Tests: invoice to VAT buyer without TIN/branch is rejected; invoice to non-VAT buyer without TIN is accepted; English
  template accepted; non-VAT tenant cannot render the label.
- Golden fixtures: one full invoice to a registered buyer (branch 00001) and one to an individual.
