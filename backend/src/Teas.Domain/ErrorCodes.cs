namespace Teas.Domain;

/// <summary>One registry row: HTTP status (AltStatus = the second status of a code that differs by route), Thai and English title.</summary>
public sealed record ErrorEntry(int Status, string Th, string En, int? AltStatus = null);

/// <summary>
/// SP3 5.2 error-code registry. Must equal the frozen frontend ERROR_CODES (test) plus the backend-only codes at the end.
/// A code literal anywhere in source that is not a key here fails the architecture test.
/// </summary>
public static class ErrorCodes
{
    public static IReadOnlyDictionary<string, ErrorEntry> All { get; } = new Dictionary<string, ErrorEntry>
    {
        ["auth.invalid_credentials"] = new(401, "อีเมลหรือรหัสผ่านไม่ถูกต้อง", "Email or password is incorrect"),
        ["auth.locked"] = new(429, "พยายามเข้าสู่ระบบผิดหลายครั้ง บัญชีถูกล็อกชั่วคราว 15 นาที ลองใหม่ภายหลัง", "The account is temporarily locked"),
        ["auth.challenge_invalid"] = new(401, "การเข้าสู่ระบบหมดอายุ กรอกอีเมลและรหัสผ่านใหม่อีกครั้ง", "The sign-in challenge is invalid or expired"),
        ["auth.totp_invalid"] = new(401, "รหัสยืนยันไม่ถูกต้อง", "The verification code is incorrect"),
        ["auth.session_expired"] = new(401, "เซสชันหมดอายุ กรอกรหัสผ่านเพื่อดำเนินการต่อ", "The session has expired"),
        ["auth.unauthenticated"] = new(401, "ยังไม่ได้เข้าสู่ระบบ", "Not signed in"),
        ["auth.not_expired"] = new(409, "เซสชันยังไม่หมดอายุ", "The session has not expired"),
        ["auth.current_password_invalid"] = new(422, "รหัสผ่านปัจจุบันไม่ถูกต้อง", "The current password is incorrect"),
        ["auth.password_mismatch"] = new(422, "รหัสผ่านใหม่และการยืนยันไม่ตรงกัน", "The password and its confirmation do not match"),
        ["auth.password_weak"] = new(422, "รหัสผ่านใหม่ต้องยาวอย่างน้อย 10 ตัวอักษร และมีตัวพิมพ์เล็ก ตัวพิมพ์ใหญ่ และตัวเลข", "The password is too weak"),
        ["auth.password_reuse"] = new(422, "รหัสผ่านใหม่ต้องไม่ซ้ำกับรหัสผ่านเดิม", "The password was used before"),
        ["auth.enrol_not_started"] = new(409, "ยังไม่ได้เริ่มตั้งค่ารหัสยืนยันสองขั้น เริ่มใหม่อีกครั้ง", "Two-step verification setup has not started"),
        ["auth.session_not_found"] = new(404, "ไม่พบอุปกรณ์ที่เข้าสู่ระบบนี้", "Session not found"),
        ["auth.link_invalid"] = new(404, "ลิงก์นี้ใช้ไม่ได้แล้วหรือหมดอายุ ขอลิงก์ใหม่จากผู้ดูแลระบบ", "The link is invalid or has expired"),
        ["auth.forbidden"] = new(403, "คุณไม่มีสิทธิ์ดูข้อมูลนี้", "You do not have permission for this action"),
        ["company.not_found"] = new(404, "ไม่พบบริษัท", "Company not found"),
        ["company.section_unknown"] = new(404, "ไม่รู้จักส่วนของข้อมูลบริษัท", "Unknown company section"),
        ["company.confirm_required"] = new(422, "ต้องยืนยันก่อนแก้ไขข้อมูลตามทะเบียน เอกสารที่ออกแล้วยังคงแสดงข้อมูลเดิม", "Confirmation is required"),
        ["company.vat_readonly"] = new(422, "เปลี่ยนสถานะ VAT ที่นี่ไม่ได้ การเปลี่ยนสถานะ VAT ทำผ่านการตั้งค่าภาษี", "VAT registration cannot be changed here"),
        ["company.fiscal_year_unsupported"] = new(422, "ระบบรองรับเฉพาะปีบัญชีตามปีปฏิทินในขณะนี้", "This fiscal year start is not supported"),
        ["company.fiscal_year_locked"] = new(409, "แก้ไขเดือนเริ่มต้นปีบัญชีไม่ได้ เพราะมีงวดที่ปิดแล้ว ทางออก: ติดต่อผู้ดูแลระบบเพื่อเปิดงวดก่อน", "The fiscal year is locked"),
        ["record.invalid"] = new(422, "ข้อมูลไม่ถูกต้อง", "The data is invalid"),
        ["record.not_found"] = new(404, "ไม่พบข้อมูลนี้", "Record not found"),
        ["record.version_conflict"] = new(409, "ข้อมูลนี้ถูกแก้ไขโดยผู้อื่นแล้ว โหลดข้อมูลใหม่ก่อนบันทึก", "The record was changed by someone else; reload"),
        ["user.last_admin"] = new(409, "ผู้ดูแลระบบคนสุดท้ายของบริษัท ปิดใช้งานหรือลดสิทธิ์ไม่ได้ ทางออก: เพิ่มผู้ดูแลอีกคนก่อน", "The company must keep at least one administrator"),
        ["user.inactive"] = new(409, "ผู้ใช้นี้ถูกปิดใช้งานอยู่ เปิดใช้งานก่อนจึงจะออกลิงก์ได้", "The user is inactive"),
        ["user.invite_pending"] = new(409, "ผู้ใช้นี้ยังไม่ได้รับคำเชิญ ใช้ลิงก์เชิญที่ออกไว้ (ออกคำเชิญใหม่ได้ทางการแก้ไข)", "The user has not accepted the invitation"),
        ["user.cross_company"] = new(403, "ผู้ใช้นี้เป็นสมาชิกบริษัทอื่นด้วย ทางออก: ให้ผู้ดูแลเซิร์ฟเวอร์รีเซ็ตด้วยคำสั่ง reset-password / reset-mfa หลังยืนยันตัวตน", "The user also belongs to a company you do not manage"),
        ["role.system_readonly"] = new(409, "บทบาทของระบบแก้ไขไม่ได้ ใช้ “คัดลอกเป็นบทบาทใหม่”", "System roles cannot be changed"),
        ["role.in_use"] = new(409, "ลบบทบาทนี้ไม่ได้ เพราะมีผู้ใช้ใช้อยู่ เปลี่ยนบทบาทของผู้ใช้ก่อน", "The role is still in use"),
        ["connect.not_member"] = new(403, "ต้องเป็นสมาชิกที่ใช้งานอยู่ของบริษัทนี้", "Not a member of this company"),
        ["connect.wrong_company"] = new(403, "คีย์นี้ใช้กับบริษัทอื่นไม่ได้", "This key cannot be used for another company"),
        ["connect.scope_forbidden"] = new(422, "ขอบเขตสิทธิ์นี้ให้คีย์ไม่ได้", "This scope cannot be granted to a key"),
        ["connect.scope_exceeds"] = new(422, "ขอบเขตสิทธิ์เกินกว่าสิทธิ์ของเจ้าของคีย์", "The scope exceeds the owner's rights"),
        ["connect.key_revoked"] = new(401, "คีย์ API นี้ถูกเพิกถอนแล้ว", "The key has been revoked", 409),
        ["connect.key_expired"] = new(401, "คีย์ API นี้หมดอายุแล้ว", "The key has expired", 409),
        ["connect.key_invalid"] = new(401, "คีย์ API ไม่ถูกต้อง", "The key is invalid"),
        ["connect.owner_inactive"] = new(409, "เจ้าของคีย์ไม่ได้ใช้งานในบริษัทนี้แล้ว หมุนเวียนคีย์ไม่ได้ เพิกถอนคีย์แทน", "The key owner is inactive"),
        ["connect.key_kind_mismatch"] = new(403, "คีย์ชนิดนี้ใช้กับช่องทางนี้ไม่ได้", "This kind of key cannot be used on this channel"),
        ["agent.forbidden_action"] = new(403, "ตัวแทน (agent) ทำรายการนี้ไม่ได้ ต้องให้ผู้ใช้ทำเอง", "An agent may not perform this action"),
        ["agent.forbidden_setting"] = new(403, "ตัวแทน (agent) เปลี่ยนการตั้งค่าไม่ได้ ต้องให้ผู้ใช้ทำเอง", "An agent may not change settings"),
        ["idempotency.key_required"] = new(400, "ต้องระบุ Idempotency-Key", "The Idempotency-Key header is required"),
        ["idempotency.key_reused"] = new(422, "Idempotency-Key นี้เคยใช้กับคำขออื่นแล้ว", "The Idempotency-Key was used with a different request"),
        ["http.rate_limited"] = new(429, "ส่งคำขอถี่เกินไป โปรดลองใหม่ภายหลัง", "Too many requests; try again later"),
        ["http.403"] = new(403, "คำขอถูกปฏิเสธ", "The request was refused"),
        ["storage.full"] = new(507, "พื้นที่จัดเก็บเต็ม", "Storage is full"),
        ["http.500"] = new(500, "เกิดข้อผิดพลาดภายในระบบ", "Internal server error"),
        // SP4.1 ledger codes (frozen in contract/ledger.ts LEDGER_ERROR_CODES; the registry holds those the backend throws so far). Titles from the mock's refusal texts.
        ["ledger.account_invalid"] = new(422, "บัญชีไม่มีอยู่ ลงรายการไม่ได้ หรือปิดใช้งานแล้ว", "The account does not exist, cannot be posted to, or is inactive"),
        ["ledger.control_account"] = new(422, "บัญชีนี้มีเจ้าของ ลงรายการด้วยมือไม่ได้", "This account is owned by a document or screen and cannot be posted to by hand"),
        ["ledger.invariant"] = new(500, "รายการบัญชีไม่ถูกต้องตามหลักการของระบบ (ข้อผิดพลาดภายใน)", "The journal entry breaks a ledger invariant (internal error)"),
        ["posting.unresolved"] = new(422, "ไม่พบกฎการลงบัญชีสำหรับบทบาทนี้", "No posting rule resolves this role"),
        ["posting.invalid_rule"] = new(422, "กฎบัญชีชี้ไปยังบัญชีที่ไม่มีหรือลงบัญชีไม่ได้", "The posting rule points at an account that is missing or not postable"),
        ["posting.class_mismatch"] = new(422, "หมวดของบัญชีไม่ตรงกับบทบาทที่กำหนด", "The account class does not fit the role"),
        ["posting.account_invalid"] = new(422, "บัญชีของกฎไม่มีอยู่ เป็นบัญชีหมวด หรือปิดใช้งานแล้ว", "The rule's account does not exist, is a group account, or is inactive"),
        ["posting.control_account"] = new(422, "บัญชีนี้เป็นบัญชีคุมของบทบาทอื่น ใช้กับบทบาทนี้ไม่ได้", "The account is the control account of another role"),
        ["posting.control_level"] = new(422, "บทบาทบัญชีคุมตั้งได้เฉพาะค่าเริ่มต้นของบริษัท", "A control role can only be set as the company default"),
        ["posting.control_in_use"] = new(409, "บัญชีของบทบาทนี้มีรายการลงบัญชีแล้ว เปลี่ยนหรือลบกฎไม่ได้", "The role's account has postings; the rule can no longer be changed or deleted"),
        ["posting.key_invalid"] = new(422, "กุญแจของกฎไม่ถูกต้องสำหรับระดับนี้", "The rule key is not valid for this level"),
        ["posting.duplicate"] = new(422, "มีกฎของระดับ กุญแจ และบทบาทนี้อยู่แล้ว", "A rule for this level, key and role already exists"),
        ["posting.default_required"] = new(409, "ลบกฎค่าเริ่มต้นของบทบาทไม่ได้", "The default rule of a role cannot be deleted"),
        ["posting.category_rule"] = new(409, "ลบกฎบัญชีของหมวดค่าใช้จ่ายไม่ได้", "The account rule of an expense category cannot be deleted on its own"),
        ["posting.rule_not_found"] = new(404, "ไม่พบกฎการลงบัญชี", "The posting rule was not found"),
        ["posting.preview_type"] = new(422, "เลือกประเภทเอกสารที่ลงบัญชี", "Choose a document type that posts"),
        ["category.not_found"] = new(404, "ไม่พบหมวดค่าใช้จ่าย", "The expense category was not found"),
        ["category.in_use"] = new(409, "หมวดค่าใช้จ่ายนี้มีการใช้งานอยู่ ลบไม่ได้", "The expense category is in use and cannot be deleted"),
        ["category.cycle"] = new(422, "ตั้งหมวดแม่เป็นตัวเองหรือหมวดลูกของตัวเองไม่ได้", "A category cannot be its own parent, directly or through its children"),
        ["dimension.not_found"] = new(404, "ไม่พบมิติ", "The dimension was not found"),
        ["dimension.duplicate"] = new(422, "มีมิติรหัสหรือชื่อนี้อยู่แล้ว", "A dimension with this key or name already exists"),
        ["dimension.max_types"] = new(422, "มิติมีได้ไม่เกิน 4 ประเภท", "At most 4 dimension types are allowed"),
        ["dimension.in_use"] = new(409, "มิตินี้มีเอกสารหรือรายการลงบัญชีใช้อยู่ ลบไม่ได้", "The dimension is in use and cannot be deleted"),
        ["dimension.rule_invalid"] = new(422, "กฎมิติของบัญชีไม่ถูกต้อง", "The account's dimension rule is not valid"),
        ["account.in_use"] = new(422, "บัญชีนี้มีรายการบัญชีแล้ว แก้ส่วนนี้ไม่ได้", "The account has journal lines; this part is frozen"),
        ["account.controlled"] = new(422, "บัญชีควบคุมเปลี่ยนหมวดบัญชีหรือประเภทย่อยไม่ได้", "A control account cannot change class or sub-class"),
        ["account.mapped"] = new(409, "บัญชีนี้ถูกกำหนดในกฎการลงบัญชีหรือเป็นบัญชีควบคุม", "A posting rule or control role uses the account"),
        ["account.bank_bound"] = new(409, "บัญชีนี้ผูกกับบัญชีธนาคารหรือเงินสด", "A bank or cash account is bound to it"),
        ["record.kind_unknown"] = new(404, "ไม่รู้จักข้อมูลหลักประเภทนี้", "Unknown record kind"),
        ["record.in_use"] = new(409, "ปิดใช้งานไม่ได้", "The record is in use and cannot be deactivated"),
        ["items.invalid_usage"] = new(422, "usage ต้องเป็น sales หรือ purchase", "usage must be sales or purchase"),
        ["account.scheduled"] = new(409, "บัญชีนี้ถูกใช้ในตารางตัดจ่าย", "An amortisation schedule uses the account"),
        ["account.has_children"] = new(409, "บัญชีนี้ยังมีบัญชีย่อยที่ใช้งานอยู่", "The account still has active sub-accounts"),
        ["account.has_balance"] = new(409, "บัญชีนี้ยังมียอดคงเหลือ", "The account still has a balance"),
        ["period.closed"] = new(422, "งวดบัญชีนี้ปิดแล้ว", "The accounting period is closed"),
        ["period.not_found"] = new(404, "ไม่พบงวดบัญชี", "The period was not found"),
        ["report.bad_param"] = new(422, "พารามิเตอร์ของรายงานไม่ถูกต้อง", "A report parameter is invalid"),
        ["report.not_built"] = new(404, "รายงานนี้ยังไม่เปิดให้ใช้งาน", "This report is not available yet"),
        ["ledger.account_not_found"] = new(404, "ไม่พบบัญชีในผังบัญชีของบริษัท", "The account is not in the company chart"),
        ["party.not_found"] = new(404, "ไม่พบคู่ค้านี้ในบริษัท", "The party is not in the company"),
        ["period.invalid"] = new(422, "งวดบัญชีไม่ถูกต้อง", "The period is not valid"),
        ["period.already_closed"] = new(409, "งวดบัญชีนี้ปิดแล้ว", "The period is already closed"),
        ["period.order"] = new(422, "ต้องปิดงวดบัญชีตามลำดับ", "Periods close in order"),
        ["period.blocked"] = new(422, "ปิดไม่ได้ เพราะยังมีรายการที่ต้องแก้", "Something blocks the close"),
        ["period.warnings"] = new(422, "ต้องรับทราบข้อควรระวังก่อนปิดงวด", "The warnings must be acknowledged"),
        ["period.not_closed"] = new(409, "งวดบัญชีนี้ยังเปิดอยู่", "The period is not closed"),
        ["period.reason_required"] = new(422, "ต้องระบุเหตุผล", "A reason is required"),
        ["period.reopen_order"] = new(422, "เปิดงวดย้อนหลังได้ครั้งละงวดล่าสุดเท่านั้น", "Only the latest closed period can be reopened"),
        ["period.year_already_closed"] = new(409, "ปีบัญชีนี้ปิดแล้ว", "The year is already closed"),
        ["period.year_months_open"] = new(422, "ต้องปิดครบ 12 งวดก่อนปิดปีบัญชี", "All twelve periods must be closed first"),
        ["period.year_not_ended"] = new(422, "ปีบัญชียังไม่สิ้นสุด", "The year has not ended"),
        ["period.year_order"] = new(422, "ต้องปิดหรือเปิดปีบัญชีตามลำดับ", "Years close and reopen in order"),
        ["period.year_not_closed"] = new(409, "ปีบัญชีนี้ยังไม่ได้ปิด", "The year is not closed"),
        ["filing.locked"] = new(409, "ยื่นแบบแล้ว แก้ไขไม่ได้", "A filing locks this"),
        ["period.year_closed"] = new(422, "ปีบัญชีนี้ปิดแล้ว", "The accounting year is closed"),
        // backend-only (not in the frozen frontend table): thrown by Money.Of
        ["money.out_of_range"] = new(422, "จำนวนเงินเกินช่วงที่รองรับ", "The amount is out of range"),
    };
}

/// <summary>A domain failure with a registered code; the API renders it as ApiProblem. <paramref name="status"/> may only be the row's
/// Status or AltStatus (a code with two statuses, e.g. connect.key_revoked 401 on use / 409 on rotate); default = the row's Status.</summary>
public class TeasException : Exception
{
    public TeasException(string code, string? detail = null, IReadOnlyDictionary<string, string[]>? fieldErrors = null, int? status = null) : base(detail ?? code)
    {
        if (!ErrorCodes.All.TryGetValue(code, out var entry)) throw new ArgumentException($"Unregistered error code '{code}'.", nameof(code));
        if (status is { } s && s != entry.Status && s != entry.AltStatus) throw new ArgumentException($"{code} has no status {s}.", nameof(status));
        Code = code;
        Status = status ?? entry.Status;
        Detail = detail;
        FieldErrors = fieldErrors;
    }

    public string Code { get; }
    public int Status { get; }
    public string? Detail { get; }
    public IReadOnlyDictionary<string, string[]>? FieldErrors { get; }
}
