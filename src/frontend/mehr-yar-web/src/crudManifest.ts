export const crudManifest = {
  "pages": {
    "classrooms": [
      "academic.classroom_availability_slots"
    ],
    "bank_accounts": [
      "finance.bank_accounts",
      "finance.pos_terminals",
      "finance.gateway_configs",
      "integration.secret_refs"
    ],
    "edu_groups": [
      "integration.external_sync_jobs"
    ],
    "edu_calendar": [
      "academic.course_definitions",
      "academic.courses",
      "academic.course_instructors",
      "academic.calendar_rules",
      "academic.calendar_rule_days",
      "academic.class_sessions",
      "academic.session_conflicts"
    ],
    "employment_insurance": [
      "finance.annual_compensation_rules",
      "finance.tax_brackets"
    ],
    "instructors": [
      "people.persons",
      "people.instructor_profiles",
      "people.qualifications",
      "people.instructor_bank_refs"
    ],
    "applicant_approval": [
      "people.instructor_applications",
      "people.application_decisions",
      "people.conversion_events"
    ],
    "placement_examiners": [
      "people.examiner_assignments"
    ],
    "instructor_availability": [
      "academic.instructor_availability_slots"
    ],
    "system_users": [
      "identity.accounts",
      "identity.scope_grants",
      "people.persons"
    ],
    "learners": [
      "people.persons",
      "people.learner_profiles",
      "people.student_profiles"
    ],
    "account_control": [
      "identity.accounts",
      "identity.account_states",
      "identity.activation_challenges",
      "identity.account_security_events",
      "identity.sessions",
      "audit.events",
      "integration.notification_jobs",
      "integration.outbox_messages",
      "integration.inbox_messages",
      "integration.idempotency_records"
    ],
    "access_levels": [
      "identity.roles",
      "identity.permissions",
      "identity.role_permissions",
      "identity.scope_grants"
    ],
    "learner_restrictions": [
      "people.restriction_categories",
      "people.learner_restrictions",
      "people.restriction_decisions"
    ],
    "eval_forms": [
      "evaluation.forms",
      "evaluation.form_versions",
      "evaluation.questions",
      "evaluation.answer_options"
    ],
    "instructor_eval_assign": [
      "evaluation.instructor_evaluation_assignments",
      "evaluation.instructor_evaluation_responses",
      "evaluation.instructor_evaluation_answers"
    ],
    "course_survey": [
      "evaluation.course_survey_assignments",
      "evaluation.survey_responses",
      "evaluation.survey_answers",
      "academic.enrollments"
    ],
    "discount_types": [
      "finance.discount_policies",
      "finance.discount_policy_versions",
      "finance.discount_limits"
    ],
    "discount_assign": [
      "finance.discount_assignments",
      "finance.discount_import_batches",
      "finance.redemption_events"
    ],
    "course_reg_link": [
      "academic.registration_links",
      "academic.courses",
      "academic.enrollments"
    ],
    "term_schedule_link": [
      "academic.term_schedule_links"
    ],
    "center_vision": [
      "planning.center_targets",
      "planning.target_breakdowns"
    ],
    "book_allocation": [
      "inventory.allocations",
      "inventory.allocation_lines",
      "inventory.center_stock",
      "inventory.stock_movements"
    ],
    "book_sales": [
      "inventory.sales",
      "inventory.sale_lines",
      "inventory.reservations",
      "finance.payment_intents",
      "finance.payment_events"
    ],
    "sales_management": [
      "inventory.sales",
      "inventory.amendments",
      "finance.payment_events"
    ],
    "sales_report": [
      "inventory.sales",
      "inventory.sale_lines",
      "finance.payment_intents",
      "finance.payment_events"
    ],
    "inventory_report": [
      "inventory.center_stock",
      "inventory.stock_movements"
    ],
    "book_requests": [
      "inventory.book_requests",
      "inventory.request_lines",
      "inventory.approval_decisions"
    ]
  },
  "tables": {
    "people.persons": {
      "label": "اشخاص",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FullName",
          "column": "full_name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "FatherName",
          "column": "father_name",
          "kind": "s150",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Gender",
          "column": "gender",
          "kind": "s32",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "MaritalStatus",
          "column": "marital_status",
          "kind": "s32",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "identity.accounts": {
      "label": "حساب‌های کاربری",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PersonId",
          "column": "person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": true
        },
        {
          "name": "Issuer",
          "column": "issuer",
          "kind": "s300",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Subject",
          "column": "subject",
          "kind": "s300",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "active",
            "suspended",
            "revoked"
          ]
        },
        {
          "name": "LastLoginAt",
          "column": "last_login_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "identity.roles": {
      "label": "نقش‌ها",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Name",
          "column": "name",
          "kind": "s150",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Description",
          "column": "description",
          "kind": "s1000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "identity.permissions": {
      "label": "مجوزها",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s150",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Description",
          "column": "description",
          "kind": "s1000",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "identity.role_permissions": {
      "label": "مجوزهای نقش",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RoleId",
          "column": "role_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.roles",
          "write": true
        },
        {
          "name": "PermissionId",
          "column": "permission_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.permissions",
          "write": true
        }
      ],
      "guard": null
    },
    "identity.scope_grants": {
      "label": "دامنه‌های دسترسی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AccountId",
          "column": "account_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": true
        },
        {
          "name": "RoleId",
          "column": "role_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.roles",
          "write": true
        },
        {
          "name": "UnitId",
          "column": "unit_id",
          "kind": "u",
          "nullable": true,
          "ref": "organization.units",
          "write": true
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": true,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "GrantedBy",
          "column": "granted_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "ValidFrom",
          "column": "valid_from",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ValidUntil",
          "column": "valid_until",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "RevokedAt",
        "value": "@null"
      }
    },
    "identity.account_states": {
      "label": "سوابق وضعیت حساب",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AccountId",
          "column": "account_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "ActorId",
          "column": "actor_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "PreviousStatus",
          "column": "previous_status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "NewStatus",
          "column": "new_status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "active",
            "suspended",
            "revoked"
          ]
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s1000",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "identity.activation_challenges": {
      "label": "درخواست‌های فعال‌سازی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AccountId",
          "column": "account_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Purpose",
          "column": "purpose",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ExpiresAt",
          "column": "expires_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ConsumedAt",
          "column": "consumed_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "AttemptCount",
          "column": "attempt_count",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "identity.sessions": {
      "label": "نشست‌های کاربران",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AccountId",
          "column": "account_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "ExpiresAt",
          "column": "expires_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "identity.account_security_events": {
      "label": "سوابق امنیت حساب",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AccountId",
          "column": "account_id",
          "kind": "u",
          "nullable": true,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "EventType",
          "column": "event_type",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Outcome",
          "column": "outcome",
          "kind": "s30",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "integration.secret_refs": {
      "label": "مراجع اتصال",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Version",
          "column": "version",
          "kind": "s80",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.bank_accounts": {
      "label": "حساب‌های بانکی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": false
        },
        {
          "name": "AccountType",
          "column": "account_type",
          "kind": "s50",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Usage",
          "column": "usage",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "BankName",
          "column": "bank_name",
          "kind": "s150",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "Branch",
          "column": "branch",
          "kind": "s150",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.pos_terminals": {
      "label": "دستگاه‌های کارت‌خوان",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "BankAccountId",
          "column": "bank_account_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.bank_accounts",
          "write": true
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "TerminalCode",
          "column": "terminal_code",
          "kind": "s100",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "SerialNumber",
          "column": "serial_number",
          "kind": "s100",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "ConnectionType",
          "column": "connection_type",
          "kind": "s40",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.gateway_configs": {
      "label": "درگاه‌های پرداخت",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "BankAccountId",
          "column": "bank_account_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.bank_accounts",
          "write": true
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "MerchantCode",
          "column": "merchant_code",
          "kind": "s150",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "SecretRefId",
          "column": "secret_ref_id",
          "kind": "u",
          "nullable": false,
          "ref": "integration.secret_refs",
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.annual_compensation_rules": {
      "label": "قواعد سالانه حقوق",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Year",
          "column": "year",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "MonthlySalary",
          "column": "monthly_salary",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "TaxExemption",
          "column": "tax_exemption",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Currency",
          "column": "currency",
          "kind": "s3",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s20",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "Status",
        "value": "draft"
      }
    },
    "finance.tax_brackets": {
      "label": "طبقات مالیات",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RuleId",
          "column": "rule_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.annual_compensation_rules",
          "write": true
        },
        {
          "name": "LowerBound",
          "column": "lower_bound",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "UpperBound",
          "column": "upper_bound",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Rate",
          "column": "rate",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "people.instructor_profiles": {
      "label": "پرونده مدرس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PersonId",
          "column": "person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": true
        },
        {
          "name": "EducationId",
          "column": "education_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.education_defs",
          "write": true
        },
        {
          "name": "Major",
          "column": "major",
          "kind": "s200",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "University",
          "column": "university",
          "kind": "s200",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "EnglishLevel",
          "column": "english_level",
          "kind": "s80",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "JobId",
          "column": "job_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.job_defs",
          "write": true
        },
        {
          "name": "EmploymentStatusId",
          "column": "employment_status_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.job_defs",
          "write": true
        },
        {
          "name": "ComputerLevelId",
          "column": "computer_level_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.acquaintance_defs",
          "write": true
        },
        {
          "name": "FinancialFileStatus",
          "column": "financial_file_status",
          "kind": "s40",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "StartDate",
          "column": "start_date",
          "kind": "d",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Website",
          "column": "website",
          "kind": "s500",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Skills",
          "column": "skills",
          "kind": "s2000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "active",
            "inactive"
          ]
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "people.qualifications": {
      "label": "مدارک و سوابق",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": true
        },
        {
          "name": "EducationId",
          "column": "education_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.education_defs",
          "write": true
        },
        {
          "name": "Title",
          "column": "title",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "IssuedOn",
          "column": "issued_on",
          "kind": "d",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "people.instructor_bank_refs": {
      "label": "حساب‌های بانکی مدرسان",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": false
        },
        {
          "name": "BankName",
          "column": "bank_name",
          "kind": "s150",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "people.instructor_applications": {
      "label": "درخواست تدریس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PersonId",
          "column": "person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": true
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "SubmittedAt",
          "column": "submitted_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "approved",
            "rejected",
            "withdrawn"
          ]
        },
        {
          "name": "Note",
          "column": "note",
          "kind": "s2000",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "people.application_decisions": {
      "label": "نتایج بررسی درخواست‌ها",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ApplicationId",
          "column": "application_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_applications",
          "write": false
        },
        {
          "name": "ReviewerId",
          "column": "reviewer_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Decision",
          "column": "decision",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "approved",
            "rejected",
            "returned"
          ]
        },
        {
          "name": "Note",
          "column": "note",
          "kind": "s2000",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "people.conversion_events": {
      "label": "سوابق تشکیل پرونده",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ApplicationId",
          "column": "application_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_applications",
          "write": false
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": false
        },
        {
          "name": "ActorId",
          "column": "actor_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        }
      ],
      "guard": null
    },
    "people.examiner_assignments": {
      "label": "تخصیص تعیین سطح",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PersonId",
          "column": "person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": true
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "Specialty",
          "column": "specialty",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ValidFrom",
          "column": "valid_from",
          "kind": "d",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ValidUntil",
          "column": "valid_until",
          "kind": "d",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "people.learner_profiles": {
      "label": "پرونده فراگیر",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PersonId",
          "column": "person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": true
        },
        {
          "name": "EducationId",
          "column": "education_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.education_defs",
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "active",
            "inactive"
          ]
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "people.student_profiles": {
      "label": "پرونده دانشجویی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "LearnerId",
          "column": "learner_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_profiles",
          "write": true
        },
        {
          "name": "University",
          "column": "university",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Major",
          "column": "major",
          "kind": "s200",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "people.restriction_categories": {
      "label": "انواع محدودیت",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Name",
          "column": "name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Description",
          "column": "description",
          "kind": "s1000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "people.learner_restrictions": {
      "label": "محدودیت‌های فراگیران",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "LearnerId",
          "column": "learner_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_profiles",
          "write": true
        },
        {
          "name": "CategoryId",
          "column": "category_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.restriction_categories",
          "write": true
        },
        {
          "name": "RequestedBy",
          "column": "requested_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s2000",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "active",
            "rejected",
            "revoked"
          ]
        },
        {
          "name": "ValidFrom",
          "column": "valid_from",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ValidUntil",
          "column": "valid_until",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "people.restriction_decisions": {
      "label": "نتایج بررسی محدودیت‌ها",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RestrictionId",
          "column": "restriction_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_restrictions",
          "write": false
        },
        {
          "name": "ReviewerId",
          "column": "reviewer_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Decision",
          "column": "decision",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "approved",
            "rejected",
            "revoked"
          ]
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s2000",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "academic.course_definitions": {
      "label": "تعریف درس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EduGroupId",
          "column": "edu_group_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.edu_groups",
          "write": true
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Title",
          "column": "title",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "GradingPatternId",
          "column": "grading_pattern_id",
          "kind": "u",
          "nullable": true,
          "ref": "catalog.grading_patterns",
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "academic.courses": {
      "label": "دوره‌ها",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "DefinitionId",
          "column": "definition_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.course_definitions",
          "write": true
        },
        {
          "name": "TermId",
          "column": "term_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.terms",
          "write": true
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Capacity",
          "column": "capacity",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "draft",
            "published",
            "confirmed",
            "closed",
            "cancelled"
          ]
        }
      ],
      "guard": {
        "field": "Status",
        "value": "draft"
      }
    },
    "academic.course_instructors": {
      "label": "مدرسان دوره",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": true
        },
        {
          "name": "Role",
          "column": "role",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "academic.enrollments": {
      "label": "ثبت‌نام دوره",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "LearnerId",
          "column": "learner_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_profiles",
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "registered",
            "withdrawn",
            "completed"
          ]
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "academic.calendar_rules": {
      "label": "قواعد تقویم",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "StartDate",
          "column": "start_date",
          "kind": "d",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "SessionCount",
          "column": "session_count",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "IncludeFridays",
          "column": "include_fridays",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Timezone",
          "column": "timezone",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "academic.calendar_rule_days": {
      "label": "روزهای تقویم",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RuleId",
          "column": "rule_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.calendar_rules",
          "write": true
        },
        {
          "name": "DayOfWeek",
          "column": "day_of_week",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "StartMinute",
          "column": "start_minute",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "DurationMinutes",
          "column": "duration_minutes",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "academic.class_sessions": {
      "label": "جلسات آموزشی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": false
        },
        {
          "name": "ClassroomId",
          "column": "classroom_id",
          "kind": "u",
          "nullable": true,
          "ref": "organization.classrooms",
          "write": false
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": false
        },
        {
          "name": "StartsAt",
          "column": "starts_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EndsAt",
          "column": "ends_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "scheduled",
            "held",
            "cancelled"
          ]
        }
      ],
      "guard": null
    },
    "academic.session_conflicts": {
      "label": "تداخل جلسات",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SessionId",
          "column": "session_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.class_sessions",
          "write": false
        },
        {
          "name": "ConflictingSessionId",
          "column": "conflicting_session_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.class_sessions",
          "write": false
        },
        {
          "name": "ConflictType",
          "column": "conflict_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ResolvedBy",
          "column": "resolved_by",
          "kind": "u",
          "nullable": true,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s1000",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "academic.instructor_availability_slots": {
      "label": "زمان‌های آزاد مدرس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": true
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "StartsAt",
          "column": "starts_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "EndsAt",
          "column": "ends_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "academic.classroom_availability_slots": {
      "label": "زمان‌های آزاد کلاس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ClassroomId",
          "column": "classroom_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.classrooms",
          "write": true
        },
        {
          "name": "StartsAt",
          "column": "starts_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "EndsAt",
          "column": "ends_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Available",
          "column": "available",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "academic.registration_links": {
      "label": "پیوندهای ثبت‌نام",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "ExpiresAt",
          "column": "expires_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "PublishedAt",
          "column": "published_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "PublishedAt",
        "value": "@null"
      }
    },
    "academic.term_schedule_links": {
      "label": "پیوندهای برنامه ترم",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "TermId",
          "column": "term_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.terms",
          "write": true
        },
        {
          "name": "PublishedAt",
          "column": "published_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "PublishedAt",
        "value": "@null"
      }
    },
    "evaluation.forms": {
      "label": "فرم‌های ارزیابی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Name",
          "column": "name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "FormType",
          "column": "form_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.form_versions": {
      "label": "نسخه‌های فرم",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FormId",
          "column": "form_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.forms",
          "write": true
        },
        {
          "name": "VersionNumber",
          "column": "version_number",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "MaxScore",
          "column": "max_score",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "MinPass",
          "column": "min_pass",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "draft",
            "published",
            "retired"
          ]
        },
        {
          "name": "PublishedAt",
          "column": "published_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": {
        "field": "Status",
        "value": "draft"
      }
    },
    "evaluation.questions": {
      "label": "سؤال‌ها",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "Position",
          "column": "position",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Prompt",
          "column": "prompt",
          "kind": "s2000",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "QuestionType",
          "column": "question_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Weight",
          "column": "weight",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Required",
          "column": "required",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.answer_options": {
      "label": "گزینه‌های پاسخ",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "QuestionId",
          "column": "question_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.questions",
          "write": true
        },
        {
          "name": "Position",
          "column": "position",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Label",
          "column": "label",
          "kind": "s1000",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Score",
          "column": "score",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.instructor_evaluation_assignments": {
      "label": "تخصیص ارزیابی مدرس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "InstructorId",
          "column": "instructor_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.instructor_profiles",
          "write": true
        },
        {
          "name": "AssignedBy",
          "column": "assigned_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "OpensAt",
          "column": "opens_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ClosesAt",
          "column": "closes_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.course_survey_assignments": {
      "label": "تخصیص نظرسنجی درس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "AssignedBy",
          "column": "assigned_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "OpensAt",
          "column": "opens_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ClosesAt",
          "column": "closes_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.survey_responses": {
      "label": "پاسخ‌های نظرسنجی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AssignmentId",
          "column": "assignment_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.course_survey_assignments",
          "write": true
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "CourseId",
          "column": "course_id",
          "kind": "u",
          "nullable": false,
          "ref": "academic.courses",
          "write": true
        },
        {
          "name": "LearnerId",
          "column": "learner_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_profiles",
          "write": true
        },
        {
          "name": "SubmittedAt",
          "column": "submitted_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "SubmittedAt",
        "value": "@null"
      }
    },
    "evaluation.survey_answers": {
      "label": "جزئیات پاسخ نظرسنجی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ResponseId",
          "column": "response_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.survey_responses",
          "write": true
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "QuestionId",
          "column": "question_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.questions",
          "write": true
        },
        {
          "name": "OptionId",
          "column": "option_id",
          "kind": "u",
          "nullable": true,
          "ref": "evaluation.answer_options",
          "write": true
        },
        {
          "name": "TextAnswer",
          "column": "text_answer",
          "kind": "s4000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "NumericAnswer",
          "column": "numeric_answer",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "evaluation.instructor_evaluation_responses": {
      "label": "پاسخ‌های ارزیابی مدرس",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AssignmentId",
          "column": "assignment_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.instructor_evaluation_assignments",
          "write": true
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "EvaluatorId",
          "column": "evaluator_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": true
        },
        {
          "name": "SubmittedAt",
          "column": "submitted_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "TotalScore",
          "column": "total_score",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "SubmittedAt",
        "value": "@null"
      }
    },
    "evaluation.instructor_evaluation_answers": {
      "label": "جزئیات پاسخ ارزیابی",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ResponseId",
          "column": "response_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.instructor_evaluation_responses",
          "write": true
        },
        {
          "name": "FormVersionId",
          "column": "form_version_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.form_versions",
          "write": true
        },
        {
          "name": "QuestionId",
          "column": "question_id",
          "kind": "u",
          "nullable": false,
          "ref": "evaluation.questions",
          "write": true
        },
        {
          "name": "OptionId",
          "column": "option_id",
          "kind": "u",
          "nullable": true,
          "ref": "evaluation.answer_options",
          "write": true
        },
        {
          "name": "TextAnswer",
          "column": "text_answer",
          "kind": "s4000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "NumericAnswer",
          "column": "numeric_answer",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "finance.discount_policies": {
      "label": "سیاست‌های تخفیف",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Code",
          "column": "code",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Name",
          "column": "name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "IsActive",
          "column": "is_active",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "finance.discount_policy_versions": {
      "label": "نسخه‌های سیاست تخفیف",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PolicyId",
          "column": "policy_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.discount_policies",
          "write": true
        },
        {
          "name": "VersionNumber",
          "column": "version_number",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "DiscountType",
          "column": "discount_type",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": true,
          "choices": [
            "fixed",
            "percent"
          ]
        },
        {
          "name": "GeneralValue",
          "column": "general_value",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "SpecialValue",
          "column": "special_value",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Currency",
          "column": "currency",
          "kind": "s3",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Stackable",
          "column": "stackable",
          "kind": "b",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "StartsAt",
          "column": "starts_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "EndsAt",
          "column": "ends_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "finance.discount_limits": {
      "label": "سقف استفاده از تخفیف",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "VersionId",
          "column": "version_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.discount_policy_versions",
          "write": true
        },
        {
          "name": "TotalUses",
          "column": "total_uses",
          "kind": "i",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "PerPersonUses",
          "column": "per_person_uses",
          "kind": "i",
          "nullable": true,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "finance.discount_import_batches": {
      "label": "سوابق ورود تخفیف‌ها",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "VersionId",
          "column": "version_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.discount_policy_versions",
          "write": false
        },
        {
          "name": "RequestedBy",
          "column": "requested_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.discount_assignments": {
      "label": "تخفیف‌های تخصیص‌یافته",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "VersionId",
          "column": "version_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.discount_policy_versions",
          "write": false
        },
        {
          "name": "LearnerId",
          "column": "learner_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.learner_profiles",
          "write": false
        },
        {
          "name": "ImportBatchId",
          "column": "import_batch_id",
          "kind": "u",
          "nullable": true,
          "ref": "finance.discount_import_batches",
          "write": false
        },
        {
          "name": "AssignedBy",
          "column": "assigned_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "RevokedAt",
          "column": "revoked_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "planning.center_targets": {
      "label": "اهداف مراکز",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "Year",
          "column": "year",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Name",
          "column": "name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "TargetTotal",
          "column": "target_total",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "StudentGrowthPct",
          "column": "student_growth_pct",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "IncomeGrowthPct",
          "column": "income_growth_pct",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "Status",
        "value": "draft"
      }
    },
    "planning.target_breakdowns": {
      "label": "تفکیک اهداف",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "TargetId",
          "column": "target_id",
          "kind": "u",
          "nullable": false,
          "ref": "planning.center_targets",
          "write": true
        },
        {
          "name": "EducationType",
          "column": "education_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "ContractType",
          "column": "contract_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "DeliveryType",
          "column": "delivery_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "TargetCount",
          "column": "target_count",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "inventory.center_stock": {
      "label": "موجودی مراکز",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "BookId",
          "column": "book_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.books_list",
          "write": true
        },
        {
          "name": "OnHand",
          "column": "on_hand",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Reserved",
          "column": "reserved",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ReorderLevel",
          "column": "reorder_level",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Version",
          "column": "version",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.book_requests": {
      "label": "درخواست‌های کتاب",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": true
        },
        {
          "name": "RequestedBy",
          "column": "requested_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Note",
          "column": "note",
          "kind": "s2000",
          "nullable": true,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "draft",
            "submitted",
            "approved",
            "rejected",
            "fulfilled",
            "cancelled"
          ]
        }
      ],
      "guard": {
        "field": "Status",
        "value": "draft"
      }
    },
    "inventory.request_lines": {
      "label": "اقلام درخواست",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RequestId",
          "column": "request_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.book_requests",
          "write": true
        },
        {
          "name": "BookId",
          "column": "book_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.books_list",
          "write": true
        },
        {
          "name": "Quantity",
          "column": "quantity",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": true
        }
      ],
      "guard": null
    },
    "inventory.approval_decisions": {
      "label": "نتایج بررسی درخواست",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RequestId",
          "column": "request_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.book_requests",
          "write": false
        },
        {
          "name": "ReviewerId",
          "column": "reviewer_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Decision",
          "column": "decision",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "approved",
            "rejected",
            "returned"
          ]
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s1000",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.allocations": {
      "label": "تخصیص‌های کتاب",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": false
        },
        {
          "name": "RequestId",
          "column": "request_id",
          "kind": "u",
          "nullable": true,
          "ref": "inventory.book_requests",
          "write": false
        },
        {
          "name": "AllocatedBy",
          "column": "allocated_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "AllocationDate",
          "column": "allocation_date",
          "kind": "d",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "posted",
            "cancelled"
          ]
        }
      ],
      "guard": null
    },
    "inventory.allocation_lines": {
      "label": "اقلام تخصیص",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AllocationId",
          "column": "allocation_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.allocations",
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": false
        },
        {
          "name": "BookId",
          "column": "book_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.books_list",
          "write": false
        },
        {
          "name": "StockId",
          "column": "stock_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Quantity",
          "column": "quantity",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.sales": {
      "label": "فروش‌ها",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": false
        },
        {
          "name": "BuyerPersonId",
          "column": "buyer_person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": false
        },
        {
          "name": "SellerId",
          "column": "seller_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "SaleNumber",
          "column": "sale_number",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Currency",
          "column": "currency",
          "kind": "s3",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "paid",
            "cancelled",
            "amended"
          ]
        },
        {
          "name": "CompletedAt",
          "column": "completed_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.sale_lines": {
      "label": "اقلام فروش",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SaleId",
          "column": "sale_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.sales",
          "write": false
        },
        {
          "name": "CenterId",
          "column": "center_id",
          "kind": "u",
          "nullable": false,
          "ref": "organization.centers",
          "write": false
        },
        {
          "name": "BookId",
          "column": "book_id",
          "kind": "u",
          "nullable": false,
          "ref": "catalog.books_list",
          "write": false
        },
        {
          "name": "StockId",
          "column": "stock_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Quantity",
          "column": "quantity",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "UnitPrice",
          "column": "unit_price",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "DiscountAmount",
          "column": "discount_amount",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.reservations": {
      "label": "رزروهای موجودی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SaleLineId",
          "column": "sale_line_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.sale_lines",
          "write": false
        },
        {
          "name": "StockId",
          "column": "stock_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Quantity",
          "column": "quantity",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ExpiresAt",
          "column": "expires_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "reserved",
            "released",
            "consumed",
            "expired"
          ]
        }
      ],
      "guard": null
    },
    "finance.payment_intents": {
      "label": "درخواست‌های پرداخت",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SaleId",
          "column": "sale_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.sales",
          "write": false
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Method",
          "column": "method",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Currency",
          "column": "currency",
          "kind": "s3",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Amount",
          "column": "amount",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false,
          "choices": [
            "pending",
            "confirmed",
            "failed",
            "cancelled"
          ]
        }
      ],
      "guard": null
    },
    "finance.payment_events": {
      "label": "سوابق پرداخت",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "IntentId",
          "column": "intent_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.payment_intents",
          "write": false
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ExternalEventId",
          "column": "external_event_id",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EventType",
          "column": "event_type",
          "kind": "s40",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Amount",
          "column": "amount",
          "kind": "m",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "VerifiedAt",
          "column": "verified_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "finance.redemption_events": {
      "label": "سوابق استفاده از تخفیف",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AssignmentId",
          "column": "assignment_id",
          "kind": "u",
          "nullable": false,
          "ref": "finance.discount_assignments",
          "write": false
        },
        {
          "name": "SaleId",
          "column": "sale_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.sales",
          "write": false
        },
        {
          "name": "Amount",
          "column": "amount",
          "kind": "m",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "inventory.amendments": {
      "label": "اصلاحیه‌ها",
      "mode": "crud",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SaleId",
          "column": "sale_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.sales",
          "write": true
        },
        {
          "name": "RequestedBy",
          "column": "requested_by",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "ApprovedBy",
          "column": "approved_by",
          "kind": "u",
          "nullable": true,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "Reason",
          "column": "reason",
          "kind": "s2000",
          "nullable": false,
          "ref": null,
          "write": true
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": {
        "field": "Status",
        "value": "pending"
      }
    },
    "inventory.stock_movements": {
      "label": "گردش موجودی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "StockId",
          "column": "stock_id",
          "kind": "u",
          "nullable": false,
          "ref": "inventory.center_stock",
          "write": false
        },
        {
          "name": "QuantityDelta",
          "column": "quantity_delta",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "MovementType",
          "column": "movement_type",
          "kind": "s32",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ActorId",
          "column": "actor_id",
          "kind": "u",
          "nullable": false,
          "ref": "identity.accounts",
          "write": false
        },
        {
          "name": "AllocationLineId",
          "column": "allocation_line_id",
          "kind": "u",
          "nullable": true,
          "ref": "inventory.allocation_lines",
          "write": false
        },
        {
          "name": "SaleLineId",
          "column": "sale_line_id",
          "kind": "u",
          "nullable": true,
          "ref": "inventory.sale_lines",
          "write": false
        },
        {
          "name": "AmendmentId",
          "column": "amendment_id",
          "kind": "u",
          "nullable": true,
          "ref": "inventory.amendments",
          "write": false
        }
      ],
      "guard": null
    },
    "integration.outbox_messages": {
      "label": "سوابق ارسال پیام",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EventType",
          "column": "event_type",
          "kind": "s150",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AggregateId",
          "column": "aggregate_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "OccurredAt",
          "column": "occurred_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AvailableAt",
          "column": "available_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "PublishedAt",
          "column": "published_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "Attempts",
          "column": "attempts",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "integration.inbox_messages": {
      "label": "سوابق دریافت پیام",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Consumer",
          "column": "consumer",
          "kind": "s120",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "MessageId",
          "column": "message_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ProcessedAt",
          "column": "processed_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "integration.idempotency_records": {
      "label": "سوابق ثبت عملیات",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Scope",
          "column": "scope",
          "kind": "s150",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "ResourceId",
          "column": "resource_id",
          "kind": "u",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "ExpiresAt",
          "column": "expires_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "integration.notification_jobs": {
      "label": "اطلاع‌رسانی‌ها",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RecipientPersonId",
          "column": "recipient_person_id",
          "kind": "u",
          "nullable": false,
          "ref": "people.persons",
          "write": false
        },
        {
          "name": "Channel",
          "column": "channel",
          "kind": "s30",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "TemplateCode",
          "column": "template_code",
          "kind": "s100",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "AvailableAt",
          "column": "available_at",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "SentAt",
          "column": "sent_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        },
        {
          "name": "Attempts",
          "column": "attempts",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "integration.external_sync_jobs": {
      "label": "سوابق همگام‌سازی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "CreatedAtUtc",
          "column": "created_at_utc",
          "kind": "t",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Provider",
          "column": "provider",
          "kind": "s80",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EntityType",
          "column": "entity_type",
          "kind": "s100",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EntityId",
          "column": "entity_id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Status",
          "column": "status",
          "kind": "s24",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Attempts",
          "column": "attempts",
          "kind": "i",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "NextAttemptAt",
          "column": "next_attempt_at",
          "kind": "t",
          "nullable": true,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "organization.units": {
      "label": "واحدها",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "organization.centers": {
      "label": "مراکز",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "organization.buildings": {
      "label": "ساختمان‌ها",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "organization.classrooms": {
      "label": "کلاس‌ها",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.edu_groups": {
      "label": "گروه‌های آموزشی",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.terms": {
      "label": "ترم‌ها",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "TName",
          "column": "TName",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.education_defs": {
      "label": "تعاریف تحصیلات",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.grading_patterns": {
      "label": "الگوهای نمره‌دهی",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "GpTitle",
          "column": "GpTitle",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.job_defs": {
      "label": "تعاریف شغلی",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.acquaintance_defs": {
      "label": "نحوه آشنایی",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.employment_insurance": {
      "label": "استخدام و بیمه",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "DictName",
          "column": "DictName",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.books_list": {
      "label": "فهرست کتاب‌ها",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "FaName",
          "column": "FaName",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.certificate_types": {
      "label": "انواع گواهینامه",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "catalog.objection_defs": {
      "label": "انواع اعتراض",
      "mode": "dedicated",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "u",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Name",
          "column": "Name",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    },
    "audit.events": {
      "label": "سوابق ممیزی",
      "mode": "read",
      "fields": [
        {
          "name": "Id",
          "column": "Id",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Actor",
          "column": "Actor",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EntityType",
          "column": "EntityType",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "EntityId",
          "column": "EntityId",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "Operation",
          "column": "Operation",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "OccurredAtUtc",
          "column": "OccurredAtUtc",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        },
        {
          "name": "RequestId",
          "column": "RequestId",
          "kind": "s200",
          "nullable": false,
          "ref": null,
          "write": false
        }
      ],
      "guard": null
    }
  }
}
