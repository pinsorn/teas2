// SP3 4.8 conformance: the frozen platform contract vs the types generated from docs/api/openapi.v1.json (`pnpm gen:api`).
// A mismatch is a `tsc` error in `pnpm typecheck`. One line per route is added by the task that makes the route live, e.g.
//   type _me = Assert<Same<Me, Gen.paths['/me']['get']['responses'][200]['content']['application/json']>>;
// (routes.test.ts fails a documented route that has no line here). Not frozen: this file only reads the frozen ones.
import type { CreateCompanyBody, CreatedCompany, ReportModel, ReportRow, TieOut, AccountBody, AccountRow, ChecklistItem, ClosePeriodBody, PeriodMonth, PeriodsView, ReasonBody, AccountRuleRow, JournalLinePreview, DimensionTypeBody, DimensionTypeRow, DimensionValueBody, DimensionValueRow, DimensionsView, ExpenseCategoriesView, ExpenseCategoryBody, ExpenseCategoryItem, PostableAccount, PostingPreviewRequest, PostingPreviewResult, PostingRuleBody, PostingRuleRow, PostingRulesView, RecordActiveBody, UpdateAccountBody, UpdateDimensionTypeBody, UpdateDimensionValueBody, UpdateExpenseCategoryBody, UpdatePostingRuleBody } from '../ledger';
import type { ApiKeyBody, ApiKeyCreated, ApiKeyRow, ApiKeysView, ApiProblem, CompanyContactBody, CompanyFiscalBody, CompanyIdentityBody, CompanyImagesBody, CompanyNotesBody, CompanyPayrollBody, CompanySettings, InviteBody, LinkInfo,
  LoginResult, Me, Page, ProfileView, RoleBody, RoleRow, SessionRow, SessionState, SetPasswordBody, UpdateMemberBody, UpdateRoleBody, UserRow, WhoAmI } from '../platform';
import type { BankAccountRow, BankGlAccount, CustomerRow, ItemRow, ItemSummary, PartySummary, SearchHit, VendorRow } from '../documents';
import type { DocType } from '@/domain/types';
import type { Money } from '../scalars';
import type * as Gen from '../generated/openapi';

export type Same<A, B> = [A] extends [B] ? ([B] extends [A] ? true : false) : false;
export type Assert<T extends true> = T;

// Wire scalars and the error body (no route needed): Money is the 2-dp pattern string, never a number.
export type _money = Assert<Same<Money, Gen.components['schemas']['Money']>>;
export type _apiProblem = Assert<Same<ApiProblem, Gen.components['schemas']['ApiProblem']>>;


