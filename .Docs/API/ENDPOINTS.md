# API Endpoints

## 1. الهدف

تحديد وتوثيق مسارات واجهات البرمجة API الخاصة بنظام تقييم أداء الموظفين QA، وتوضيح العمليات المتاحة وطريقة إرسال البيانات واستقبالها والصلاحيات المطلوبة.

تمثل المسارات الواردة في هذا الملف تصميماً مقترحاً يجب مطابقته مع المتطلبات والكود الموجود قبل التنفيذ.

## 2. القواعد العامة

- استخدام RESTful API.
- استخدام HTTPS لحماية الاتصال.
- استخدام JSON لتبادل البيانات.
- استخدام أسماء واضحة للموارد.
- استخدام أسماء الجمع في المسارات.
- استخدام الأحرف الإنجليزية الصغيرة.
- استخدام الشرطة للفصل بين الكلمات.
- تطبيق Authentication وAuthorization.
- التحقق من البيانات قبل تنفيذ العمليات.
- توحيد استجابات النجاح والفشل.
- دعم Pagination وFiltering وSorting عند الحاجة.
- توثيق جميع المسارات باستخدام Swagger/OpenAPI.

## 3. المسار الأساسي Base URL

المسار الأساسي المقترح لجميع الخدمات:

    /api

أمثلة:

    /api/employees
    /api/departments
    /api/job-titles
    /api/kpis
    /api/evaluations
    /api/dashboard

يجب تحديد عنوان الخادم من إعدادات البيئة وعدم كتابته بشكل ثابت داخل الكود.

## 4. HTTP Methods

| Method | الاستخدام |
|---|---|
| GET | استرجاع البيانات |
| POST | إنشاء سجل جديد أو تنفيذ عملية |
| PUT | تحديث المورد بالكامل |
| PATCH | تحديث جزء من المورد |
| DELETE | حذف المورد عند السماح بذلك |

## 5. Authentication Endpoints

المسارات الخاصة بالمصادقة وإدارة الجلسات.

| Method | Endpoint | الوظيفة |
|---|---|---|
| POST | /api/auth/login | تسجيل الدخول |
| POST | /api/auth/logout | تسجيل الخروج |
| POST | /api/auth/refresh-token | تجديد رمز الوصول |
| GET | /api/auth/me | بيانات المستخدم الحالي |
| POST | /api/auth/change-password | تغيير كلمة المرور |
| POST | /api/auth/forgot-password | طلب استعادة كلمة المرور |
| POST | /api/auth/reset-password | إعادة تعيين كلمة المرور |
| GET | /api/auth/permissions | عرض صلاحيات المستخدم الحالي |

### قواعد التنفيذ

- التحقق من بيانات تسجيل الدخول.
- التحقق من حالة الحساب.
- تطبيق سياسة انتهاء الجلسات.
- عدم إعادة كلمات المرور في الاستجابات.
- عدم كشف معلومات الحساب عند فشل تسجيل الدخول.
- تنفيذ مسارات تجديد الرموز عند اعتماد آلية JWT المناسبة.

## 6. Users Endpoints

المسارات الخاصة بإدارة حسابات المستخدمين.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/users | عرض المستخدمين |
| GET | /api/users/{id} | عرض مستخدم محدد |
| POST | /api/users | إضافة مستخدم |
| PUT | /api/users/{id} | تعديل مستخدم |
| PATCH | /api/users/{id}/activate | تفعيل الحساب |
| PATCH | /api/users/{id}/deactivate | تعطيل الحساب |
| GET | /api/users/{id}/roles | عرض أدوار المستخدم |
| PUT | /api/users/{id}/roles | تحديث أدوار المستخدم |
| GET | /api/users/{id}/permissions | عرض صلاحيات المستخدم |

### قواعد التنفيذ

