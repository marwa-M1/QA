# Validation and Responses

## 1. الهدف

تحديد معايير التحقق من صحة البيانات Validation وتوحيد الاستجابات Responses داخل الواجهة الخلفية API لنظام تقييم أداء الموظفين QA، لضمان صحة البيانات وسلامة العمليات وتسهيل التكامل مع واجهة Blazor.

## 2. التقنيات المستهدفة

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Data Annotations
- FluentValidation عند اعتماده في المشروع
- DTOs
- JSON
- Dependency Injection

## 3. المبادئ الأساسية

- التحقق من جميع البيانات المدخلة.
- تنفيذ التحقق داخل API حتى عند وجود تحقق داخل الواجهة الأمامية.
- الفصل بين التحقق من المدخلات وقواعد العمل.
- توحيد استجابات النجاح والفشل.
- استخدام رسائل واضحة باللغة العربية.
- استخدام رموز أخطاء ثابتة باللغة الإنجليزية.
- استخدام HTTP Status Codes المناسبة.
- منع حفظ البيانات غير الصالحة.
- المحافظة على سلامة العلاقات بين البيانات.
- عدم كشف المعلومات الحساسة.
- الالتزام بملف requirements.md وملف Business Rules.md.

## 4. مستويات التحقق Validation Layers

### 4.1 Frontend Validation

التحقق داخل واجهة Blazor.

المسؤوليات:

- التحقق من الحقول المطلوبة.
- التحقق من تنسيق البيانات.
- التحقق من القيم الرقمية.
- عرض رسائل الخطأ بجانب الحقول.
- منع الإرسال عند وجود أخطاء ظاهرة.
- تقديم ملاحظات فورية للمستخدم.

### 4.2 API Request Validation

التحقق من البيانات المستلمة داخل API.

المسؤوليات:

- التحقق من DTOs.
- التحقق من أنواع البيانات.
- التحقق من القيم الإلزامية.
- التحقق من أطوال النصوص.
- التحقق من تنسيق البريد الإلكتروني عند استخدامه.
- التحقق من القيم الرقمية.
- التحقق من صحة المعرفات.
- التحقق من بنية الطلب.

### 4.3 Business Rules Validation

التحقق من قواعد العمل داخل Services أو Domain.

المسؤوليات:

- منع تكرار البيانات.
- التحقق من وجود السجلات المرتبطة.
- التحقق من العلاقات الإدارية.
- التحقق من مجموع الأوزان.
- التحقق من مؤشرات الأداء.
- التحقق من صلاحية التقييم.
- التحقق من حالة السجلات.
- التحقق من القيود المرتبطة بالفترة الزمنية.

### 4.4 Database Validation

التحقق على مستوى قاعدة البيانات.

المسؤوليات:

- Primary Keys.
- Foreign Keys.
- Unique Constraints.
- Required Columns.
- Check Constraints.
- Data Types.
- Decimal Precision.
- Referential Integrity.

## 5. هيكل المجلدات المقترح

QA.Application/
├── Validators/
│   ├── Employees/
│   │   ├── CreateEmployeeValidator.cs
│   │   └── UpdateEmployeeValidator.cs
│   ├── Departments/
│   │   ├── CreateDepartmentValidator.cs
│   │   └── UpdateDepartmentValidator.cs
│   ├── JobTitles/
│   │   ├── CreateJobTitleValidator.cs
│   │   └── UpdateJobTitleValidator.cs
│   ├── KPIs/
│   │   ├── CreateKpiValidator.cs
│   │   └── UpdateKpiValidator.cs
│   ├── Evaluations/
│   │   ├── CreateEvaluationValidator.cs
│   │   └── UpdateEvaluationValidator.cs
│   ├── Users/
│   └── Settings/
│
├── Common/
│   ├── Responses/
│   │   ├── ApiResponse.cs
│   │   ├── ApiErrorDto.cs
│   │   ├── PagedResult.cs
│   │   └── PaginationMetadata.cs
│   └── Constants/
│       └── ErrorCodes.cs
│
└── DTOs/

يجب مراجعة الهيكل الموجود في المشروع وإعادة استخدام النماذج والخدمات الموجودة قبل إنشاء ملفات جديدة.

## 6. قواعد التحقق العامة

### الحقول النصية

- التحقق من الحقول الإلزامية.
- منع النصوص الفارغة.
- منع النصوص التي تحتوي على مسافات فقط.
- إزالة المسافات الزائدة من بداية النص ونهايته عند ملاءمة ذلك.
- التحقق من الحد الأعلى لطول النص وفق تصميم قاعدة البيانات.
- دعم النصوص العربية والإنجليزية.
- المحافظة على الأحرف العربية بصورة صحيحة.

### الحقول الرقمية

- التحقق من نوع القيمة.
- التحقق من الحدود الدنيا والعليا المعتمدة.
- منع القيم السالبة عندما لا تسمح بها قواعد العمل.
- استخدام decimal للأوزان والنسب والدرجات.
- التمييز بين القيمة صفر والقيمة غير المدخلة.
- منع القسمة على صفر.