// ---- SP4.1 L5: routes 26-31 of ledger.ts (periods). On the wire a checklist code / severity and a month's status are plain strings, and `reason` / `acknowledge` may be absent (the mock's `b.reason ?? ''`
// answers period.reason_required; an absent list is "none acknowledged"). Route 30 binds no body.
type ReqOpt<O> = O extends { requestBody?: { content: { 'application/json': infer B } } } ? B : never;   // the body is optional (and may be null) on the wire
type ChecklistW = Omit<ChecklistItem, 'code' | 'severity'> & { code: string; severity: string };
type MonthW = Omit<PeriodMonth, 'status' | 'acknowledged'> & { status: string; acknowledged: ChecklistW[] };
// BusinessDate has no OpenAPI schema yet (its component is `{}`, so `date` reads `unknown`): the date of a year close is the only one of these routes.
type PeriodsW = Omit<PeriodsView, 'months' | 'yearClose'> & { months: MonthW[]; yearClose?: Omit<NonNullable<PeriodsView['yearClose']>, 'date'> & { date: unknown } };
export type _periods = Assert<Same<PeriodsW, Res<Gen.paths['/periods']['get']>>>;
export type _checklist = Assert<Same<{ items: ChecklistW[] }, Res<Gen.paths['/periods/checklist']['get']>>>;
export type _periodClose = Assert<Same<PeriodsW, Res<Gen.paths['/periods/{month}/close']['post']>>>;
export type _periodCloseReq = Assert<Same<{ acknowledge?: { code: string; count: number }[] } | null, ReqOpt<Gen.paths['/periods/{month}/close']['post']>>>;
export type _periodReopen = Assert<Same<PeriodsW, Res<Gen.paths['/periods/{month}/reopen']['post']>>>;
export type _periodReopenReq = Assert<Same<Partial<ReasonBody> | null, ReqOpt<Gen.paths['/periods/{month}/reopen']['post']>>>;
export type _yearClose = Assert<Same<PeriodsW, Res<Gen.paths['/periods/year/{year}/close']['post']>>>;
export type _yearReopen = Assert<Same<PeriodsW, Res<Gen.paths['/periods/year/{year}/reopen']['post']>>>;
export type _yearReopenReq = Assert<Same<Partial<ReasonBody> | null, ReqOpt<Gen.paths['/periods/year/{year}/reopen']['post']>>>;
type _closeBodyFrozen = Assert<Same<ClosePeriodBody['acknowledge'][number]['count'], number>>;   // the frozen body's count stays a number
// ---- P7: routes 1-14 (auth). Response = the 200 JSON body of the operation, Req = its JSON request body. Shapes that have no named frozen type are written
// out from the ROUTES row of platform.ts (request / response column).
type Res<O> = O extends { responses: { 200: { content: { 'application/json': infer R } } } } ? R : never;
type Req<O> = O extends { requestBody: { content: { 'application/json': infer B } } } ? B : never;
type OkBody = { status: 'ok' };

export type _login = Assert<Same<LoginResult, Res<Gen.paths['/auth/login']['post']>>>;
export type _loginReq = Assert<Same<{ email: string; password: string }, Req<Gen.paths['/auth/login']['post']>>>;
export type _totp = Assert<Same<OkBody, Res<Gen.paths['/auth/totp']['post']>>>;
export type _totpReq = Assert<Same<{ challenge: string; code?: string; recoveryCode?: string }, Req<Gen.paths['/auth/totp']['post']>>>;
export type _session = Assert<Same<{ state: SessionState; email?: string; expiresInSec?: number }, Res<Gen.paths['/auth/session']['get']>>>;
export type _extend = Assert<Same<{ state: 'active' }, Res<Gen.paths['/auth/session/extend']['post']>>>;
export type _logout = Assert<Same<{ state: 'out' }, Res<Gen.paths['/auth/logout']['post']>>>;
export type _relogin = Assert<Same<{ status: 'ok' | 'totp_required' }, Res<Gen.paths['/auth/relogin']['post']>>>;
export type _reloginReq = Assert<Same<{ password: string; code?: string; recoveryCode?: string }, Req<Gen.paths['/auth/relogin']['post']>>>;
export type _profile = Assert<Same<ProfileView, Res<Gen.paths['/auth/profile']['get']>>>;
export type _password = Assert<Same<OkBody, Res<Gen.paths['/auth/password']['post']>>>;
export type _passwordReq = Assert<Same<{ current: string; next: string; confirm: string }, Req<Gen.paths['/auth/password']['post']>>>;
export type _enrol = Assert<Same<{ secret: string; uri: string }, Res<Gen.paths['/auth/totp/enrol']['post']>>>;
export type _enrolVerify = Assert<Same<{ recoveryCodes: string[] }, Res<Gen.paths['/auth/totp/enrol/verify']['post']>>>;
export type _enrolVerifyReq = Assert<Same<{ code: string }, Req<Gen.paths['/auth/totp/enrol/verify']['post']>>>;
export type _sessions = Assert<Same<{ items: SessionRow[] }, Res<Gen.paths['/auth/sessions']['get']>>>;
export type _revoke = Assert<Same<{ signedOut: boolean }, Res<Gen.paths['/auth/sessions/{id}/revoke']['post']>>>;
export type _linkInfo = Assert<Same<LinkInfo, Res<Gen.paths['/auth/links/{token}']['get']>>>;
export type _linkAccept = Assert<Same<OkBody, Res<Gen.paths['/auth/links/{token}']['post']>>>;
export type _linkAcceptReq = Assert<Same<SetPasswordBody, Req<Gen.paths['/auth/links/{token}']['post']>>>;