- منع تكرار اسم المستخدم وفق سياسة النظام.
- التحقق من صحة البريد الإلكتروني عند استخدامه.
- التحقق من وجود الأدوار.
- منع منح صلاحيات غير مصرح بها.
- حماية حسابات المستخدمين من التعديل غير المصرح به.
- تسجيل التغييرات الحساسة.

## 7. Roles and Permissions Endpoints

المسارات الخاصة بالأدوار والصلاحيات.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/roles | عرض الأدوار |
| GET | /api/roles/{id} | عرض دور محدد |
| POST | /api/roles | إنشاء دور |
| PUT | /api/roles/{id} | تعديل دور |
| DELETE | /api/roles/{id} | حذف دور عند السماح |
| GET | /api/permissions | عرض الصلاحيات |
| GET | /api/roles/{id}/permissions | عرض صلاحيات الدور |
| PUT | /api/roles/{id}/permissions | تحديث صلاحيات الدور |

### قواعد التنفيذ

- منع تكرار أسماء الأدوار.
- منع حذف الأدوار الأساسية المحمية.
- التحقق من الصلاحيات قبل تعديل الأدوار.
- تسجيل جميع التعديلات.
- مراجعة ارتباط الدور بالمستخدمين قبل حذفه.

## 8. Organizations Endpoints

المسارات الخاصة بإدارة المؤسسة.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/organizations | عرض المؤسسات المصرح بها |
| GET | /api/organizations/{id} | عرض بيانات مؤسسة |
| POST | /api/organizations | إضافة مؤسسة |
| PUT | /api/organizations/{id} | تعديل بيانات المؤسسة |
| GET | /api/organizations/{id}/departments | عرض أقسام المؤسسة |
| GET | /api/organizations/{id}/employees | عرض موظفي المؤسسة |

### قواعد التنفيذ

- التحقق من البيانات الأساسية للمؤسسة.
- منع الوصول إلى مؤسسة خارج نطاق المستخدم.
- مراعاة العلاقات مع الأقسام والموظفين.
- اعتماد دعم مؤسسة واحدة أو عدة مؤسسات قبل التنفيذ.

## 9. Departments Endpoints

المسارات الخاصة بإدارة الأقسام.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/departments | عرض الأقسام |
| GET | /api/departments/{id} | عرض قسم محدد |
| POST | /api/departments | إضافة قسم |
| PUT | /api/departments/{id} | تعديل قسم |
| PATCH | /api/departments/{id}/activate | تفعيل قسم |
| PATCH | /api/departments/{id}/deactivate | تعطيل قسم |
| GET | /api/departments/{id}/employees | عرض موظفي القسم |
| GET | /api/departments/{id}/manager | عرض مدير القسم |
| PUT | /api/departments/{id}/manager | تعيين مدير القسم |

### قواعد التنفيذ

- التحقق من وجود المؤسسة.
- التحقق من اسم القسم.
- التحقق من وجود المدير عند تعيينه.
- منع العلاقات غير الصحيحة.
- التحقق من ارتباط القسم بالموظفين قبل تعطيله.
- المحافظة على البيانات التاريخية.

## 10. Job Titles Endpoints

المسارات الخاصة بإدارة المسميات الوظيفية.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/job-titles | عرض الوظائف |
| GET | /api/job-titles/{id} | عرض وظيفة محددة |
| POST | /api/job-titles | إضافة وظيفة |
| PUT | /api/job-titles/{id} | تعديل وظيفة |
| PATCH | /api/job-titles/{id}/activate | تفعيل وظيفة |
| PATCH | /api/job-titles/{id}/deactivate | تعطيل وظيفة |
| GET | /api/job-titles/{id}/employees | عرض موظفي الوظيفة |
| GET | /api/job-titles/{id}/kpis | عرض مؤشرات الوظيفة |

### قواعد التنفيذ

- التحقق من صحة المسمى الوظيفي.
- منع التكرار وفق قواعد العمل.
- ربط الوظيفة بمؤشرات الأداء.
- عدم التأثير على التقييمات التاريخية عند تعديل الوظيفة.
- التحقق من الموظفين المرتبطين قبل التعطيل.

