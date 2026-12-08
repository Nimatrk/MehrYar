export type Value = string | number | boolean | null
export type Values = Record<string, Value>
export type RealPage = 'units' | 'centers' | 'buildings' | 'classrooms'
export type Mode = 'real' | 'catalog' | 'service'
export type Role = 'admin' | 'manager' | 'viewer'
export interface Field {
  name: string
  label: string
  type: string
  required?: boolean
  options?: string[]
  full?: boolean
  min?: number
  max?: number
  when?: { field: string; values: Value[] }
  positive?: string
  onlyTab?: string
  exceptTab?: string
}
export interface PageSpec {
  addLabel: string
  filters: string[]
  columns: string[]
  fields: Field[]
  subTabs?: string[]
  sensitive: boolean
  mode: Mode
  route?: string
}
export interface MenuGroup { id: string; title: string; items: { id: string; title: string }[] }
export interface PhaseData { groups: MenuGroup[]; pages: Record<string, PageSpec> }
export type OrgRecord = Values & { id: string; name: string; isActive: boolean; createdAtUtc: string; version: string }
export type OrgData = Record<RealPage, OrgRecord[]>
export interface DraftRecord { id: string; pageId: string; section: string; data: Values; isArchived: boolean; createdAtUtc: string; updatedAtUtc?: string | null; version: string }
export const realPages: RealPage[] = ['units', 'centers', 'buildings', 'classrooms']
export const routes: Record<RealPage, string> = { units: 'organizational-units', centers: 'centers', buildings: 'buildings', classrooms: 'classrooms' }
export const emptyOrg: OrgData = { units: [], centers: [], buildings: [], classrooms: [] }
export const labels: Record<string, string> = { Owned: 'ملکی', Leased: 'استیجاری', Provided: 'در اختیار', Theory: 'تئوری', Practical: 'عملی', Mixed: 'تئوری–عملی', ComputerLab: 'سایت کامپیوتر', Workshop: 'کارگاه', Laboratory: 'آزمایشگاه' }
export const parentOf: Partial<Record<RealPage, { page: RealPage; field: string }>> = { centers: { page: 'units', field: 'unitId' }, buildings: { page: 'centers', field: 'centerId' }, classrooms: { page: 'buildings', field: 'buildingId' } }
export function isRealPage(id: string): id is RealPage { return realPages.includes(id as RealPage) }
export function digit(value: number): string { return new Intl.NumberFormat('fa-IR').format(value) }
export function normalize(value: string): string { return value.replace(/[۰-۹]/g, c => String(c.charCodeAt(0) - 1776)).replace(/[٠-٩]/g, c => String(c.charCodeAt(0) - 1632)).replace(/ي/g, 'ی').replace(/ك/g, 'ک').trim().toLowerCase() }
export function visible(field: Field, values: Values, tab: string): boolean {
  if (field.onlyTab && field.onlyTab !== tab) return false
  if (field.exceptTab && field.exceptTab === tab) return false
  if (field.when && !field.when.values.includes(values[field.when.field] ?? null)) return false
  if (field.positive && Number(values[field.positive] ?? 0) <= 0) return false
  return true
}
export function display(value: Value | undefined): string {
  if (value === undefined || value === null || value === '') return '—'
  if (typeof value === 'boolean') return value ? 'بله' : 'خیر'
  if (typeof value === 'number') return digit(value)
  return labels[value] ?? value
}
export function scopeFor(page: RealPage, row: OrgRecord, org: OrgData) {
  if (page === 'units') return { unit: row.id, center: '', building: '' }
  const building = page === 'classrooms' ? org.buildings.find(x => x.id === row.buildingId) : page === 'buildings' ? row : undefined
  const center = page === 'centers' ? row : org.centers.find(x => x.id === building?.centerId)
  return { unit: String(center?.unitId ?? ''), center: center?.id ?? '', building: building?.id ?? '' }
}