// ---- P8: routes 15-29 (me, company settings, users, roles). A 201 answer is read with Res201; the DELETE carries its version in the query string. ----
type Res201<O> = O extends { responses: { 201: { content: { 'application/json': infer R } } } } ? R : never;
type Query<O> = O extends { parameters: { query: infer Q } } ? Q : never;

export type _me = Assert<Same<Me, Res<Gen.paths['/me']['get']>>>;
export type _switch = Assert<Same<Me, Res<Gen.paths['/me/active-company']['post']>>>;
export type _switchReq = Assert<Same<{ companyId: string }, Req<Gen.paths['/me/active-company']['post']>>>;
export type _company = Assert<Same<CompanySettings, Res<Gen.paths['/settings/companies/{id}']['get']>>>;
export type _companyPut = Assert<Same<CompanySettings, Res<Gen.paths['/settings/companies/{id}/{section}']['put']>>>;
// one operation for the six sections: its body is the union of the six Company<Section>Body shapes
export type _companyPutReq = Assert<Same<CompanyIdentityBody | CompanyContactBody | CompanyPayrollBody | CompanyFiscalBody | CompanyImagesBody | CompanyNotesBody,
  Req<Gen.paths['/settings/companies/{id}/{section}']['put']>>>;
export type _defaultNotes = Assert<Same<Partial<Record<DocType, string>>, Res<Gen.paths['/settings/default-notes']['get']>>>;
export type _users = Assert<Same<{ items: UserRow[] }, Res<Gen.paths['/settings/users']['get']>>>;
export type _invite = Assert<Same<UserRow & { link: string }, Res201<Gen.paths['/settings/users']['post']>>>;
export type _inviteReq = Assert<Same<InviteBody, Req<Gen.paths['/settings/users']['post']>>>;
export type _userUpdate = Assert<Same<UserRow, Res<Gen.paths['/settings/users/{id}']['put']>>>;
export type _userUpdateReq = Assert<Same<UpdateMemberBody, Req<Gen.paths['/settings/users/{id}']['put']>>>;
export type _active = Assert<Same<UserRow, Res<Gen.paths['/settings/users/{id}/active']['post']>>>;
export type _activeReq = Assert<Same<{ active: boolean; version: number }, Req<Gen.paths['/settings/users/{id}/active']['post']>>>;
export type _resetLink = Assert<Same<{ link: string }, Res<Gen.paths['/settings/users/{id}/reset-link']['post']>>>;
export type _totpReset = Assert<Same<UserRow, Res<Gen.paths['/settings/users/{id}/totp-reset']['post']>>>;
export type _totpResetReq = Assert<Same<{ version: number }, Req<Gen.paths['/settings/users/{id}/totp-reset']['post']>>>;
export type _roles = Assert<Same<{ items: RoleRow[] }, Res<Gen.paths['/settings/roles']['get']>>>;
export type _roleCreate = Assert<Same<RoleRow, Res201<Gen.paths['/settings/roles']['post']>>>;
export type _roleCreateReq = Assert<Same<RoleBody, Req<Gen.paths['/settings/roles']['post']>>>;
export type _roleUpdate = Assert<Same<RoleRow, Res<Gen.paths['/settings/roles/{id}']['put']>>>;
export type _roleUpdateReq = Assert<Same<UpdateRoleBody, Req<Gen.paths['/settings/roles/{id}']['put']>>>;
export type _roleDelete = Assert<Same<{ ok: true }, Res<Gen.paths['/settings/roles/{id}']['delete']>>>;
export type _roleDeleteQuery = Assert<Same<{ version: number }, Query<Gen.paths['/settings/roles/{id}']['delete']>>>;