## 11. Employees Endpoints

المسارات الخاصة بإدارة الموظفين.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/employees | عرض الموظفين |
| GET | /api/employees/{id} | عرض موظف محدد |
| POST | /api/employees | إضافة موظف |
| PUT | /api/employees/{id} | تعديل موظف |
| PATCH | /api/employees/{id}/activate | تفعيل موظف |
| PATCH | /api/employees/{id}/deactivate | تعطيل موظف |
| GET | /api/employees/{id}/manager | عرض المدير المباشر |
| GET | /api/employees/{id}/subordinates | عرض الموظفين التابعين |
| GET | /api/employees/{id}/kpis | عرض مؤشرات الموظف |
| GET | /api/employees/{id}/evaluations | عرض تقييمات الموظف |
| GET | /api/employees/{id}/results | عرض نتائج الموظف |

### Query Parameters المقترحة

| Parameter | النوع | الوظيفة |
|---|---|---|
| search | string | البحث بالاسم أو الرقم الوظيفي |
| departmentId | int | التصفية حسب القسم |
| jobTitleId | int | التصفية حسب الوظيفة |
| managerId | int | التصفية حسب المدير |
| isActive | bool | التصفية حسب الحالة |
| pageNumber | int | رقم الصفحة |
| pageSize | int | عدد السجلات |
| sortBy | string | حقل الترتيب |
| sortDirection | string | اتجاه الترتيب |

### مثال طلب إضافة موظف

    POST /api/employees

    {
        "employeeNumber": "A117",
        "fullName": "رانيا",
        "departmentId": 1,
        "jobTitleId": 2,
        "managerId": 3
    }

جميع معرفات السجلات في الأمثلة توضيحية.

### قواعد التنفيذ

- منع تكرار الرقم الوظيفي.
- التحقق من وجود القسم.
- التحقق من وجود الوظيفة.
- التحقق من وجود المدير المباشر عند تحديده.
- منع الموظف من الإشراف على نفسه.
- منع العلاقات الإدارية الدائرية.
- المحافظة على سجل التقييمات السابقة.
- تطبيق نطاق الوصول المصرح به.

## 12. KPI Endpoints

المسارات الخاصة بإدارة مؤشرات الأداء الرئيسية.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/kpis | عرض المؤشرات |
| GET | /api/kpis/{id} | عرض مؤشر محدد |
| POST | /api/kpis | إضافة مؤشر |
| PUT | /api/kpis/{id} | تعديل مؤشر |
| PATCH | /api/kpis/{id}/activate | تفعيل مؤشر |
| PATCH | /api/kpis/{id}/deactivate | تعطيل مؤشر |
| GET | /api/job-titles/{id}/kpis | عرض مؤشرات الوظيفة |
| PUT | /api/job-titles/{id}/kpis | تحديث مجموعة مؤشرات الوظيفة |
| GET | /api/job-titles/{id}/kpis/weight-summary | عرض مجموع الأوزان |

### مثال طلب إضافة مؤشر

    POST /api/kpis

    {
        "jobTitleId": 2,
        "axis": "الجودة",
        "name": "جودة تنفيذ المهام",
        "weight": 20,
        "targetValue": 95
    }

### قواعد التنفيذ

- التحقق من وجود الوظيفة.
- التحقق من اسم المؤشر والمحور.
- التحقق من صحة الوزن.
- التحقق من صحة القيمة المستهدفة.
- التأكد من أن مجموع الأوزان يساوي 100% قبل اعتماد مجموعة المؤشرات.
- السماح بإدخال المؤشرات تدريجياً وفق آلية الحفظ المعتمدة.
- استخدام DefaultKpiTargetValue عند إنشاء مؤشر جديد دون مستهدف محدد وفق قواعد العمل.
- عدم تعديل المستهدفات السابقة تلقائياً.
- المحافظة على المؤشرات المستخدمة في التقييمات السابقة.

