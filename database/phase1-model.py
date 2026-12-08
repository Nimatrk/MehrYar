"""Deterministic Code First source generator. Run from any path with Python 3."""
from pathlib import Path
import re, json, hashlib
ROOT=Path(__file__).resolve().parents[1]
# syntax: column:type[:target] ; ? means nullable. All entities have uuid id and created_at_utc.
# Types: u=uuid, sN=bounded string, i=int, l=long, m=decimal(19,4), b=bool, d=date, t=UTC timestamp, x=byte array.
external={ 'organization.units':'UnitRef','organization.centers':'CenterRef','organization.buildings':'BuildingRef','organization.classrooms':'ClassroomRef','catalog.edu_groups':'EduGroupRef','catalog.terms':'TermRef','catalog.education_defs':'EducationDefRef','catalog.grading_patterns':'GradingPatternRef','catalog.job_defs':'JobDefRef','catalog.acquaintance_defs':'AcquaintanceDefRef','catalog.employment_insurance':'EmploymentInsuranceRef','catalog.books_list':'BookRef','catalog.certificate_types':'CertificateTypeRef','catalog.objection_defs':'ObjectionDefRef'}
T={}
def add(name, fields, unique='', checks='', indexes='', composite=''):
    cols={'id':('u',None),'created_at_utc':('t',None)}
    for f in fields.split():
        n,typ,*ref=f.split(':'); assert n not in cols; cols[n]=(typ,ref[0] if ref else None)
    T[name]={'columns':cols,'unique':[x.split(',') for x in unique.split()], 'checks':checks.split(';') if checks else [], 'indexes':[x.split(',') for x in indexes.split()], 'composite': [x.split('|') for x in composite.split(';') if x]}