// ---- P9: routes 30-34 (API keys, whoami). Route 34 is a machine route: its documented path is the full /api/v1 path. ----
export type _keys = Assert<Same<ApiKeysView, Res<Gen.paths['/connect/keys']['get']>>>;
export type _keyCreate = Assert<Same<ApiKeyCreated, Res201<Gen.paths['/connect/keys']['post']>>>;
export type _keyCreateReq = Assert<Same<ApiKeyBody, Req<Gen.paths['/connect/keys']['post']>>>;
export type _keyRotate = Assert<Same<ApiKeyCreated, Res201<Gen.paths['/connect/keys/{id}/rotate']['post']>>>;
export type _keyRotateReq = Assert<Same<{ version: number }, Req<Gen.paths['/connect/keys/{id}/rotate']['post']>>>;
export type _keyRevoke = Assert<Same<ApiKeyRow, Res<Gen.paths['/connect/keys/{id}/revoke']['post']>>>;
export type _keyRevokeReq = Assert<Same<{ version: number }, Req<Gen.paths['/connect/keys/{id}/revoke']['post']>>>;
export type _whoami = Assert<Same<WhoAmI, Res<Gen.paths['/api/v1/whoami']['get']>>>;

// ---- SP4.1 L3: routes 1-7 of ledger.ts (chart of accounts). On the wire `class`, `dbdLine` and `pnd50Box` are plain strings (the server checks them against the contract lists and answers
// the mock's field error, not a binding failure), so the rows and bodies are compared without them and the three are compared as strings.
type Wire = 'class' | 'dbdLine' | 'pnd50Box';
type Strip<T> = Omit<T, Wire>;
type QueryOpt<O> = O extends { parameters: { query?: infer Q } } ? NonNullable<Q> : never;   // every parameter of these reads is optional, so the generator makes `query` optional too
type GenRow = Gen.components['schemas']['AccountRow'];
export type _accountWire = Assert<Same<Pick<GenRow, Wire>, { class: string; dbdLine?: string; pnd50Box?: string }>>;
export type _accountRow = Assert<Same<Strip<AccountRow>, Strip<GenRow>>>;
export type _accountList = Assert<Same<Page<GenRow>, Res<Gen.paths['/records/account']['get']>>>;
export type _accountListQuery = Assert<Same<{ q?: string; active?: string; limit?: number; cursor?: string }, QueryOpt<Gen.paths['/records/account']['get']>>>;
export type _accountGet = Assert<Same<GenRow, Res<Gen.paths['/records/account/{id}']['get']>>>;
export type _accountCreate = Assert<Same<GenRow, Res201<Gen.paths['/records/account']['post']>>>;
export type _accountCreateReq = Assert<Same<Strip<AccountBody>, Strip<Req<Gen.paths['/records/account']['post']>>>>;
export type _accountUpdate = Assert<Same<GenRow, Res<Gen.paths['/records/account/{id}']['put']>>>;
export type _accountUpdateReq = Assert<Same<Strip<UpdateAccountBody>, Strip<Req<Gen.paths['/records/account/{id}']['put']>>>>;
export type _accountActive = Assert<Same<GenRow, Res<Gen.paths['/records/account/{id}/active']['post']>>>;
export type _accountActiveReq = Assert<Same<RecordActiveBody, Req<Gen.paths['/records/account/{id}/active']['post']>>>;
export type _journalAccounts = Assert<Same<PostableAccount[], Res<Gen.paths['/accounting/journal-accounts']['get']>>>;
export type _journalAccountsQuery = Assert<Same<{ for?: string }, QueryOpt<Gen.paths['/accounting/journal-accounts']['get']>>>;
export type _postableAccounts = Assert<Same<PostableAccount[], Res<Gen.paths['/finance/postable-accounts']['get']>>>;