## 13. Evaluations Endpoints

المسارات الخاصة بالتقييم الشهري للموظفين.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/evaluations | عرض التقييمات |
| GET | /api/evaluations/{id} | عرض تقييم محدد |
| POST | /api/evaluations | إنشاء تقييم |
| PUT | /api/evaluations/{id} | تعديل تقييم |
| GET | /api/evaluations/{id}/details | عرض تفاصيل التقييم |
| POST | /api/evaluations/preview | معاينة النتيجة قبل الحفظ |
| POST | /api/evaluations/{id}/submit | إرسال التقييم عند اعتماد الآلية |
| POST | /api/evaluations/{id}/approve | اعتماد التقييم عند إقرار الميزة |
| POST | /api/evaluations/{id}/reject | رفض التقييم عند إقرار الميزة |

### Query Parameters

| Parameter | النوع | الوظيفة |
|---|---|---|
| employeeId | int | الموظف |
| departmentId | int | القسم |
| year | int | السنة |
| month | int | الشهر |
| status | string | حالة التقييم |
| pageNumber | int | رقم الصفحة |
| pageSize | int | عدد السجلات |

### مثال توضيحي لبنية طلب التقييم

    POST /api/evaluations

    {
        "employeeId": 1,
        "year": 2026,
        "month": 11,
        "details": [
            {
                "kpiId": 1,
                "actualValue": 95
            },
            {
                "kpiId": 2,
                "actualValue": 90
            },
            {
                "kpiId": 3,
                "actualValue": 100
            }
        ]
    }

### قواعد التنفيذ

- التحقق من وجود الموظف.
- التحقق من صلاحية المستخدم لإجراء التقييم.
- التحقق من الشهر والسنة.
- التحقق من ارتباط المؤشرات بوظيفة الموظف.
- التحقق من اكتمال المؤشرات المطلوبة.
- منع تكرار المؤشر داخل التقييم.
- منع تكرار التقييم لنفس الموظف والفترة وفق السياسة المعتمدة.
- التحقق من صحة نسب الأداء.
- حساب الدرجة النهائية داخل الخادم.
- حساب الفجوات وفق قواعد العمل.
- تحديد حالة الالتزام وفق القاعدة المعتمدة.
- عدم الاعتماد على الدرجة النهائية المرسلة من الواجهة.
- حفظ التقييم وتفاصيله ضمن عملية مترابطة.
- المحافظة على القيم التاريخية للأوزان والمستهدفات.

## 14. Results Endpoints

المسارات الخاصة بنتائج التقييم.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/results | عرض النتائج |
| GET | /api/results/{id} | عرض نتيجة محددة |
| GET | /api/results/monthly | عرض النتائج الشهرية |
| GET | /api/results/employees/{id} | عرض نتائج موظف |
| GET | /api/results/departments/{id} | عرض نتائج قسم |
| GET | /api/results/top-performers | عرض أعلى النتائج |
| GET | /api/results/lowest-performers | عرض أدنى النتائج |
| GET | /api/results/non-compliant-kpis | عرض المؤشرات غير الملتزمة |

### مثال

    GET /api/results/monthly?year=2026&month=11&departmentId=1

### قواعد التنفيذ

- التصفية حسب الشهر والسنة.
- التصفية حسب القسم والموظف.
- عرض الدرجة النهائية وفق قواعد التقريب.
- التمييز بين الموظف غير المقيّم والموظف الحاصل على صفر.
- مراعاة حالات التعادل.
- تطبيق صلاحيات الوصول إلى النتائج.
- عدم تغيير النتائج التاريخية دون إجراء معتمد.

## 15. Dashboard Endpoints

