# API Coding Standards

## 1. الهدف

تحديد معايير كتابة الكود البرمجي للواجهة الخلفية API في مشروع QA لضمان جودة الكود وسهولة قراءته وصيانته وتطويره واختباره.

## 2. التقنيات المستهدفة

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- Dependency Injection
- RESTful API

## 3. المبادئ البرمجية الأساسية

يجب الالتزام بالمبادئ التالية:

- Clean Code
- SOLID Principles
- DRY (Don't Repeat Yourself)
- KISS (Keep It Simple)
- Separation of Concerns
- Single Responsibility Principle
- Dependency Inversion
- Reusability
- Maintainability
- Testability

تجنب التعقيد غير الضروري وتكرار الكود وإنشاء حلول لا تخدم متطلبات المشروع.

## 4. معايير التسمية Naming Conventions

| العنصر | أسلوب التسمية | مثال |
|---|---|---|
| Classes | PascalCase | EmployeeService |
| Interfaces | PascalCase مع I | IEmployeeService |
| Methods | PascalCase | GetEmployeeByIdAsync |
| Properties | PascalCase | EmployeeName |
| Variables | camelCase | employeeName |
| Parameters | camelCase | employeeId |
| Private Fields | _camelCase | _employeeService |
| Constants | PascalCase | DefaultPageSize |
| Controllers | PascalCase | EmployeesController |
| DTOs | PascalCase | EmployeeDto |
| Enums | PascalCase | EvaluationStatus |
| Namespaces | PascalCase | QA.Application.Services |
| Async Methods | Async Suffix | CreateEmployeeAsync |

### قواعد التسمية

- استخدام أسماء إنجليزية واضحة ومعبرة.
- تجنب الاختصارات غير المفهومة.
- عدم استخدام أسماء عربية داخل الكود البرمجي.
- استخدام أسماء تعبر عن وظيفة العنصر.
- توحيد المصطلحات في جميع طبقات المشروع.
- استخدام أسماء مفردة للكيانات.
- استخدام أسماء الجمع للموارد في API.

## 5. تنظيم الملفات والمجلدات

- وضع كل Class رئيسي في ملف مستقل.
- مطابقة اسم الملف مع اسم Class.
- تنظيم الملفات حسب مسؤولياتها.
- عدم خلط Controllers مع Services.
- فصل DTOs عن Entities.
- فصل Validators عن Controllers.
- فصل إعدادات قاعدة البيانات عن منطق العمل.
- إعادة استخدام الملفات والخدمات الموجودة.

### مثال مقترح

QA.Application/
├── Services/
│   ├── EmployeeService.cs
│   ├── DepartmentService.cs
│   └── EvaluationService.cs
├── Interfaces/
│   ├── IEmployeeService.cs
│   ├── IDepartmentService.cs
│   └── IEvaluationService.cs
├── DTOs/
│   ├── Employees/
│   ├── Departments/
│   └── Evaluations/
├── Validators/
└── Mapping/

## 6. معايير كتابة Controllers

يجب أن تكون Controllers بسيطة ومحدودة المسؤوليات.

### المسؤوليات المسموح بها

- استقبال الطلبات.
- استقبال Parameters.
- تطبيق سياسات Authorization.
- استدعاء Services.
- إعادة HTTP Responses.

### الممارسات الممنوعة

- كتابة قواعد العمل داخل Controller.
- تنفيذ حسابات مؤشرات الأداء داخل Controller.
- كتابة استعلامات قاعدة البيانات مباشرة داخل Controller.
- تكرار منطق الخدمات.
- إعادة Entities مباشرة إلى المستخدم.
- كتابة عمليات معقدة داخل Controller.

### مثال

    [ApiController]
    [Route("api/employees")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(
            IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var employee = await _employeeService
                .GetByIdAsync(id, cancellationToken);

            if (employee is null)
                return NotFound();

            return Ok(employee);
        }
    }

يجب تطبيق صلاحيات العملية ونطاق الوصول إلى بيانات الموظف وفق سياسة المشروع.

## 7. معايير كتابة Services

- وضع منطق العمل داخل الخدمات المناسبة.
- فصل مسؤوليات الخدمات.
- استخدام Interfaces عند الحاجة إلى فصل الاعتمادات.
- استخدام Dependency Injection.
- تجنب الخدمات التي تحتوي على مسؤوليات متعددة غير مترابطة.
- إعادة استخدام الخدمات المشتركة.
- عدم الاعتماد على HTTP Responses داخل خدمات الأعمال.
- تطبيق قواعد العمل قبل حفظ البيانات.
- تمرير CancellationToken للعمليات التي تدعمه.

### مثال

    public interface IEmployeeService
    {
        Task<EmployeeDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken);

        Task<EmployeeDto> CreateAsync(
            CreateEmployeeDto request,
            CancellationToken cancellationToken);
    }

