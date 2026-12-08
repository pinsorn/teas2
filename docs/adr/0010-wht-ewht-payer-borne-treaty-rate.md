# ADR-0010: WHT — no ภ.ง.ด.3/53 line or 50 ทวิ after a successful e-WHT remittance; payer-borne modes; treaty rate per payment

| Date | Status | Deciders |
|---|---|---|
| 2026-12-08 (D-06-2 added the same day, round 2) | Accepted | Ham, orchestrator |

## Context

SP0 §6.2 I7 gives three payer modes (deduct, gross-up once, gross-up always) and one WT per income type per payment;
SP0 §6.5 G3 takes the WHT rate from the WHT type in force on the payment date (TEAS 1's free-typed rate was defect
C-6). The accountant research of 2026-12 answered three points that change this:

- D-06-4 (accountant question 20): a WHT amount remitted successfully through the e-WHT bank channel (ม.3 ปัณรส,
  กฎกระทรวง 402) is already filed; listing it again on ภ.ง.ด.3/53 is a duplicate filing.
- D-06-1 / D-19-2 (questions 17, 47, 50): "once" and "in full" are both lawful for domestic WHT (ป.7/2528 ข้อ 3;
  ป.96/2543); for ภ.ง.ด.54 / ภ.พ.36 the borne tax is added in full, iteratively (ป.104/2544 ข้อ 4), and no source gives
  a VAT base under "once".
- D-19-1 (question 49): a treaty rate needs treaty and residence evidence (ม.70; ภ.ง.ด.54 instructions).

## Decision

Ham rulings 2026-12-08 (Sana's ruling pack, research-backed; decision 5 from round 2):

1. **e-WHT (D-06-4):** a successful e-WHT remittance gets no ภ.ง.ด.3/53 line and no 50 ทวิ. An ordinary transfer or
   a failed e-WHT keeps the normal flow (ภ.ง.ด.3/53 line + 50 ทวิ).
2. **Payer-borne tax, domestic (D-06-1 Rec B):** the mode (once or in full) is chosen per contract every time; there
   is no silent default mode. Under "once", the amount A is user-entered, defaulted to the first-round tax.
3. **Payer-borne tax, foreign (D-19-2 Rec B):** ภ.ง.ด.54 / ภ.พ.36 use "in full" only. Net 100,000.00 at 15% → base
   117,647.06, tax 17,647.06, ภ.พ.36 VAT 8,235.29.
4. **Treaty rate (D-19-1 Rec B):** the user enters the treaty rate per payment, with treaty and residence evidence;
   0% or a treaty rate is never applied automatically; fallback 15%, dividends 10%.
5. **e-WHT rate (D-06-2 Rec A, round 2 the same day, without the "order pending" note):** 1% for payments from
   1 ม.ค. 2569 to 31 ธ.ค. 2570 remitted through the ม.3 ปัณรส bank channel only, as effective-dated WHT rate rows with
   the e-WHT flag; ท.ป.371/2569 amends ท.ป.4/2528 for that method. An ordinary transfer keeps the normal rate.

## Consequences

- A WHT line needs an e-WHT flag and the remittance outcome (success / failed) before the ภ.ง.ด.3/53 export and the
  50 ทวิ run. The same flag selects the 1% rate of decision 5.
- A WHT contract or payment carries the payer mode with no default; ภ.ง.ด.54 offers deduct and "in full" only.
- A treaty rate below the WHT type's rate is per-payment data with evidence attached, not tax reference data (§6.6).
- Item 50 (ภ.ง.ด.54 "once") and item 51 (zero ภ.ง.ด.54 under a treaty; interim: prompt case by case) stay open for
  the accountant.
- No mock or code changed: `filings/pnd-wht.ts` lists every WHT line, `filings/pp36.ts` keeps the line net as the base,
  `wht.ts` and `settlement.ts` are as built.

## Spec changes (to apply when SP0 is next revised; SP0 is not edited here)

- SP0 §6.2 I7: "three payer modes" → deduct, gross-up once (domestic only, chosen per contract, no default), gross-up in
  full; "one WT per income type per payment" → except a payment whose WHT was remitted successfully through e-WHT,
  which gets no WT and no ภ.ง.ด.3/53 line.
- SP0 §3.1 WT row and §7.11 "Issues | PV / PR → WT": the same e-WHT exception.
- SP0 §6.5 G3 "WHT rate comes from the WHT type in force on the payment date": except a ภ.ง.ด.54 treaty rate entered
  per payment with evidence; the 1% e-WHT rate (decision 5) applies only to a payment remitted through e-WHT.

Links: [DECISIONS.md](../research/tax/DECISIONS.md) (D-06-1, D-06-2, D-06-4, D-19-1, D-19-2) ·
[R-06](../research/tax/R-06-wht-rates-modes-50tawi.md) · [R-07](../research/tax/R-07-reverse-charge-pp36.md) ·
[R-19](../research/tax/R-19-payments-abroad-pnd54.md) · [HAM-RULINGS-2026-12.md](../research/tax/HAM-RULINGS-2026-12.md) §2, §4 ·
[ACCOUNTANT-CROSSWALK.md](../research/tax/ACCOUNTANT-CROSSWALK.md) rows 17, 18, 20, 47, 49, 50.