المسارات الخاصة بلوحة المعلومات.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/dashboard | بيانات لوحة المعلومات |
| GET | /api/dashboard/summary | الملخص العام |
| GET | /api/dashboard/average-performance | متوسط الأداء |
| GET | /api/dashboard/top-performers | أعلى النتائج |
| GET | /api/dashboard/lowest-performers | أدنى النتائج |
| GET | /api/dashboard/department-performance | أداء الأقسام |
| GET | /api/dashboard/kpi-compliance | مستوى الالتزام بالمؤشرات |
| GET | /api/dashboard/non-compliant-kpis | المؤشرات غير الملتزمة |
| GET | /api/dashboard/evaluation-progress | مستوى اكتمال التقييمات |

### مثال

    GET /api/dashboard?year=2026&month=11

### قواعد التنفيذ

- عرض البيانات ضمن الفترة المحددة.
- تطبيق صلاحيات المستخدم.
- تطبيق نطاق المؤسسة والقسم.
- توحيد طريقة حساب المتوسطات.
- عدم احتساب الموظفين غير المقيّمين كدرجات صفرية دون قاعدة معتمدة.
- معالجة حالة عدم وجود بيانات.
- تحسين أداء الاستعلامات الإحصائية.

## 16. Reports Endpoints

المسارات المقترحة للتقارير عند اعتمادها ضمن نطاق المشروع.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/reports/monthly | التقرير الشهري |
| GET | /api/reports/employees/{id} | تقرير موظف |
| GET | /api/reports/departments/{id} | تقرير قسم |
| GET | /api/reports/kpis | تقرير مؤشرات الأداء |
| GET | /api/reports/compliance | تقرير الالتزام |
| GET | /api/reports/performance | تقرير الأداء |
| GET | /api/reports/export/pdf | تصدير PDF |
| GET | /api/reports/export/excel | تصدير Excel |

### قواعد التنفيذ

- تحديد الفترة الزمنية للتقرير.
- التحقق من صلاحية عرض التقرير.
- التحقق من صلاحية التصدير.
- احترام نطاق البيانات المصرح بها.
- توضيح تاريخ إنشاء التقرير.
- ضمان تطابق نتائج التقرير مع البيانات المعتمدة.
- عدم تضمين معلومات غير مصرح بعرضها.

## 17. Settings Endpoints

المسارات الخاصة بإعدادات النظام.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/settings | عرض الإعدادات المسموح بها |
| GET | /api/settings/{key} | عرض إعداد محدد |
| PUT | /api/settings/{key} | تحديث إعداد محدد |
| GET | /api/settings/default-kpi-target | عرض المستهدف الافتراضي |
| PUT | /api/settings/default-kpi-target | تعديل المستهدف الافتراضي |

### مثال توضيحي

    PUT /api/settings/default-kpi-target

    {
        "value": 90
    }

القيمة السابقة مثال توضيحي ويجب الرجوع إلى القيمة المعتمدة في المتطلبات.

### قواعد التنفيذ

- السماح للمستخدمين المخولين فقط بتعديل الإعدادات.
- التحقق من صحة القيمة الجديدة.
- تسجيل القيمة السابقة والجديدة عند الحاجة.
- عدم تعديل المؤشرات السابقة تلقائياً.
- عدم إعادة الأسرار أو إعدادات الاتصال الحساسة.

## 18. Audit Logs Endpoints

المسارات المقترحة لسجل العمليات.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/audit-logs | عرض سجل العمليات |
| GET | /api/audit-logs/{id} | عرض تفاصيل عملية |
| GET | /api/audit-logs/users/{id} | عرض عمليات مستخدم |

### قواعد التنفيذ

- السماح للمستخدمين المخولين فقط بالوصول.
- دعم التصفية حسب المستخدم والتاريخ ونوع العملية.
- عدم توفير تعديل مباشر لسجلات التدقيق.
- حماية السجلات من الحذف غير المصرح به.
- عدم عرض كلمات المرور أو رموز الوصول.

## 19. Lookup Endpoints

المسارات المقترحة لجلب بيانات القوائم المنسدلة.