# Identity is a persistence contract, not a replacement for a vetted identity provider.
add('people.persons','national_id_digest:x? national_id_ciphertext:x? full_name:s200 father_name:s150? mobile_ciphertext:x? email_ciphertext:x? birth_date_ciphertext:x? gender:s32? marital_status:s32? is_active:b','national_id_digest', 'length(national_id_digest) = 32')
add('identity.accounts','person_id:u:people.persons issuer:s300 subject:s300 status:s24 last_login_at:t? revoked_at:t?','issuer,subject person_id',"status IN ('pending','active','suspended','revoked')")
add('identity.roles','code:s80 name:s150 description:s1000? is_active:b','code')
add('identity.permissions','code:s150 description:s1000?','code')
add('identity.role_permissions','role_id:u:identity.roles permission_id:u:identity.permissions','role_id,permission_id')
add('identity.scope_grants','account_id:u:identity.accounts role_id:u:identity.roles unit_id:u?:organization.units center_id:u?:organization.centers granted_by:u:identity.accounts valid_from:t valid_until:t? revoked_at:t?', '', 'NOT (unit_id IS NOT NULL AND center_id IS NOT NULL);valid_until IS NULL OR valid_until > valid_from','account_id,revoked_at')
add('identity.account_states','account_id:u:identity.accounts actor_id:u:identity.accounts previous_status:s24 new_status:s24 reason:s1000','',"new_status IN ('pending','active','suspended','revoked')",'account_id,created_at_utc')
add('identity.activation_challenges','account_id:u:identity.accounts purpose:s40 token_digest:x expires_at:t consumed_at:t? attempt_count:i','token_digest','length(token_digest) = 32;expires_at > created_at_utc;attempt_count >= 0')
add('identity.sessions','account_id:u:identity.accounts session_digest:x expires_at:t revoked_at:t?','session_digest','length(session_digest) = 32;expires_at > created_at_utc','account_id,revoked_at')
add('identity.account_security_events','account_id:u?:identity.accounts event_type:s80 correlation_id:s100 outcome:s30','', '', 'account_id,created_at_utc')
add('integration.secret_refs','provider:s80 secret_locator:s400 version:s80? revoked_at:t?','provider,secret_locator')
add('finance.bank_accounts','center_id:u:organization.centers account_type:s50 usage:s80 iban_ciphertext:x iban_digest:x account_number_ciphertext:x? card_number_ciphertext:x? bank_name:s150? branch:s150? is_active:b','center_id,iban_digest','length(iban_digest) = 32')
add('finance.pos_terminals','bank_account_id:u:finance.bank_accounts provider:s80 terminal_code:s100 serial_number:s100? connection_type:s40? is_active:b','provider,terminal_code')
add('finance.gateway_configs','bank_account_id:u:finance.bank_accounts provider:s80 merchant_code:s150 secret_ref_id:u:integration.secret_refs is_active:b','provider,merchant_code')
add('finance.annual_compensation_rules','year:i monthly_salary:m tax_exemption:m currency:s3 status:s20','year,currency','year > 0;monthly_salary >= 0;tax_exemption >= 0', '')
add('finance.tax_brackets','rule_id:u:finance.annual_compensation_rules lower_bound:m upper_bound:m? rate:m','rule_id,lower_bound','lower_bound >= 0;upper_bound IS NULL OR upper_bound > lower_bound;rate BETWEEN 0 AND 100')
add('people.instructor_profiles','person_id:u:people.persons education_id:u?:catalog.education_defs major:s200? university:s200? english_level:s80? job_id:u?:catalog.job_defs employment_status_id:u?:catalog.job_defs computer_level_id:u?:catalog.acquaintance_defs financial_file_status:s40? start_date:d? website:s500? skills:s2000? status:s24','person_id',"status IN ('pending','active','inactive')")
add('people.qualifications','instructor_id:u:people.instructor_profiles education_id:u?:catalog.education_defs title:s200 issuer:s200? issued_on:d? evidence_ref:s400?')
add('people.instructor_bank_refs','instructor_id:u:people.instructor_profiles iban_ciphertext:x iban_digest:x card_ciphertext:x? bank_name:s150? is_active:b','instructor_id,iban_digest','length(iban_digest) = 32')
add('people.instructor_applications','person_id:u:people.persons center_id:u:organization.centers submitted_at:t status:s24 note:s2000?','',"status IN ('pending','approved','rejected','withdrawn')",'center_id,status')
add('people.application_decisions','application_id:u:people.instructor_applications reviewer_id:u:identity.accounts decision:s24 note:s2000?','',"decision IN ('approved','rejected','returned')")
add('people.conversion_events','application_id:u:people.instructor_applications instructor_id:u:people.instructor_profiles actor_id:u:identity.accounts','application_id')
add('people.examiner_assignments','person_id:u:people.persons center_id:u:organization.centers specialty:s200 valid_from:d valid_until:d?','person_id,center_id,specialty,valid_from','valid_until IS NULL OR valid_until >= valid_from')
add('people.learner_profiles','person_id:u:people.persons education_id:u?:catalog.education_defs status:s24','person_id',"status IN ('pending','active','inactive')")
add('people.student_profiles','learner_id:u:people.learner_profiles student_code_ciphertext:x? university:s200 major:s200?','learner_id')
add('people.restriction_categories','code:s80 name:s200 description:s1000? is_active:b','code')
add('people.learner_restrictions','learner_id:u:people.learner_profiles category_id:u:people.restriction_categories requested_by:u:identity.accounts reason:s2000 status:s24 valid_from:t valid_until:t?','',"status IN ('pending','active','rejected','revoked');valid_until IS NULL OR valid_until > valid_from",'learner_id,status')
add('people.restriction_decisions','restriction_id:u:people.learner_restrictions reviewer_id:u:identity.accounts decision:s24 reason:s2000?','',"decision IN ('approved','rejected','revoked')")
add('academic.course_definitions','edu_group_id:u:catalog.edu_groups code:s80 title:s200 grading_pattern_id:u?:catalog.grading_patterns is_active:b','code')
add('academic.courses','definition_id:u:academic.course_definitions term_id:u:catalog.terms code:s80 capacity:i status:s24','term_id,code',"capacity > 0;status IN ('draft','published','confirmed','closed','cancelled')")
add('academic.course_instructors','course_id:u:academic.courses instructor_id:u:people.instructor_profiles role:s40','course_id,instructor_id')
add('academic.enrollments','course_id:u:academic.courses learner_id:u:people.learner_profiles status:s24','course_id,learner_id',"status IN ('pending','registered','withdrawn','completed')")
add('academic.calendar_rules','course_id:u:academic.courses start_date:d session_count:i include_fridays:b timezone:s80','', 'session_count > 0')
add('academic.calendar_rule_days','rule_id:u:academic.calendar_rules day_of_week:i start_minute:i duration_minutes:i','rule_id,day_of_week,start_minute','day_of_week BETWEEN 0 AND 6;start_minute BETWEEN 0 AND 1439;duration_minutes > 0;start_minute + duration_minutes <= 1440')
add('academic.class_sessions','course_id:u:academic.courses classroom_id:u?:organization.classrooms instructor_id:u:people.instructor_profiles starts_at:t ends_at:t status:s24','course_id,starts_at',"ends_at > starts_at;status IN ('scheduled','held','cancelled')",'classroom_id,starts_at instructor_id,starts_at', 'course_id,instructor_id|academic.course_instructors|course_id,instructor_id')
add('academic.session_conflicts','session_id:u:academic.class_sessions conflicting_session_id:u:academic.class_sessions conflict_type:s40 status:s24 resolved_by:u?:identity.accounts reason:s1000?','session_id,conflicting_session_id,conflict_type','session_id <> conflicting_session_id')
add('academic.instructor_availability_slots','instructor_id:u:people.instructor_profiles center_id:u:organization.centers starts_at:t ends_at:t status:s24','instructor_id,center_id,starts_at','ends_at > starts_at', 'instructor_id,ends_at')
add('academic.classroom_availability_slots','classroom_id:u:organization.classrooms starts_at:t ends_at:t available:b','classroom_id,starts_at','ends_at > starts_at')
add('academic.registration_links','course_id:u:academic.courses slug:s120 expires_at:t? revoked_at:t? published_at:t?','slug')
add('academic.term_schedule_links','term_id:u:catalog.terms slug:s120 published_at:t? revoked_at:t?','slug')
add('evaluation.forms','code:s80 name:s200 form_type:s40 is_active:b','code')
add('evaluation.form_versions','form_id:u:evaluation.forms version_number:i max_score:m min_pass:m status:s24 published_at:t?','form_id,version_number',"version_number > 0;max_score > 0;min_pass BETWEEN 0 AND max_score;status IN ('draft','published','retired')")
add('evaluation.questions','form_version_id:u:evaluation.form_versions position:i prompt:s2000 question_type:s40 weight:m required:b','form_version_id,position id,form_version_id','position > 0;weight >= 0')
add('evaluation.answer_options','question_id:u:evaluation.questions position:i label:s1000 score:m','question_id,position id,question_id','position > 0;score >= 0')
add('evaluation.instructor_evaluation_assignments','form_version_id:u:evaluation.form_versions course_id:u:academic.courses instructor_id:u:people.instructor_profiles assigned_by:u:identity.accounts opens_at:t closes_at:t','form_version_id,course_id,instructor_id id,form_version_id','closes_at > opens_at','', 'course_id,instructor_id|academic.course_instructors|course_id,instructor_id')
add('evaluation.course_survey_assignments','form_version_id:u:evaluation.form_versions course_id:u:academic.courses assigned_by:u:identity.accounts opens_at:t closes_at:t','form_version_id,course_id id,form_version_id id,course_id','closes_at > opens_at')
add('evaluation.survey_responses','assignment_id:u:evaluation.course_survey_assignments form_version_id:u:evaluation.form_versions course_id:u:academic.courses learner_id:u:people.learner_profiles submitted_at:t?','assignment_id,learner_id id,form_version_id','','','assignment_id,form_version_id|evaluation.course_survey_assignments|id,form_version_id;assignment_id,course_id|evaluation.course_survey_assignments|id,course_id;course_id,learner_id|academic.enrollments|course_id,learner_id')
add('evaluation.survey_answers','response_id:u:evaluation.survey_responses form_version_id:u:evaluation.form_versions question_id:u:evaluation.questions option_id:u? text_answer:s4000? numeric_answer:m?','response_id,question_id','num_nonnulls(option_id,text_answer,numeric_answer) = 1','','response_id,form_version_id|evaluation.survey_responses|id,form_version_id;question_id,form_version_id|evaluation.questions|id,form_version_id;option_id,question_id|evaluation.answer_options|id,question_id')
add('evaluation.instructor_evaluation_responses','assignment_id:u:evaluation.instructor_evaluation_assignments form_version_id:u:evaluation.form_versions evaluator_id:u:identity.accounts submitted_at:t? total_score:m?','assignment_id,evaluator_id id,form_version_id','total_score IS NULL OR total_score >= 0','','assignment_id,form_version_id|evaluation.instructor_evaluation_assignments|id,form_version_id')
add('evaluation.instructor_evaluation_answers','response_id:u:evaluation.instructor_evaluation_responses form_version_id:u:evaluation.form_versions question_id:u:evaluation.questions option_id:u? text_answer:s4000? numeric_answer:m?','response_id,question_id','num_nonnulls(option_id,text_answer,numeric_answer) = 1','','response_id,form_version_id|evaluation.instructor_evaluation_responses|id,form_version_id;question_id,form_version_id|evaluation.questions|id,form_version_id;option_id,question_id|evaluation.answer_options|id,question_id')
add('finance.discount_policies','code:s80 name:s200 is_active:b','code')
add('finance.discount_policy_versions','policy_id:u:finance.discount_policies version_number:i discount_type:s24 general_value:m special_value:m? currency:s3? stackable:b starts_at:t? ends_at:t?','policy_id,version_number',"version_number > 0;general_value >= 0;special_value IS NULL OR special_value >= 0;discount_type IN ('fixed','percent');discount_type <> 'percent' OR (general_value <= 100 AND (special_value IS NULL OR special_value <= 100));discount_type <> 'fixed' OR currency IS NOT NULL;ends_at IS NULL OR starts_at IS NULL OR ends_at > starts_at")
add('finance.discount_limits','version_id:u:finance.discount_policy_versions total_uses:i? per_person_uses:i?','version_id','total_uses IS NULL OR total_uses > 0;per_person_uses IS NULL OR per_person_uses > 0')
add('finance.discount_import_batches','version_id:u:finance.discount_policy_versions requested_by:u:identity.accounts source_digest:x status:s24','version_id,source_digest id,version_id', 'length(source_digest) = 32')
add('finance.discount_assignments','version_id:u:finance.discount_policy_versions learner_id:u:people.learner_profiles import_batch_id:u?:finance.discount_import_batches assigned_by:u:identity.accounts revoked_at:t?','version_id,learner_id','','','import_batch_id,version_id|finance.discount_import_batches|id,version_id')
add('planning.center_targets','center_id:u:organization.centers year:i name:s200 target_total:i student_growth_pct:m income_growth_pct:m status:s24','center_id,year,name','year > 0;target_total >= 0')
add('planning.target_breakdowns','target_id:u:planning.center_targets education_type:s40 contract_type:s40 delivery_type:s40 target_count:i','target_id,education_type,contract_type,delivery_type','target_count >= 0')
add('inventory.center_stock','center_id:u:organization.centers book_id:u:catalog.books_list on_hand:i reserved:i reorder_level:i version:u','center_id,book_id id,center_id,book_id','on_hand >= 0;reserved >= 0;reserved <= on_hand;reorder_level >= 0')
add('inventory.book_requests','center_id:u:organization.centers requested_by:u:identity.accounts note:s2000? status:s24','id,center_id',"status IN ('draft','submitted','approved','rejected','fulfilled','cancelled')",'center_id,status')
add('inventory.request_lines','request_id:u:inventory.book_requests book_id:u:catalog.books_list quantity:i','request_id,book_id','quantity > 0')
add('inventory.approval_decisions','request_id:u:inventory.book_requests reviewer_id:u:identity.accounts decision:s24 reason:s1000?','',"decision IN ('approved','rejected','returned')")
add('inventory.allocations','center_id:u:organization.centers request_id:u?:inventory.book_requests allocated_by:u:identity.accounts allocation_date:d operation_key:u status:s24','operation_key id,center_id',"status IN ('pending','posted','cancelled')",'', 'request_id,center_id|inventory.book_requests|id,center_id')
add('inventory.allocation_lines','allocation_id:u:inventory.allocations center_id:u:organization.centers book_id:u:catalog.books_list stock_id:u quantity:i','allocation_id,book_id id,stock_id','quantity > 0','','allocation_id,center_id|inventory.allocations|id,center_id;stock_id,center_id,book_id|inventory.center_stock|id,center_id,book_id')
add('inventory.sales','center_id:u:organization.centers buyer_person_id:u:people.persons seller_id:u:identity.accounts sale_number:s80 currency:s3 status:s24 operation_key:u completed_at:t?','center_id,sale_number operation_key id,center_id id,currency',"status IN ('pending','paid','cancelled','amended')",'center_id,created_at_utc')
add('inventory.sale_lines','sale_id:u:inventory.sales center_id:u:organization.centers book_id:u:catalog.books_list stock_id:u quantity:i unit_price:m discount_amount:m','sale_id,book_id id,stock_id','quantity > 0;unit_price >= 0;discount_amount >= 0;discount_amount <= unit_price * quantity','','sale_id,center_id|inventory.sales|id,center_id;stock_id,center_id,book_id|inventory.center_stock|id,center_id,book_id')
add('inventory.reservations','sale_line_id:u:inventory.sale_lines stock_id:u quantity:i expires_at:t status:s24','sale_line_id',"quantity > 0;expires_at > created_at_utc;status IN ('reserved','released','consumed','expired')",'stock_id,status','sale_line_id,stock_id|inventory.sale_lines|id,stock_id')
add('finance.payment_intents','sale_id:u:inventory.sales provider:s80 method:s40 currency:s3 amount:m operation_key:u status:s24','operation_key','amount > 0;status IN (\'pending\',\'confirmed\',\'failed\',\'cancelled\')','','sale_id,currency|inventory.sales|id,currency')
add('finance.payment_events','intent_id:u:finance.payment_intents provider:s80 external_event_id:s200 event_type:s40 amount:m? verified_at:t?','provider,external_event_id','amount IS NULL OR amount >= 0')
add('finance.redemption_events','assignment_id:u:finance.discount_assignments sale_id:u:inventory.sales amount:m operation_key:u','operation_key assignment_id,sale_id','amount >= 0')
add('inventory.amendments','sale_id:u:inventory.sales requested_by:u:identity.accounts approved_by:u?:identity.accounts reason:s2000 status:s24 operation_key:u','operation_key')
# No automatic book refunds: source states nonrefundable; correction/refund semantics await policy approval.
add('inventory.stock_movements','stock_id:u:inventory.center_stock quantity_delta:i movement_type:s32 operation_key:u actor_id:u:identity.accounts allocation_line_id:u?:inventory.allocation_lines sale_line_id:u?:inventory.sale_lines amendment_id:u?:inventory.amendments','operation_key','quantity_delta <> 0;num_nonnulls(allocation_line_id,sale_line_id,amendment_id) <= 1', 'stock_id,created_at_utc','allocation_line_id,stock_id|inventory.allocation_lines|id,stock_id;sale_line_id,stock_id|inventory.sale_lines|id,stock_id')
add('integration.outbox_messages','event_type:s150 aggregate_id:u payload:s16000 occurred_at:t available_at:t published_at:t? attempts:i last_error_code:s100?','', 'attempts >= 0','published_at,available_at')
add('integration.inbox_messages','consumer:s120 message_id:u processed_at:t','consumer,message_id')
add('integration.idempotency_records','scope:s150 request_key:s150 request_digest:x resource_id:u? expires_at:t','scope,request_key','length(request_digest) = 32;expires_at > created_at_utc')
add('integration.notification_jobs','recipient_person_id:u:people.persons channel:s30 template_code:s100 status:s24 operation_key:u available_at:t sent_at:t? attempts:i','operation_key','attempts >= 0','status,available_at')
add('integration.external_sync_jobs','provider:s80 entity_type:s100 entity_id:u operation_key:u status:s24 attempts:i next_attempt_at:t? external_reference:s200?','operation_key','attempts >= 0','status,next_attempt_at')