## 8. معايير كتابة DTOs

- استخدام DTOs لنقل البيانات بين API والواجهة.
- فصل بيانات الإدخال عن بيانات الإخراج.
- عدم تضمين خصائص حساسة في الاستجابات.
- عدم السماح للواجهة بتعديل خصائص غير مصرح بها.
- استخدام DTO مناسب لكل عملية.

### أمثلة

- EmployeeDto
- CreateEmployeeDto
- UpdateEmployeeDto
- EmployeeDetailsDto
- DepartmentDto
- CreateEvaluationDto
- EvaluationResultDto
- KpiDefinitionDto

### مثال

    public class CreateEmployeeDto
    {
        public string EmployeeNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public int JobTitleId { get; set; }

        public int? ManagerId { get; set; }
    }

## 9. معايير كتابة Entities

- استخدام أسماء مفردة وواضحة.
- تعريف Primary Key لكل كيان وفق تصميم قاعدة البيانات.
- تعريف العلاقات بشكل واضح.
- تحديد الخصائص الإلزامية والاختيارية.
- استخدام أنواع البيانات المناسبة.
- تجنب إضافة خصائص غير مطلوبة.
- عدم ربط Entities بعناصر واجهة المستخدم.
- عدم وضع منطق متعلق بطلبات HTTP داخل Entities.

### الكيانات المقترحة

- Organization
- Department
- Employee
- JobTitle
- KpiDefinition
- Evaluation
- EvaluationDetail
- SystemSetting
- AuditLog

## 10. معايير أنواع البيانات Data Types

| نوع البيانات | الاستخدام |
|---|---|
| int | المعرفات والأعداد الصحيحة حسب التصميم |
| long | المعرفات الكبيرة عند الحاجة |
| Guid | المعرفات الفريدة عند اعتمادها |
| string | النصوص والأسماء والأرقام الوظيفية |
| decimal | النسب والأوزان والدرجات |
| DateTimeOffset | التوقيتات المرتبطة بلحظة زمنية |
| DateOnly | التواريخ دون وقت |
| bool | القيم المنطقية |
| enum | الحالات المحددة مسبقاً |

### قواعد الحسابات

- استخدام decimal لحسابات مؤشرات الأداء.
- تجنب استخدام float وdouble في الحسابات التي تتطلب دقة عشرية.
- تحديد الدقة العشرية المناسبة في SQL Server.
- عدم تقريب النتائج بشكل عشوائي.
- تطبيق التقريب وفق قواعد العمل المعتمدة.
- الاحتفاظ بالدقة المطلوبة قبل عرض النتيجة النهائية.
- التحقق من عدم القسمة على صفر.

## 11. معايير Entity Framework Core

- استخدام DbContext لإدارة البيانات.
- استخدام Fluent API لإعداد العلاقات والقيود عند الحاجة.
- استخدام LINQ لكتابة الاستعلامات.
- استخدام AsNoTracking للقراءة فقط عند ملاءمته.
- استخدام Select لجلب البيانات المطلوبة فقط.
- تجنب الاستعلامات غير الضرورية.
- تجنب مشكلة N+1 Queries.
- استخدام Include عند الحاجة الفعلية.
- استخدام SaveChangesAsync للعمليات غير المتزامنة.
- استخدام Transactions عند تعدد العمليات المترابطة التي تتطلب ذلك.
- عدم تنفيذ عمليات متوازية على نفس DbContext.

