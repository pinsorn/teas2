namespace Teas.Domain.Ledger;

/// <summary>What the kernel knows of an account (a row of <c>teas.accounts</c>): class and sub-class decide fit and control exits.</summary>
public sealed record AccountFacts(Guid Id, string Code, string Name, string Class, string SubClass, string? ControlRole, bool Postable, bool Active);

/// <summary>Contract <c>GROUP_OF</c>: the five statement groups the 12 account classes belong to.</summary>
public static class AccountClasses
{
    public static readonly IReadOnlyDictionary<string, string> GroupOf = new Dictionary<string, string>
    {
        ["current-asset"] = "asset", ["non-current-asset"] = "asset", ["current-liability"] = "liability", ["non-current-liability"] = "liability", ["equity"] = "equity",
        ["sales-revenue"] = "revenue", ["other-income"] = "revenue", ["cost-of-sales"] = "expense", ["selling-admin-expense"] = "expense", ["other-expense"] = "expense",
        ["finance-cost"] = "expense", ["income-tax"] = "expense",
    };

    public static string? Group(string cls) => GroupOf.GetValueOrDefault(cls);
}

/// <summary>ST2: which account may stand behind a role (mock <c>ROLE_FIT</c>, one table; spec 4.4a rows for the five new roles). A CIT role fits only its tax sub-class (review S1).</summary>
public static class RoleFit
{
    sealed record Fit(string Th, Func<AccountFacts, bool> Ok);

    static Fit Cls(string th, params string[] c) => new(th, a => c.Contains(a.Class));
    static Fit Sub(string th, string s) => new(th, a => a.SubClass == s);
    static Fit Grp(string th, params string[] g) => new(th, a => AccountClasses.Group(a.Class) is { } x && g.Contains(x));

    static readonly Fit CA = Cls("สินทรัพย์หมุนเวียน", "current-asset"), CL = Cls("หนี้สินหมุนเวียน", "current-liability"), EXP = Grp("ค่าใช้จ่าย", "expense"),
        LIAB = Grp("หนี้สิน", "liability"), REV = Cls("รายได้", "sales-revenue", "other-income");

    static readonly IReadOnlyDictionary<AccountingRole, Fit> Table = new Dictionary<AccountingRole, Fit>
    {
        [AccountingRole.AR] = CA, [AccountingRole.AP] = CL, [AccountingRole.Revenue] = REV, [AccountingRole.SalesDiscount] = REV, [AccountingRole.SalesReturn] = REV,
        [AccountingRole.OutputVat] = CL, [AccountingRole.InputVat] = CA, [AccountingRole.InputVatUnclaimed] = EXP, [AccountingRole.WhtReceivable] = CA, [AccountingRole.WhtPayable] = CL,
        [AccountingRole.WhtExpense] = EXP, [AccountingRole.Pnd36VatPayable] = CL, [AccountingRole.Cash] = CA, [AccountingRole.CustomerDeposit] = LIAB, [AccountingRole.VendorPrepayment] = CA,
        [AccountingRole.Expense] = new("ค่าใช้จ่าย (หรือค่าใช้จ่ายจ่ายล่วงหน้า)", a => AccountClasses.Group(a.Class) == "expense" || a.SubClass == "prepayment"),   // a category may land on the prepaid account (AC4)
        [AccountingRole.FixedAsset] = Cls("สินทรัพย์ไม่หมุนเวียน", "non-current-asset"), [AccountingRole.AccumulatedDepreciation] = Cls("สินทรัพย์ไม่หมุนเวียน", "non-current-asset"),
        [AccountingRole.DepreciationExpense] = EXP, [AccountingRole.DisposalGainLoss] = Grp("รายได้หรือค่าใช้จ่าย", "revenue", "expense"), [AccountingRole.SalaryExpense] = EXP,
        [AccountingRole.SsoExpense] = EXP, [AccountingRole.PitPayable] = LIAB, [AccountingRole.SsoPayable] = LIAB, [AccountingRole.SalaryPayable] = LIAB, [AccountingRole.EmployeePayable] = LIAB,
        [AccountingRole.PayrollDeductionPayable] = LIAB, [AccountingRole.BankFee] = EXP, [AccountingRole.RoundingDifference] = EXP, [AccountingRole.SmallWriteOff] = EXP,
        [AccountingRole.RetainedEarnings] = Grp("ส่วนของผู้ถือหุ้น", "equity"), [AccountingRole.OpeningBalanceEquity] = Grp("ส่วนของผู้ถือหุ้น", "equity"), [AccountingRole.VatPayable] = LIAB,
        [AccountingRole.VatCarryForward] = CA,
        [AccountingRole.PrepaidCit] = Sub("ภาษีเงินได้นิติบุคคลจ่ายล่วงหน้า (ประเภทย่อย tax-asset)", "tax-asset"),
        [AccountingRole.CitPayable] = Sub("ภาษีเงินได้นิติบุคคลค้างจ่าย (ประเภทย่อย tax-liability)", "tax-liability"),
        [AccountingRole.CitExpense] = EXP, [AccountingRole.VatPaymentRounding] = REV, [AccountingRole.BonusExpense] = EXP,
    };