# Verify graph and generate consistent FK indexes; alternate keys used for composite FKs.
def pas(s): return ''.join(w.capitalize() for w in s.split('_'))
def cls(n): return external.get(n) or ''.join(pas(x) for x in n.split('.'))
def short(s): return s if len(s)<=60 else s[:49]+'_'+hashlib.sha256(s.encode()).hexdigest()[:10]
for n,t in T.items():
 for col,(typ,ref) in t['columns'].items():
  if ref: assert ref in T or ref in external,(n,col,ref); assert typ.rstrip('?')=='u'
 for k in t['unique']+t['indexes']: assert all(c in t['columns'] for c in k),(n,k)
 for local,target,remote in t['composite']:
  lc=local.split(','); rc=remote.split(','); assert target in T and len(lc)==len(rc); assert all(c in t['columns'] for c in lc); assert all(c in T[target]['columns'] for c in rc); assert rc in T[target]['unique'],(n,target,rc)
# Mark only the specific unique combinations needed as principal keys; other unique constraints are indexes.
alt={(target,tuple(remote.split(','))) for t in T.values() for _,target,remote in t['composite']}
for n,keys in alt: assert all(not T[n]['columns'][c][0].endswith('?') for c in keys)
def ctype(t):
 nullable=t.endswith('?'); b=t.rstrip('?'); x={'u':'Guid','i':'int','l':'long','m':'decimal','b':'bool','d':'DateOnly','t':'DateTimeOffset','x':'byte[]'}.get(b,'string'); return x+('?' if nullable else '')
