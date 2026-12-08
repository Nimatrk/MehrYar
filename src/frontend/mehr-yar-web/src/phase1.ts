import type { PhaseData } from './domain'

export const phase1: PhaseData = {
  "groups": [
    {
      "id": "g1",
      "title": "ساختار سازمانی و فضاها",
      "items": [
        {
          "id": "units",
          "title": "واحدها"
        },
        {
          "id": "centers",
          "title": "مراکز"
        },
        {
          "id": "buildings",
          "title": "ساختمان‌ها"
        },
        {
          "id": "classrooms",
          "title": "کلاس‌ها و تجهیزات"
        }
      ]
    },
    {
      "id": "g2",
      "title": "تنظیمات مالی پایه",
      "items": [
        {
          "id": "bank_accounts",
          "title": "حساب‌های بانکی مراکز"
        }
      ]
    },
    {
      "id": "g3",
      "title": "تعاریف آموزشی",
      "items": [
        {
          "id": "edu_groups",
          "title": "گروه‌های آموزشی"
        },
        {
          "id": "terms",
          "title": "ترم‌ها"
        },
        {
          "id": "education_defs",
          "title": "تحصیلات (مقطع، رشته، گرایش)"
        },
        {
          "id": "grading_patterns",
          "title": "الگوهای نمره‌دهی"
        },
        {
          "id": "edu_calendar",
          "title": "تقویم آموزشی"
        }
      ]
    },
    {
      "id": "g4",
      "title": "واژه‌نامه‌های مشترک",
      "items": [
        {
          "id": "job_defs",
          "title": "تعاریف شغلی (شغل، وضعیت شغلی، دستگاه، محل اشتغال)"
        },
        {
          "id": "acquaintance_defs",
          "title": "نحوه آشنایی و آشنایی با کامپیوتر"
        },
        {
          "id": "employment_insurance",
          "title": "تعاریف استخدام و بیمه"
        },
        {
          "id": "certificate_types",
          "title": "انواع گواهینامه"
        },
        {
          "id": "objection_defs",
          "title": "انواع و نتایج اعتراض"
        }
      ]
    },
    {
      "id": "g5",
      "title": "اشخاص و پرونده‌ها",
      "items": [
        {
          "id": "instructors",
          "title": "مدرسان"
        },
        {
          "id": "applicant_approval",
          "title": "تأیید متقاضیان تدریس"
        },
        {
          "id": "placement_examiners",
          "title": "تعیین‌کنندگان سطح مراکز"
        },
        {
          "id": "instructor_availability",
          "title": "زمان‌های آزاد مدرس"
        },
        {
          "id": "system_users",
          "title": "کاربران سامانه"
        },
        {
          "id": "learners",
          "title": "فراگیران"
        },
        {
          "id": "account_control",
          "title": "کنترل حساب و دسترسی"
        },
        {
          "id": "access_levels",
          "title": "سطوح دسترسی و تخصیص"
        },
        {
          "id": "learner_restrictions",
          "title": "فهرست محدودیت فراگیران"
        }
      ]
    },
    {
      "id": "g6",
      "title": "ارزیابی و نظرسنجی",
      "items": [
        {
          "id": "eval_forms",
          "title": "فرم‌های ارزیابی"
        },
        {
          "id": "instructor_eval_assign",
          "title": "تخصیص ارزیابی مدرس"
        },
        {
          "id": "course_survey",
          "title": "نظرسنجی درس از فراگیران"
        }
      ]
    },
    {
      "id": "g7",
      "title": "تخفیف‌ها",
      "items": [
        {
          "id": "discount_types",
          "title": "تعریف انواع تخفیف"
        },
        {
          "id": "discount_assign",
          "title": "تخصیص تخفیف"
        }
      ]
    },
    {
      "id": "g8",
      "title": "برنامه‌ریزی و جذب",
      "items": [
        {
          "id": "course_reg_link",
          "title": "لینک ثبت‌نام درس"
        },
        {
          "id": "term_schedule_link",
          "title": "لینک برنامه اعلام‌شده ترم"
        },
        {
          "id": "center_vision",
          "title": "چشم‌انداز مراکز"
        }
      ]
    },
    {
      "id": "g9",
      "title": "کتاب و موجودی",
      "items": [
        {
          "id": "books_list",
          "title": "فهرست کتاب‌ها"
        },
        {
          "id": "book_allocation",
          "title": "تخصیص کتاب به مرکز"
        },
        {
          "id": "book_sales",
          "title": "فروش کتاب"
        },
        {
          "id": "sales_management",
          "title": "مدیریت فروش"
        },
        {
          "id": "sales_report",
          "title": "گزارش فروش"
        },
        {
          "id": "inventory_report",
          "title": "گزارش موجودی"
        },
        {
          "id": "book_requests",
          "title": "درخواست کتاب"
        }
      ]
    }
  ],
  "pages": {
    "units": {
      "addLabel": "افزودن واحد جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "نام واحد",
        "رئیس واحد",
        "تلفن",
        "شناسه اقتصادی",
        "وضعیت"
      ],
      "fields": [
        {
          "name": "name",
          "label": "نام واحد",
          "type": "text",
          "required": true
        },
        {
          "name": "headName",
          "label": "نام رئیس واحد",
          "type": "text",
          "required": true
        },
        {
          "name": "economicId",
          "label": "شناسه اقتصادی",
          "type": "text",
          "required": true
        },
        {
          "name": "phone",
          "label": "تلفن",
          "type": "text",
          "required": true
        },
        {
          "name": "fax",
          "label": "فکس",
          "type": "text",
          "required": false
        },
        {
          "name": "postalCode",
          "label": "کدپستی (۱۰ رقم)",
          "type": "text",
          "required": false
        },
        {
          "name": "email",
          "label": "ایمیل",
          "type": "email",
          "required": false
        },
        {
          "name": "website",
          "label": "وب‌سایت",
          "type": "url",
          "required": false
        },
        {
          "name": "socialLinks",
          "label": "شبکه‌های اجتماعی",
          "type": "text",
          "required": false
        },
        {
          "name": "address",
          "label": "نشانی",
          "type": "textarea",
          "required": false,
          "full": true
        }
      ],
      "sensitive": false,
      "mode": "real",
      "route": "organizational-units"
    },
    "centers": {
      "addLabel": "افزودن مرکز جدید",
      "filters": [
        "unit",
        "status"
      ],
      "columns": [
        "نام مرکز",
        "واحد والد",
        "مدیر فعلی",
        "تلفن مدیر",
        "وضعیت"
      ],
      "fields": [
        {
          "name": "unitId",
          "label": "واحد والد",
          "type": "parent",
          "required": true
        },
        {
          "name": "name",
          "label": "نام مرکز",
          "type": "text",
          "required": true
        },
        {
          "name": "managerName",
          "label": "مدیر فعلی",
          "type": "text",
          "required": true
        },
        {
          "name": "managerPhone",
          "label": "تلفن مدیر",
          "type": "text",
          "required": true
        },
        {
          "name": "phone",
          "label": "تلفن‌های مرکز",
          "type": "text",
          "required": true
        },
        {
          "name": "fax",
          "label": "فکس",
          "type": "text",
          "required": false
        },
        {
          "name": "email",
          "label": "ایمیل",
          "type": "email",
          "required": false
        },
        {
          "name": "socialLinks",
          "label": "شبکه‌های اجتماعی",
          "type": "text",
          "required": false
        },
        {
          "name": "address",
          "label": "نشانی",
          "type": "textarea",
          "required": false,
          "full": true
        }
      ],
      "sensitive": false,
      "mode": "real",
      "route": "centers"
    },
    "buildings": {
      "addLabel": "افزودن ساختمان جدید",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام ساختمان",
        "مرکز",
        "نوع مالکیت",
        "پلاک / کدپستی",
        "وضعیت"
      ],
      "sensitive": false,
      "fields": [
        {
          "name": "centerId",
          "label": "مرکز والد",
          "type": "parent",
          "required": true
        },
        {
          "name": "name",
          "label": "نام ساختمان",
          "type": "text",
          "required": true
        },
        {
          "name": "ownership",
          "label": "نوع مالکیت",
          "type": "select",
          "required": true,
          "options": [
            "Owned",
            "Leased",
            "Provided"
          ]
        },
        {
          "name": "ownershipNotes",
          "label": "شرایط در اختیار بودن",
          "type": "textarea",
          "required": true,
          "when": {
            "field": "ownership",
            "values": [
              "Provided"
            ]
          }
        },
        {
          "name": "phone",
          "label": "تلفن",
          "type": "text",
          "required": false
        },
        {
          "name": "fax",
          "label": "فکس",
          "type": "text",
          "required": false
        },
        {
          "name": "postalCode",
          "label": "کدپستی",
          "type": "text",
          "required": false
        },
        {
          "name": "streetNumber",
          "label": "پلاک",
          "type": "text",
          "required": false
        },
        {
          "name": "mapCoordinates",
          "label": "مختصات نقشه (ورود دستی)",
          "type": "text",
          "required": false
        },
        {
          "name": "address",
          "label": "نشانی",
          "type": "textarea",
          "required": false,
          "full": true
        }
      ],
      "mode": "real",
      "route": "buildings"
    },
    "classrooms": {
      "addLabel": "افزودن کلاس جدید",
      "filters": [
        "unit",
        "center",
        "building",
        "status"
      ],
      "columns": [
        "نام کلاس",
        "ساختمان",
        "نوع کلاس",
        "ظرفیت / طبقه",
        "تجهیزات شاخص",
        "وضعیت"
      ],
      "sensitive": false,
      "fields": [
        {
          "name": "buildingId",
          "label": "ساختمان والد",
          "type": "parent",
          "required": true
        },
        {
          "name": "name",
          "label": "نام کلاس",
          "type": "text",
          "required": true
        },
        {
          "name": "classroomType",
          "label": "نوع کلاس",
          "type": "select",
          "required": true,
          "options": [
            "Theory",
            "Practical",
            "Mixed",
            "ComputerLab",
            "Workshop",
            "Laboratory"
          ]
        },
        {
          "name": "floor",
          "label": "طبقه (صفر=همکف، منفی=زیرزمین)",
          "type": "number",
          "required": true,
          "min": -30,
          "max": 100
        },
        {
          "name": "capacity",
          "label": "ظرفیت استاندارد",
          "type": "number",
          "required": true,
          "min": 1,
          "max": 10000
        },
        {
          "name": "extraSeats",
          "label": "ظرفیت صندلی اضافه",
          "type": "number",
          "required": false,
          "min": 0
        },
        {
          "name": "boardType",
          "label": "نوع تخته",
          "type": "select",
          "required": false,
          "options": [
            "وایت‌برد ساده",
            "وایت‌برد شیشه‌ای",
            "مانیتور لمسی",
            "تخته‌سیاه"
          ]
        },
        {
          "name": "boardSize",
          "label": "ابعاد تخته",
          "type": "text",
          "required": false
        },
        {
          "name": "projector",
          "label": "ویدئوپروژکتور / مشخصات",
          "type": "text",
          "required": false
        },
        {
          "name": "cooling",
          "label": "سرمایش",
          "type": "select",
          "required": false,
          "options": [
            "کولر گازی",
            "کولر آبی",
            "فن‌کویل",
            "پنکه",
            "ندارد"
          ]
        },
        {
          "name": "heating",
          "label": "گرمایش",
          "type": "select",
          "required": false,
          "options": [
            "شوفاژ",
            "کولر گازی",
            "فن‌کویل",
            "بخاری",
            "ندارد"
          ]
        },
        {
          "name": "tvCount",
          "label": "تعداد تلویزیون",
          "type": "number",
          "required": false,
          "min": 0
        },
        {
          "name": "tvInches",
          "label": "ابعاد تلویزیون (اینچ)",
          "type": "number",
          "required": false,
          "min": 0,
          "positive": "tvCount"
        },
        {
          "name": "computerCount",
          "label": "تعداد رایانه",
          "type": "number",
          "required": false,
          "min": 0
        },
        {
          "name": "computerSpecs",
          "label": "مشخصات رایانه",
          "type": "text",
          "required": false,
          "positive": "computerCount"
        },
        {
          "name": "conferenceCapacity",
          "label": "ظرفیت همایش",
          "type": "number",
          "required": false,
          "min": 0
        },
        {
          "name": "availabilityNotes",
          "label": "بازه زمانی استفاده",
          "type": "textarea",
          "required": false
        },
        {
          "name": "equipmentNotes",
          "label": "سایر تجهیزات",
          "type": "textarea",
          "required": false
        }
      ],
      "mode": "real",
      "route": "classrooms"
    },
    "edu_groups": {
      "addLabel": "افزودن گروه آموزشی",
      "filters": [
        "status"
      ],
      "columns": [
        "کد گروه (دستی)",
        "نام گروه آموزشی",
        "وضعیت همگام‌سازی LMS",
        "وضعیت"
      ],
      "fields": [
        {
          "name": "code",
          "label": "کد گروه آموزشی (دستی و یکتا)",
          "required": true,
          "type": "text"
        },
        {
          "name": "name",
          "label": "نام گروه آموزشی",
          "required": true,
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "terms": {
      "addLabel": "افزودن ترم جدید",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "کد ۵ رقمی (سیستمی)",
        "مرکز",
        "سال / فصل",
        "عنوان ترم",
        "نمایش در پنل فراگیر",
        "وضعیت"
      ],
      "sensitive": false,
      "fields": [
        {
          "name": "tCenter",
          "label": "مرکز",
          "type": "select",
          "required": true,
          "options": []
        },
        {
          "name": "tYear",
          "label": "سال (پیش‌فرض سال جاری)",
          "type": "text",
          "required": true
        },
        {
          "name": "tSeason",
          "label": "فصل",
          "type": "select",
          "required": true,
          "options": [
            "بهار",
            "تابستان",
            "پاییز",
            "زمستان"
          ]
        },
        {
          "name": "tName",
          "label": "نام / نوع ترم",
          "type": "text",
          "required": true
        },
        {
          "name": "tLock",
          "label": "وضعیت قفل ترم",
          "type": "select",
          "required": false,
          "options": [
            "باز",
            "قفل‌شده (ویرایش فقط با سوپرادمین)"
          ]
        },
        {
          "name": "visible",
          "label": "نمایش در پنل فراگیر",
          "type": "checkbox",
          "required": false
        },
        {
          "name": "hidden",
          "label": "مخفی از سایر بخش‌ها",
          "type": "checkbox",
          "required": false
        }
      ],
      "mode": "catalog"
    },
    "education_defs": {
      "addLabel": "افزودن مورد تحصیلی",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان",
        "توضیح کاربرد",
        "وضعیت"
      ],
      "subTabs": [
        "مقطع تحصیلی",
        "رشته تحصیلی",
        "گرایش"
      ],
      "fields": [
        {
          "name": "name",
          "label": "عنوان مورد (در تب فعال)",
          "required": true,
          "type": "text"
        },
        {
          "name": "desc",
          "label": "توضیح کوتاه",
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "grading_patterns": {
      "addLabel": "افزودن الگوی نمره‌دهی",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان الگو",
        "روش محاسبه",
        "حداکثر / قبولی",
        "تعداد ورودی",
        "وضعیت"
      ],
      "sensitive": false,
      "fields": [
        {
          "name": "gpTitle",
          "label": "عنوان الگوی نمره‌دهی",
          "type": "text",
          "required": true
        },
        {
          "name": "gpMax",
          "label": "حداکثر نمره",
          "type": "number",
          "required": true,
          "min": 0
        },
        {
          "name": "gpPass",
          "label": "حداقل نمره قبولی",
          "type": "number",
          "required": true,
          "min": 0
        },
        {
          "name": "method",
          "label": "روش محاسبه",
          "type": "select",
          "required": true,
          "options": [
            "فقط پایان‌ترم",
            "میانگین چند ورودی"
          ]
        },
        {
          "name": "inputs",
          "label": "عناوین ورودی‌ها (هر خط یک عنوان، حداکثر ۱۰)",
          "type": "textarea",
          "required": true,
          "when": {
            "field": "method",
            "values": [
              "میانگین چند ورودی"
            ]
          }
        }
      ],
      "mode": "catalog"
    },
    "job_defs": {
      "addLabel": "افزودن تعریف شغلی",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان",
        "دسته‌بندی واژه‌نامه",
        "وضعیت"
      ],
      "subTabs": [
        "شغل",
        "وضعیت شغلی",
        "دستگاه محل اشتغال",
        "محل اشتغال"
      ],
      "fields": [
        {
          "name": "name",
          "label": "عنوان تعریف شغلی",
          "required": true,
          "type": "text"
        },
        {
          "name": "desc",
          "label": "توضیحات",
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "acquaintance_defs": {
      "addLabel": "افزودن گزینه جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان",
        "نوع واژه‌نامه",
        "وضعیت"
      ],
      "subTabs": [
        "نحوه آشنایی",
        "آشنایی با کامپیوتر"
      ],
      "fields": [
        {
          "name": "name",
          "label": "عنوان",
          "required": true,
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "employment_insurance": {
      "addLabel": "افزودن مورد جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان / سال مؤثر",
        "جزئیات / نرخ محاسبه‌شده",
        "وضعیت"
      ],
      "subTabs": [
        "نوع استخدام",
        "نوع قرارداد",
        "وضعیت کارمند",
        "رتبه علمی",
        "نحوه همکاری",
        "وضعیت بیمه",
        "سازمان بیمه"
      ],
      "sensitive": false,
      "fields": [
        {
          "name": "dictName",
          "label": "عنوان",
          "type": "text",
          "required": true,
          "exceptTab": "نرخ سالانه حقوق و مالیات"
        },
        {
          "name": "dictDesc",
          "label": "توضیحات",
          "type": "text",
          "required": false,
          "exceptTab": "نرخ سالانه حقوق و مالیات"
        }
      ],
      "mode": "catalog"
    },
    "certificate_types": {
      "addLabel": "افزودن نوع گواهینامه",
      "filters": [
        "status"
      ],
      "columns": [
        "نام نوع گواهینامه",
        "کد مرجع",
        "وضعیت"
      ],
      "fields": [
        {
          "name": "name",
          "label": "نام نوع گواهینامه",
          "required": true,
          "type": "text"
        },
        {
          "name": "code",
          "label": "کد مرجع",
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "objection_defs": {
      "addLabel": "افزودن مورد اعتراض",
      "filters": [
        "status"
      ],
      "columns": [
        "عنوان",
        "بخش",
        "وضعیت"
      ],
      "subTabs": [
        "نوع اعتراض",
        "نتیجه اعتراض"
      ],
      "fields": [
        {
          "name": "name",
          "label": "عنوان",
          "required": true,
          "type": "text"
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "books_list": {
      "addLabel": "افزودن کتاب جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "کد کتاب",
        "نام فارسی / انگلیسی",
        "گروه آموزشی",
        "نوع",
        "قیمت خرید / فروش (ریال)",
        "وضعیت"
      ],
      "fields": [
        {
          "name": "code",
          "label": "کد دستی کتاب (یکتا)",
          "required": true,
          "type": "text"
        },
        {
          "name": "group",
          "label": "گروه آموزشی",
          "type": "select",
          "options": []
        },
        {
          "name": "faName",
          "label": "نام فارسی کتاب",
          "required": true,
          "type": "text"
        },
        {
          "name": "enName",
          "label": "نام انگلیسی کتاب",
          "type": "text"
        },
        {
          "name": "type",
          "label": "نوع کتاب",
          "type": "select",
          "options": [
            "تخصصی",
            "عمومی"
          ]
        },
        {
          "name": "buyPrice",
          "label": "قیمت خرید (ریال)",
          "type": "number",
          "required": true,
          "min": 0
        },
        {
          "name": "sellPrice",
          "label": "قیمت فروش (ریال)",
          "type": "number",
          "required": true,
          "min": 0
        }
      ],
      "sensitive": false,
      "mode": "catalog"
    },
    "bank_accounts": {
      "addLabel": "افزودن حساب بانکی",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "مرکز",
        "بانک / نوع حساب",
        "شماره شبا (ماسک)",
        "کاربرد",
        "پذیرنده / ترمینال",
        "وضعیت"
      ],
      "sensitive": true,
      "fields": [],
      "mode": "service"
    },
    "edu_calendar": {
      "addLabel": "برنامه‌ریزی جلسات تقویم",
      "filters": [
        "unit",
        "center",
        "term"
      ],
      "columns": [
        "درس",
        "مدرس",
        "روزهای هفته",
        "تعداد جلسات",
        "بازه تولیدشده (با رد تعطیلات)",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "instructors": {
      "addLabel": "افزودن پرونده مدرس (۶ تب)",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام و نام خانوادگی",
        "کد ملی",
        "گروه آموزشی",
        "مدرک تحصیلی",
        "وضعیت پرونده مالی",
        "وضعیت"
      ],
      "sensitive": true,
      "fields": [],
      "mode": "service"
    },
    "applicant_approval": {
      "addLabel": "تأیید گروهی انتخاب‌شده‌ها",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام متقاضی",
        "کد ملی",
        "مقطع / رشته",
        "درس پیشنهادی",
        "سابقه تدریس",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "placement_examiners": {
      "addLabel": "تخصیص تعیین‌کننده سطح",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "مرکز",
        "نام و نام خانوادگی",
        "کد ملی",
        "تخصص تعیین سطح",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "instructor_availability": {
      "addLabel": "ثبت بازه آزاد جدید",
      "filters": [
        "unit",
        "center"
      ],
      "columns": [
        "مدرس",
        "کد ملی",
        "ماه / سال",
        "روزهای آزاد",
        "ساعت‌های علامت‌خورده (۸ تا ۲۳)",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "system_users": {
      "addLabel": "افزودن کاربر سامانه",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام و نام خانوادگی",
        "کد ملی",
        "مراکز مجاز",
        "نقش اصلی",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "learners": {
      "addLabel": "افزودن فراگیر جدید",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام و نام خانوادگی",
        "کد ملی",
        "وضعیت دانشجویی",
        "نوع تخفیف",
        "وضعیت"
      ],
      "sensitive": true,
      "fields": [],
      "mode": "service"
    },
    "account_control": {
      "addLabel": "بازیابی دسترسی امن",
      "filters": [
        "status"
      ],
      "columns": [
        "کاربر",
        "کد ملی",
        "آخرین ورود",
        "وضعیت حساب",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "access_levels": {
      "addLabel": "تعریف سطح دسترسی جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "نام سطح دسترسی",
        "دامنه سازمانی",
        "تعداد مجوزها",
        "کاربران تخصیص‌یافته",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "learner_restrictions": {
      "addLabel": "ثبت محدودیت فراگیر",
      "filters": [
        "status"
      ],
      "columns": [
        "نام / عنوان",
        "کد ملی / کد",
        "علت محدودیت",
        "تاریخ و ثبت‌کننده",
        "وضعیت"
      ],
      "subTabs": [
        "افراد محدودشده",
        "دسته‌بندی علل محدودیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "eval_forms": {
      "addLabel": "ساخت فرم ارزیابی جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "نام فرم",
        "نوع فرم",
        "تعداد سؤالات",
        "حداکثر امتیاز / قبولی",
        "نسخه",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "instructor_eval_assign": {
      "addLabel": "تخصیص فرم ارزیابی به درس",
      "filters": [
        "unit",
        "center",
        "term",
        "status"
      ],
      "columns": [
        "فرم انتخاب‌شده",
        "مرکز / ترم",
        "درس",
        "مدرس",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "course_survey": {
      "addLabel": "تخصیص نظرسنجی به فراگیران درس",
      "filters": [
        "unit",
        "center",
        "term",
        "status"
      ],
      "columns": [
        "فرم نظرسنجی",
        "درس",
        "تعداد مخاطبان (فراگیران)",
        "پاسخ‌دهی شروع شده؟",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "discount_types": {
      "addLabel": "تعریف نوع تخفیف جدید",
      "filters": [
        "status"
      ],
      "columns": [
        "نام تخفیف",
        "نوع / مقدار (عمومی • تخصصی)",
        "قانون محدودیت",
        "قابلیت ترکیب",
        "وضعیت"
      ],
      "sensitive": false,
      "fields": [],
      "mode": "service"
    },
    "discount_assign": {
      "addLabel": "تخصیص فردی / گروهی (اکسل)",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "عنوان تخفیف",
        "هدف تخصیص",
        "کد تخفیف / کلمه دلخواه",
        "شرط زمانی",
        "تعداد مشمول",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "course_reg_link": {
      "addLabel": "تولید لینک ثبت‌نام درس",
      "filters": [
        "unit",
        "center",
        "term",
        "status"
      ],
      "columns": [
        "درس",
        "مرکز / ترم",
        "لینک کوتاه",
        "تعداد کلیک",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "term_schedule_link": {
      "addLabel": "تولید لینک برنامه ترم",
      "filters": [
        "unit",
        "center",
        "term",
        "status"
      ],
      "columns": [
        "مرکز",
        "ترم",
        "لینک برنامه اعلام‌شده",
        "تعداد کلیک",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "center_vision": {
      "addLabel": "ثبت چشم‌انداز جدید",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "نام چشم‌انداز",
        "مرکز / سال",
        "هدف کل فراگیر (۸ دسته)",
        "رشد هدف / تحقق فعلی",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "book_allocation": {
      "addLabel": "تخصیص کتاب به مرکز",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "مرکز دریافت‌کننده",
        "عنوان کتاب",
        "تعداد",
        "قیمت واحد / مجموع (ریال)",
        "تاریخ ارسال",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "book_sales": {
      "addLabel": "ثبت فاکتور فروش کتاب",
      "filters": [
        "unit",
        "center"
      ],
      "columns": [
        "شماره فاکتور",
        "مرکز برداشت (انبار)",
        "خریدار",
        "اقلام کتاب",
        "مبلغ نهایی (ریال)",
        "وضعیت"
      ],
      "sensitive": true,
      "fields": [],
      "mode": "service"
    },
    "sales_management": {
      "addLabel": "ثبت کتاب جدید برای خریدار",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "شماره فروش",
        "مرکز",
        "خریدار",
        "تاریخ",
        "مبلغ کل (ریال)",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "sales_report": {
      "addLabel": "خروجی گزارش فروش",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "خریدار",
        "کد ملی",
        "کتاب / تعداد",
        "مبلغ خرید / فروش",
        "شماره فیش و تاریخ",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": true,
      "mode": "service"
    },
    "inventory_report": {
      "addLabel": "چاپ گزارش موجودی",
      "filters": [
        "unit",
        "center"
      ],
      "columns": [
        "کد و عنوان کتاب",
        "مرکز",
        "موجود در انبار",
        "فروخته‌شده",
        "ارزش خرید / فروش (ریال)",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    },
    "book_requests": {
      "addLabel": "ثبت درخواست کتاب جدید",
      "filters": [
        "unit",
        "center",
        "status"
      ],
      "columns": [
        "شماره درخواست",
        "مرکز درخواست‌کننده",
        "عنوان کتاب",
        "تعداد درخواستی",
        "تاریخ ثبت",
        "وضعیت"
      ],
      "fields": [],
      "sensitive": false,
      "mode": "service"
    }
  }
}