    public static bool Fits(AccountingRole role, AccountFacts a) => Table[role].Ok(a);
    public static string Th(AccountingRole role) => Table[role].Th;
    public static int Count => Table.Count;
}

/// <summary>ST2b ruling 1: the roles some reader resolves from the rules in force now (23 = the mock's 20 + the three CIT roles; the D-L1 flip list drops the last three), and the open-item roles.</summary>
public static class ControlRoles
{
    public static readonly IReadOnlySet<AccountingRole> Control = new HashSet<AccountingRole>
    {
        AccountingRole.AR, AccountingRole.AP, AccountingRole.CustomerDeposit, AccountingRole.VendorPrepayment, AccountingRole.EmployeePayable, AccountingRole.OutputVat, AccountingRole.InputVat,
        AccountingRole.InputVatUnclaimed, AccountingRole.WhtReceivable, AccountingRole.WhtPayable, AccountingRole.Pnd36VatPayable, AccountingRole.VatPayable, AccountingRole.VatCarryForward,
        AccountingRole.PitPayable, AccountingRole.SsoPayable, AccountingRole.SalaryPayable, AccountingRole.PayrollDeductionPayable, AccountingRole.Cash, AccountingRole.OpeningBalanceEquity,
        AccountingRole.RetainedEarnings, AccountingRole.PrepaidCit, AccountingRole.CitPayable, AccountingRole.CitExpense,
    };

    /// <summary>Open-item tag rule (invariant 23): a line on one of these roles' control accounts carries a party and an open item.</summary>
    public static readonly IReadOnlySet<AccountingRole> Item = new HashSet<AccountingRole>
    { AccountingRole.AR, AccountingRole.AP, AccountingRole.CustomerDeposit, AccountingRole.VendorPrepayment };
}

/// <summary>Mock <c>controlExit</c> verbatim (reconcile.ts): why an account is not for a manual line, and what to use instead; null = free to post. Scope jv = the journal voucher, inline = an inline journal.</summary>
public static class ControlExit
{
    static readonly AccountingRole[] TaxRoles =
    [
        AccountingRole.OutputVat, AccountingRole.InputVat, AccountingRole.InputVatUnclaimed, AccountingRole.Pnd36VatPayable, AccountingRole.WhtReceivable, AccountingRole.WhtPayable,
        AccountingRole.WhtExpense, AccountingRole.VatPayable, AccountingRole.VatCarryForward,
    ];
    static readonly AccountingRole[] JvTaxRoles =
    [
        AccountingRole.OutputVat, AccountingRole.InputVat, AccountingRole.Pnd36VatPayable, AccountingRole.WhtReceivable, AccountingRole.WhtPayable, AccountingRole.VatPayable, AccountingRole.VatCarryForward,
    ];