def initializer(t):
 if t.endswith('?'): return ''
 if t.startswith('s'): return ' = string.Empty;'
 if t=='x': return ' = Array.Empty<byte>();'
 return ''
def expr(cols): return 'x => x.'+pas(cols[0]) if len(cols)==1 else 'x => new { '+', '.join('x.'+pas(c) for c in cols)+' }'
base=ROOT/'src/backend/MehrYar.Api/Modules/Phase1Data'; base.mkdir(parents=True,exist_ok=True)
lines=['// Generated from database/phase1-model.py. Do not edit by hand.','#nullable enable','namespace MehrYar.Api.Modules.Phase1Data;','']
for n,c in external.items(): lines+= [f'public sealed class {c} {{ public Guid Id {{ get; set; }} }}']
for n,t in T.items():
 lines+=['',f'public sealed class {cls(n)}','{']
 for col,(typ,_) in t['columns'].items():
  init=' = Guid.NewGuid();' if col=='id' else ' = DateTimeOffset.UtcNow;' if col=='created_at_utc' else initializer(typ)
  lines.append(f'    public {ctype(typ)} {pas(col)} {{ get; set; }}'+init)
 lines+=['}']
(base/'Phase1Entities.g.cs').write_text('\n'.join(lines)+'\n')
lines=['// Generated from database/phase1-model.py. Do not edit by hand.','using Microsoft.EntityFrameworkCore;','using MehrYar.Api.Modules.Audit;','namespace MehrYar.Api.Modules.Phase1Data;','','public sealed class Phase1DbContext(DbContextOptions<Phase1DbContext> options) : DbContext(options)','{','    protected override void OnModelCreating(ModelBuilder modelBuilder)','    {','        AuditEvent.Configure(modelBuilder, false);']
for n,c in external.items():
 s,t=n.split('.'); lines.append(f'        modelBuilder.Entity<{c}>(e => {{ e.ToTable("{t}", "{s}", t => t.ExcludeFromMigrations()); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); }});')
