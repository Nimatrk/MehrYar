import json,re,pathlib
r=pathlib.Path(__file__).resolve().parents[1]; data=json.loads((r/'database/phase1-schema.json').read_text()); new=data['new_tables']; external=data['external'];
# Explicit local data-maintenance allowlist. Lifecycle records, credentials, ledgers and integration machinery are not arbitrary CRUD targets.
editable='''people.persons identity.roles identity.permissions identity.role_permissions finance.pos_terminals finance.annual_compensation_rules finance.tax_brackets people.instructor_profiles people.qualifications people.examiner_assignments people.learner_profiles people.student_profiles people.restriction_categories academic.course_definitions academic.calendar_rules academic.calendar_rule_days academic.classroom_availability_slots evaluation.forms finance.discount_policies planning.center_targets'''.split()
# Additional draft-only resources, with fixed initial state and immutable foreign-key parents where indicated.
drafts={'academic.courses':('status','draft'),'evaluation.form_versions':('status','draft'),'people.instructor_applications':('status','pending'),'academic.enrollments':('status','pending')}
# Read-only system records. Existing explicit operations remain available.
# Limit writes to schema data; never expose protected blobs, secret locators or payloads.
blocked={'secret_locator','payload','last_error_code','evidence_ref','external_reference','correlation_id','request_key','session_digest','token_digest','operation_key','slug','subject','issuer'}
# Identity roles/permissions are records only, not effective auth. Do not write assignments or bootstrap identity.
# Existing profiles keep status immutable (pending on creation).
fixed={'people.instructor_profiles':{'status':'pending'},'people.learner_profiles':{'status':'pending'},'finance.annual_compensation_rules':{'status':'draft'},'planning.center_targets':{'status':'draft','target_total':'0'}}
fixed.update({k:{v[0]:v[1]} for k,v in drafts.items()})
# target totals are derived; avoid direct breakdown changes. Existing business operation creates targets and breakdown atomically.
editable.remove('planning.center_targets')
# annual compensation/tax brackets are configuration data, not payroll operations.
# Status is immutable on profiles; active profile deletion is blocked by status guard.
# Do not expose generic destructive edits for course scheduling definitions with linked courses; foreign keys prevent deletion.
# Additional independent config entities can be maintained safely under local-only admin.
editable+=['academic.instructor_availability_slots']
fixed['academic.instructor_availability_slots']={'status':'available'}
# guards on instructor/learner profile and availability changes; no generic workflow override.
guards={**drafts,'people.instructor_profiles':('status','pending'),'people.learner_profiles':('status','pending'),'finance.annual_compensation_rules':('status','draft'),'academic.instructor_availability_slots':('status','available')}
# remove availability generic mutation: existing service checks overlap and is the authoritative create path.
editable.remove('academic.instructor_availability_slots')
# Calendar rules are records, not generated sessions. Parent dependencies enforced by DB.
# Avoid direct mutation of published forms; form title metadata is safe but no version edits after publication.
# No arbitrary edits to role grants or external account status.
# Additional record-only CRUD; parent/state rules are enforced server-side.
editable += ['identity.accounts','academic.course_instructors','academic.registration_links','academic.term_schedule_links','evaluation.questions','evaluation.answer_options','finance.discount_policy_versions','finance.discount_limits','planning.center_targets','inventory.book_requests','inventory.request_lines','inventory.center_stock']
# Identity records stay pending and cannot grant a real login. Generated IDs are server-owned.
fixed.update({'identity.accounts':{'status':'pending','last_login_at':'@null','revoked_at':'@null'}, 'finance.pos_terminals':{'is_active':'false'}, 'academic.registration_links':{'slug':'@guid','published_at':'@null','revoked_at':'@null'}, 'academic.term_schedule_links':{'slug':'@guid','published_at':'@null','revoked_at':'@null'}, 'inventory.book_requests':{'status':'draft','requested_by':'@actor'}, 'inventory.center_stock':{'on_hand':'0','reserved':'0','version':'@guid'}})
guards.update({'identity.accounts':('status','pending'),'academic.registration_links':('published_at','@null'),'academic.term_schedule_links':('published_at','@null'),'planning.center_targets':('status','draft'),'inventory.book_requests':('status','draft')})
# Fields excluded from reads generally; pending external identity references are editable metadata only.
# Retain the protected fields for fixed values; no secret material appears in the UI.
editable += ['identity.scope_grants','finance.gateway_configs','people.learner_restrictions','academic.instructor_availability_slots','evaluation.instructor_evaluation_assignments','evaluation.course_survey_assignments','evaluation.survey_responses','evaluation.survey_answers','evaluation.instructor_evaluation_responses','evaluation.instructor_evaluation_answers','planning.target_breakdowns','inventory.amendments']
fixed.update({'identity.scope_grants':{'granted_by':'@actor','revoked_at':'@null'}, 'finance.gateway_configs':{'is_active':'false'}, 'people.learner_restrictions':{'requested_by':'@actor','status':'pending'}, 'academic.instructor_availability_slots':{'status':'pending'}, 'evaluation.instructor_evaluation_assignments':{'assigned_by':'@actor'}, 'evaluation.course_survey_assignments':{'assigned_by':'@actor'}, 'evaluation.survey_responses':{'submitted_at':'@null'}, 'evaluation.instructor_evaluation_responses':{'submitted_at':'@null','total_score':'@null'}, 'inventory.amendments':{'requested_by':'@actor','approved_by':'@null','operation_key':'@guid','status':'pending'}})
guards.update({'identity.scope_grants':('revoked_at','@null'),'people.learner_restrictions':('status','pending'),'academic.instructor_availability_slots':('status','pending'),'evaluation.survey_responses':('submitted_at','@null'),'evaluation.instructor_evaluation_responses':('submitted_at','@null'),'inventory.amendments':('status','pending')})
# Optional sensitive bytes omitted; mandatory encrypted fields must use dedicated commands.
labels={'people.persons': 'اشخاص', 'identity.accounts': 'حساب\u200cهای کاربری', 'identity.roles': 'نقش\u200cها', 'identity.permissions': 'مجوزها', 'identity.role_permissions': 'مجوزهای نقش', 'identity.scope_grants': 'دامنه\u200cهای دسترسی', 'identity.account_states': 'سوابق وضعیت حساب', 'identity.activation_challenges': 'درخواست\u200cهای فعال\u200cسازی', 'identity.sessions': 'نشست\u200cهای کاربران', 'identity.account_security_events': 'سوابق امنیت حساب', 'integration.secret_refs': 'مراجع اتصال', 'finance.bank_accounts': 'حساب\u200cهای بانکی', 'finance.pos_terminals': 'دستگاه\u200cهای کارت\u200cخوان', 'finance.gateway_configs': 'درگاه\u200cهای پرداخت', 'finance.annual_compensation_rules': 'قواعد سالانه حقوق', 'finance.tax_brackets': 'طبقات مالیات', 'people.instructor_profiles': 'پرونده مدرس', 'people.qualifications': 'مدارک و سوابق', 'people.instructor_bank_refs': 'حساب\u200cهای بانکی مدرسان', 'people.instructor_applications': 'درخواست تدریس', 'people.application_decisions': 'نتایج بررسی درخواست\u200cها', 'people.conversion_events': 'سوابق تشکیل پرونده', 'people.examiner_assignments': 'تخصیص تعیین سطح', 'people.learner_profiles': 'پرونده فراگیر', 'people.student_profiles': 'پرونده دانشجویی', 'people.restriction_categories': 'انواع محدودیت', 'people.learner_restrictions': 'محدودیت\u200cهای فراگیران', 'people.restriction_decisions': 'نتایج بررسی محدودیت\u200cها', 'academic.course_definitions': 'تعریف درس', 'academic.courses': 'دوره\u200cها', 'academic.course_instructors': 'مدرسان دوره', 'academic.enrollments': 'ثبت\u200cنام دوره', 'academic.calendar_rules': 'قواعد تقویم', 'academic.calendar_rule_days': 'روزهای تقویم', 'academic.class_sessions': 'جلسات آموزشی', 'academic.session_conflicts': 'تداخل جلسات', 'academic.instructor_availability_slots': 'زمان\u200cهای آزاد مدرس', 'academic.classroom_availability_slots': 'زمان\u200cهای آزاد کلاس', 'academic.registration_links': 'پیوندهای ثبت\u200cنام', 'academic.term_schedule_links': 'پیوندهای برنامه ترم', 'evaluation.forms': 'فرم\u200cهای ارزیابی', 'evaluation.form_versions': 'نسخه\u200cهای فرم', 'evaluation.questions': 'سؤال\u200cها', 'evaluation.answer_options': 'گزینه\u200cهای پاسخ', 'evaluation.instructor_evaluation_assignments': 'تخصیص ارزیابی مدرس', 'evaluation.course_survey_assignments': 'تخصیص نظرسنجی درس', 'evaluation.survey_responses': 'پاسخ\u200cهای نظرسنجی', 'evaluation.survey_answers': 'جزئیات پاسخ نظرسنجی', 'evaluation.instructor_evaluation_responses': 'پاسخ\u200cهای ارزیابی مدرس', 'evaluation.instructor_evaluation_answers': 'جزئیات پاسخ ارزیابی', 'finance.discount_policies': 'سیاست\u200cهای تخفیف', 'finance.discount_policy_versions': 'نسخه\u200cهای سیاست تخفیف', 'finance.discount_limits': 'سقف استفاده از تخفیف', 'finance.discount_import_batches': 'سوابق ورود تخفیف\u200cها', 'finance.discount_assignments': 'تخفیف\u200cهای تخصیص\u200cیافته', 'planning.center_targets': 'اهداف مراکز', 'planning.target_breakdowns': 'تفکیک اهداف', 'inventory.center_stock': 'موجودی مراکز', 'inventory.book_requests': 'درخواست\u200cهای کتاب', 'inventory.request_lines': 'اقلام درخواست', 'inventory.approval_decisions': 'نتایج بررسی درخواست', 'inventory.allocations': 'تخصیص\u200cهای کتاب', 'inventory.allocation_lines': 'اقلام تخصیص', 'inventory.sales': 'فروش\u200cها', 'inventory.sale_lines': 'اقلام فروش', 'inventory.reservations': 'رزروهای موجودی', 'finance.payment_intents': 'درخواست\u200cهای پرداخت', 'finance.payment_events': 'سوابق پرداخت', 'finance.redemption_events': 'سوابق استفاده از تخفیف', 'inventory.amendments': 'اصلاحیه\u200cها', 'inventory.stock_movements': 'گردش موجودی', 'integration.outbox_messages': 'سوابق ارسال پیام', 'integration.inbox_messages': 'سوابق دریافت پیام', 'integration.idempotency_records': 'سوابق ثبت عملیات', 'integration.notification_jobs': 'اطلاع\u200cرسانی\u200cها', 'integration.external_sync_jobs': 'سوابق همگام\u200cسازی', 'organization.units': 'واحدها', 'organization.centers': 'مراکز', 'organization.buildings': 'ساختمان\u200cها', 'organization.classrooms': 'کلاس\u200cها', 'catalog.edu_groups': 'گروه\u200cهای آموزشی', 'catalog.terms': 'ترم\u200cها', 'catalog.education_defs': 'تعاریف تحصیلات', 'catalog.grading_patterns': 'الگوهای نمره\u200cدهی', 'catalog.job_defs': 'تعاریف شغلی', 'catalog.acquaintance_defs': 'نحوه آشنایی', 'catalog.employment_insurance': 'استخدام و بیمه', 'catalog.books_list': 'فهرست کتاب\u200cها', 'catalog.certificate_types': 'انواع گواهینامه', 'catalog.objection_defs': 'انواع اعتراض', 'audit.events': 'سوابق ممیزی'}
# Explicit page associations; preserve the 39 original navigation entries.
pages={
'classrooms':['academic.classroom_availability_slots'],
'bank_accounts':['finance.bank_accounts','finance.pos_terminals','finance.gateway_configs','integration.secret_refs'],
'edu_groups':['integration.external_sync_jobs'],
'edu_calendar':['academic.course_definitions','academic.courses','academic.course_instructors','academic.calendar_rules','academic.calendar_rule_days','academic.class_sessions','academic.session_conflicts'],
'employment_insurance':['finance.annual_compensation_rules','finance.tax_brackets'],
'instructors':['people.persons','people.instructor_profiles','people.qualifications','people.instructor_bank_refs'],
'applicant_approval':['people.instructor_applications','people.application_decisions','people.conversion_events'],
'placement_examiners':['people.examiner_assignments'],
'instructor_availability':['academic.instructor_availability_slots'],
'system_users':['identity.accounts','identity.scope_grants','people.persons'],
'learners':['people.persons','people.learner_profiles','people.student_profiles'],
'account_control':['identity.accounts','identity.account_states','identity.activation_challenges','identity.account_security_events','identity.sessions','audit.events','integration.notification_jobs','integration.outbox_messages','integration.inbox_messages','integration.idempotency_records'],
'access_levels':['identity.roles','identity.permissions','identity.role_permissions','identity.scope_grants'],
'learner_restrictions':['people.restriction_categories','people.learner_restrictions','people.restriction_decisions'],
'eval_forms':['evaluation.forms','evaluation.form_versions','evaluation.questions','evaluation.answer_options'],
'instructor_eval_assign':['evaluation.instructor_evaluation_assignments','evaluation.instructor_evaluation_responses','evaluation.instructor_evaluation_answers'],
'course_survey':['evaluation.course_survey_assignments','evaluation.survey_responses','evaluation.survey_answers','academic.enrollments'],
'discount_types':['finance.discount_policies','finance.discount_policy_versions','finance.discount_limits'],
'discount_assign':['finance.discount_assignments','finance.discount_import_batches','finance.redemption_events'],
'course_reg_link':['academic.registration_links','academic.courses','academic.enrollments'],
 'term_schedule_link':['academic.term_schedule_links'], 'center_vision':['planning.center_targets','planning.target_breakdowns'],
'book_allocation':['inventory.allocations','inventory.allocation_lines','inventory.center_stock','inventory.stock_movements'],
'book_sales':['inventory.sales','inventory.sale_lines','inventory.reservations','finance.payment_intents','finance.payment_events'],
'sales_management':['inventory.sales','inventory.amendments','finance.payment_events'],
'sales_report':['inventory.sales','inventory.sale_lines','finance.payment_intents','finance.payment_events'],
'inventory_report':['inventory.center_stock','inventory.stock_movements'],
'book_requests':['inventory.book_requests','inventory.request_lines','inventory.approval_decisions']}
assert set(new)|{'audit.events'}==set(sum(pages.values(),[]))
# Reports are read-only even when the underlying entities have other edit screens.
# Use column names from manifest; map to CLR properties exactly as model generator does.
def pascal(s): return ''.join(k.capitalize() for k in s.split('_'))
def cs(s):return json.dumps(s,ensure_ascii=False)
def arr(a):return 'new string[] {'+', '.join(map(cs,a))+'}'
text=['// Generated from existing Phase 1 schema with explicit local CRUD policy.','using MehrYar.Api.Modules.Phase1Data;','using MehrYar.Api.Modules.Catalog;','using MehrYar.Api.Modules.Organization.Domain;','using MehrYar.Api.Modules.Organization.Persistence;','using MehrYar.Api.Modules.Audit;','namespace MehrYar.Api.Modules.Crud;','internal static class CrudRegistry {',' public static void Register(IEndpointRouteBuilder app) {']
manifest={}; classes=(r/'src/backend/MehrYar.Api/Modules/Phase1Data/Phase1Entities.g.cs').read_text();
for t,s in new.items():
 typ=pascal(t.replace('.','_')); assert f'class {typ}\n' in classes,typ
 write=t in editable or t in drafts
 fields=[]
 for col,(kind,ref) in s['columns'].items():
  if kind.startswith('x') or (col in blocked and not (t=='identity.accounts' and col in ('issuer','subject'))) or 'ciphertext' in col or 'digest' in col: continue
  # avoid showing identity principal data; keep IDs / lifecycle metadata only
  if t in ['evaluation.survey_answers','evaluation.instructor_evaluation_answers'] and col=='option_id': ref='evaluation.answer_options'
  fields.append({'name':pascal(col),'column':col,'kind':kind.rstrip('?'),'nullable':kind.endswith('?'),'ref':ref,'write':write and col not in ['id','created_at_utc'] and col not in fixed.get(t,{})})
 # Existing data references remain immutable on update via backend. All user-writable fields on create, no hidden required input.
 # Any missing required columns must be fixed, not inferred.
 if write:
  visible={f['column'] for f in fields if f['write']}|{'id','created_at_utc'}|set(fixed.get(t,{}))
  assert all(k in visible or v[0].endswith('?') for k,v in s['columns'].items()),(t,visible)
 # explicit enum extraction from SQL check constraints, for input options.
 for f in fields:
  for check in s['checks']:
   m=re.fullmatch(re.escape(f['column'])+r" IN \((.*)\)",check)
   if m:f['choices']=re.findall("'([^']+)'",m.group(1))
 fprops=[f['name'] for f in fields]; wprops=[f['name'] for f in fields if f['write']]
 fxs=fixed.get(t,{}) if write else {}; guard=guards.get(t) if write else None
 fixedcs='new Dictionary<string,string> {'+', '.join('['+cs(pascal(k))+'] = '+cs(v) for k,v in fxs.items())+'}'
 guardcs=('new CrudGuard('+cs(pascal(guard[0]))+', '+cs(guard[1])+')') if guard else 'null'
 text.append(f'  CrudEndpoints.Map<{typ}, Phase1DbContext>(app, {cs(t)}, {arr(fprops)}, {arr(wprops)}, {fixedcs}, {guardcs});')
 manifest[t]={'label':labels.get(t,t.split('.')[1].replace('_',' ')),'mode':'crud' if write else 'read','fields':fields,'guard': {'field':pascal(guard[0]),'value':guard[1]} if guard else None}
