# Design notes: check of the 2026-12-11 evidence report

Design notes only. Not rulings: nothing here changes a Ham ruling (HAM-RULINGS-*). Source: the project coordinator's check of Rimi's evidence report, 2026-12-11.

- **53:** still 1 Mar 2570; MOF notice No.9 (18 Nov 2568) is the latest.
- **62:** moot in v1. ม.65 ตรี(12) says "ไม่เกินห้าปี", but under ADR-0006 (calendar FY only), "5 periods" and "5 years" give the same result.
- **3:** no change. ADR-0014 already rests on พ.ร.ฎ.10 ม.5 and the e-Filing payment page.
- **60:** the SSO "+7 working days for e-Service + e-Payment" comes from one Labour Ministry notice dated 27 Dec 2567, for wages from Jan 2568 onward. Store it as date-ranged config, not yearly.
- **51:** one COR may be reused across payments when payee, country and coverage period match; otherwise a human check (SP4.4).
- **Bonus:** a per-pay-item "SSO wage" flag that the user sets, with no automatic default (SP4.7). Still open with the accountant.
- **80–83:** official templates were found (WHT Format V2.0, SWC 1.5.4, SSO 135-char + Excel sample), but none is proven accepted yet (SP4.8 / P7).