for n,t in T.items():
 s,tab=n.split('.'); lines += [f'        modelBuilder.Entity<{cls(n)}>(e =>','        {']
 checks=' '.join(f't.HasCheckConstraint("{short("ck_"+tab+"_"+str(i))}", {json.dumps(c)});' for i,c in enumerate(t['checks'],1))
 lines += [f'            e.ToTable("{tab}", "{s}"'+(f', t => {{ {checks} }}' if checks else '')+');','            e.HasKey(x => x.Id);']
 for col,(typ,ref) in t['columns'].items():
  b=typ.rstrip('?'); p=f'            e.Property(x => x.{pas(col)}).HasColumnName("{col}")';
  if b.startswith('s'): p+=f'.HasMaxLength({b[1:]})'
  if b=='m': p+='.HasPrecision(19, 4)'
  if n=='inventory.center_stock' and col=='version': p+='.IsConcurrencyToken()'
  lines.append(p+';')
  if ref: lines.append(f'            e.HasOne<{cls(ref)}>().WithMany().HasForeignKey(x => x.{pas(col)}).OnDelete(DeleteBehavior.Restrict);')
 for cols in t['unique']:
  if (n,tuple(cols)) in alt: lines.append(f'            e.HasAlternateKey({expr(cols)});')
  else: lines.append(f'            e.HasIndex({expr(cols)}).IsUnique();')
 for cols in t['indexes']: lines.append(f'            e.HasIndex({expr(cols)});')
 for local,target,remote in t['composite']:
  lines.append(f'            e.HasOne<{cls(target)}>().WithMany().HasForeignKey({expr(local.split(","))}).HasPrincipalKey({expr(remote.split(","))}).OnDelete(DeleteBehavior.Restrict);')
 lines += ['        });']