### المعرفات

- التحقق من صحة المعرف.
- التحقق من وجود السجل المرتبط.
- التحقق من حالة السجل.
- التحقق من صلاحية المستخدم للوصول إلى السجل.

### التواريخ والفترات

- التحقق من صحة التاريخ.
- التحقق من صحة الشهر والسنة.
- منع الفترات غير الصالحة.
- تطبيق قواعد الفترات المغلقة عند اعتمادها.
- توحيد تنسيق التاريخ والوقت.

## 7. Organization Validation

### قواعد التحقق من المؤسسة

| Field | Validation | الرسالة |
|---|---|---|
| Name | Required | يرجى إدخال اسم المؤسسة |
| Code | Unique عند اعتماده | رمز المؤسسة مستخدم مسبقاً |
| Description | MaxLength | الوصف يتجاوز الطول المسموح |

### قواعد العمل

- التحقق من البيانات الأساسية.
- منع التكرار وفق سياسة النظام.
- التحقق من صلاحية المستخدم.
- مراعاة العلاقات مع الأقسام والموظفين.
- تطبيق نطاق المؤسسة المعتمد.

## 8. Department Validation

### قواعد التحقق من القسم

| Field | Validation | الرسالة |
|---|---|---|
| Name | Required | يرجى إدخال اسم القسم |
| OrganizationId | Required عند الحاجة | يرجى تحديد المؤسسة |
| OrganizationId | Exists | المؤسسة المحددة غير موجودة |
| ManagerId | Exists عند تحديده | المدير المحدد غير موجود |
| Code | Unique عند اعتماده | رمز القسم مستخدم مسبقاً |

### قواعد العمل

- التحقق من وجود المؤسسة.
- منع تكرار القسم وفق النطاق المعتمد.
- التحقق من صحة المدير عند تعيينه.
- السماح بإنشاء القسم دون مدير عند اعتماد هذا التسلسل.
- مراجعة الموظفين المرتبطين قبل تعطيل القسم.
- منع فقدان البيانات التاريخية.

## 9. Job Title Validation

### قواعد التحقق من الوظيفة

| Field | Validation | الرسالة |
|---|---|---|
| Name | Required | يرجى إدخال المسمى الوظيفي |
| Name | Unique حسب السياسة | المسمى الوظيفي مستخدم مسبقاً |
| Code | Unique عند اعتماده | رمز الوظيفة مستخدم مسبقاً |
| Description | MaxLength | الوصف يتجاوز الطول المسموح |

### قواعد العمل

- التحقق من صحة المسمى الوظيفي.
- التحقق من نطاق الوظيفة.
- التحقق من الموظفين المرتبطين.
- التحقق من مؤشرات الأداء المرتبطة.
- المحافظة على التقييمات السابقة.

## 10. Employee Validation

### قواعد التحقق من الموظف

| Field | Validation | الرسالة |
|---|---|---|
| EmployeeNumber | Required | يرجى إدخال الرقم الوظيفي |
| EmployeeNumber | Unique | الرقم الوظيفي مستخدم مسبقاً |
| FullName | Required | يرجى إدخال اسم الموظف |
| DepartmentId | Required | يرجى اختيار القسم |
| DepartmentId | Exists | القسم المحدد غير موجود |
| JobTitleId | Required | يرجى اختيار المسمى الوظيفي |
| JobTitleId | Exists | الوظيفة المحددة غير موجودة |
| ManagerId | Exists عند تحديده | المدير المباشر غير موجود |
| ManagerId | Not Self | لا يمكن تعيين الموظف مديراً لنفسه |

### قواعد العمل

- الرقم الوظيفي يجب أن يكون فريداً ضمن النطاق المعتمد.
- يدعم الرقم الوظيفي الأحرف والأرقام وفق المتطلبات.
- التحقق من وجود القسم والوظيفة.
- التحقق من صحة المدير المباشر.
- منع العلاقات الإدارية الدائرية.
- عند تعديل الموظف يجب استثناء سجله الحالي من فحص التكرار.
- عدم فقدان البيانات التاريخية عند تحديث الموظف.

### مثال باستخدام Data Annotations

    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "يرجى إدخال الرقم الوظيفي")]
        public string EmployeeNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "يرجى إدخال اسم الموظف")]
        public string FullName { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "يرجى اختيار القسم")]
        public int DepartmentId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "يرجى اختيار المسمى الوظيفي")]
        public int JobTitleId { get; set; }

        public int? ManagerId { get; set; }
    }

المثال يفترض استخدام معرفات رقمية موجبة ويجب مطابقته مع نموذج البيانات الفعلي.

## 11. KPI Validation

### قواعد التحقق من مؤشرات الأداء