// ---- SP4.1 L4: routes 8-25 of ledger.ts (posting rules, categories, dimensions, account rules). On the wire the contract's string unions (level, role, docType, dimension rule) are plain strings:
// the server checks them against the contract lists and answers the mock's field error, not a binding failure.
type L = { level: string };
type RuleRowW = Omit<PostingRuleRow, 'level'> & L;
type PreviewW = Omit<PostingPreviewResult, 'winners' | 'journal'> & { winners: (Omit<PostingPreviewResult['winners'][number], 'level'> & L)[] };
export type _rules = Assert<Same<{ items: RuleRowW[]; roles: { role: string; accepts: string; accountCodes: string[] }[]; accounts: PostingRulesView['accounts'] }, Res<Gen.paths['/settings/posting/rules']['get']>>>;
export type _ruleCreate = Assert<Same<RuleRowW, Res201<Gen.paths['/settings/posting/rules']['post']>>>;
export type _ruleCreateReq = Assert<Same<Omit<PostingRuleBody, 'level' | 'role'> & L & { role: string }, Req<Gen.paths['/settings/posting/rules']['post']>>>;
export type _ruleUpdate = Assert<Same<RuleRowW, Res<Gen.paths['/settings/posting/rules/{id}']['put']>>>;
export type _ruleUpdateReq = Assert<Same<UpdatePostingRuleBody, Req<Gen.paths['/settings/posting/rules/{id}']['put']>>>;
export type _ruleDelete = Assert<Same<{ ok: true }, Res<Gen.paths['/settings/posting/rules/{id}']['delete']>>>;
export type _ruleDeleteQuery = Assert<Same<{ version: number }, Query<Gen.paths['/settings/posting/rules/{id}']['delete']>>>;
export type _preview = Assert<Same<PreviewW, Omit<Res<Gen.paths['/settings/posting/preview']['post']>, 'journal'>>>;
export type _previewLine = Assert<Same<JournalLinePreview, Gen.components['schemas']['JournalLinePreview']>>;   // the engine's own lines: the wire reuses the contract's
type PreviewEntryW = { date: string; kind: string; late?: boolean; lines: JournalLinePreview[] };
export type _previewEntries = Assert<Same<{ entries: PreviewEntryW[] }, { entries: { date: string; kind: string; late?: boolean; lines: Gen.components['schemas']['JournalLinePreview'][] }[] }>>;
export type _previewJournal = Assert<Same<{ entries: PreviewEntryW[] }, Res<Gen.paths['/settings/posting/preview']['post']>['journal']>>;
export type _previewReq = Assert<Same<Omit<PostingPreviewRequest, 'docType'> & { docType: string }, Req<Gen.paths['/settings/posting/preview']['post']>>>;
export type _categories = Assert<Same<ExpenseCategoriesView, Res<Gen.paths['/settings/expense-categories']['get']>>>;
export type _categoryCreate = Assert<Same<ExpenseCategoryItem, Res201<Gen.paths['/settings/expense-categories']['post']>>>;
export type _categoryCreateReq = Assert<Same<Omit<ExpenseCategoryBody, 'recoverableVat'> & { recoverableVat: boolean | null }, Req<Gen.paths['/settings/expense-categories']['post']>>>;
export type _categoryUpdate = Assert<Same<ExpenseCategoryItem, Res<Gen.paths['/settings/expense-categories/{code}']['put']>>>;
export type _categoryUpdateReq = Assert<Same<Omit<UpdateExpenseCategoryBody, 'recoverableVat'> & { recoverableVat: boolean | null }, Req<Gen.paths['/settings/expense-categories/{code}']['put']>>>;
export type _categoryDelete = Assert<Same<{ ok: true }, Res<Gen.paths['/settings/expense-categories/{code}']['delete']>>>;
export type _categoryDeleteQuery = Assert<Same<{ version: number }, Query<Gen.paths['/settings/expense-categories/{code}']['delete']>>>;
export type _dimensions = Assert<Same<DimensionsView, Res<Gen.paths['/settings/dimensions']['get']>>>;
export type _dimensionCreate = Assert<Same<DimensionTypeRow, Res201<Gen.paths['/settings/dimensions']['post']>>>;
export type _dimensionCreateReq = Assert<Same<DimensionTypeBody, Req<Gen.paths['/settings/dimensions']['post']>>>;
export type _dimensionUpdate = Assert<Same<DimensionTypeRow, Res<Gen.paths['/settings/dimensions/{key}']['put']>>>;
export type _dimensionUpdateReq = Assert<Same<UpdateDimensionTypeBody, Req<Gen.paths['/settings/dimensions/{key}']['put']>>>;
export type _dimensionDelete = Assert<Same<{ ok: true }, Res<Gen.paths['/settings/dimensions/{key}']['delete']>>>;
export type _dimensionDeleteQuery = Assert<Same<{ version: number }, Query<Gen.paths['/settings/dimensions/{key}']['delete']>>>;
export type _valueCreate = Assert<Same<DimensionValueRow, Res201<Gen.paths['/settings/dimensions/{key}/values']['post']>>>;
export type _valueCreateReq = Assert<Same<DimensionValueBody, Req<Gen.paths['/settings/dimensions/{key}/values']['post']>>>;
export type _valueUpdate = Assert<Same<DimensionValueRow, Res<Gen.paths['/settings/dimensions/{key}/values/{code}']['put']>>>;
export type _valueUpdateReq = Assert<Same<UpdateDimensionValueBody, Req<Gen.paths['/settings/dimensions/{key}/values/{code}']['put']>>>;
export type _valueDelete = Assert<Same<{ ok: true }, Res<Gen.paths['/settings/dimensions/{key}/values/{code}']['delete']>>>;
export type _valueDeleteQuery = Assert<Same<{ version: number }, Query<Gen.paths['/settings/dimensions/{key}/values/{code}']['delete']>>>;
type RuleW = Record<string, string>;
export type _accountRules = Assert<Same<{ items: (Omit<AccountRuleRow, 'rules'> & { rules: RuleW })[] }, Res<Gen.paths['/settings/dimensions/account-rules']['get']>>>;
export type _accountRulesPut = Assert<Same<Omit<AccountRuleRow, 'rules'> & { rules: RuleW }, Res<Gen.paths['/settings/dimensions/account-rules/{code}']['put']>>>;
export type _accountRulesReq = Assert<Same<{ rules: RuleW | null; version: number }, Req<Gen.paths['/settings/dimensions/account-rules/{code}']['put']>>>;