lines+=['    }','}']
(base/'Phase1DbContext.g.cs').write_text('\n'.join(lines)+'\n')
# An auditable inventory rather than an independently maintained SQL schema.
(ROOT/'database/phase1-schema.json').write_text(json.dumps({'external':external,'new_tables':T},indent=2)+'\n')
rows=['# Phase 1 database expansion — table and relationship inventory','','Generated from the Code First model generator. Existing RC1 tables are not recreated. All new entities have a GUID PK and UTC creation timestamp.','', '| Table | Business columns (nullable marked ?) | Foreign keys | Unique keys | Checks |','|---|---|---|---|---|']
for n,t in T.items():
 fields=', '.join(f'{c} ({typ})' for c,(typ,_) in t['columns'].items() if c not in ('id','created_at_utc'))
 fks=', '.join(f'{c} → {r}' for c,(_,r) in t['columns'].items() if r)+''.join(f'; ({a}) → {b}({c})' for a,b,c in t['composite'])
 rows.append(f'| `{n}` | {fields} | {fks.strip("; ")} | {"; ".join(", ".join(k) for k in t["unique"])} | {"; ".join(t["checks"])} |')
(ROOT/'database/TABLES.md').write_text('\n'.join(rows)+'\n')
print(f'{len(T)} new tables, {sum(sum(bool(r) for _,r in t["columns"].values())+len(t["composite"]) for t in T.values())} new FK definitions, {sum(len(t["checks"]) for t in T.values())} checks')
# Review-only SQL representation. Do not apply to a database managed by EF migrations.
def sqltype(typ):
 b=typ.rstrip('?'); return {'u':'uuid','i':'integer','l':'bigint','m':'numeric(19,4)','b':'boolean','d':'date','t':'timestamp with time zone','x':'bytea'}.get(b, 'varchar('+b[1:]+')' if b.startswith('s') else '')