| Field | Validation | الرسالة |
|---|---|---|
| JobTitleId | Required | يرجى تحديد الوظيفة |
| JobTitleId | Exists | الوظيفة المحددة غير موجودة |
| Axis | Required | يرجى إدخال محور التقييم |
| Name | Required | يرجى إدخال اسم المؤشر |
| Weight | Required | يرجى إدخال وزن المؤشر |
| Weight | Valid Range | وزن المؤشر غير صالح |
| TargetValue | Valid Range | القيمة المستهدفة غير صالحة |
| DisplayOrder | Valid Number | ترتيب العرض غير صالح |

### قواعد العمل

- التحقق من ارتباط المؤشر بالوظيفة.
- التحقق من عدم تكرار المؤشر وفق القاعدة المعتمدة.
- التحقق من صحة الوزن.
- التحقق من صحة المستهدف.
- التحقق من مجموع أوزان المؤشرات.
- يجب أن يساوي مجموع الأوزان 100% قبل اعتماد مجموعة المؤشرات.
- منع اعتماد مجموعة مؤشرات غير مكتملة.
- السماح بالإدخال التدريجي وفق آلية الحفظ المعتمدة.
- قراءة DefaultKpiTargetValue عند الحاجة.
- عدم تغيير المستهدفات السابقة تلقائياً.

### مثال للتحقق من مجموع الأوزان

    decimal totalWeight = kpis.Sum(kpi => kpi.Weight);

    if (totalWeight != 100m)
    {
        throw new BusinessRuleException(
            "INVALID_TOTAL_WEIGHT",
            "يجب أن يكون مجموع أوزان المؤشرات 100%");
    }

يطبق هذا التحقق عند اعتماد المجموعة النهائية للمؤشرات.

## 12. Evaluation Validation

### قواعد التحقق من التقييم الشهري

| Field | Validation | الرسالة |
|---|---|---|
| EmployeeId | Required | يرجى اختيار الموظف |
| EmployeeId | Exists | الموظف غير موجود |
| Year | Required | يرجى تحديد السنة |
| Month | Range 1-12 | يرجى تحديد شهر صحيح |
| Details | Required | يرجى إدخال تفاصيل التقييم |
| KpiId | Exists | مؤشر الأداء غير موجود |
| ActualValue | Required | يرجى إدخال قيمة الأداء الفعلية |
| ActualValue | Valid Range | قيمة الأداء الفعلية غير صالحة |

### قواعد العمل

- التحقق من وجود الموظف.
- التحقق من صلاحية المستخدم لتقييم الموظف.
- التحقق من الفترة الزمنية.
- التحقق من وجود مؤشرات مرتبطة بالوظيفة.
- التحقق من مجموع أوزان المؤشرات.
- التحقق من اكتمال جميع المؤشرات المطلوبة.
- منع تكرار المؤشر داخل التقييم.
- منع إدخال مؤشر غير مرتبط بوظيفة الموظف.
- منع تكرار التقييم لنفس الموظف والفترة وفق السياسة المعتمدة.
- عدم قبول الدرجة النهائية من المستخدم.
- عدم قبول الأوزان والمستهدفات المعدلة من الواجهة دون صلاحية.
- حساب النتائج داخل الخادم.
- عدم حفظ تقييم نهائي غير مكتمل.
- المحافظة على سلامة التقييمات السابقة.

### مثال للتحقق من الشهر

    if (request.Month < 1 || request.Month > 12)
    {
        throw new BusinessRuleException(
            "INVALID_EVALUATION_MONTH",
            "يرجى إدخال شهر صحيح من 1 إلى 12");
    }

### مثال للتحقق من تفاصيل التقييم

    if (request.Details == null || !request.Details.Any())
    {
        throw new BusinessRuleException(
            "MISSING_EVALUATION_DETAILS",
            "يرجى إدخال تفاصيل التقييم");
    }

### مثال للتحقق من تكرار المؤشرات

    bool hasDuplicateKpis = request.Details
        .GroupBy(detail => detail.KpiId)
        .Any(group => group.Count() > 1);

    if (hasDuplicateKpis)
    {
        throw new BusinessRuleException(
            "DUPLICATE_EVALUATION_KPI",
            "يوجد مؤشر مكرر داخل التقييم");
    }

## 13. Calculation Validation

يجب التحقق من صحة جميع العمليات الحسابية المتعلقة بالتقييم.

### القواعد

- استخدام decimal.
- التحقق من مجموع الأوزان.
- التحقق من القيم الفعلية.
- التحقق من المستهدفات.
- منع القسمة على صفر.
- عدم تقريب النتائج الوسيطة دون قاعدة معتمدة.
- الاحتفاظ بالدرجة الدقيقة قبل العرض.
- تطبيق قواعد التقريب المعتمدة.
- التحقق من حساب الفجوات.
- التحقق من حالة الالتزام.
- التمييز بين القيمة صفر والقيمة غير المدخلة.
- عدم استخدام معادلات غير معتمدة.

### المثال المرجعي

- الموظفة: رانيا.
- الرقم الوظيفي: A117.
- الشهر: نوفمبر.
- السنة: 2026.
- الدرجة الدقيقة: 93.75%.
- الدرجة المعروضة: 94%.

