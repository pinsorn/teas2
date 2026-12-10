# ADR-0014: Output VAT is computed once per document per rate; a ภ.พ.30 payment drops the satang to other income

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 | Accepted | Ham, orchestrator |

## Context

- SP0 §6.2 I2 today reads "Rounding: per line, half away from zero, 2 decimals; header = Σ lines" (TEAS 1 behaviour;
  "[SP-R] confirm"). This ADR amends I2. The charter text itself changes in SP-R Task 11; SP0 is not edited here.
- The mock engine computes VAT per line and sums it: `computeLine` rounds each line's VAT
  (`frontend/src/mocks/engine/vat.ts:25-26`) and `computeDoc` takes the header VAT as the sum of the lines
  (`vat.ts:33-37`). A correction note carries `vatOverride` per line (`vat.ts:27`, `notes.ts:48-65`,
  `corrections.ts:56`). The ledger posts `OutputVat` from that header sum (`ledger.ts:27`); the ภ.พ.30 and the sales
  register read the per-line results (`filings/pp30.ts:73`, `reports/sales-summary.ts:55`). (Cited from the main
  checkout; the `docs/sp-r` worktree carries no `frontend/`.)
- The research for D-01-1 (accountant questions 1 and ผ.4; R-01) found that both methods are legal. ป.86/2542 ข้อ 4(6)
  and 10 fix the rounding at the third decimal and tolerate a rounding gap, but state no per-line or per-total rule. The
  ruling กค 0706/พ./691 (https://www.rd.go.th/30745.html) allows VAT on the total, for an abbreviated tax invoice (RC
  reads it as an abbreviated-invoice ruling only). Rev 3 item 1 cites the ETDA e-Tax structure (ETDA Rec. 3-2560 V03),
  which carries the tax total per rate at document level; that point was taken from Rev 3 and not opened for this note.
  Dated note 2026-12-09: opened ETDA Rec. 3-2560 (Trade Services Message Standard, version 2.0), English translation V03 (https://www.etda.or.th/getattachment/43f4a6d7-946e-4fc3-b5d4-e3c64f9d197a/20250515_ETDA-Rec-3-2560_English-V03.pdf.aspx; the Thai text is the authoritative one). In its Table 2 the header trade tax (3.3.2 `ApplicableHeaderTradeSettlement/ApplicableTradeTax`, 0..n: tax type, rate, basis amount and VAT amount, pp. 20–21) is required on a tax invoice and on a debit / credit note, while the line trade tax (3.4.5.1 `SpecifiedLineTradeSettlement/ApplicableTradeTax`, p. 31) is bilaterally determined; guideline 8.15 (p. 41) shows one header entry per tax type and rate (VAT 7%, VAT 0%, FRE). No rule found in section 7 (R1–R3, debit / credit notes) or guideline 8.19 ties the header VAT amount to the sum of line VAT amounts. The structure does carry VAT per rate at document level, as Rev 3 says; it does not prescribe how that amount is computed.
  The example: two lines of 0.50 at 7% give 0.08 per line and 0.07 on the total.
- Ham's rule B for D-01-2 (2026-10-14; confirmed 2026-12-08): each CN / DN line per tax code carries that code's actual
  VAT change, original against proposed, so the note total is the absolute delta. ADR-0011 caps the cumulative note VAT
  per tax code at the invoice's VAT for that code.
- Item 3 / D-01-3: พ.ร.ฎ. 10 ม.5 exempts "เศษของบาท". The RD e-Filing payment page (https://efiling.rd.go.th/rd-cms/bank,
  opened 2026-12-09, Rev 3 ข้อ 3) waives the satang of the computed tax on payment, except the WHT returns (ภ.ง.ด.1, 2,
  3, 53, 54) and ภ.พ.36. So a ภ.พ.30 payment drops the satang (Rev 3: 200.39 pays 200) and a ภ.พ.36 or WHT payment keeps
  it. The mock accepts only the exact satang as a payment (`frontend/src/mocks/engine/filings/payment.ts:60`).

## Decision

Ham rulings 2026-12-08 round 3 (Sana's recommendation, research-backed). Ham chose "Use all three recommendations" on the
decision card "ข้อ 1 ใช้ยอดรวมต่ออัตรา · ข้อ 3 เศษสตางค์เข้ารายได้อื่น · ข้อ 75 หาร 365". Lines marked "(ADR detail)"
elaborate the ruling for the spec; they are not part of it.

1. **D-01-1 Rec A (items 1 and ผ.4): VAT is computed once per document per rate.**
   - `VAT_r = round_half_away_from_zero(Σ taxable base of the lines at rate r × r, 2)`. Line amounts stay rounded per
     line, as today.
   - Per-line VAT is display-only. Allocate `VAT_r` across the rate-r lines in proportion to their base, round each
     line half away from zero, and put the residual (`VAT_r` − Σ rounded) on the line with the largest base; on a tie,
     the first such line.
   - With VAT-inclusive pricing: `VAT_r = round(gross_r × r / (1 + r), 2)` and `base_r = gross_r − VAT_r`, at document
     level.
   - Invariants: Σ display line VAT = `VAT_r` for each rate; document total = Σ line amounts + Σ `VAT_r`; the output VAT
     posting, the output VAT register and the ภ.พ.30 carry `VAT_r` per document; Dr = Cr.
   - Abbreviated tax invoices follow the same rule.
   - **Interaction with D-01-2 rule B and ADR-0011:** a CN / DN's VAT per tax code = the original document's `VAT_r` −
     `VAT_r` recomputed on the proposed values. Both are once-rounded totals, so the note total is still the absolute
     delta. The cumulative cap per tax code (ADR-0011) still holds.
   - (ADR detail) For a note issued after other live notes, "the original document's `VAT_r`" is the open VAT from
     stored figures and "the proposed values" are the open base after the note ("Notes after issue" below); after a
     cancel the open VAT is not a once-rounded total. "Still holds" means the ADR-0011 cap stays in force and is
     checked when each note is issued (A2 below for debit notes; a cancel: "Not ruled here").
   - **ADR-0011 cap with debit notes** (Sana's reading of the round-2 ruling, consistent with its stated reason; not a
     new Ham ruling; Ham may veto): per invoice and tax code, the VAT of the live CNs may not exceed the issued `VAT_r`
     plus the VAT of the live DNs, and their value may not exceed the original value plus the value of the live DNs;
     cancelled notes do not count. The per-line credit cap (G3, ADR-0002) is unchanged: a DN never raises a line's
     credit room (`notes.ts:104-118`), so on the value side that cap binds first. The ruling's ground is that a CN
     cannot reduce output VAT beyond what was charged, and a DN raises what was charged (ม.86/9–86/10). Example: base
     100.07 (VAT 7.00), DN 0.01 (VAT 0.01: 100.08 × 7% = 7.0056 → 7.01), then CN 100.07 (VAT 7.01 − round(0.01 × 7%)
     = 7.01 ≤ 7.00 + 0.01) is allowed; read as credits only, 7.01 > 7.00 would refuse it.
   - Reason: both methods are legal (R-01); ruling 691 allows the total method; Rev 3 item 1 reports that the ETDA
     e-Tax structure carries the tax total per rate at document level.
   - (ADR detail) **Per tax code.** `VAT_r` is computed per tax code. Each code has one rate, so per code = per rate; if
     two codes ever share a rate, compute per code.
   - (ADR detail) **Exclusive prices.** Line net = the line amount rounded after line discount;
     `VAT_r = round_half_away_from_zero(Σ line net × r, 2)`; document total = Σ line net + Σ `VAT_r`.
   - (ADR detail) **Inclusive prices.** `gross_r` = Σ rounded line gross after discount;
     `VAT_r = round_half_away_from_zero(gross_r × r / (1 + r), 2)`; `base_r = gross_r − VAT_r`. Display VAT is allocated in
     proportion to line gross, with the residual rule; line net = line gross − line display VAT, so Σ line net = `base_r`;
     document total = Σ `gross_r`. The "line amounts + Σ `VAT_r`" invariant above holds for exclusive prices only.
     Worked check: two inclusive lines of 0.50 at 7%. `gross_r` = 1.00; `VAT_r` = round(1.00 × 7 / 107 = 0.0654) = 0.07;
     base 0.93. Each line's share is 0.035, which rounds half away from zero to 0.04, so Σ = 0.08 and the residual is
     0.07 − 0.08 = −0.01. It goes on the line with the largest |gross|, the first on a tie. Display VAT is 0.03 (line 1) +
     0.04 (line 2), the nets are 0.47 + 0.46 = 0.93, and the total is 1.00.
   - (ADR detail) **Posting, both branches.** Dr AR = document total; Cr revenue = Σ line net; Cr output VAT = Σ `VAT_r`;
     Dr = Cr.
   - (ADR detail) **Allocation.** When every rate-r line has the same sign: allocate `VAT_r` in proportion to the line
     base (line gross for inclusive prices), round each share half away from zero, and put the residual on the line
     with the largest |base| (|gross|), the first on a tie; when `VAT_r` = 0, every line's display VAT is 0.
   - (ADR detail) **Notes after issue.** Per tax code, an invoice's open VAT = its issued `VAT_r` − the stored VAT of
     its live CNs + the stored VAT of its live DNs, and its open base = its issued base − the stored nets of its live
     CNs + the stored nets of its live DNs ("live" = not cancelled). Stored figures are never recomputed. A CN's VAT
     per tax code = the open VAT before it − `round_half_away_from_zero(open base after it × r, 2)`; a DN's is the
     mirror. Each note stores its own per-code VAT and net at issue. For an ADR-0002 CN + DN pair, the CN is computed
     first and the DN on the state after it. Properties: with no cancel the notes telescope (base 1.50 at 7%: CN 0.75
     + CN 0.75 → 0.06 + 0.05 = 0.11; base 100.00: CN 30 + CN 30 → 2.10 + 2.10), and a note never puts the live notes
     over the cap of A2 (after any note the open VAT is the once-rounded VAT on the open base, never below 0); only a
     cancel can ("Not ruled here"). A note that brings the open base to 0 makes the signed VAT total of the live notes
     (CN +, DN −) exactly the issued `VAT_r`, also after a cancel (base 100.00: CN 1.50 → 0.10, CN 1.50 → 0.11, cancel
     the first, CN 98.50 → 6.89; live 0.11 + 6.89 = 7.00).
2. **D-01-3 (item 3): a ภ.พ.30 payment drops the satang to other income.**
   - e-Filing waives the satang when a ภ.พ.30 is paid. The ภ.พ.36 and the WHT returns (ภ.ง.ด.1, 2, 3, 53, 54) are paid
     in full, satang included.
   - The payment of a ภ.พ.30 posts: Dr VAT payable, the exact amount; Cr bank, the amount paid (the exact amount
     truncated to whole baht); Cr an other-income account set in the posting rules, the difference. Example: payable
     200.39 → Dr VAT payable 200.39, Cr bank 200.00, Cr other income 0.39.
   - Verification note, not a blocker: Rev 3 still suggests one real-portal payment test before the payment spec freezes.
   - (ADR detail) Cr bank = the amount actually paid; an e-Filing ภ.พ.30 payment pays the whole-baht truncation of the
     exact amount. Cr other income = exact − paid, allowed only for a ภ.พ.30 and only when 0 ≤ difference < 1.00. The
     payment check accepts paid ∈ {exact, its whole-baht truncation} for a ภ.พ.30 and paid = exact for any other return.
     The first-line check (`payment.ts:57`) compares the payable debit with the tax due, not with the amount paid.
     Dr = Cr.

Item 75 (D-16-3) was ruled on the same card: tax depreciation for a partial holding period is days held ÷ 365 × the annual
amount, capped at the annual amount, also across 29 ก.พ. It changes no SP0 text, so it has no decision here; it is
recorded in DECISIONS.md, R-16 and the vector V-14 (scenario S-23).

Not ruled here:

- The other-income account code and the posting-rule role that resolves to it (ADR-0013 likewise leaves codes to the
  spec). The mock's `RoundingDifference` role resolves to an expense account
  (`frontend/src/mocks/fixtures/posting-profiles.ts:8`), so it is not that role as it stands.
- A ภ.พ.30 payable below one baht (the truncated payment would be zero), and a payment that carries a surcharge: the
  ruling states the whole-baht truncation of the tax payable only.
- How a CN / DN is rounded when the proposed document is recomputed: rule B and its 0.01 possible gap against VAT on the
  value difference are unchanged (D-01-2).
- The `VAT_r` base when a document carries document-level allowances or charges, or an applied deposit (ADR-0012; S-28
  `applyDeposit`): left to the SP4.2 / SP4.3 spec.
- The purchase side: the method used for the ข้อ 10 computed-VAT comparison is not ruled. Computing per line
  under-claims against a vendor who computes per rate (S-03: printed 7.66, per line 7.65). Recommendation for Ham / Sana:
  compute per rate as for sales, or accept a printed figure equal to either legal method. ผ.2 / S-01-2 stays pending
  evidence. SP4.4 spec note (coordinator 2026-12-09; not a ruling): on the purchase side, accept the printed VAT on a vendor's tax invoice when it equals either legal method (once per rate, or per line summed); otherwise flag the invoice for review. Never silently replace the printed figure. ผ.2 stays pending evidence.
- Lines of both signs at one rate (a negative line on a VAT-inclusive document): how display VAT, and so each line's
  net, is allocated. Two inclusive lines of +107.00 and −107.00 at 7% give `VAT_r` = 0, and a 0 share would leave nets
  of ±107.00 rather than ±100.00.
- A residual can give a same-sign line display VAT of the opposite sign: 20 inclusive lines of 0.08 at 7% give
  `VAT_r` 0.10, each share 0.005 rounds to 0.01, the residual −0.10 makes line 1's display VAT −0.09 and its net 0.17
  against a gross of 0.08.
- After a cancel in the middle of a note sequence, the open VAT can differ by a few satang (0.02 seen) from the VAT on
  the open base, and a later note can then carry VAT of the opposite sign (base 1.00: CN 0.02 → 0.00, CN 0.34 → 0.03,
  cancel the first, CN 0.01 → −0.01): allow it or floor it; the spec decides and tests it.
- Whether a cancel is checked against the caps like an issue: cancelling a DN after a CN can leave the live CNs above
  the cap of A2 (base 0.06, VAT 0.00: DN 0.02 → 0.01, CN 0.04 → 0.01, cancel the DN: live CN VAT 0.01 > 0.00).
- Notes against a VAT-inclusive invoice: the note formula above is written on base × r.

## Consequences

- The mock engine that computes per-line VAT today (`frontend/src/mocks/engine/vat.ts:18-39`, with its consumers
  `ledger.ts`, `notes.ts`, `corrections.ts`, `filings/pp30.ts`, `reports/sales-summary.ts`) must move to the per-rate
  total plus the display allocation. The mock is not changed in this work.
- The contract and the SP4.2 document engine carry VAT per rate at header level (`VAT_r` is the stored figure); the line
  VAT is an allocation shown on the document, not a second source of truth. (ADR detail) "Frozen at issue" means the
  issued document's own stored `VAT_r`; each note stores its own per-code VAT at its issue; neither is re-derived when
  master data changes.
- Golden fixtures: S-03 is expected to differ from the TEAS 1 capture by 0.01 (per line 0.03 + 2.33 + 5.29 = 7.65; on
  the total 109.42 × 7% = 7.6594 → 7.66; document total 117.08 against 117.07), and S-17's output VAT total, which
  includes S-03, by the same 0.01. Both are Task 10 deltas. No other captured scenario has two lines at one rate, so the
  others do not change (README, `teas2Delta`).
- Payment: `payment.ts:60` (`sat(ref.amount) !== taxDueOf(f)`) must accept the whole-baht truncation of the tax due, for
  the ภ.พ.30 only. The posting-shape checks next to it (`payment.ts:57-59`: one debit on the payable, debit-only middle
  lines, a bank credit equal to everything debited) also have to allow the other-income credit.
- Rule B: the CN / DN engine computes, stores and then allocates each note's per-code VAT as in "Notes after issue";
  `vatOverride` per line becomes the allocation. The mock does this today per invoice line from stored VAT
  (`notes.ts:36-42`, `:47-65`); the per-code rule is its per-code version. The cap check reads the same stored per-code
  figures.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §6.2 I2 "Rounding: per line, half away from zero, 2 decimals; header = Σ lines": line amounts round half away from
  zero to 2 decimals; VAT is computed once per document per rate on the taxable total (or on the gross, when prices
  include VAT); the line VAT is an allocation with a residual line.
- SP0 §6.2 I9 / §6.5 G3 (CN / DN per tax code): a CN's VAT per tax code = the open VAT (issued `VAT_r` − live CN VAT
  + live DN VAT, all stored figures) − the once-rounded VAT on the open base after the note; a DN's is the mirror. The
  per-line cap of ADR-0002 and the per-code cap of ADR-0011 (read as in A2) are unchanged.
- The filing payment spec: ภ.พ.30 payment posting with the satang to other income; the posting-rule role for it.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (D-01-1, D-01-3, D-16-3) · [R-01](../research/tax/R-01-vat-rounding.md) ·
[R-16](../research/tax/R-16-used-asset-sale-vat-depreciation.md) · [ADR-0002](0002-tax-invoice-adjustment-notes.md) ·
[ADR-0011](0011-cn-cap-hard-block-service-billing.md) · [HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §9 ·
[ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md) rows 1, 3, 75, ผ.4 ·
[ACCOUNTANT-VECTORS.md](../research/tax/ACCOUNTANT-VECTORS.md) V-14 · `fixtures/golden/scenarios.json` S-03, S-17, S-23.