def fk_defs(n,t):
 for col,(_,ref) in t['columns'].items():
  if ref: yield [col],ref,['id']
 for local,target,remote in t['composite']: yield local.split(','),target,remote.split(',')
q=lambda cols:', '.join('"'+c+'"' for c in cols)
preview=['-- REVIEW ONLY: new tables; requires existing RC1 organization, catalog and audit schemas.', '-- Use EF Core migrations as the sole authoritative provisioning path. Do not apply this separately.','BEGIN;']
for schema in sorted({n.split('.')[0] for n in T}): preview.append(f'CREATE SCHEMA IF NOT EXISTS {schema};')
for n,t in T.items():
 schema,tab=n.split('.')
 fields=[f'    "{col}" {sqltype(typ)}'+('' if typ.endswith('?') else ' NOT NULL') for col,(typ,_) in t['columns'].items()]
 fields+=['    PRIMARY KEY (id)']+[f'    UNIQUE ({q(cols)})' for cols in t['unique']]+[f'    CONSTRAINT {short("ck_"+tab+"_"+str(i))} CHECK ({c})' for i,c in enumerate(t['checks'],1)]
 preview.append(f'CREATE TABLE {n} (\n'+',\n'.join(fields)+'\n);')
for n,t in T.items():
 tab=n.split('.')[1]; keys=set(tuple(k) for k in t['unique']+t['indexes']); fk_indexes=set()
 for cols,ref,rcols in fk_defs(n,t):
  preview.append(f'ALTER TABLE {n} ADD CONSTRAINT {short("fk_"+tab+"_"+"_".join(cols)+"_"+ref.split(".")[1])} FOREIGN KEY ({q(cols)}) REFERENCES {ref} ({q(rcols)}) ON DELETE RESTRICT;')
  if not any(tuple(cols)==k[:len(cols)] for k in keys): fk_indexes.add(tuple(cols))
 for cols in sorted(fk_indexes|set(tuple(k) for k in t['indexes'])):
  preview.append(f'CREATE INDEX {short("ix_"+tab+"_"+"_".join(cols))} ON {n} ({q(cols)});')
preview.append('COMMIT;'); (ROOT/'database/REVIEW-ONLY-new-tables.sql').write_text('\n'.join(preview)+'\n')
# Physical schema verification; tests compare FK column order and referenced relation, not generated names.
vals=lambda a:'ARRAY['+', '.join("'"+c+"'" for c in a)+']::text[]'
verify=['-- Run with psql -v ON_ERROR_STOP=1 against isolated migrated RC5 database.','BEGIN;','DO $$','DECLARE r record;','BEGIN'," IF current_database() <> 'mehryar_rc5' THEN RAISE EXCEPTION 'RC5 test database required'; END IF;"]
for n in list(external)+['audit.events']+list(T): verify.append(f" IF to_regclass('{n}') IS NULL THEN RAISE EXCEPTION 'Missing table {n}'; END IF;")
# All business tables must have a single UUID primary key. Audit uses the original PascalCase mapping.
for n in list(external)+['audit.events']+list(T):
 id_col='Id' if n=='audit.events' else 'id'
 verify.append(f" IF NOT EXISTS (SELECT 1 FROM pg_constraint c JOIN pg_attribute a ON a.attrelid=c.conrelid AND a.attnum=c.conkey[1] WHERE c.conrelid='{n}'::regclass AND c.contype='p' AND cardinality(c.conkey)=1 AND a.attname='{id_col}' AND a.atttypid='uuid'::regtype) THEN RAISE EXCEPTION 'Missing UUID primary key {n}'; END IF;")
