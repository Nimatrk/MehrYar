export interface ActionField { name:string; label:string; type:string; lookup?:string }
export interface ServiceAction { key:string; title:string; fields:ActionField[] }
export const serviceActions: Record<string,ServiceAction[]> = {
  "instructors": [
    {
      "key": "create",
      "title": "ثبت پرونده پایه مدرس",
      "fields": [
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        },
        {
          "name": "major",
          "label": "رشته",
          "type": "text"
        },
        {
          "name": "university",
          "label": "دانشگاه",
          "type": "text"
        },
        {
          "name": "skills",
          "label": "مهارت‌ها",
          "type": "text"
        }
      ]
    },
    {
      "key": "qualification",
      "title": "ثبت مدرک مدرس",
      "fields": [
        {
          "name": "instructor",
          "label": "مدرس",
          "type": "ref",
          "lookup": "instructors"
        },
        {
          "name": "title",
          "label": "عنوان مدرک",
          "type": "text"
        },
        {
          "name": "issuer",
          "label": "صادرکننده",
          "type": "text"
        },
        {
          "name": "issued",
          "label": "تاریخ میلادی",
          "type": "date"
        }
      ]
    },
    {
      "key": "person",
      "title": "ثبت هویت پایه مدرس",
      "fields": [
        {
          "name": "name",
          "label": "نام و نام خانوادگی",
          "type": "text"
        }
      ]
    }
  ],
  "learners": [
    {
      "key": "person",
      "title": "ثبت هویت پایه شخص",
      "fields": [
        {
          "name": "name",
          "label": "نام و نام خانوادگی",
          "type": "text"
        }
      ]
    },
    {
      "key": "create",
      "title": "ثبت پرونده پایه فراگیر",
      "fields": [
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        }
      ]
    },
    {
      "key": "student",
      "title": "ثبت پرونده دانشجویی",
      "fields": [
        {
          "name": "learner",
          "label": "فراگیر",
          "type": "ref",
          "lookup": "learners"
        },
        {
          "name": "university",
          "label": "دانشگاه",
          "type": "text"
        },
        {
          "name": "major",
          "label": "رشته",
          "type": "text"
        }
      ]
    }
  ],
  "applicant_approval": [
    {
      "key": "submit",
      "title": "ثبت درخواست تدریس",
      "fields": [
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        },
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "note",
          "label": "توضیحات",
          "type": "text"
        }
      ]
    },
    {
      "key": "decide",
      "title": "تصمیم درباره درخواست",
      "fields": [
        {
          "name": "application",
          "label": "درخواست",
          "type": "ref",
          "lookup": "applications"
        },
        {
          "name": "decision",
          "label": "تصمیم",
          "type": "select",
          "lookup": "approved,rejected"
        },
        {
          "name": "note",
          "label": "علت تصمیم",
          "type": "text"
        }
      ]
    }
  ],
  "placement_examiners": [
    {
      "key": "assign",
      "title": "تخصیص تعیین‌کننده سطح",
      "fields": [
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        },
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "specialty",
          "label": "تخصص",
          "type": "text"
        },
        {
          "name": "from",
          "label": "شروع (میلادی)",
          "type": "date"
        },
        {
          "name": "until",
          "label": "پایان (میلادی)",
          "type": "date"
        }
      ]
    }
  ],
  "instructor_availability": [
    {
      "key": "create",
      "title": "ثبت بازه آزاد",
      "fields": [
        {
          "name": "instructor",
          "label": "مدرس",
          "type": "ref",
          "lookup": "instructors"
        },
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "start",
          "label": "شروع UTC",
          "type": "utc"
        },
        {
          "name": "end",
          "label": "پایان UTC",
          "type": "utc"
        }
      ]
    }
  ],
  "system_users": [
    {
      "key": "pending",
      "title": "ثبت هویت خارجی در انتظار فعال‌سازی",
      "fields": [
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        },
        {
          "name": "issuer",
          "label": "صادرکننده هویت",
          "type": "text"
        },
        {
          "name": "subject",
          "label": "شناسه خارجی",
          "type": "text"
        }
      ]
    }
  ],
  "account_control": [
    {
      "key": "suspend",
      "title": "تعلیق حساب خارجی و ابطال نشست‌های ثبت‌شده",
      "fields": [
        {
          "name": "account",
          "label": "حساب",
          "type": "ref",
          "lookup": "accounts"
        },
        {
          "name": "reason",
          "label": "علت",
          "type": "text"
        }
      ]
    }
  ],
  "access_levels": [
    {
      "key": "role",
      "title": "تعریف نقش (بدون اعطای دسترسی)",
      "fields": [
        {
          "name": "code",
          "label": "کد نقش",
          "type": "text"
        },
        {
          "name": "name",
          "label": "نام نقش",
          "type": "text"
        },
        {
          "name": "description",
          "label": "توضیح",
          "type": "text"
        }
      ]
    }
  ],
  "learner_restrictions": [
    {
      "key": "category",
      "title": "تعریف دسته علت",
      "fields": [
        {
          "name": "code",
          "label": "کد",
          "type": "text"
        },
        {
          "name": "name",
          "label": "نام علت",
          "type": "text"
        }
      ]
    },
    {
      "key": "request",
      "title": "درخواست محدودیت (بدون اعمال)",
      "fields": [
        {
          "name": "learner",
          "label": "فراگیر",
          "type": "ref",
          "lookup": "learners"
        },
        {
          "name": "category",
          "label": "دسته علت",
          "type": "ref",
          "lookup": "restriction_categories"
        },
        {
          "name": "reason",
          "label": "علت",
          "type": "text"
        },
        {
          "name": "start",
          "label": "شروع UTC",
          "type": "utc"
        },
        {
          "name": "end",
          "label": "پایان UTC",
          "type": "utc"
        }
      ]
    }
  ],
  "edu_calendar": [
    {
      "key": "definition",
      "title": "تعریف درس",
      "fields": [
        {
          "name": "group",
          "label": "گروه آموزشی",
          "type": "ref",
          "lookup": "groups"
        },
        {
          "name": "code",
          "label": "کد درس",
          "type": "text"
        },
        {
          "name": "title",
          "label": "عنوان درس",
          "type": "text"
        }
      ]
    },
    {
      "key": "course",
      "title": "ایجاد درس در ترم",
      "fields": [
        {
          "name": "definition",
          "label": "تعریف درس",
          "type": "ref",
          "lookup": "definitions"
        },
        {
          "name": "term",
          "label": "ترم",
          "type": "ref",
          "lookup": "terms"
        },
        {
          "name": "code",
          "label": "کد ارائه",
          "type": "text"
        },
        {
          "name": "capacity",
          "label": "ظرفیت",
          "type": "integer"
        }
      ]
    },
    {
      "key": "assign",
      "title": "تخصیص مدرس به درس",
      "fields": [
        {
          "name": "course",
          "label": "درس",
          "type": "ref",
          "lookup": "courses"
        },
        {
          "name": "instructor",
          "label": "مدرس",
          "type": "ref",
          "lookup": "instructors"
        }
      ]
    },
    {
      "key": "session",
      "title": "ثبت جلسه منفرد با کنترل تعارض",
      "fields": [
        {
          "name": "course",
          "label": "درس",
          "type": "ref",
          "lookup": "courses"
        },
        {
          "name": "instructor",
          "label": "مدرس",
          "type": "ref",
          "lookup": "instructors"
        },
        {
          "name": "classroom",
          "label": "کلاس",
          "type": "ref",
          "lookup": "classrooms"
        },
        {
          "name": "start",
          "label": "شروع UTC",
          "type": "utc"
        },
        {
          "name": "end",
          "label": "پایان UTC",
          "type": "utc"
        }
      ]
    }
  ],
  "eval_forms": [
    {
      "key": "form",
      "title": "ساخت فرم و نسخه پیش‌نویس",
      "fields": [
        {
          "name": "code",
          "label": "کد فرم",
          "type": "text"
        },
        {
          "name": "name",
          "label": "نام فرم",
          "type": "text"
        },
        {
          "name": "type",
          "label": "نوع",
          "type": "select",
          "lookup": "instructor,learner,placement"
        },
        {
          "name": "max",
          "label": "حداکثر امتیاز",
          "type": "decimal"
        },
        {
          "name": "pass",
          "label": "حد قبولی",
          "type": "decimal"
        }
      ]
    },
    {
      "key": "question",
      "title": "افزودن سؤال عددی به نسخه پیش‌نویس",
      "fields": [
        {
          "name": "version",
          "label": "نسخه فرم",
          "type": "ref",
          "lookup": "form_versions"
        },
        {
          "name": "prompt",
          "label": "متن سؤال",
          "type": "text"
        },
        {
          "name": "weight",
          "label": "بارم",
          "type": "decimal"
        }
      ]
    },
    {
      "key": "publish",
      "title": "انتشار نسخه با کنترل مجموع بارم",
      "fields": [
        {
          "name": "version",
          "label": "نسخه فرم",
          "type": "ref",
          "lookup": "form_versions"
        }
      ]
    },
    {
      "key": "version",
      "title": "ایجاد نسخه جدید فرم",
      "fields": [
        {
          "name": "form",
          "label": "فرم",
          "type": "ref",
          "lookup": "forms"
        },
        {
          "name": "max",
          "label": "حداکثر امتیاز",
          "type": "decimal"
        },
        {
          "name": "pass",
          "label": "حد قبولی",
          "type": "decimal"
        }
      ]
    }
  ],
  "instructor_eval_assign": [
    {
      "key": "assign",
      "title": "تخصیص فرم منتشرشده",
      "fields": [
        {
          "name": "version",
          "label": "نسخه فرم",
          "type": "ref",
          "lookup": "form_versions"
        },
        {
          "name": "course",
          "label": "درس",
          "type": "ref",
          "lookup": "courses"
        },
        {
          "name": "instructor",
          "label": "مدرس",
          "type": "ref",
          "lookup": "instructors"
        },
        {
          "name": "start",
          "label": "شروع UTC",
          "type": "utc"
        },
        {
          "name": "end",
          "label": "پایان UTC",
          "type": "utc"
        }
      ]
    }
  ],
  "course_survey": [
    {
      "key": "assign",
      "title": "تخصیص نظرسنجی منتشرشده",
      "fields": [
        {
          "name": "version",
          "label": "نسخه فرم",
          "type": "ref",
          "lookup": "form_versions"
        },
        {
          "name": "course",
          "label": "درس",
          "type": "ref",
          "lookup": "courses"
        },
        {
          "name": "start",
          "label": "شروع UTC",
          "type": "utc"
        },
        {
          "name": "end",
          "label": "پایان UTC",
          "type": "utc"
        }
      ]
    }
  ],
  "discount_types": [
    {
      "key": "create",
      "title": "تعریف سیاست تخفیف",
      "fields": [
        {
          "name": "code",
          "label": "کد تخفیف",
          "type": "text"
        },
        {
          "name": "name",
          "label": "نام تخفیف",
          "type": "text"
        },
        {
          "name": "type",
          "label": "نوع",
          "type": "select",
          "lookup": "percent,fixed"
        },
        {
          "name": "value",
          "label": "مقدار عمومی",
          "type": "decimal"
        },
        {
          "name": "special",
          "label": "مقدار تخصصی",
          "type": "decimal"
        },
        {
          "name": "stack",
          "label": "ترکیب",
          "type": "select",
          "lookup": "no,yes"
        },
        {
          "name": "limit",
          "label": "سقف کل (صفر = نامحدود)",
          "type": "integer"
        },
        {
          "name": "perPerson",
          "label": "سقف هر نفر (صفر = نامحدود)",
          "type": "integer"
        },
        {
          "name": "start",
          "label": "شروع UTC (اختیاری)",
          "type": "utcOptional"
        },
        {
          "name": "end",
          "label": "پایان UTC (اختیاری)",
          "type": "utcOptional"
        }
      ]
    }
  ],
  "discount_assign": [
    {
      "key": "assign",
      "title": "تخصیص فردی تخفیف",
      "fields": [
        {
          "name": "version",
          "label": "نسخه تخفیف",
          "type": "ref",
          "lookup": "discount_versions"
        },
        {
          "name": "learner",
          "label": "فراگیر",
          "type": "ref",
          "lookup": "learners"
        }
      ]
    },
    {
      "key": "revoke",
      "title": "لغو تخصیص",
      "fields": [
        {
          "name": "assignment",
          "label": "تخصیص",
          "type": "ref",
          "lookup": "discount_assignments"
        }
      ]
    }
  ],
  "course_reg_link": [
    {
      "key": "draft",
      "title": "رزرو شناسه لینک (منتشر نشده)",
      "fields": [
        {
          "name": "course",
          "label": "درس",
          "type": "ref",
          "lookup": "courses"
        }
      ]
    }
  ],
  "term_schedule_link": [
    {
      "key": "draft",
      "title": "رزرو شناسه برنامه (منتشر نشده)",
      "fields": [
        {
          "name": "term",
          "label": "ترم",
          "type": "ref",
          "lookup": "terms"
        }
      ]
    }
  ],
  "center_vision": [
    {
      "key": "draft",
      "title": "ثبت هدف سالانه با تفکیک ۸ دسته",
      "fields": [
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "year",
          "label": "سال شمسی",
          "type": "integer"
        },
        {
          "name": "name",
          "label": "نام هدف",
          "type": "text"
        },
        {
          "name": "growth",
          "label": "رشد فراگیر (%)",
          "type": "decimal"
        },
        {
          "name": "income",
          "label": "رشد درآمد (%)",
          "type": "decimal"
        },
        {
          "name": "count000",
          "label": "عمومی / آزاد / حضوری",
          "type": "integer"
        },
        {
          "name": "count001",
          "label": "عمومی / آزاد / مجازی",
          "type": "integer"
        },
        {
          "name": "count010",
          "label": "عمومی / قراردادی / حضوری",
          "type": "integer"
        },
        {
          "name": "count011",
          "label": "عمومی / قراردادی / مجازی",
          "type": "integer"
        },
        {
          "name": "count100",
          "label": "تخصصی / آزاد / حضوری",
          "type": "integer"
        },
        {
          "name": "count101",
          "label": "تخصصی / آزاد / مجازی",
          "type": "integer"
        },
        {
          "name": "count110",
          "label": "تخصصی / قراردادی / حضوری",
          "type": "integer"
        },
        {
          "name": "count111",
          "label": "تخصصی / قراردادی / مجازی",
          "type": "integer"
        }
      ]
    }
  ],
  "book_requests": [
    {
      "key": "submit",
      "title": "ثبت درخواست تک‌قلم کتاب",
      "fields": [
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "book",
          "label": "کتاب",
          "type": "ref",
          "lookup": "books"
        },
        {
          "name": "qty",
          "label": "تعداد",
          "type": "integer"
        },
        {
          "name": "note",
          "label": "توضیح",
          "type": "text"
        }
      ]
    },
    {
      "key": "decide",
      "title": "تصمیم درخواست کتاب",
      "fields": [
        {
          "name": "request",
          "label": "درخواست",
          "type": "ref",
          "lookup": "requests"
        },
        {
          "name": "decision",
          "label": "تصمیم",
          "type": "select",
          "lookup": "approved,rejected"
        },
        {
          "name": "reason",
          "label": "علت",
          "type": "text"
        }
      ]
    }
  ],
  "book_allocation": [
    {
      "key": "post",
      "title": "ثبت تخصیص تأییدشده و افزایش موجودی",
      "fields": [
        {
          "name": "request",
          "label": "درخواست تأییدشده",
          "type": "ref",
          "lookup": "requests"
        }
      ]
    }
  ],
  "book_sales": [
    {
      "key": "quote",
      "title": "ثبت سفارش پرداخت‌نشده (بدون کسر موجودی)",
      "fields": [
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "book",
          "label": "کتاب",
          "type": "ref",
          "lookup": "books"
        },
        {
          "name": "person",
          "label": "شخص",
          "type": "ref",
          "lookup": "persons"
        },
        {
          "name": "qty",
          "label": "تعداد",
          "type": "integer"
        }
      ]
    }
  ],
  "sales_management": [
    {
      "key": "cancel",
      "title": "لغو سفارش پرداخت‌نشده بدون تراکنش",
      "fields": [
        {
          "name": "sale",
          "label": "سفارش",
          "type": "ref",
          "lookup": "sales"
        }
      ]
    }
  ],
  "bank_accounts": [
    {
      "key": "register",
      "title": "ثبت رمزنگاری‌شده حساب (در انتظار تأیید بانک)",
      "fields": [
        {
          "name": "center",
          "label": "مرکز",
          "type": "ref",
          "lookup": "centers"
        },
        {
          "name": "iban",
          "label": "شماره شبا",
          "type": "secret"
        },
        {
          "name": "type",
          "label": "نوع حساب",
          "type": "text"
        },
        {
          "name": "usage",
          "label": "کاربرد",
          "type": "select",
          "lookup": "pos,gateway,both"
        },
        {
          "name": "bank",
          "label": "نام بانک اعلام‌شده",
          "type": "text"
        },
        {
          "name": "branch",
          "label": "شعبه",
          "type": "text"
        }
      ]
    },
    {
      "key": "terminal",
      "title": "ثبت پایانه غیرفعال (بدون اتصال به ارائه‌دهنده)",
      "fields": [
        {
          "name": "account",
          "label": "حساب",
          "type": "ref",
          "lookup": "bank_accounts"
        },
        {
          "name": "provider",
          "label": "ارائه‌دهنده",
          "type": "text"
        },
        {
          "name": "code",
          "label": "کد ترمینال",
          "type": "text"
        }
      ]
    }
  ]
}