### مثال لاستعلام القراءة

    var employees = await _context.Employees
        .AsNoTracking()
        .Where(e => e.DepartmentId == departmentId)
        .OrderBy(e => e.FullName)
        .Select(e => new EmployeeDto
        {
            Id = e.Id,
            FullName = e.FullName,
            EmployeeNumber = e.EmployeeNumber
        })
        .ToListAsync(cancellationToken);

يجب التحقق من صلاحية الوصول إلى القسم وتطبيق Pagination عند التعامل مع القوائم الكبيرة.

## 12. معايير البرمجة غير المتزامنة Async/Await

- استخدام async وawait في عمليات قواعد البيانات والاتصالات الخارجية.
- إضافة Async إلى نهاية أسماء الدوال غير المتزامنة.
- استخدام Task أو Task<T>.
- تجنب async void باستثناء الحالات التي تتطلب ذلك.
- تجنب استخدام Result وWait.
- تمرير CancellationToken عند توفره.
- عدم استخدام Task.Run لتغليف استعلامات قاعدة البيانات غير المتزامنة.

## 13. معايير Dependency Injection

- تسجيل الخدمات في حاوية Dependency Injection.
- استخدام Constructor Injection.
- اختيار دورة حياة الخدمة المناسبة.
- تجنب إنشاء الخدمات يدوياً داخل Controllers.
- تجنب الاعتمادات الدائرية.
- عدم تخزين بيانات المستخدم داخل خدمات Singleton.

### دورات حياة الخدمات

| Lifetime | الاستخدام |
|---|---|
| Scoped | الخدمات المرتبطة بطلب HTTP مثل DbContext |
| Transient | الخدمات الخفيفة التي تحتاج إلى نسخة جديدة |
| Singleton | الخدمات المشتركة الآمنة للاستخدام المتزامن |

### مثال

    builder.Services.AddScoped<IEmployeeService, EmployeeService>();

    builder.Services.AddScoped<IDepartmentService, DepartmentService>();

    builder.Services.AddScoped<IEvaluationService, EvaluationService>();

## 14. معايير التحقق من البيانات Validation

- التحقق من الحقول الإلزامية.
- التحقق من أنواع البيانات.
- التحقق من أطوال النصوص.
- التحقق من القيم الرقمية.
- التحقق من وجود السجلات المرتبطة.
- منع تكرار الرقم الوظيفي.
- التحقق من مجموع أوزان المؤشرات.
- التحقق من صحة الشهر والسنة.
- منع الموظف من الإشراف على نفسه.
- تطبيق قواعد العمل قبل الحفظ.
- تنفيذ التحقق داخل API حتى عند وجود تحقق داخل الواجهة.

يمكن استخدام Data Annotations أو FluentValidation وفق التقنية المعتمدة في المشروع.

## 15. معايير معالجة الأخطاء Error Handling

- استخدام Global Exception Handling.
- تجنب تكرار try-catch في جميع الدوال دون حاجة.
- معالجة الاستثناءات المتوقعة بشكل واضح.
- عدم تجاهل الاستثناءات.
- عدم إظهار Stack Trace للمستخدم.
- عدم كشف معلومات قاعدة البيانات.
- استخدام رسائل أخطاء واضحة.
- توحيد تنسيق استجابات الأخطاء.
- استخدام HTTP Status Codes المناسبة.

## 16. معايير التسجيل Logging

- استخدام ILogger<T>.
- استخدام Structured Logging.
- تسجيل الأخطاء المهمة.
- تسجيل العمليات الحساسة وفق سياسة التدقيق.
- استخدام CorrelationId لتتبع الطلبات عند اعتماده.
- عدم تسجيل كلمات المرور.
- عدم تسجيل Access Tokens.
- عدم تسجيل Connection Strings.
- تجنب تسجيل البيانات الشخصية غير الضرورية.