for n,t in T.items():
 for col,(typ,_) in t['columns'].items():
  physical_type=sqltype(typ).replace('varchar(', 'character varying(')
  nullable='false' if typ.endswith('?') else 'true'
  verify.append(f" IF NOT EXISTS (SELECT 1 FROM pg_attribute a WHERE a.attrelid='{n}'::regclass AND a.attname='{col}' AND a.attnum>0 AND NOT a.attisdropped AND a.attnotnull={nullable} AND format_type(a.atttypid,a.atttypmod)='{physical_type}') THEN RAISE EXCEPTION 'Missing or incompatible column {n}.{col}'; END IF;")
 for cols in t['unique']+t['indexes']:
  unique='AND i.indisunique' if cols in t['unique'] else ''
  verify.append(f" IF NOT EXISTS (SELECT 1 FROM pg_index i WHERE i.indrelid='{n}'::regclass AND i.indisvalid AND i.indisready AND i.indpred IS NULL {unique} AND (SELECT array_agg(a.attname::text ORDER BY k.ord) FROM unnest(i.indkey) WITH ORDINALITY AS k(num,ord) JOIN pg_attribute a ON a.attrelid=i.indrelid AND a.attnum=k.num WHERE k.ord<=i.indnkeyatts)={vals(cols)}) THEN RAISE EXCEPTION 'Missing expected index {n} ({','.join(cols)})'; END IF;")
 for cols,ref,rc in fk_defs(n,t):
  verify.append(f" IF NOT EXISTS (SELECT 1 FROM pg_constraint c WHERE c.contype='f' AND c.conrelid='{n}'::regclass AND c.confrelid='{ref}'::regclass AND c.convalidated AND c.confdeltype IN ('a','r') AND (SELECT array_agg(a.attname::text ORDER BY k.ord) FROM unnest(c.conkey) WITH ORDINALITY AS k(num,ord) JOIN pg_attribute a ON a.attrelid=c.conrelid AND a.attnum=k.num)={vals(cols)} AND (SELECT array_agg(a.attname::text ORDER BY k.ord) FROM unnest(c.confkey) WITH ORDINALITY AS k(num,ord) JOIN pg_attribute a ON a.attrelid=c.confrelid AND a.attnum=k.num)={vals(rc)}) THEN RAISE EXCEPTION 'Missing or invalid FK {n} ({','.join(cols)}) -> {ref}'; END IF;")
 for i,_ in enumerate(t['checks'],1): verify.append(f" IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid='{n}'::regclass AND contype='c' AND convalidated AND conname='{short('ck_'+n.split('.')[1]+'_'+str(i))}') THEN RAISE EXCEPTION 'Missing check {n} #{i}'; END IF;")
verify+=['END $$;', '''DO $$
DECLARE person uuid := gen_random_uuid(); role uuid := gen_random_uuid(); perm uuid := gen_random_uuid(); form uuid := gen_random_uuid(); version uuid := gen_random_uuid(); stamp timestamptz := now(); code text := gen_random_uuid()::text;
BEGIN
 INSERT INTO people.persons (id,created_at_utc,full_name,is_active) VALUES (person,stamp,'Synthetic DB test',true);
 INSERT INTO identity.roles (id,created_at_utc,code,name,is_active) VALUES (role,stamp,code,'Test role',true);
 INSERT INTO identity.permissions (id,created_at_utc,code) VALUES (perm,stamp,code);
 INSERT INTO identity.role_permissions (id,created_at_utc,role_id,permission_id) VALUES (gen_random_uuid(),stamp,role,perm);
 BEGIN
  INSERT INTO identity.role_permissions (id,created_at_utc,role_id,permission_id) VALUES (gen_random_uuid(),stamp,role,perm);
  RAISE EXCEPTION 'Duplicate role/permission accepted';
 EXCEPTION WHEN unique_violation THEN NULL; END;
 BEGIN
  INSERT INTO identity.role_permissions (id,created_at_utc,role_id,permission_id) VALUES (gen_random_uuid(),stamp,gen_random_uuid(),perm);
  RAISE EXCEPTION 'Orphan role/permission accepted';
 EXCEPTION WHEN foreign_key_violation THEN NULL; END;
 BEGIN
  DELETE FROM identity.roles WHERE id=role;
  RAISE EXCEPTION 'Referenced role deletion accepted';
 EXCEPTION WHEN foreign_key_violation THEN NULL; END;
 INSERT INTO evaluation.forms (id,created_at_utc,code,name,form_type,is_active) VALUES (form,stamp,code,'Synthetic evaluation','learner',true);
 INSERT INTO evaluation.form_versions (id,created_at_utc,form_id,version_number,max_score,min_pass,status) VALUES (version,stamp,form,1,100,60,'draft');
 BEGIN
  INSERT INTO evaluation.form_versions (id,created_at_utc,form_id,version_number,max_score,min_pass,status) VALUES (gen_random_uuid(),stamp,form,2,100,110,'draft');
  RAISE EXCEPTION 'Invalid evaluation score accepted';
 EXCEPTION WHEN check_violation THEN NULL; END;
 RAISE NOTICE 'Physical schema inventory and selected integrity smoke tests passed; all fixtures rolled back.';
END $$;''','ROLLBACK;']
(ROOT/'database/verify-schema.sql').write_text('\n'.join(verify)+'\n')
# Domain relationship overview, intentionally not all 153 edges on one diagram.