| Method | Endpoint | الوظيفة |
|---|---|---|
| GET | /api/lookups/departments | قائمة الأقسام |
| GET | /api/lookups/job-titles | قائمة الوظائف |
| GET | /api/lookups/employees | قائمة الموظفين |
| GET | /api/lookups/managers | قائمة المديرين |
| GET | /api/lookups/kpis | قائمة المؤشرات |
| GET | /api/lookups/roles | قائمة الأدوار |

يجب إعادة البيانات الضرورية للاختيار فقط وتطبيق صلاحيات المستخدم.

## 20. Pagination

يجب دعم تقسيم النتائج إلى صفحات في القوائم الكبيرة.

### مثال الطلب

    GET /api/employees?pageNumber=1&pageSize=20

### مثال الاستجابة

    {
        "success": true,
        "data": [],
        "pagination": {
            "pageNumber": 1,
            "pageSize": 20,
            "totalCount": 0,
            "totalPages": 0
        }
    }

### قواعد التنفيذ

- التحقق من رقم الصفحة.
- التحقق من حجم الصفحة.
- تحديد حد أعلى لحجم الصفحة.
- تطبيق الترتيب قبل تقسيم النتائج.
- تطبيق الصلاحيات والتصفية قبل حساب عدد السجلات.

## 21. Filtering and Sorting

### أمثلة البحث والتصفية

    GET /api/employees?search=A117

    GET /api/employees?departmentId=1

    GET /api/employees?jobTitleId=2

    GET /api/evaluations?year=2026&month=11

    GET /api/results?departmentId=1&year=2026&month=11

### أمثلة الترتيب

    GET /api/employees?sortBy=fullName&sortDirection=asc

    GET /api/results?sortBy=score&sortDirection=desc

### قواعد التنفيذ

- السماح بالترتيب باستخدام الحقول المعتمدة فقط.
- التحقق من اتجاه الترتيب.
- تطبيق التصفية داخل قاعدة البيانات.
- تجنب تحميل جميع البيانات إلى الذاكرة.
- تطبيق ترتيب ثابت لضمان استقرار نتائج الصفحات.

## 22. Standard Success Response

نموذج مقترح لاستجابة النجاح.

    {
        "success": true,
        "message": "تمت العملية بنجاح",
        "data": {
            "id": 1,
            "employeeNumber": "A117",
            "fullName": "رانيا"
        },
        "errors": []
    }

## 23. Standard Error Response

نموذج مقترح لاستجابة الخطأ.

    {
        "success": false,
        "message": "تعذر حفظ البيانات",
        "data": null,
        "errors": [
            {
                "field": "employeeNumber",
                "code": "DUPLICATE_EMPLOYEE_NUMBER",
                "message": "الرقم الوظيفي مستخدم مسبقاً"
            }
        ]
    }

يجب توحيد شكل الاستجابات وفق ملف VALIDATION-AND-RESPONSES.md.

## 24. HTTP Status Codes

| Code | الوصف | الاستخدام |
|---|---|---|
| 200 | OK | نجاح الطلب |
| 201 | Created | إنشاء سجل جديد |
| 204 | No Content | نجاح العملية دون محتوى |
| 400 | Bad Request | بيانات طلب غير صحيحة |
| 401 | Unauthorized | المصادقة مفقودة أو غير صالحة |
| 403 | Forbidden | عدم امتلاك الصلاحية |
| 404 | Not Found | المورد غير موجود |
| 409 | Conflict | تعارض في البيانات |
| 422 | Unprocessable Content | مخالفة قواعد التحقق عند اعتماد هذا الرمز |
| 429 | Too Many Requests | تجاوز الحد المسموح للطلبات |
| 500 | Internal Server Error | خطأ داخلي في الخادم |
| 503 | Service Unavailable | الخدمة غير متاحة مؤقتاً |

## 25. معايير الأمان