// ---- SP4.1 L6: routes 32-35 (reports). The wire type is DERIVED from the frozen contract (every literal widened to its base type: OpenAPI has no literal unions for kind / align / level), so a contract change shows here;
// only what is not on the wire yet is dropped: a row's `chips` and a tie-out's `reconciling` belong to later reports. The three CSV routes answer text/csv (a string).
type Csv<O> = O extends { responses: { 200: { content: { 'text/csv': infer R } } } } ? R : never;
type Wide<T> = T extends string ? string : T extends number ? number : T extends readonly (infer U)[] ? Wide<U>[] : T extends object ? { [K in keyof T]: Wide<T[K]> } : T;
type ReportModelW = Wide<Omit<ReportModel, 'rows' | 'tieOuts'> & { rows: Omit<ReportRow, 'chips'>[]; tieOuts?: Omit<TieOut, 'reconciling'>[] }>;
export type _trialBalance = Assert<Same<ReportModelW, Res<Gen.paths['/reports/trial-balance']['get']>>>;
export type _generalLedger = Assert<Same<ReportModelW, Res<Gen.paths['/reports/general-ledger']['get']>>>;
export type _generalJournal = Assert<Same<ReportModelW, Res<Gen.paths['/reports/general-journal']['get']>>>;
export type _trialBalanceCsv = Assert<Same<string, Csv<Gen.paths['/reports/trial-balance/export']['get']>>>;
export type _generalLedgerCsv = Assert<Same<string, Csv<Gen.paths['/reports/general-ledger/export']['get']>>>;
export type _generalJournalCsv = Assert<Same<string, Csv<Gen.paths['/reports/general-journal/export']['get']>>>;

