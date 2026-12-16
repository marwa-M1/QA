# Models and Mapping

## 1. الهدف

تحديد معايير تصميم نماذج البيانات وآلية تحويل البيانات بين الطبقات المختلفة في نظام تقييم أداء الموظفين QA، لضمان تنظيم البيانات وسلامتها وتقليل التكرار والمحافظة على الفصل بين قاعدة البيانات وواجهات API والواجهة الأمامية.

## 2. التقنيات المستخدمة

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- Data Transfer Objects (DTOs)
- Manual Mapping
- Fluent API
- AutoMapper عند اعتماده في المشروع.

## 3. أنواع نماذج البيانات

| النوع | الاستخدام |
|---|---|
| Entity | تمثيل البيانات المخزنة في قاعدة البيانات |
| DTO | نقل البيانات بين الطبقات |
| Request Model | استقبال البيانات من المستخدم |
| Response Model | إعادة البيانات إلى الواجهة |
| View Model | تمثيل البيانات المطلوبة للعرض |
| Enum | تعريف الحالات والقيم المحددة |
| Value Object | تمثيل القيم ذات المعنى المشترك عند الحاجة |
| Configuration | تعريف خصائص وعلاقات قاعدة البيانات |

## 4. المبادئ الأساسية

- الفصل بين Entities وDTOs.
- عدم إعادة Entities مباشرة من API.
- استخدام DTO مناسب لكل عملية.
- عدم تضمين البيانات الحساسة في الاستجابات.
- تجنب تكرار نماذج البيانات دون حاجة.
- استخدام أسماء واضحة ومعبرة.
- تحديد الحقول الإلزامية والاختيارية بدقة.
- المحافظة على سلامة العلاقات بين الكيانات.
- عدم وضع منطق العرض داخل Entities.
- تنفيذ التحويل بين النماذج بطريقة واضحة وقابلة للاختبار.
- عدم السماح للمستخدم بتعديل الحقول الداخلية للنظام.
- الالتزام بملفات المتطلبات وقواعد العمل.

## 5. هيكل المجلدات المقترح

QA.Domain/
├── Entities/
│   ├── Organization.cs
│   ├── Department.cs
│   ├── JobTitle.cs
│   ├── Employee.cs
│   ├── KpiDefinition.cs
│   ├── Evaluation.cs
│   ├── EvaluationDetail.cs
│   ├── SystemSetting.cs
│   └── AuditLog.cs
├── Enums/
└── ValueObjects/

QA.Application/
├── DTOs/
│   ├── Organizations/
│   ├── Departments/
│   ├── JobTitles/
│   ├── Employees/
│   ├── KPIs/
│   ├── Evaluations/
│   ├── Results/
│   ├── Dashboard/
│   ├── Reports/
│   └── Settings/
├── Mapping/
├── Validators/
└── Common/

QA.Infrastructure/
├── Data/
├── Configurations/
└── Migrations/

يجب مراجعة الهيكل الموجود فعلياً في المشروع قبل إنشاء ملفات أو مجلدات جديدة.

## 6. الكيانات الأساسية Entities

تمثل الكيانات التالية تصميماً مقترحاً يخضع للمراجعة وفق المتطلبات النهائية وقواعد العمل المعتمدة.

### 6.1 Organization

يمثل بيانات المؤسسة.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| Name | string | اسم المؤسسة |
| Code | string? | رمز المؤسسة |
| Description | string? | وصف المؤسسة |
| IsActive | bool | حالة المؤسسة |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

العلاقات المقترحة:

- المؤسسة تحتوي على عدة أقسام.
- المؤسسة تحتوي على عدة وظائف عند اعتماد نطاق الوظائف حسب المؤسسة.
- المؤسسة ترتبط بالمستخدمين وفق نموذج الصلاحيات المعتمد.

### 6.2 Department

يمثل الأقسام الإدارية داخل المؤسسة.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| OrganizationId | int | معرف المؤسسة |
| Name | string | اسم القسم |
| Code | string? | رمز القسم |
| ManagerId | int? | معرف مدير القسم |
| Description | string? | وصف القسم |
| IsActive | bool | حالة القسم |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

العلاقات المقترحة:

- القسم يتبع مؤسسة واحدة.
- القسم يحتوي على عدة موظفين.
- القسم يمكن أن يرتبط بمدير.
- يسمح بإنشاء القسم قبل تعيين المدير عند اعتماد هذا التسلسل.

### 6.3 JobTitle

يمثل المسمى الوظيفي للموظف.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| Name | string | المسمى الوظيفي |
| Code | string? | رمز الوظيفة |
| Description | string? | وصف الوظيفة |
| IsActive | bool | حالة الوظيفة |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

العلاقات المقترحة:

- الوظيفة ترتبط بعدة موظفين.
- الوظيفة ترتبط بعدة مؤشرات أداء.
- تحدد الوظيفة المؤشرات المستخدمة في تقييم الموظف.

### 6.4 Employee

يمثل بيانات الموظف داخل النظام.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| EmployeeNumber | string | الرقم الوظيفي |
| FullName | string | الاسم الكامل |
| DepartmentId | int | معرف القسم |
| JobTitleId | int | معرف الوظيفة |
| ManagerId | int? | معرف المدير المباشر |
| IsActive | bool | حالة الموظف |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

العلاقات المقترحة:

- الموظف ينتمي إلى قسم.
- الموظف يمتلك مسمى وظيفياً.
- الموظف يمكن أن يرتبط بمدير مباشر.
- المدير يمكن أن يشرف على عدة موظفين.
- الموظف يمتلك عدة تقييمات شهرية.
- الموظف يمكن أن يرتبط بحساب مستخدم.

قواعد العمل:

- منع تكرار الرقم الوظيفي ضمن النطاق المعتمد.
- التحقق من وجود القسم.
- التحقق من وجود الوظيفة.
- منع الموظف من الإشراف على نفسه.
- منع العلاقات الإدارية الدائرية.
- المحافظة على التقييمات السابقة عند تغيير الوظيفة أو القسم.

### 6.5 KpiDefinition

يمثل تعريف مؤشر الأداء المرتبط بالوظيفة.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| JobTitleId | int | معرف الوظيفة |
| Axis | string | محور التقييم |
| Name | string | اسم المؤشر |
| Description | string? | وصف المؤشر |
| Weight | decimal | وزن المؤشر |
| TargetValue | decimal | القيمة المستهدفة |
| DisplayOrder | int | ترتيب العرض |
| IsActive | bool | حالة المؤشر |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

قواعد العمل:

- ربط المؤشر بوظيفة معتمدة.
- التحقق من صحة الوزن.
- التحقق من صحة المستهدف.
- التأكد من أن مجموع الأوزان يساوي 100% عند اعتماد مجموعة المؤشرات.
- استخدام DefaultKpiTargetValue وفق القواعد المعتمدة.
- عدم تغيير بيانات التقييمات السابقة عند تعديل المؤشر.
- عدم حذف مؤشر مرتبط بتقييمات تاريخية بطريقة تؤدي إلى فقدان البيانات.

### 6.6 Evaluation

يمثل التقييم الشهري الرئيسي للموظف.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| EmployeeId | int | معرف الموظف |
| Year | int | سنة التقييم |
| Month | int | شهر التقييم |
| DepartmentId | int | القسم وقت التقييم |
| JobTitleId | int | الوظيفة وقت التقييم |
| TotalScore | decimal | الدرجة النهائية الدقيقة |
| EvaluatedById | string | معرف المستخدم الذي أجري التقييم |
| EvaluatedAt | DateTimeOffset | تاريخ تنفيذ التقييم |
| Notes | string? | الملاحظات |
| CreatedAt | DateTimeOffset | تاريخ الإنشاء |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |

يجب مطابقة نوع EvaluatedById مع نوع معرف المستخدم الفعلي في نظام المصادقة.

العلاقات المقترحة:

- التقييم يرتبط بموظف واحد.
- التقييم يحتوي على عدة تفاصيل.
- التقييم يرتبط بالفترة الزمنية.
- التقييم يرتبط بالمستخدم الذي قام بتنفيذه.

قواعد العمل:

- التحقق من صحة الشهر والسنة.
- منع تكرار التقييم للموظف والفترة وفق السياسة المعتمدة.
- حساب الدرجة النهائية داخل الخادم.
- عدم قبول الدرجة النهائية مباشرة من المستخدم.
- المحافظة على دقة النتيجة قبل التقريب.
- حفظ بيانات الوظيفة والقسم وقت التقييم عند اعتماد حفظ السجل التاريخي.

### 6.7 EvaluationDetail

يمثل تفاصيل مؤشرات الأداء داخل التقييم.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| EvaluationId | int | معرف التقييم |
| KpiDefinitionId | int | معرف المؤشر |
| KpiName | string | اسم المؤشر وقت التقييم |
| Axis | string | المحور وقت التقييم |
| Weight | decimal | الوزن وقت التقييم |
| TargetValue | decimal | المستهدف وقت التقييم |
| ActualValue | decimal | القيمة الفعلية |
| Gap | decimal | الفجوة المحسوبة |
| WeightedScore | decimal | الدرجة الموزونة |
| IsCompliant | bool | حالة الالتزام |
| Notes | string? | ملاحظات المؤشر |

قواعد العمل:

- ارتباط كل تفصيل بتقييم رئيسي.
- منع تكرار المؤشر داخل التقييم نفسه.
- جلب الوزن والمستهدف من البيانات المعتمدة في الخادم.
- حفظ نسخة من بيانات المؤشر وقت التقييم.
- حساب الفجوة وفق المعادلة المعتمدة.
- حساب الدرجة الموزونة وفق قواعد العمل.
- تحديد الالتزام بعد حسم قاعدة المستهدف المعتمدة.
- عدم تعديل التفاصيل التاريخية تلقائياً عند تغيير تعريف المؤشر.

### 6.8 SystemSetting

يمثل إعدادات النظام.

| Property | Type | الوصف |
|---|---|---|
| Id | int | المعرف الأساسي |
| Key | string | مفتاح الإعداد |
| Value | string | قيمة الإعداد |
| DataType | string | نوع القيمة |
| Description | string? | وصف الإعداد |
| UpdatedAt | DateTimeOffset? | تاريخ التعديل |
| UpdatedById | string? | معرف المستخدم المعدل |

مثال على مفاتيح الإعدادات:

- DefaultKpiTargetValue

قواعد العمل:

- منع تكرار مفتاح الإعداد ضمن نطاقه.
- التحقق من نوع القيمة.
- التحقق من صلاحية المستخدم قبل التعديل.
- تسجيل التغييرات المهمة.
- عدم تخزين كلمات المرور أو مفاتيح التشفير ضمن الإعدادات العامة.
- عدم تعديل المستهدفات السابقة تلقائياً عند تغيير القيمة الافتراضية.

### 6.9 AuditLog

يمثل سجل العمليات والتعديلات.

| Property | Type | الوصف |
|---|---|---|
| Id | long | المعرف الأساسي |
| UserId | string? | معرف المستخدم |
| Action | string | نوع العملية |
| EntityName | string | اسم الكيان |
| EntityId | string? | معرف السجل |
| OldValues | string? | القيم السابقة المسموح بتسجيلها |
| NewValues | string? | القيم الجديدة المسموح بتسجيلها |
| Timestamp | DateTimeOffset | وقت العملية |
| TraceId | string? | معرف التتبع |

قواعد العمل:

- حماية سجل العمليات من التعديل غير المصرح به.
- عدم تسجيل كلمات المرور.
- عدم تسجيل رموز الوصول.
- استبعاد البيانات الحساسة غير الضرورية.
- تحديد صلاحيات قراءة سجل العمليات.

## 7. العلاقات بين الكيانات

| الكيان الرئيسي | الكيان المرتبط | العلاقة |
|---|---|---|
| Organization | Department | One-to-Many |
| Department | Employee | One-to-Many |
| JobTitle | Employee | One-to-Many |
| JobTitle | KpiDefinition | One-to-Many |
| Employee | Evaluation | One-to-Many |
| Evaluation | EvaluationDetail | One-to-Many |
| KpiDefinition | EvaluationDetail | One-to-Many |
| Employee | Employee Manager | Self-Referencing |
| Employee | User | Optional One-to-One عند اعتمادها |