يجب استخدام بيانات المثال المرجعي الموجودة في ملف المتطلبات للتحقق من صحة النتائج.

يجب حسم التعارض المتعلق بقاعدة BR-KPI-02 قبل اعتماد آلية تحديد المؤشرات الملتزمة وغير الملتزمة.

## 14. User Validation

### قواعد التحقق من المستخدمين

| Field | Validation | الرسالة |
|---|---|---|
| UserName | Required | يرجى إدخال اسم المستخدم |
| UserName | Unique | اسم المستخدم مستخدم مسبقاً |
| Email | Valid Format عند استخدامه | البريد الإلكتروني غير صحيح |
| Password | Required عند إنشاء الحساب بكلمة مرور | يرجى إدخال كلمة المرور |
| ConfirmPassword | Match عند استخدامه | كلمتا المرور غير متطابقتين |
| RoleId | Exists | الدور المحدد غير موجود |
| EmployeeId | Exists عند الربط | الموظف المحدد غير موجود |

### قواعد العمل

- تطبيق سياسة كلمات المرور المعتمدة.
- منع تكرار الحسابات وفق سياسة النظام.
- التحقق من وجود الأدوار.
- التحقق من صلاحية تعيين الأدوار.
- منع منح صلاحيات غير مصرح بها.
- عدم إعادة كلمات المرور ضمن الاستجابات.
- عدم كشف معلومات الحساب الحساسة.

## 15. Settings Validation

يجب التحقق من الإعدادات قبل حفظها.

### القواعد

- التحقق من وجود مفتاح الإعداد.
- التحقق من نوع القيمة.
- التحقق من حدود القيمة.
- التحقق من صلاحية المستخدم.
- منع تحديث الإعدادات المحمية دون تصريح.
- تسجيل التغييرات المهمة.
- عدم تعديل البيانات التاريخية تلقائياً.

### DefaultKpiTargetValue

- التحقق من إمكانية تحويل القيمة إلى decimal.
- التحقق من النطاق المعتمد للمستهدف.
- تطبيق القيمة على المؤشرات الجديدة وفق قواعد العمل.
- عدم تغيير المستهدفات السابقة بصورة تلقائية.
- عدم استخدام قيمة ثابتة غير معتمدة عند غياب الإعداد.

## 16. Pagination Validation

### الحقول

| Field | Validation |
|---|---|
| PageNumber | قيمة موجبة |
| PageSize | قيمة موجبة ضمن الحد المسموح |
| SortBy | حقل ترتيب معتمد |
| SortDirection | asc أو desc |
| Search | نص ضمن الطول المسموح |

### القواعد

- منع أرقام الصفحات السالبة.
- منع حجم الصفحة غير الصالح.
- تحديد حد أعلى لحجم الصفحة.
- استخدام قائمة محددة لحقول الترتيب.
- تطبيق التصفية قبل تقسيم الصفحات.
- تطبيق الصلاحيات قبل احتساب العدد الإجمالي.
- استخدام ترتيب ثابت للنتائج.

## 17. Standard API Response

يجب توحيد شكل استجابات JSON في النظام.

### نموذج الاستجابة المقترح

    {
        "success": true,
        "message": "تمت العملية بنجاح",
        "data": {},
        "errors": [],
        "pagination": null,
        "traceId": "example-trace-id"
    }

### خصائص الاستجابة

| Property | Type | الوصف |
|---|---|---|
| success | bool | حالة نجاح العملية |
| message | string | رسالة الاستجابة |
| data | object أو array أو null | البيانات المطلوبة |
| errors | array | قائمة الأخطاء |
| pagination | object أو null | معلومات تقسيم الصفحات |
| traceId | string أو null | معرف تتبع الطلب |

يستثنى من هذا النموذج استجابات الملفات والاستجابات التي لا تحتوي على محتوى مثل HTTP 204.

## 18. ApiResponse Model

### النموذج المقترح

    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<ApiErrorDto> Errors { get; set; } = new();

        public PaginationMetadata? Pagination { get; set; }

        public string? TraceId { get; set; }
    }

## 19. ApiError Model

    public class ApiErrorDto
    {
        public string? Field { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

### قواعد الاستخدام

- Field يمثل اسم الحقل المرتبط بالخطأ.
- Code يمثل رمز الخطأ البرمجي.
- Message يمثل الرسالة المعروضة للمستخدم.
- استخدام Field بقيمة null للأخطاء العامة.
- توحيد أسماء الحقول مع أسماء JSON المستخدمة في الطلب.

## 20. Pagination Metadata Model

    public class PaginationMetadata
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalCount / PageSize)
                : 0;

        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages;
    }

عند استخدام PagedResult<T> داخل Services يتم تحويل عناصره إلى data ومعلومات الصفحات إلى pagination في الاستجابة النهائية لتجنب تكرار البيانات.

## 21. Success Response Examples