### مستويات التسجيل

| المستوى | الاستخدام |
|---|---|
| Trace | تفاصيل التتبع الدقيقة |
| Debug | معلومات التطوير |
| Information | العمليات الطبيعية |
| Warning | الحالات التي تحتاج إلى انتباه |
| Error | الأخطاء التي تؤثر على العمليات |
| Critical | الأخطاء الحرجة |

### مثال

    _logger.LogInformation(
        "Employee {EmployeeId} created successfully",
        employeeId);

## 17. معايير تصميم API Endpoints

- استخدام أسماء موارد واضحة.
- استخدام أسماء الجمع.
- استخدام الأحرف الإنجليزية الصغيرة في المسارات.
- استخدام الشرطة للفصل بين الكلمات.
- توحيد أسلوب كتابة المسارات.
- استخدام HTTP Methods المناسبة.
- دعم Pagination وFiltering وSorting عند الحاجة.
- توثيق Endpoints باستخدام OpenAPI.

### أمثلة

| HTTP Method | Endpoint |
|---|---|
| GET | /api/employees |
| GET | /api/employees/{id} |
| POST | /api/employees |
| PUT | /api/employees/{id} |
| GET | /api/departments |
| GET | /api/job-titles |
| GET | /api/kpis |
| POST | /api/evaluations |
| GET | /api/reports |

## 18. معايير التعليقات والتوثيق

- كتابة تعليقات توضح أسباب القرارات البرمجية المعقدة.
- تجنب التعليقات التي تكرر الكود.
- استخدام XML Documentation للدوال العامة التي تحتاج إلى توثيق.
- توثيق المعادلات الحسابية المهمة.
- توثيق قواعد العمل المرتبطة بالحسابات.
- تحديث التعليقات عند تعديل الكود.
- إزالة الأكواد القديمة غير المستخدمة.
- استخدام TODO فقط للمهام المحددة والواضحة.

## 19. معايير تنسيق الكود

- استخدام أربع مسافات للمسافة البادئة.
- وضع الأقواس وفق أسلوب C# المعتمد في المشروع.
- استخدام أسطر فارغة للفصل بين الأجزاء المنطقية.
- حذف using غير المستخدمة.
- تجنب الدوال الطويلة والمعقدة.
- تقليل التداخل العميق للشروط.
- استخدام Guard Clauses عند ملاءمتها.
- استخدام ملف .editorconfig لتوحيد التنسيق.
- الالتزام بإعدادات التحليل البرمجي الموجودة في المشروع.
- معالجة التحذيرات الناتجة عن التعديلات.

## 20. معايير الأمان Security

- التحقق من المصادقة والصلاحيات.
- حماية البيانات الحساسة.
- عدم تخزين الأسرار داخل الكود.
- عدم كتابة كلمات المرور بشكل مباشر.
- استخدام الاستعلامات المعلّمة بالمعاملات عند الحاجة إلى SQL مباشر.
- التحقق من نطاق الوصول إلى البيانات.
- منع تعديل الخصائص غير المصرح بها.
- استخدام HTTPS.
- عدم تعطيل آليات الحماية لتجاوز الأخطاء.
- تطبيق مبدأ أقل صلاحية.

## 21. معايير الاختبارات Testing

يجب كتابة اختبارات تغطي:

- الخدمات الرئيسية.
- قواعد العمل.
- حسابات الأوزان.
- حسابات مؤشرات الأداء.
- حساب درجات التقييم.
- التقريب الحسابي.
- التحقق من البيانات.
- الحالات الاستثنائية.
- الصلاحيات.
- عمليات قاعدة البيانات.
- استجابات API.

### تسمية الاختبارات

استخدام النمط التالي:

    MethodName_Condition_ExpectedResult

### أمثلة

    CreateEmployee_DuplicateNumber_ReturnsValidationError

    CalculateScore_ValidInputs_ReturnsCorrectScore

    CreateEvaluation_InvalidWeights_ReturnsValidationError

    GetEmployee_UnauthorizedUser_ReturnsForbidden