const businessFields: Record<string,string> = {"AccountId": "حساب کاربری", "AccountType": "نوع حساب", "Actor": "کاربر", "ActorId": "کاربر", "AggregateId": "شناسه پرونده", "AllocatedBy": "تخصیص‌دهنده", "AllocationDate": "تاریخ تخصیص", "AllocationId": "تخصیص", "AllocationLineId": "قلم تخصیص", "AmendmentId": "اصلاحیه", "Amount": "مبلغ", "ApplicationId": "درخواست", "ApprovedBy": "تأییدکننده", "AssignedBy": "تخصیص‌دهنده", "AssignmentId": "تخصیص", "AttemptCount": "تعداد تلاش", "Attempts": "تعداد تلاش", "Available": "قابل استفاده", "AvailableAt": "زمان دسترسی", "BankAccountId": "حساب بانکی", "BankName": "نام بانک", "BookId": "کتاب", "Branch": "شعبه", "BuyerPersonId": "خریدار", "Capacity": "ظرفیت", "CategoryId": "دسته‌بندی", "CenterId": "مرکز", "Channel": "کانال ارسال", "ClassroomId": "کلاس", "ClosesAt": "زمان پایان", "Code": "کد", "CompletedAt": "زمان تکمیل", "ComputerLevelId": "سطح آشنایی با رایانه", "ConflictType": "نوع تداخل", "ConflictingSessionId": "جلسه متداخل", "ConnectionType": "نوع ارتباط", "ConsumedAt": "زمان استفاده", "Consumer": "دریافت‌کننده", "ContractType": "نوع قرارداد", "CourseId": "دوره آموزشی", "CreatedAtUtc": "زمان ثبت", "Currency": "واحد پول", "DayOfWeek": "روز هفته", "Decision": "تصمیم", "DefinitionId": "تعریف درس", "DeliveryType": "شیوه برگزاری", "Description": "توضیحات", "DictName": "عنوان", "DiscountAmount": "مبلغ تخفیف", "DiscountType": "نوع تخفیف", "DurationMinutes": "مدت (دقیقه)", "EduGroupId": "گروه آموزشی", "EducationId": "تحصیلات", "EducationType": "نوع تحصیلات", "EmploymentStatusId": "وضعیت اشتغال", "EndsAt": "زمان پایان", "EnglishLevel": "سطح زبان انگلیسی", "EntityId": "شناسه پرونده", "EntityType": "نوع پرونده", "EvaluatorId": "ارزیاب", "EventType": "نوع رویداد", "ExpiresAt": "زمان انقضا", "ExternalEventId": "شناسه رویداد بیرونی", "FaName": "نام فارسی", "FatherName": "نام پدر", "FinancialFileStatus": "وضعیت پرونده مالی", "FormId": "فرم", "FormType": "نوع فرم", "FormVersionId": "نسخه فرم", "FullName": "نام و نام خانوادگی", "Gender": "جنسیت", "GeneralValue": "مقدار عمومی", "GpTitle": "عنوان الگوی نمره‌دهی", "GradingPatternId": "الگوی نمره‌دهی", "GrantedBy": "اعطاکننده", "Id": "شناسه", "ImportBatchId": "نوبت ورود اطلاعات", "IncludeFridays": "شامل جمعه‌ها", "IncomeGrowthPct": "رشد درآمد (درصد)", "InstructorId": "مدرس", "IntentId": "درخواست پرداخت", "IsActive": "فعال", "IssuedOn": "تاریخ صدور", "Issuer": "صادرکننده", "JobId": "شغل", "Label": "عنوان", "LastLoginAt": "آخرین ورود", "LearnerId": "فراگیر", "LowerBound": "حد پایین", "Major": "رشته", "MaritalStatus": "وضعیت تأهل", "MaxScore": "حداکثر نمره", "MerchantCode": "کد پذیرنده", "MessageId": "شناسه پیام", "Method": "روش", "MinPass": "حد قبولی", "MonthlySalary": "حقوق ماهانه", "MovementType": "نوع گردش", "Name": "نام", "NewStatus": "وضعیت جدید", "NextAttemptAt": "زمان تلاش بعدی", "Note": "یادداشت", "NumericAnswer": "پاسخ عددی", "OccurredAt": "زمان رویداد", "OccurredAtUtc": "زمان رویداد", "OnHand": "موجودی فعلی", "OpensAt": "زمان آغاز", "Operation": "نوع عملیات", "OptionId": "گزینه پاسخ", "Outcome": "نتیجه", "PerPersonUses": "سقف استفاده هر نفر", "PermissionId": "مجوز", "PersonId": "شخص", "PolicyId": "سیاست تخفیف", "Position": "ترتیب", "PreviousStatus": "وضعیت پیشین", "ProcessedAt": "زمان پردازش", "Prompt": "متن سؤال", "Provider": "ارائه‌دهنده", "PublishedAt": "زمان انتشار", "Purpose": "کاربرد", "Quantity": "تعداد", "QuantityDelta": "تغییر تعداد", "QuestionId": "سؤال", "QuestionType": "نوع سؤال", "Rate": "نرخ", "Reason": "علت", "RecipientPersonId": "گیرنده", "ReorderLevel": "حد سفارش", "RequestId": "درخواست", "RequestedBy": "درخواست‌دهنده", "Required": "الزامی", "Reserved": "رزرو شده", "ResolvedBy": "رسیدگی‌کننده", "ResourceId": "شناسه مورد", "ResponseId": "پاسخ", "RestrictionId": "محدودیت", "ReviewerId": "بررسی‌کننده", "RevokedAt": "زمان لغو", "Role": "نقش", "RoleId": "نقش", "RuleId": "قاعده تقویم", "SaleId": "فروش", "SaleLineId": "قلم فروش", "SaleNumber": "شماره فروش", "Scope": "دامنه دسترسی", "Score": "امتیاز", "SecretRefId": "مرجع اتصال", "SellerId": "فروشنده", "SentAt": "زمان ارسال", "SerialNumber": "شماره سریال", "SessionCount": "تعداد جلسات", "SessionId": "جلسه", "Skills": "مهارت‌ها", "SpecialValue": "مقدار ویژه", "Specialty": "تخصص", "Stackable": "قابل ترکیب", "StartDate": "تاریخ آغاز", "StartMinute": "دقیقه آغاز روز", "StartsAt": "زمان آغاز", "Status": "وضعیت", "StockId": "موجودی مرکز", "StudentGrowthPct": "رشد فراگیر (درصد)", "Subject": "موضوع", "SubmittedAt": "زمان ثبت درخواست", "TName": "نام ترم", "TargetCount": "تعداد هدف", "TargetId": "هدف", "TargetTotal": "هدف کل", "TaxExemption": "معافیت مالیاتی", "TemplateCode": "کد الگو", "TermId": "ترم", "TerminalCode": "کد پایانه", "TextAnswer": "پاسخ متنی", "Timezone": "منطقه زمانی", "Title": "عنوان", "TotalScore": "امتیاز کل", "TotalUses": "سقف کل استفاده", "UnitId": "واحد سازمانی", "UnitPrice": "قیمت واحد", "University": "دانشگاه", "UpperBound": "حد بالا", "Usage": "کاربرد", "ValidFrom": "شروع اعتبار", "ValidUntil": "پایان اعتبار", "VerifiedAt": "زمان تأیید", "Version": "نسخه", "VersionId": "نسخه", "VersionNumber": "شماره نسخه", "Website": "وب‌سایت", "Weight": "بارم", "Year": "سال", "BookName": "عنوان کتاب", "Sold": "تعداد فروخته‌شده", "LowStock": "کمبود موجودی", "PurchaseValue": "ارزش خرید", "SaleValue": "ارزش فروش", "Net": "مبلغ خالص", "Slug": "شناسه پیوند"}
const businessStates: Record<string,string> = {"active": "فعال", "amended": "اصلاح‌شده", "approved": "تأییدشده", "cancelled": "لغوشده", "closed": "بسته", "completed": "تکمیل‌شده", "confirmed": "تأییدشده", "consumed": "استفاده‌شده", "draft": "پیش‌نویس", "expired": "منقضی", "failed": "ناموفق", "fixed": "مبلغی", "fulfilled": "تأمین‌شده", "held": "در انتظار", "inactive": "غیرفعال", "paid": "پرداخت‌شده", "pending": "در انتظار", "percent": "درصدی", "posted": "ثبت قطعی", "published": "منتشرشده", "registered": "ثبت‌شده", "rejected": "ردشده", "released": "آزادشده", "reserved": "رزروشده", "retired": "بازنشسته", "returned": "برگشت‌خورده", "revoked": "باطل‌شده", "scheduled": "زمان‌بندی‌شده", "submitted": "ثبت‌شده", "suspended": "معلق", "withdrawn": "انصراف‌داده", "male": "مرد", "female": "زن", "single": "مجرد", "married": "متأهل", "true": "بله", "false": "خیر", "yes": "بله", "no": "خیر", "instructor": "مدرس", "learner": "فراگیر", "placement": "تعیین سطح", "pos": "کارت‌خوان", "gateway": "درگاه", "both": "هر دو", "owned": "ملکی", "leased": "استیجاری", "provided": "در اختیار", "theory": "تئوری", "practical": "عملی", "mixed": "تئوری–عملی", "computerlab": "سایت رایانه", "workshop": "کارگاه", "laboratory": "آزمایشگاه"}
export function businessLabel(key:string) { const name=key.charAt(0).toUpperCase()+key.slice(1);return businessFields[name] ?? "اطلاعات تکمیلی" }
export function businessValue(value:Value|undefined, translate=false):string { if(value===null||value===undefined||value==='')return "—"; if(typeof value==='boolean')return value?"بله":"خیر"; if(typeof value==='number')return digit(value); if(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}/.test(value)&&!Number.isNaN(Date.parse(value)))return new Date(value).toLocaleString("fa-IR",{dateStyle:"medium",timeStyle:"short"});return translate?(businessStates[value.toLowerCase()]??value):value }