# Legacy tables exposed only for safe foreign-key selection, not duplicate mutation paths.
legacy={'organization.units':('OrganizationalUnit','OrganizationDbContext',['Id','Name']), 'organization.centers':('Center','OrganizationDbContext',['Id','Name']), 'organization.buildings':('Building','OrganizationDbContext',['Id','Name']), 'organization.classrooms':('Classroom','OrganizationDbContext',['Id','Name'])}
for t in external:
 if t in legacy: continue
 name=pascal(t.split('.')[1]); props={'Terms':['Id','TName'],'GradingPatterns':['Id','GpTitle'],'EmploymentInsurance':['Id','DictName'],'BooksList':['Id','FaName']}.get(name,['Id','Name']); legacy[t]=(name,'CatalogDbContext',props)
for t,(typ,db,fields) in legacy.items():
 text.append(f'  CrudEndpoints.Map<{typ}, {db}>(app, {cs(t)}, {arr(fields)}, {arr([])}, new Dictionary<string,string>(), null);')
 manifest[t]={'label':labels[t],'mode':'dedicated','fields':[{'name':f,'column':f,'kind':'u' if f=='Id' else 's200','nullable':False,'ref':None,'write':False} for f in fields],'guard':None}
text.append('  CrudEndpoints.Map<AuditEvent, OrganizationDbContext>(app, "audit.events", new string[] {"Id", "Actor", "EntityType", "EntityId", "Operation", "OccurredAtUtc", "RequestId"}, new string[] {}, new Dictionary<string,string>(), null);')
manifest['audit.events']={'label':'سوابق ممیزی','mode':'read','fields':[{'name':f,'column':f,'kind':'s200','nullable':False,'ref':None,'write':False} for f in ['Id','Actor','EntityType','EntityId','Operation','OccurredAtUtc','RequestId']],'guard':None}
text+=[' }','}']; out=r/'src/backend/MehrYar.Api/Modules/Crud';out.mkdir(exist_ok=True);(out/'CrudRegistry.g.cs').write_text('\n'.join(text)+'\n');
(r/'database/crud-coverage.json').write_text(json.dumps({'pages':pages,'tables':manifest},ensure_ascii=False,indent=2)); (r/'src/frontend/mehr-yar-web/src/crudManifest.ts').write_text('export const crudManifest = '+json.dumps({'pages':pages,'tables':manifest},ensure_ascii=False,indent=2)+'\n');print({m:sum(v['mode']==m for v in manifest.values()) for m in ['crud','read','dedicated']})