### استجابة استرجاع موظف

HTTP Status Code: 200

    {
        "success": true,
        "message": "تم استرجاع بيانات الموظف بنجاح",
        "data": {
            "id": 1,
            "employeeNumber": "A117",
            "fullName": "رانيا",
            "departmentName": "القسم التجريبي",
            "jobTitleName": "الوظيفة التجريبية",
            "isActive": true
        },
        "errors": [],
        "pagination": null,
        "traceId": "example-trace-id"
    }

### استجابة إضافة موظف

HTTP Status Code: 201

    {
        "success": true,
        "message": "تمت إضافة الموظف بنجاح",
        "data": {
            "id": 1,
            "employeeNumber": "A117",
            "fullName": "رانيا"
        },
        "errors": [],
        "pagination": null,
        "traceId": "example-trace-id"
    }

### استجابة تعديل البيانات

HTTP Status Code: 200

    {
        "success": true,
        "message": "تم تحديث البيانات بنجاح",
        "data": null,
        "errors": [],
        "pagination": null,
        "traceId": "example-trace-id"
    }

### استجابة حفظ التقييم

HTTP Status Code: 201

    {
        "success": true,
        "message": "تم حفظ التقييم بنجاح",
        "data": {
            "evaluationId": 1,
            "employeeNumber": "A117",
            "employeeName": "رانيا",
            "year": 2026,
            "month": 11,
            "totalScore": 93.75,
            "displayScore": 94
        },
        "errors": [],
        "pagination": null,
        "traceId": "example-trace-id"
    }

المعرفات المستخدمة في الأمثلة توضيحية.

## 22. Paginated Response

### مثال لاستجابة قائمة الموظفين

HTTP Status Code: 200

    {
        "success": true,
        "message": "تم استرجاع الموظفين بنجاح",
        "data": [
            {
                "id": 1,
                "employeeNumber": "A117",
                "fullName": "رانيا"
            },
            {
                "id": 2,
                "employeeNumber": "A118",
                "fullName": "موظف تجريبي"
            }
        ],
        "errors": [],
        "pagination": {
            "pageNumber": 1,
            "pageSize": 10,
            "totalCount": 2,
            "totalPages": 1,
            "hasPreviousPage": false,
            "hasNextPage": false
        },
        "traceId": "example-trace-id"
    }

## 23. Empty Response

عند عدم وجود نتائج في قائمة يجب إعادة قائمة فارغة دون اعتبار ذلك خطأ.

HTTP Status Code: 200

    {
        "success": true,
        "message": "لا توجد بيانات مطابقة",
        "data": [],
        "errors": [],
        "pagination": {
            "pageNumber": 1,
            "pageSize": 10,
            "totalCount": 0,
            "totalPages": 0,
            "hasPreviousPage": false,
            "hasNextPage": false
        },
        "traceId": "example-trace-id"
    }

## 24. Validation Error Response