    /// <param name="roles">The roles the account plays: its chart <c>control_role</c> and every posting rule that points at it.</param>
    public static string? Of(AccountFacts a, IReadOnlyCollection<AccountingRole> roles, ManualScope scope)
    {
        var jv = scope == ManualScope.Jv;
        var sub = a.SubClass;
        bool Has(params AccountingRole[] r) => roles.Any(x => Array.IndexOf(r, x) >= 0);
        if (sub == "current-year") return "บัญชีกำไร(ขาดทุน)ปีปัจจุบัน (3300) ระบบลงจากการปิดบัญชีสิ้นปีเท่านั้น (หน้าปิดงวดบัญชี) ปิดบัญชีสิ้นปีเมื่อปิดครบ 12 งวด";
        if (jv ? Has(AccountingRole.OpeningBalanceEquity) || sub == "opening" : a.Class == "equity" || Has(AccountingRole.RetainedEarnings, AccountingRole.OpeningBalanceEquity))
            return jv ? "บัญชียอดยกมา ปรับที่หน้ายอดยกมา (opening balances) ไม่ใช่ใบสำคัญทั่วไป" : "บัญชีส่วนของเจ้าของ ปรับด้วยสมุดรายวันทั่วไป (JV) ไม่ใช่รายการเดินบัญชี";
        if (Has(AccountingRole.Cash) || sub is "cash" or "bank") return "บัญชีเงินสด/ธนาคาร ใช้ปุ่ม \"โอนระหว่างบัญชี\" ที่รายการเดินบัญชี";
        if (Has(AccountingRole.AR, AccountingRole.CustomerDeposit) || sub == "receivable") return "บัญชีลูกหนี้/เงินรับล่วงหน้า ใช้ใบเสร็จรับเงิน (RC)";
        if (Has(AccountingRole.AP, AccountingRole.EmployeePayable, AccountingRole.VendorPrepayment) || sub == "payable") return "บัญชีเจ้าหนี้/เงินจ่ายล่วงหน้า ใช้ใบสำคัญจ่าย (PV)";
        if (!jv && (Has(AccountingRole.Revenue, AccountingRole.SalesReturn, AccountingRole.SalesDiscount) || sub is "sales" or "contra-sales")) return "บัญชีรายได้จากการขาย ลงจากใบกำกับภาษี/ใบลดหนี้เท่านั้น (ต้องมีภาษีขาย)";
        if (Has(AccountingRole.FixedAsset, AccountingRole.AccumulatedDepreciation) || sub is "fixed-asset" or "accumulated-depreciation")
            return "บัญชีสินทรัพย์ถาวร/ค่าเสื่อมราคาสะสม ลงจากทะเบียนสินทรัพย์ (/accounting/fixed-assets) และรายการค่าเสื่อมราคา (/accounting/depreciation-runs) เท่านั้น";
        if ((jv ? Has(JvTaxRoles) : Has(TaxRoles)) || sub is "tax-asset" or "tax-liability")
            return "บัญชีควบคุมภาษี ภาษีลงจากเอกสารเท่านั้น (ภาษีที่ยื่นแบบในระบบแล้ว ชำระด้วยปุ่ม \"ชำระภาษี\" ที่หน้าแบบภาษี)";
        if (Has(AccountingRole.SalaryPayable, AccountingRole.PitPayable, AccountingRole.SsoPayable) || sub == "payroll-liability")
            return jv ? "บัญชีเจ้าหนี้เงินเดือน/ภาษี-ประกันสังคมหัก ณ ที่จ่าย ลงจากรอบเงินเดือนเท่านั้น (ตั้งค้างจ่ายเงินเดือนที่ 2120 ไปก่อน)" : "บัญชีเจ้าหนี้เงินเดือน ลงจากเอกสารเงินเดือนเท่านั้น";
        return null;
    }
}