- حماية جميع المسارات التي تتطلب تسجيل الدخول.
- التحقق من صلاحية كل عملية.
- التحقق من نطاق الوصول لكل سجل.
- عدم الاعتماد على معرف المستخدم المرسل من الواجهة لتحديد الهوية.
- عدم إرجاع Entities مباشرة.
- استخدام DTOs.
- منع تعديل الحقول غير المصرح بها.
- عدم كشف تفاصيل قاعدة البيانات.
- عدم تضمين الأسرار داخل الاستجابات.
- تطبيق Rate Limiting عند الحاجة.
- التحقق من جميع Query Parameters.
- استخدام HTTPS.

## 26. توثيق Swagger وOpenAPI

يجب توثيق كل Endpoint بالمعلومات التالية:

- اسم العملية.
- وصف الوظيفة.
- HTTP Method.
- Route.
- Request Parameters.
- Request Body.
- Response Body.
- HTTP Status Codes.
- الصلاحيات المطلوبة.
- أمثلة الطلبات.
- أمثلة الاستجابات.
- حالات الأخطاء المتوقعة.

## 27. الاختبارات المطلوبة

- اختبار الطلبات الصحيحة.
- اختبار البيانات المفقودة.
- اختبار البيانات غير الصحيحة.
- اختبار السجلات غير الموجودة.
- اختبار البيانات المكررة.
- اختبار تسجيل الدخول.
- اختبار انتهاء الجلسة.
- اختبار الصلاحيات.
- اختبار نطاق الوصول إلى البيانات.
- اختبار البحث والتصفية.
- اختبار تقسيم الصفحات.
- اختبار حسابات التقييم.
- اختبار النتائج الشهرية.
- اختبار التقارير.
- اختبار معالجة الأخطاء.
- اختبار سلامة البيانات بعد التعديل.

## 28. تعليمات مساعد البرمجة AI

عند إنشاء أو تعديل أي Endpoint يجب الالتزام بالتالي:

1. قراءة ملف requirements.md.
2. قراءة ملف Business Rules.md.
3. مراجعة ملفات المعمارية.
4. مراجعة المسارات الموجودة في المشروع.
5. عدم إنشاء Endpoint مكرر.
6. عدم تغيير المسارات الموجودة دون مراجعة تأثير التغيير.
7. الالتزام بمعايير REST API.
8. استخدام DTOs المناسبة.
9. تنفيذ منطق العمل داخل Services.
10. تطبيق Validation قبل حفظ البيانات.
11. تطبيق Authentication وAuthorization.
12. توحيد الاستجابات.
13. استخدام Async/Await.
14. تمرير CancellationToken عند الحاجة.
15. توثيق المسارات باستخدام OpenAPI.
16. مراعاة التكامل مع Blazor.
17. عدم إنشاء عمليات حذف مادي دون اعتماد.
18. عدم تنفيذ ميزات غير معتمدة في المتطلبات.
19. تشغيل الاختبارات ذات العلاقة.
20. التحقق من نجاح Build.
21. تحديث التوثيق بعد التعديلات.
22. توضيح أي تعارض أو متطلبات غير مكتملة.

## 29. المراجع

- [Requirements](../requirements.md)
- [Business Rules](../Business%20Rules.md)
- [Acceptance Criteria](../ACCEPTANCE-CRITERIA.md)
- [API Architecture](./ARCHITECTURE.md)
- [Authentication and Authorization](./AUTHENTICATION-AND-AUTHORIZATION.md)
- [Coding Standards](./CODING-STANDARDS.md)
- [Error Handling](./ERROR-HANDLING.md)
- [Models and Mapping](./MODELS-AND-MAPPING.md)
- [Services](./SERVICES.md)
- [Validation and Responses](./VALIDATION-AND-RESPONSES.md)
- [Web API Integration](../Web/API-INTEGRATION.md)
- [Security](../SECURITY.md)
- [Testing](../TESTING.md)