HTTP Status Code: 400

    {
        "success": false,
        "message": "يرجى تصحيح البيانات المدخلة",
        "data": null,
        "errors": [
            {
                "field": "fullName",
                "code": "EMPLOYEE_NAME_REQUIRED",
                "message": "يرجى إدخال اسم الموظف"
            },
            {
                "field": "departmentId",
                "code": "DEPARTMENT_REQUIRED",
                "message": "يرجى اختيار القسم"
            },
            {
                "field": "jobTitleId",
                "code": "JOB_TITLE_REQUIRED",
                "message": "يرجى اختيار المسمى الوظيفي"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 25. Business Rule Error Response

HTTP Status Code: 422

    {
        "success": false,
        "message": "تعذر اعتماد مؤشرات الأداء",
        "data": null,
        "errors": [
            {
                "field": "weight",
                "code": "INVALID_TOTAL_WEIGHT",
                "message": "يجب أن يكون مجموع أوزان المؤشرات 100%"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 26. Duplicate Data Response

HTTP Status Code: 409

    {
        "success": false,
        "message": "تعذر إضافة الموظف",
        "data": null,
        "errors": [
            {
                "field": "employeeNumber",
                "code": "DUPLICATE_EMPLOYEE_NUMBER",
                "message": "الرقم الوظيفي مستخدم مسبقاً"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 27. Unauthorized Response

HTTP Status Code: 401

    {
        "success": false,
        "message": "يرجى تسجيل الدخول",
        "data": null,
        "errors": [
            {
                "field": null,
                "code": "UNAUTHENTICATED",
                "message": "يلزم تسجيل الدخول لتنفيذ العملية"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 28. Forbidden Response

HTTP Status Code: 403

    {
        "success": false,
        "message": "لا تمتلك صلاحية تنفيذ هذه العملية",
        "data": null,
        "errors": [
            {
                "field": null,
                "code": "ACCESS_DENIED",
                "message": "الوصول غير مصرح به"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 29. Not Found Response

HTTP Status Code: 404

    {
        "success": false,
        "message": "تعذر العثور على الموظف",
        "data": null,
        "errors": [
            {
                "field": "employeeId",
                "code": "EMPLOYEE_NOT_FOUND",
                "message": "الموظف المطلوب غير موجود"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 30. Internal Server Error Response

HTTP Status Code: 500

    {
        "success": false,
        "message": "حدث خطأ غير متوقع، يرجى المحاولة لاحقاً",
        "data": null,
        "errors": [
            {
                "field": null,
                "code": "INTERNAL_SERVER_ERROR",
                "message": "تعذر إكمال العملية"
            }
        ],
        "pagination": null,
        "traceId": "example-trace-id"
    }

## 31. HTTP Status Codes

| Code | الاسم | الاستخدام |
|---|---|---|
| 200 | OK | نجاح العملية |
| 201 | Created | إنشاء سجل جديد |
| 204 | No Content | نجاح العملية دون محتوى |
| 400 | Bad Request | بيانات الطلب غير صحيحة |
| 401 | Unauthorized | المصادقة مفقودة أو غير صالحة |
| 403 | Forbidden | عدم امتلاك الصلاحية |
| 404 | Not Found | المورد غير موجود |
| 405 | Method Not Allowed | طريقة الطلب غير مدعومة |
| 409 | Conflict | تعارض في البيانات |
| 415 | Unsupported Media Type | نوع المحتوى غير مدعوم |
| 422 | Unprocessable Content | مخالفة دلالية لقواعد العمل |
| 429 | Too Many Requests | تجاوز الحد المسموح للطلبات |
| 500 | Internal Server Error | خطأ داخلي في الخادم |
| 503 | Service Unavailable | الخدمة غير متاحة مؤقتاً |

## 32. Error Codes Standards

يجب كتابة رموز الأخطاء باستخدام الأحرف الإنجليزية الكبيرة والفاصل السفلي.

### أمثلة

- VALIDATION_ERROR
- REQUIRED_FIELD
- INVALID_VALUE
- INVALID_FORMAT
- INVALID_RANGE
- EMPLOYEE_NOT_FOUND
- EMPLOYEE_NAME_REQUIRED
- DUPLICATE_EMPLOYEE_NUMBER
- DEPARTMENT_NOT_FOUND
- JOB_TITLE_NOT_FOUND
- KPI_NOT_FOUND
- INVALID_KPI_WEIGHT
- INVALID_KPI_TARGET
- INVALID_TOTAL_WEIGHT
- DUPLICATE_EVALUATION
- INVALID_EVALUATION_MONTH
- INVALID_EVALUATION_YEAR
- MISSING_KPI_VALUES
- INVALID_ACTUAL_VALUE
- DUPLICATE_EVALUATION_KPI
- ACCESS_DENIED
- UNAUTHENTICATED
- CONCURRENCY_CONFLICT
- INTERNAL_SERVER_ERROR

يجب توحيد رموز الأخطاء مع ملف ERROR-HANDLING.md وعدم إنشاء رموز مختلفة للمشكلة نفسها.

## 33. قواعد كتابة الرسائل

- استخدام اللغة العربية في الرسائل المعروضة للمستخدم.
- استخدام لغة بسيطة ومباشرة.
- توضيح المشكلة والإجراء المطلوب.
- تجنب المصطلحات التقنية غير الضرورية.
- عدم لوم المستخدم.
- عدم عرض رسائل قاعدة البيانات الأصلية.
- عدم عرض Stack Trace.
- توحيد المصطلحات في النظام.
- دعم الترجمة مستقبلاً عند الحاجة.

### رسائل النجاح

| العملية | الرسالة |
|---|---|
| إضافة موظف | تمت إضافة الموظف بنجاح |
| تعديل موظف | تم تحديث بيانات الموظف بنجاح |
| إضافة قسم | تمت إضافة القسم بنجاح |
| إضافة وظيفة | تمت إضافة الوظيفة بنجاح |
| إضافة مؤشر | تمت إضافة مؤشر الأداء بنجاح |
| حفظ تقييم | تم حفظ التقييم بنجاح |
| تحديث الإعدادات | تم تحديث الإعدادات بنجاح |
| تسجيل الدخول | تم تسجيل الدخول بنجاح |
| تسجيل الخروج | تم تسجيل الخروج بنجاح |

### رسائل الأخطاء

| الحالة | الرسالة |
|---|---|
| حقل مطلوب | يرجى تعبئة الحقل المطلوب |
| بيانات غير صحيحة | يرجى التحقق من البيانات المدخلة |
| رقم وظيفي مكرر | الرقم الوظيفي مستخدم مسبقاً |
| وزن غير صالح | يرجى إدخال وزن صحيح للمؤشر |
| مجموع الأوزان غير صحيح | يجب أن يكون مجموع الأوزان 100% |
| تقييم مكرر | يوجد تقييم لهذا الموظف خلال الفترة المحددة |
| عدم وجود مؤشرات | لا توجد مؤشرات أداء مرتبطة بهذه الوظيفة |
| جلسة منتهية | انتهت جلستك، يرجى تسجيل الدخول مجدداً |
| صلاحية غير كافية | لا تمتلك صلاحية تنفيذ هذه العملية |
| تعذر الحفظ | تعذر حفظ البيانات، يرجى المحاولة لاحقاً |
| خطأ في الاتصال | تعذر الاتصال بالخادم |

## 34. التكامل مع Blazor

يجب أن تلتزم واجهة Blazor بعقد الاستجابات المعتمد في API.

### عند نجاح العملية

- قراءة البيانات من Data.
- عرض رسالة النجاح عند الحاجة.
- تحديث البيانات المعروضة.
- إغلاق النموذج عند نجاح الحفظ إذا كان ذلك مناسباً.
- تحديث الجداول والقوائم المرتبطة.

### عند فشل التحقق

- قراءة قائمة Errors.
- ربط كل خطأ بالحقل المناسب.
- عرض رسالة الخطأ أسفل الحقل.
- المحافظة على البيانات المدخلة.
- توجيه المستخدم إلى أول حقل يحتوي على خطأ عند الحاجة.

### عند حدوث خطأ عام

- عرض رسالة مفهومة.
- إيقاف مؤشر التحميل.
- المحافظة على حالة الصفحة عند الإمكان.
- توفير إعادة المحاولة عندما تكون العملية آمنة.
- عدم عرض التفاصيل التقنية.

### عند انتهاء الجلسة

- معالجة HTTP 401.
- تنفيذ آلية تجديد الجلسة عند اعتمادها.
- إعادة المستخدم إلى تسجيل الدخول عند الحاجة.
- حماية البيانات الموجودة في الصفحة.

### عند عدم وجود صلاحية

- معالجة HTTP 403.
- عرض رسالة توضح عدم امتلاك الصلاحية.
- منع تنفيذ العملية المطلوبة.

## 35. قواعد JSON Serialization

- استخدام camelCase لأسماء الخصائص.
- توحيد تنسيق التواريخ باستخدام ISO 8601.
- استخدام القيم الرقمية بصورتها الرقمية.
- استخدام true وfalse للقيم المنطقية.
- استخدام null للقيم غير المحددة.
- استخدام [] للقوائم الفارغة.
- تجنب القوائم والعلاقات الدائرية.
- عدم تضمين خصائص حساسة.
- المحافظة على دقة القيم العشرية.
- توحيد تمثيل Enums.

## 36. معايير الأمان

- تنفيذ التحقق داخل الخادم.
- التحقق من صلاحيات المستخدم.
- التحقق من نطاق الوصول لكل سجل.
- عدم الاعتماد على البيانات المحسوبة القادمة من الواجهة.
- منع تعديل الحقول المحمية.
- عدم إعادة كلمات المرور.
- عدم إعادة PasswordHash.
- عدم إعادة المفاتيح السرية.
- عدم عرض تفاصيل الاستثناءات الداخلية.
- عدم كشف معلومات الاتصال بقاعدة البيانات.
- عدم تسجيل البيانات الحساسة.
- التحقق من جميع المعرفات المدخلة.

## 37. الاختبارات المطلوبة

### Validation Tests

- اختبار الحقول المطلوبة.
- اختبار النصوص الفارغة.
- اختبار المسافات فقط.
- اختبار القيم الرقمية غير الصحيحة.
- اختبار الحدود المسموح بها.
- اختبار البيانات المكررة.
- اختبار العلاقات غير الصحيحة.
- اختبار القيم الاختيارية.
- اختبار الفرق بين الصفر والقيمة المفقودة.

### Business Rules Tests

- اختبار مجموع الأوزان 100%.
- اختبار مجموع أوزان أقل من 100%.
- اختبار مجموع أوزان أكبر من 100%.
- اختبار تكرار الرقم الوظيفي.
- اختبار تكرار التقييم.
- اختبار المؤشرات غير المكتملة.
- اختبار المؤشرات غير المرتبطة بالوظيفة.
- اختبار المستهدف الافتراضي.
- اختبار المحافظة على البيانات التاريخية.

### Response Tests

- اختبار استجابة النجاح.
- اختبار استجابة إنشاء سجل جديد.
- اختبار استجابة التحقق من البيانات.
- اختبار استجابة القائمة الفارغة.
- اختبار استجابة تقسيم الصفحات.
- اختبار استجابة عدم وجود السجل.
- اختبار استجابة تعارض البيانات.
- اختبار استجابة عدم المصادقة.
- اختبار استجابة عدم امتلاك الصلاحية.
- اختبار استجابة الخطأ الداخلي.
- اختبار عدم وجود محتوى عند HTTP 204.

### Integration Tests

- اختبار قراءة الاستجابات داخل Blazor.
- اختبار عرض أخطاء الحقول.
- اختبار رسائل النجاح.
- اختبار رسائل الفشل.
- اختبار معالجة انتهاء الجلسة.
- اختبار توافق DTOs بين API وBlazor.
- اختبار عدم تسريب البيانات الحساسة.

## 38. الممارسات الممنوعة

- الاعتماد على Frontend Validation فقط.
- حفظ بيانات غير صالحة.
- تجاهل الحقول المطلوبة.
- استخدام HTTP 200 لجميع حالات الفشل.
- إعادة رسائل استثناءات داخلية للمستخدم.
- استخدام تنسيقات مختلفة للاستجابة دون مبرر.
- تكرار قواعد التحقق في عدة أماكن بصورة متعارضة.
- استخدام رموز أخطاء مختلفة للمشكلة نفسها.
- اعتبار القيمة صفر دائماً قيمة غير مدخلة.
- السماح بتعديل الحقول المحسوبة مباشرة.
- كشف أسماء الجداول والقيود الداخلية.
- إعادة Entities مباشرة.
- تعطيل آليات التحقق لتجاوز الأخطاء.
- اختراع حدود رقمية غير موجودة في المتطلبات.
- إضافة قواعد عمل جديدة دون اعتماد.

## 39. تعليمات مساعد البرمجة AI

عند إنشاء أو تعديل Validation أو API Responses يجب الالتزام بالتالي:

1. قراءة ملف requirements.md.
2. قراءة ملف Business Rules.md.
3. مراجعة ملف ACCEPTANCE-CRITERIA.md.
4. مراجعة ملف ERROR-HANDLING.md.
5. مراجعة ملف MODELS-AND-MAPPING.md.
6. مراجعة DTOs الموجودة.
7. مراجعة Validators الموجودة.
8. عدم إنشاء Validators مكررة.
9. الالتزام بمعايير التسمية.
10. استخدام آلية التحقق المعتمدة في المشروع.
11. عدم تثبيت حدود رقمية غير معتمدة.
12. تطبيق قواعد العمل داخل الطبقة المناسبة.
13. توحيد استجابات النجاح والفشل.
14. استخدام HTTP Status Codes المناسبة.
15. استخدام رسائل عربية واضحة.
16. استخدام Error Codes ثابتة.
17. مراعاة التكامل مع Blazor.
18. المحافظة على البيانات التاريخية.
19. عدم كشف البيانات الحساسة.
20. عدم تثبيت مكتبات إضافية دون حاجة.
21. عدم تغيير عقود API دون مراجعة تأثير التعديل.
22. كتابة اختبارات لحالات النجاح والفشل.
23. تشغيل الاختبارات ذات العلاقة.
24. التحقق من نجاح Build.
25. تحديث التوثيق بعد التعديل.
26. توضيح أي تعارض في المتطلبات.
27. عدم الادعاء بنجاح الاختبارات دون تشغيلها فعلياً.

## 40. قائمة التحقق قبل التسليم

- [ ] جميع الحقول المطلوبة تخضع للتحقق.
- [ ] جميع أنواع البيانات صحيحة.
- [ ] تم التحقق من القيم الرقمية.
- [ ] تم التحقق من العلاقات بين السجلات.
- [ ] تم التحقق من عدم تكرار البيانات.
- [ ] تم تطبيق قواعد العمل.
- [ ] تم التحقق من مجموع الأوزان.
- [ ] تم التحقق من صحة التقييمات.
- [ ] تم التحقق من صلاحيات المستخدم.
- [ ] تم توحيد استجابات النجاح.
- [ ] تم توحيد استجابات الفشل.
- [ ] تم توحيد رموز الأخطاء.
- [ ] رسائل المستخدم واضحة ومفهومة.
- [ ] تم استخدام HTTP Status Codes المناسبة.
- [ ] تم التحقق من Pagination.
- [ ] تم التحقق من الاستجابات الفارغة.
- [ ] لا توجد معلومات حساسة ضمن الاستجابات.
- [ ] تم التحقق من التكامل مع Blazor.
- [ ] تم اختبار حالات النجاح والفشل.
- [ ] تم تنفيذ Build بنجاح.
- [ ] تم تحديث ملفات التوثيق.

## 41. المراجع

- [Requirements](../requirements.md)
- [Business Rules](../Business%20Rules.md)
- [Acceptance Criteria](../ACCEPTANCE-CRITERIA.md)
- [API Architecture](./ARCHITECTURE.md)
- [Authentication and Authorization](./AUTHENTICATION-AND-AUTHORIZATION.md)
- [Coding Standards](./CODING-STANDARDS.md)
- [Endpoints](./ENDPOINTS.md)
- [Error Handling](./ERROR-HANDLING.md)
- [Models and Mapping](./MODELS-AND-MAPPING.md)
- [Services](./SERVICES.md)
- [Web API Integration](../Web/API-INTEGRATION.md)
- [UX Writing](../Web/UX-WRITING.md)
- [Security](../SECURITY.md)
- [Testing](../TESTING.md)
- [Code Review](../CODE-REVIEW.md)
- [Development Workflow](../DEVELOPMENT-WORKFLOW.md)