يجب تحديد العلاقات النهائية وسلوك الحذف وفق قواعد العمل وتصميم قاعدة البيانات المعتمد.

## 8. معايير تصميم DTOs

- إنشاء DTO مستقل لكل عملية تحتاج إلى بيانات مختلفة.
- استخدام أسماء واضحة.
- عدم إعادة Entity مباشرة.
- عدم تضمين كلمات المرور في DTOs الخاصة بالعرض.
- عدم استقبال الحقول المحسوبة من المستخدم.
- تجنب الحقول غير الضرورية.
- تحديد Nullability بشكل صحيح.
- استخدام أنواع البيانات المطابقة لعقد API.

## 9. Organization DTOs

النماذج المقترحة:

- OrganizationDto
- OrganizationDetailsDto
- CreateOrganizationDto
- UpdateOrganizationDto

## 10. Department DTOs

النماذج المقترحة:

- DepartmentDto
- DepartmentDetailsDto
- CreateDepartmentDto
- UpdateDepartmentDto
- AssignDepartmentManagerDto
- DepartmentLookupDto

### مثال

    public class CreateDepartmentDto
    {
        public string Name { get; set; } = string.Empty;

        public int OrganizationId { get; set; }

        public int? ManagerId { get; set; }

        public string? Description { get; set; }
    }

يجب التحقق من صلاحية المستخدم على المؤسسة المحددة.

## 11. Employee DTOs

النماذج المقترحة:

- EmployeeDto
- EmployeeDetailsDto
- CreateEmployeeDto
- UpdateEmployeeDto
- EmployeeLookupDto
- EmployeeFilterDto
- EmployeeEvaluationSummaryDto

### CreateEmployeeDto

    public class CreateEmployeeDto
    {
        public string EmployeeNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public int JobTitleId { get; set; }

        public int? ManagerId { get; set; }
    }

### EmployeeDto

    public class EmployeeDto
    {
        public int Id { get; set; }

        public string EmployeeNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public string JobTitleName { get; set; } = string.Empty;

        public string? ManagerName { get; set; }

        public bool IsActive { get; set; }
    }

### EmployeeLookupDto

    public class EmployeeLookupDto
    {
        public int Id { get; set; }

        public string EmployeeNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;
    }

## 12. KPI DTOs

النماذج المقترحة:

- KpiDefinitionDto
- CreateKpiDto
- UpdateKpiDto
- KpiDetailsDto
- KpiWeightSummaryDto
- JobTitleKpisDto
- KpiLookupDto