// ---- SP4.1 L8: route 36 (company create). On the wire `template` is a plain string (the server answers 422 on another value).
export type _companyCreate = Assert<Same<CreatedCompany, Res201<Gen.paths['/companies']['post']>>>;
export type _companyCreateReq = Assert<Same<Omit<CreateCompanyBody, 'template'> & { template: string }, Req<Gen.paths['/companies']['post']>>>;

// ---- SP4.2 D2: routes 1-9 of documents.ts (masters), the rows typed as documents.ts writes them. On the wire the literal unions (`entityKind`, `vatStatus`, `kind`, `taxCode`, `usage`, `subClass`) are plain strings (the server checks them
// against the contract lists and answers the mock's field error, not a binding failure); everything else must be equal. Employee-only members of PartySummary (`payroll`, `linkedPartyId`) are not served by D2.
type PartyWire = 'entityKind' | 'vatStatus';
type CustomerW = Omit<CustomerRow, PartyWire> & { entityKind: string; vatStatus: string };
type VendorW = Omit<VendorRow, PartyWire> & { entityKind: string; vatStatus: string };
type ItemW = Omit<ItemRow, 'kind' | 'taxCode' | 'usage'> & { kind: string; taxCode: string; usage: string };
type BankW = Omit<BankAccountRow, 'kind'> & { kind: string };
type PartySummaryW = Omit<PartySummary, 'kind' | 'vatStatus' | 'entityKind' | 'payroll' | 'linkedPartyId'> & { kind: string; vatStatus: string; entityKind: string };
type ItemSummaryW = Omit<ItemSummary, 'kind' | 'taxCode'> & { kind: string; taxCode: string };
type SearchHitW = Omit<SearchHit, 'kind'> & { kind: string };
type BankGlW = Omit<BankGlAccount, 'subClass'> & { subClass: string };
type Sch = Gen.components['schemas'];
export type _customerRow = Assert<Same<CustomerW, Sch['CustomerRow']>>;
export type _vendorRow = Assert<Same<VendorW, Sch['VendorRow']>>;
export type _itemRow = Assert<Same<ItemW, Sch['ItemRow']>>;
export type _bankAccountRow = Assert<Same<BankW, Sch['BankAccountRow']>>;
export type _partySummary = Assert<Same<PartySummaryW, Sch['PartySummary']>>;
export type _itemSummary = Assert<Same<ItemSummaryW, Sch['ItemSummary']>>;
export type _searchHit = Assert<Same<SearchHitW, Sch['SearchHit']>>;
export type _bankGlAccount = Assert<Same<BankGlW, Sch['BankGlAccount']>>;
export type _customerList = Assert<Same<Page<CustomerW>, Res<Gen.paths['/records/customer']['get']>>>;
export type _customerListQuery = Assert<Same<{ q?: string; active?: string; limit?: number; cursor?: string }, QueryOpt<Gen.paths['/records/customer']['get']>>>;
export type _customerGet = Assert<Same<CustomerW, Res<Gen.paths['/records/customer/{id}']['get']>>>;
export type _customerCreate = Assert<Same<CustomerW, Res201<Gen.paths['/records/customer']['post']>>>;
export type _customerUpdate = Assert<Same<CustomerW, Res<Gen.paths['/records/customer/{id}']['put']>>>;
export type _customerActive = Assert<Same<CustomerW, Res<Gen.paths['/records/customer/{id}/active']['post']>>>;
export type _customerActiveReq = Assert<Same<RecordActiveBody, Req<Gen.paths['/records/customer/{id}/active']['post']>>>;
export type _vendorList = Assert<Same<Page<VendorW>, Res<Gen.paths['/records/vendor']['get']>>>;
export type _vendorListQuery = Assert<Same<{ q?: string; active?: string; limit?: number; cursor?: string }, QueryOpt<Gen.paths['/records/vendor']['get']>>>;
export type _vendorGet = Assert<Same<VendorW, Res<Gen.paths['/records/vendor/{id}']['get']>>>;
export type _vendorCreate = Assert<Same<VendorW, Res201<Gen.paths['/records/vendor']['post']>>>;
export type _vendorUpdate = Assert<Same<VendorW, Res<Gen.paths['/records/vendor/{id}']['put']>>>;
export type _vendorActive = Assert<Same<VendorW, Res<Gen.paths['/records/vendor/{id}/active']['post']>>>;
export type _vendorActiveReq = Assert<Same<RecordActiveBody, Req<Gen.paths['/records/vendor/{id}/active']['post']>>>;
export type _itemList = Assert<Same<Page<ItemW>, Res<Gen.paths['/records/item']['get']>>>;
export type _itemListQuery = Assert<Same<{ q?: string; active?: string; limit?: number; cursor?: string }, QueryOpt<Gen.paths['/records/item']['get']>>>;
export type _itemGet = Assert<Same<ItemW, Res<Gen.paths['/records/item/{id}']['get']>>>;
export type _itemCreate = Assert<Same<ItemW, Res201<Gen.paths['/records/item']['post']>>>;
export type _itemUpdate = Assert<Same<ItemW, Res<Gen.paths['/records/item/{id}']['put']>>>;
export type _itemActive = Assert<Same<ItemW, Res<Gen.paths['/records/item/{id}/active']['post']>>>;
export type _itemActiveReq = Assert<Same<RecordActiveBody, Req<Gen.paths['/records/item/{id}/active']['post']>>>;
export type _bankAccountList = Assert<Same<Page<BankW>, Res<Gen.paths['/records/bank-account']['get']>>>;
export type _bankAccountListQuery = Assert<Same<{ q?: string; active?: string; limit?: number; cursor?: string }, QueryOpt<Gen.paths['/records/bank-account']['get']>>>;
export type _bankAccountGet = Assert<Same<BankW, Res<Gen.paths['/records/bank-account/{id}']['get']>>>;
export type _bankAccountCreate = Assert<Same<BankW, Res201<Gen.paths['/records/bank-account']['post']>>>;
export type _bankAccountUpdate = Assert<Same<BankW, Res<Gen.paths['/records/bank-account/{id}']['put']>>>;
export type _bankAccountActive = Assert<Same<BankW, Res<Gen.paths['/records/bank-account/{id}/active']['post']>>>;
export type _bankAccountActiveReq = Assert<Same<RecordActiveBody, Req<Gen.paths['/records/bank-account/{id}/active']['post']>>>;
export type _parties = Assert<Same<Page<PartySummaryW>, Res<Gen.paths['/parties']['get']>>>;
export type _partiesQuery = Assert<Same<{ kind?: string; q?: string; limit?: number }, QueryOpt<Gen.paths['/parties']['get']>>>;
export type _items = Assert<Same<Page<ItemSummaryW>, Res<Gen.paths['/items']['get']>>>;
export type _itemsQuery = Assert<Same<{ q?: string; usage?: string; limit?: number }, QueryOpt<Gen.paths['/items']['get']>>>;
export type _search = Assert<Same<{ items: SearchHitW[] }, Res<Gen.paths['/search']['get']>>>;
export type _searchQuery = Assert<Same<{ q?: string }, QueryOpt<Gen.paths['/search']['get']>>>;
export type _bankGl = Assert<Same<BankGlW[], Res<Gen.paths['/finance/bank-gl-accounts']['get']>>>;