## 22. الممارسات الممنوعة

- تكرار الكود دون مبرر.
- استخدام Magic Numbers دون توضيح.
- كتابة قواعد العمل داخل Controllers.
- استخدام متغيرات عامة غير ضرورية.
- تخزين بيانات المستخدم في متغيرات Static مشتركة.
- تجاهل الأخطاء والاستثناءات.
- إرجاع بيانات حساسة.
- تعديل قاعدة البيانات دون مراجعة.
- إضافة مكتبات غير ضرورية.
- تغيير المعمارية دون مبرر.
- استخدام بيانات وهمية في بيئة الإنتاج.
- تعطيل الاختبارات لتجاوز فشلها.
- تغيير معادلات التقييم دون اعتماد.
- حذف بيانات تاريخية دون تصريح.

## 23. تعليمات مساعد البرمجة AI

عند إنشاء أو تعديل أي كود داخل API يجب الالتزام بالتالي:

1. قراءة ملفات التوثيق ذات العلاقة.
2. فهم المتطلبات وقواعد العمل.
3. مراجعة الكود الموجود قبل كتابة كود جديد.
4. الالتزام بمعمارية المشروع.
5. الالتزام بالتقنيات والإصدارات المعتمدة.
6. إعادة استخدام الخدمات الموجودة.
7. عدم إنشاء ملفات أو طبقات مكررة.
8. استخدام أسماء واضحة ومتناسقة.
9. المحافظة على الوظائف الموجودة.
10. عدم اختراع متطلبات إضافية.
11. عدم تعديل ملفات خارج نطاق المهمة دون حاجة.
12. عدم تغيير تصميم قاعدة البيانات دون مراجعة.
13. عدم تنفيذ عمليات حذف أو تعديل مدمرة دون موافقة.
14. عدم تثبيت مكتبات إضافية دون حاجة واضحة.
15. التحقق من نجاح Build.
16. تشغيل الاختبارات ذات العلاقة.
17. معالجة الأخطاء الناتجة عن التعديلات.
18. توثيق التغييرات المنفذة.
19. توضيح أي تعارض بين ملفات المتطلبات.
20. عدم الادعاء بنجاح الاختبارات دون تشغيلها فعلياً.

## 24. قائمة التحقق قبل تسليم الكود

- [ ] الكود يطابق المتطلبات.
- [ ] الكود يلتزم بمعمارية المشروع.
- [ ] أسماء الملفات والكلاسات واضحة.
- [ ] لا يوجد تكرار غير ضروري.
- [ ] قواعد العمل مطبقة.
- [ ] التحقق من البيانات مكتمل.
- [ ] الصلاحيات مطبقة.
- [ ] معالجة الأخطاء مكتملة.
- [ ] لا توجد بيانات حساسة مكشوفة.
- [ ] الاستعلامات مناسبة من ناحية الأداء.
- [ ] الحسابات مطابقة للمتطلبات.
- [ ] تم تحديث التوثيق عند الحاجة.
- [ ] تم تنفيذ Build بنجاح.
- [ ] تم تشغيل الاختبارات ذات العلاقة بنجاح.

## 25. المراجع

- [Requirements](../requirements.md)
- [Business Rules](../Business%20Rules.md)
- [Project Coding Standards](../CODING-STANDARDS.md)
- [API Architecture](./ARCHITECTURE.md)
- [Authentication and Authorization](./AUTHENTICATION-AND-AUTHORIZATION.md)
- [Endpoints](./ENDPOINTS.md)
- [Error Handling](./ERROR-HANDLING.md)
- [Models and Mapping](./MODELS-AND-MAPPING.md)
- [Services](./SERVICES.md)
- [Validation and Responses](./VALIDATION-AND-RESPONSES.md)
- [Security](../SECURITY.md)
- [Testing](../TESTING.md)
- [Code Review](../CODE-REVIEW.md)