### CreateKpiDto

    public class CreateKpiDto
    {
        public int JobTitleId { get; set; }

        public string Axis { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Weight { get; set; }

        public decimal? TargetValue { get; set; }

        public int DisplayOrder { get; set; }
    }

يسمح باستخدام TargetValue كقيمة اختيارية عند إنشاء المؤشر إذا كان النظام سيطبق المستهدف الافتراضي المعتمد.

## 13. Evaluation DTOs

النماذج المقترحة:

- EvaluationDto
- EvaluationDetailsDto
- CreateEvaluationDto
- UpdateEvaluationDto
- EvaluationDetailDto
- CreateEvaluationDetailDto
- EvaluationPreviewDto
- EvaluationResultDto
- EvaluationFilterDto

### CreateEvaluationDto

    public class CreateEvaluationDto
    {
        public int EmployeeId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public string? Notes { get; set; }

        public List<CreateEvaluationDetailDto> Details
            { get; set; } = new();
    }

### CreateEvaluationDetailDto

    public class CreateEvaluationDetailDto
    {
        public int KpiId { get; set; }

        public decimal? ActualValue { get; set; }

        public string? Notes { get; set; }
    }

يجب التحقق من إدخال ActualValue قبل اعتماد التقييم مع التمييز بين القيمة غير المدخلة والقيمة صفر.

### EvaluationResultDto

    public class EvaluationResultDto
    {
        public int EvaluationId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Month { get; set; }

        public decimal TotalScore { get; set; }

        public decimal DisplayScore { get; set; }

        public int CompliantKpis { get; set; }

        public int NonCompliantKpis { get; set; }

        public List<EvaluationDetailDto> Details
            { get; set; } = new();
    }

## 14. Dashboard DTOs

النماذج المقترحة:

- DashboardSummaryDto
- PerformanceStatisticsDto
- DepartmentPerformanceDto
- TopPerformerDto
- LowestPerformerDto
- KpiComplianceDto
- EvaluationProgressDto

### DashboardSummaryDto

    public class DashboardSummaryDto
    {
        public int TotalEmployees { get; set; }

        public int EvaluatedEmployees { get; set; }

        public int NotEvaluatedEmployees { get; set; }

        public decimal? AveragePerformance { get; set; }

        public decimal? HighestScore { get; set; }

        public decimal? LowestScore { get; set; }

        public int NonCompliantKpis { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }
    }

يجب استخدام القيم الاختيارية للإحصائيات التي لا يمكن حسابها عند عدم وجود تقييمات بدلاً من افتراض أن النتيجة صفر.

## 15. Reports DTOs

النماذج المقترحة:

- MonthlyReportDto
- EmployeeReportDto
- DepartmentReportDto
- KpiReportDto
- ComplianceReportDto
- ReportFilterDto
- ExportReportDto

تستخدم هذه النماذج عند اعتماد التقارير ضمن نطاق المشروع.

## 16. Settings DTOs

النماذج المقترحة:

- SystemSettingDto
- UpdateSystemSettingDto
- DefaultKpiTargetDto

### مثال

    public class DefaultKpiTargetDto
    {
        public decimal Value { get; set; }
    }

## 17. Common DTOs

النماذج المشتركة المقترحة:

- ApiResponse<T>
- ApiErrorDto
- PagedResult<T>
- PaginationRequest
- LookupDto
- FilterRequest

### ApiResponse

    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<ApiErrorDto> Errors { get; set; } = new();

        public string? TraceId { get; set; }
    }

### ApiErrorDto

    public class ApiErrorDto
    {
        public string? Field { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

### PagedResult

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalCount / PageSize)
                : 0;
    }

يجب توحيد شكل هذه النماذج مع عقد الاستجابات المعتمد في ملف VALIDATION-AND-RESPONSES.md.

## 18. Mapping Strategy

المقصود بـ Mapping هو تحويل البيانات بين النماذج المختلفة.

أنواع التحويل المطلوبة:

- Entity to DTO
- DTO to Entity
- Request to Entity
- Entity to Response
- Entity to Lookup DTO
- Entity to Report DTO
- Entity to Dashboard DTO

يفضل استخدام Manual Mapping عندما يكون التحويل بسيطاً وواضحاً.

يمكن استخدام AutoMapper عند اعتماده في المشروع ووجود حاجة فعلية لتقليل التكرار.

## 19. Manual Mapping

### مثال تحويل Employee إلى EmployeeDto

    public static class EmployeeMapper
    {
        public static EmployeeDto ToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                EmployeeNumber = employee.EmployeeNumber,
                FullName = employee.FullName,
                DepartmentName = employee.Department.Name,
                JobTitleName = employee.JobTitle.Name,
                ManagerName = employee.Manager?.FullName,
                IsActive = employee.IsActive
            };
        }
    }

يجب التأكد من تحميل العلاقات المطلوبة قبل استخدام هذا التحويل.

### مثال تحويل CreateEmployeeDto إلى Employee

    public static Employee ToEntity(CreateEmployeeDto dto)
    {
        return new Employee
        {
            EmployeeNumber = dto.EmployeeNumber.Trim(),
            FullName = dto.FullName.Trim(),
            DepartmentId = dto.DepartmentId,
            JobTitleId = dto.JobTitleId,
            ManagerId = dto.ManagerId,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

يطبق التحويل بعد التحقق من البيانات والصلاحيات، مع اعتماد الحالة الابتدائية للموظف وفق قواعد العمل.

## 20. Mapping باستخدام LINQ Projection

يفضل استخدام Select عند قراءة البيانات من قاعدة البيانات لتحديد الحقول المطلوبة فقط.

### مثال

    var employees = await _context.Employees
        .AsNoTracking()
        .Where(e => e.DepartmentId == departmentId)
        .OrderBy(e => e.FullName)
        .ThenBy(e => e.Id)
        .Select(e => new EmployeeDto
        {
            Id = e.Id,
            EmployeeNumber = e.EmployeeNumber,
            FullName = e.FullName,
            DepartmentName = e.Department.Name,
            JobTitleName = e.JobTitle.Name,
            ManagerName = e.Manager != null
                ? e.Manager.FullName
                : null,
            IsActive = e.IsActive
        })
        .ToListAsync(cancellationToken);

يجب تطبيق نطاق الوصول المصرح به وتقسيم الصفحات عند الحاجة.

## 21. قواعد تحديث البيانات

عند تحويل Update DTO إلى Entity موجودة يجب:

- استرجاع السجل الحالي.
- التحقق من وجود السجل.
- التحقق من صلاحية المستخدم.
- تحديث الحقول المسموح بها فقط.
- المحافظة على المعرف الأساسي.
- المحافظة على تاريخ الإنشاء.
- تحديث تاريخ التعديل من الخادم.
- عدم تغيير الحقول المحمية.
- التحقق من العلاقات الجديدة.
- التحقق من تعارض التحديث عند اعتماد آلية Concurrency.

### الحقول التي يمنع تحديثها مباشرة من المستخدم

- Id
- CreatedAt
- CreatedById
- UpdatedAt
- UpdatedById
- TotalScore
- WeightedScore
- IsCompliant
- EvaluatedById
- PasswordHash
- SecurityStamp

يحدد الخادم هذه القيم وفق سياق العملية وقواعد العمل.

## 22. معايير أنواع البيانات

| البيانات | C# Type | SQL Server Type المقترح |
|---|---|---|
| المعرفات | int | int |
| المعرفات الكبيرة | long | bigint |
| النصوص العربية | string | nvarchar |
| الرقم الوظيفي | string | nvarchar |
| الأوزان | decimal | decimal(9,4) |
| النسب | decimal | decimal(9,4) |
| الدرجات | decimal | decimal(18,6) |
| الحالة المنطقية | bool | bit |
| التاريخ والوقت | DateTimeOffset | datetimeoffset |
| التاريخ فقط | DateOnly | date |
| معرفات GUID | Guid | uniqueidentifier |

دقة الأرقام وأطوال النصوص المقترحة تحتاج إلى مراجعة وفق حدود البيانات والمعادلات الفعلية.

## 23. معايير Entity Framework Core Configuration

يفضل فصل إعدادات كل Entity باستخدام IEntityTypeConfiguration<T>.

### الملفات المقترحة

- OrganizationConfiguration.cs
- DepartmentConfiguration.cs
- EmployeeConfiguration.cs
- JobTitleConfiguration.cs
- KpiDefinitionConfiguration.cs
- EvaluationConfiguration.cs
- EvaluationDetailConfiguration.cs
- SystemSettingConfiguration.cs
- AuditLogConfiguration.cs

### مثال

    public class EmployeeConfiguration
        : IEntityTypeConfiguration<Employee>
    {
        public void Configure(
            EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.EmployeeNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(e => e.EmployeeNumber)
                .IsUnique();

            builder.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.JobTitle)
                .WithMany(j => j.Employees)
                .HasForeignKey(e => e.JobTitleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Manager)
                .WithMany(e => e.Subordinates)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

المثال يفترض أن الرقم الوظيفي فريد على مستوى النظام. عند اعتماد التفرد على مستوى المؤسسة يجب تعديل القيد بما يتوافق مع التصميم المعتمد.

## 24. القيود والفهارس Database Constraints and Indexes

### القيود المقترحة

- Primary Keys لجميع الكيانات.
- Foreign Keys للعلاقات.
- Unique Index للرقم الوظيفي ضمن النطاق المعتمد.
- Unique Index لمفتاح الإعداد ضمن نطاقه.
- منع تكرار المؤشر داخل التقييم.
- منع تكرار التقييم الشهري عند اعتماد تقييم واحد لكل فترة.
- التحقق من أن الشهر بين 1 و12.
- تطبيق القيود المناسبة على القيم الرقمية.

### الفهارس المقترحة

- EmployeeNumber
- DepartmentId
- JobTitleId
- ManagerId
- EmployeeId
- EvaluationId
- KpiDefinitionId
- Year and Month

تحدد الفهارس النهائية وفق الاستعلامات الفعلية وحجم البيانات ومتطلبات الأداء.

## 25. الحفاظ على البيانات التاريخية

يجب المحافظة على نتائج التقييمات السابقة عند تغيير البيانات الأساسية.

### البيانات التي يجب مراعاتها وقت التقييم

- معرف الموظف.
- المسمى الوظيفي.
- القسم.
- اسم المؤشر.
- محور المؤشر.
- الوزن.
- المستهدف.
- القيمة الفعلية.
- الفجوة.
- الدرجة الموزونة.
- حالة الالتزام.
- الدرجة النهائية.
- شهر وسنة التقييم.

### قواعد التنفيذ

- عدم إعادة حساب التقييمات السابقة تلقائياً عند تغيير الوزن.
- عدم تغيير النتائج السابقة عند تعديل المستهدف.
- عدم ربط عرض النتائج التاريخية حصراً بالقيم الحالية للمؤشرات.
- المحافظة على السجلات المرتبطة بالتقييمات.
- توثيق أي تعديل معتمد على التقييمات السابقة.

## 26. القيم الاختيارية Nullable Values

- استخدام nullable للحقول التي يمكن أن تكون غير محددة.
- عدم استخدام الصفر بديلاً عن القيمة المفقودة.
- التمييز بين الموظف غير المقيّم والموظف الحاصل على صفر.
- السماح بعدم تحديد المدير عند الحاجة وفق قواعد العمل.
- استخدام قيم اختيارية للتواريخ التي لم تحدث بعد.
- التحقق من القيم قبل استخدامها.
- تجنب إخفاء تحذيرات Nullability دون معالجة السبب.

## 27. معايير JSON Serialization

- استخدام camelCase لأسماء خصائص JSON.
- توحيد تنسيق التواريخ.
- استخدام ISO 8601 للتواريخ والأوقات.
- منع العلاقات الدائرية في الاستجابات.
- عدم إرسال Navigation Properties بشكل مباشر.
- استخدام DTOs لتحديد البيانات المعروضة.
- توحيد تمثيل القيم الفارغة.
- توحيد طريقة تمثيل Enums.
- عدم تحويل الأرقام إلى نصوص دون حاجة.
- المحافظة على دقة القيم العشرية.

## 28. معايير الأمان

- عدم إعادة PasswordHash.
- عدم إعادة SecurityStamp.
- عدم إعادة المفاتيح السرية.
- عدم إرسال Connection Strings.
- عدم السماح بتعديل الحقول الحساسة عبر Mapping.
- منع Overposting.
- التحقق من صلاحيات المستخدم قبل استرجاع البيانات.
- تطبيق نطاق الوصول على الاستعلامات.
- إرجاع الحد المطلوب فقط من البيانات.
- عدم الاعتماد على القيم المحسوبة القادمة من الواجهة.

## 29. الاختبارات المطلوبة

### Entity Tests

- التحقق من العلاقات.
- التحقق من الحقول الإلزامية.
- التحقق من القيود.
- التحقق من عدم تكرار البيانات.
- التحقق من سلوك الحذف.

### Mapping Tests

- تحويل Entity إلى DTO.
- تحويل Create DTO إلى Entity.
- تحديث Entity باستخدام Update DTO.
- التحقق من القيم الاختيارية.
- التحقق من عدم فقدان البيانات المطلوبة.
- التحقق من عدم تعديل الحقول المحمية.
- التحقق من عدم ظهور البيانات الحساسة.

### Evaluation Tests

- التحقق من حفظ الأوزان التاريخية.
- التحقق من حفظ المستهدفات التاريخية.
- التحقق من دقة القيم العشرية.
- التحقق من الفرق بين الصفر والقيمة غير المدخلة.
- التحقق من تحويل تفاصيل التقييم.
- التحقق من عرض الدرجة النهائية وفق قواعد التقريب.
- اختبار المثال المرجعي للموظفة رانيا.
- التحقق من الاحتفاظ بالدرجة الدقيقة 93.75% وعرضها 94% وفق المثال المرجعي.

## 30. الممارسات الممنوعة

- استخدام Entity مباشرة داخل API Response.
- استخدام DTO واحد لجميع العمليات دون مراعاة اختلاف الحقول.
- استقبال الحقول المحسوبة من المستخدم واعتمادها دون تحقق.
- تعديل المعرف الأساسي عبر Mapping.
- استخدام float في حسابات الدرجات التي تتطلب دقة عشرية.
- حذف البيانات التاريخية دون تصريح.
- إنشاء علاقات غير ضرورية.
- تكرار الكيانات الموجودة.
- إنشاء أعمدة غير مرتبطة بالمتطلبات دون اعتماد.
- استخدام AutoMapper دون مراجعة إعدادات التحويل.
- استخدام ReverseMap بصورة تلقائية على النماذج الحساسة.
- تجاهل القيم الفارغة.
- تحميل جميع البيانات عند الحاجة إلى حقول محددة فقط.

## 31. تعليمات مساعد البرمجة AI

عند إنشاء أو تعديل Models وMapping يجب الالتزام بالتالي:

1. قراءة ملف requirements.md.
2. قراءة ملف Business Rules.md.
3. مراجعة الكيانات الموجودة في المشروع.
4. مراجعة تصميم قاعدة البيانات الحالي.
5. مراجعة العلاقات بين الجداول.
6. عدم إنشاء Entity مكررة.
7. عدم إنشاء DTO مكرر دون حاجة.
8. الالتزام بمعايير التسمية.
9. الفصل بين Entities وDTOs.
10. استخدام أنواع البيانات المناسبة.
11. استخدام decimal للحسابات الدقيقة.
12. تحديد الحقول الإلزامية والاختيارية.
13. حماية الحقول المحسوبة.
14. المحافظة على البيانات التاريخية.
15. تطبيق Mapping واضح وقابل للاختبار.
16. عدم إضافة مكتبات خارجية دون حاجة.
17. عدم تغيير العلاقات دون مراجعة تأثير التعديل.
18. عدم تنفيذ Migration مدمرة دون موافقة.
19. عدم تغيير معادلات التقييم دون اعتماد.
20. مراعاة التكامل مع Blazor.
21. التحقق من توافق DTOs مع API Endpoints.
22. تشغيل الاختبارات ذات العلاقة.
23. التحقق من نجاح Build.
24. تحديث التوثيق بعد التعديل.
25. توضيح أي تعارض في المتطلبات قبل التنفيذ.

## 32. قائمة التحقق قبل التسليم

- [ ] جميع الكيانات مطابقة للمتطلبات المعتمدة.
- [ ] جميع العلاقات معرفة بشكل صحيح.
- [ ] جميع المفاتيح الأساسية محددة.
- [ ] جميع المفاتيح الخارجية محددة.
- [ ] الحقول الإلزامية والاختيارية واضحة.
- [ ] أنواع البيانات مناسبة.
- [ ] دقة القيم العشرية محددة.
- [ ] DTOs منفصلة عن Entities.
- [ ] Mapping يعمل بشكل صحيح.
- [ ] الحقول الحساسة محمية.
- [ ] الحقول المحسوبة محمية.
- [ ] البيانات التاريخية محفوظة.
- [ ] استجابات API متوافقة مع الواجهة.
- [ ] تم اختبار العلاقات والقيود.
- [ ] تم اختبار عمليات التحويل.
- [ ] تم تشغيل الاختبارات بنجاح.
- [ ] تم تنفيذ Build بنجاح.

## 33. المراجع

- [Requirements](../requirements.md)
- [Business Rules](../Business%20Rules.md)
- [Acceptance Criteria](../ACCEPTANCE-CRITERIA.md)
- [API Architecture](./ARCHITECTURE.md)
- [Authentication and Authorization](./AUTHENTICATION-AND-AUTHORIZATION.md)
- [Coding Standards](./CODING-STANDARDS.md)
- [Endpoints](./ENDPOINTS.md)
- [Error Handling](./ERROR-HANDLING.md)
- [Services](./SERVICES.md)
- [Validation and Responses](./VALIDATION-AND-RESPONSES.md)
- [Web API Integration](../Web/API-INTEGRATION.md)
- [Security](../SECURITY.md)
- [Testing](../TESTING.md)
- [Code Review](../CODE-REVIEW.md)