# SCSS Standards
# معايير كتابة وتنظيم تنسيقات الواجهات

## 1. الهدف (Purpose)

توحيد آلية كتابة وتنظيم وإدارة ملفات SCSS داخل مشروعي QA.Web وQA.Web.Client، لضمان تناسق التصميم وسهولة الصيانة وإعادة استخدام التنسيقات وتحسين الأداء ودعم اللغة العربية واتجاه RTL.

## 2. نطاق التطبيق (Scope)

تطبق هذه المعايير على:

- Global Styles.
- Component Styles.
- Page Styles.
- Layout Styles.
- CSS Isolation.
- SCSS Variables.
- CSS Custom Properties.
- Mixins.
- Functions.
- Design Tokens.
- Responsive Design.
- RTL Support.
- Animations.
- Transitions.
- Themes.
- Accessibility Styles.

## 3. التقنيات المعتمدة والمقترحة

- SCSS.
- Dart Sass.
- CSS3.
- CSS Custom Properties.
- CSS Grid.
- Flexbox.
- CSS Isolation.
- CSS Logical Properties.
- Media Queries.
- Container Queries عند الحاجة.
- Blazor Interactive Auto.

يتم تحديد آلية تحويل SCSS إلى CSS بعد مراجعة أدوات البناء الموجودة فعلياً داخل المشروع.

## 4. المبادئ الأساسية (Core Principles)

- الالتزام بنظام التصميم المعتمد.
- فصل التنسيقات عن منطق البرمجة.
- استخدام مصدر مركزي لقيم التصميم.
- تجنب تكرار التنسيقات.
- إعادة استخدام المتغيرات والمكونات.
- المحافظة على قابلية القراءة والصيانة.
- تقليل تعقيد CSS Selectors.
- دعم اللغة العربية واتجاه RTL.
- دعم مختلف أحجام الشاشات.
- تقليل الاعتماد على التنسيقات الخارجية.
- استخدام CSS Isolation عند ملاءمته.
- تجنب استخدام !important دون مبرر.
- تجنب التنسيقات المباشرة Inline Styles إلا للحالات الديناميكية المبررة.
- عدم إنشاء تنسيقات أو ملفات غير مستخدمة.
- المحافظة على توافق التنسيقات مع Blazor Interactive Auto.

## 5. الهيكل التنظيمي لملفات SCSS

الهيكل المقترح للتنسيقات العامة داخل QA.Web:

QA.Web/
└── Styles/
    ├── abstracts/
    │   ├── _index.scss
    │   ├── _variables.scss
    │   ├── _colors.scss
    │   ├── _typography.scss
    │   ├── _spacing.scss
    │   ├── _breakpoints.scss
    │   ├── _mixins.scss
    │   ├── _functions.scss
    │   ├── _shadows.scss
    │   ├── _radius.scss
    │   └── _z-index.scss
    ├── base/
    │   ├── _reset.scss
    │   ├── _base.scss
    │   ├── _fonts.scss
    │   ├── _typography.scss
    │   └── _accessibility.scss
    ├── layout/
    │   ├── _app-layout.scss
    │   ├── _sidebar.scss
    │   ├── _header.scss
    │   ├── _content.scss
    │   └── _grid.scss
    ├── components/
    │   ├── _buttons.scss
    │   ├── _forms.scss
    │   ├── _tables.scss
    │   ├── _cards.scss
    │   ├── _badges.scss
    │   ├── _dialogs.scss
    │   ├── _alerts.scss
    │   └── _pagination.scss
    ├── utilities/
    │   ├── _spacing.scss
    │   ├── _display.scss
    │   ├── _flex.scss
    │   ├── _text.scss
    │   └── _visibility.scss
    ├── themes/
    │   ├── _light.scss
    │   └── _dark.scss
    └── app.scss

مجلد الملفات الناتجة:

QA.Web/
└── wwwroot/
    └── css/
        └── app.css

القواعد:

- هذا الهيكل يمثل تنظيماً مستهدفاً قابلاً للتبسيط.
- يتم إنشاء الملفات عند الحاجة الفعلية إليها فقط.
- لا يتم إنشاء ملف مستقل لكل قيمة تصميمية إذا أمكن تجميع القيم المرتبطة بصورة واضحة.
- لا يتم إنشاء ملفات الوضع الداكن قبل اعتماد الميزة.
- لا يتم تكرار تنسيقات المكونات المعزولة داخل التنسيقات العامة.
- يتم الاحتفاظ بملفات SCSS المصدرية خارج wwwroot عند ملاءمة ذلك لآلية البناء.
- يتم تقديم ملفات CSS الناتجة للمتصفح.
- يمنع تعديل ملفات CSS المولدة آلياً بصورة مباشرة.

## 6. مسؤوليات مجلدات SCSS

### abstracts

يحتوي على القيم والأدوات التي تساعد في كتابة التنسيقات.

يتضمن:

- المتغيرات.
- الألوان.
- المسافات.
- أحجام الخطوط.
- نقاط التوقف.
- Mixins.
- Functions.
- الظلال.
- الحواف.
- مستويات الطبقات.

يفضل ألا ينتج هذا المجلد قواعد CSS فعلية إلا عند استدعائها بصورة مقصودة.

### base

يحتوي على التنسيقات الأساسية المشتركة.

يتضمن:

- إعدادات HTML.
- إعدادات Body.
- الخطوط.
- تنسيقات النصوص.
- إعادة ضبط التنسيقات.
- إعدادات إمكانية الوصول.
- الاتجاه الافتراضي للواجهة.

### layout

يحتوي على التنسيقات المرتبطة بالهيكل العام للنظام.

يتضمن:

- القائمة الجانبية.
- الشريط العلوي.
- منطقة المحتوى.
- توزيع الصفحات.
- الشبكة العامة.
- التخطيطات المتجاوبة.

### components

يحتوي على التنسيقات المشتركة التي تحتاج إليها عدة مكونات ولا يناسب وضعها داخل CSS Isolation.

### utilities

يحتوي على فئات مساعدة محدودة قابلة لإعادة الاستخدام.

يمنع تحويل هذا المجلد إلى مكتبة ضخمة من الفئات غير المستخدمة.

### themes

يحتوي على تعريف القيم البصرية الخاصة بالهوية والوضع اللوني المعتمد.

### app.scss

يمثل نقطة التجميع الرئيسية لملفات التنسيق العامة.

## 7. معايير تسمية الملفات (File Naming)

- استخدام الأحرف الإنجليزية الصغيرة.
- استخدام kebab-case.
- استخدام البادئة _ لملفات SCSS الجزئية Partials.
- استخدام أسماء واضحة تعبر عن مسؤولية الملف.
- تجنب المسافات داخل أسماء الملفات.
- مطابقة أسماء ملفات التنسيقات المعزولة مع أسماء مكونات Blazor.

### أمثلة صحيحة

- _variables.scss
- _colors.scss
- _mixins.scss
- _breakpoints.scss
- _data-table.scss
- _form-controls.scss
- _dashboard-card.scss
- app.scss
- EmployeeForm.razor.scss
- AppButton.razor.scss

### أمثلة غير معتمدة

- style1.scss
- new-style.scss
- final-final.scss
- custom123.scss
- My Styles.scss
- test.scss

## 8. تنظيم الاستيراد (SCSS Modules)

يتم استخدام نظام Sass Modules لتنظيم الاعتماديات بين الملفات.

- استخدام @use.
- استخدام @forward.
- استخدام Namespaces واضحة.
- تجنب استخدام @import القديم في ملفات Sass الجديدة.
- منع الاستيراد الدائري.
- منع استيراد الملفات العامة بالكامل داخل كل مكون.
- فصل الملفات التي تنتج CSS عن الملفات التي تحتوي على أدوات ومتغيرات فقط.

### مثال لملف abstracts/_index.scss

~~~scss
@forward "colors";
@forward "spacing";
@forward "typography";
@forward "breakpoints";
@forward "mixins";
@forward "functions";
@forward "radius";
@forward "shadows";
~~~

### مثال لملف app.scss

~~~scss
@use "themes/light";

@use "base/reset";
@use "base/fonts";
@use "base/base";
@use "base/typography";
@use "base/accessibility";

@use "layout/app-layout";
@use "layout/sidebar";
@use "layout/header";
@use "layout/content";
@use "layout/grid";

@use "components/buttons";
@use "components/forms";
@use "components/tables";
@use "components/cards";

@use "utilities/spacing";
@use "utilities/display";
@use "utilities/text";
~~~

يتم تضمين الملفات الموجودة والمستخدمة فعلياً فقط.

## 9. نظام متغيرات التصميم (Design Tokens)

يعتبر ملف DESIGN-SYSTEM.md المرجع الرئيسي للقيم البصرية المعتمدة.

تستخدم CSS Custom Properties للقيم التي تحتاج إلى المشاركة بين المكونات أو التغيير أثناء التشغيل.

تستخدم SCSS Variables للقيم التي تحتاج إليها عملية التجميع مثل نقاط التوقف وأدوات Sass.

القيم التالية مقترحة وفق نظام التصميم الأولي للمشروع، ويتم تحديثها بعد اعتماد الهوية البصرية النهائية.

### متغيرات الألوان

~~~scss
:root {
    --color-primary: #2563eb;
    --color-primary-hover: #1d4ed8;
    --color-primary-active: #1e40af;
    --color-primary-light: #eff6ff;

    --color-secondary: #0f766e;
    --color-secondary-light: #f0fdfa;

    --color-background: #f8fafc;
    --color-surface: #ffffff;
    --color-surface-muted: #f1f5f9;

    --color-text-primary: #0f172a;
    --color-text-secondary: #475569;
    --color-text-muted: #64748b;

    --color-border: #e2e8f0;
    --color-border-control: #64748b;
    --color-focus: #2563eb;

    --color-success: #166534;
    --color-success-background: #dcfce7;

    --color-warning: #92400e;
    --color-warning-background: #fef3c7;

    --color-danger: #991b1b;
    --color-danger-background: #fee2e2;

    --color-info: #1e40af;
    --color-info-background: #dbeafe;

    --color-sidebar: #0f172a;
    --color-sidebar-text: #cbd5e1;
    --color-sidebar-active: #1e40af;
}
~~~

### متغيرات الخطوط

~~~scss
:root {
    --font-family-arabic:
        "IBM Plex Sans Arabic",
        Arial,
        sans-serif;

    --font-family-english:
        "Inter",
        Arial,
        sans-serif;

    --font-size-xs: 0.8125rem;
    --font-size-sm: 0.875rem;
    --font-size-base: 1rem;
    --font-size-lg: 1.125rem;
    --font-size-xl: 1.375rem;
    --font-size-2xl: 1.75rem;
    --font-size-3xl: 2rem;

    --font-weight-regular: 400;
    --font-weight-medium: 500;
    --font-weight-semibold: 600;
    --font-weight-bold: 700;

    --line-height-heading: 1.4;
    --line-height-body: 1.7;
    --line-height-control: 1.5;
}
~~~

### متغيرات المسافات

~~~scss
:root {
    --space-0: 0;
    --space-1: 0.25rem;
    --space-2: 0.5rem;
    --space-3: 0.75rem;
    --space-4: 1rem;
    --space-5: 1.25rem;
    --space-6: 1.5rem;
    --space-7: 1.75rem;
    --space-8: 2rem;
    --space-10: 2.5rem;
    --space-12: 3rem;
    --space-16: 4rem;
}
~~~

### متغيرات الحواف

~~~scss
:root {
    --radius-none: 0;
    --radius-xs: 4px;
    --radius-sm: 6px;
    --radius-md: 8px;
    --radius-lg: 12px;
    --radius-xl: 16px;
    --radius-full: 9999px;
}
~~~

### متغيرات الظلال

~~~scss
:root {
    --shadow-sm:
        0 1px 2px rgba(15, 23, 42, 0.05);

    --shadow-md:
        0 4px 8px rgba(15, 23, 42, 0.08);

    --shadow-lg:
        0 10px 24px rgba(15, 23, 42, 0.12);

    --shadow-overlay:
        0 20px 48px rgba(15, 23, 42, 0.16);
}
~~~

### متغيرات الحركة

~~~scss
:root {
    --transition-fast: 100ms;
    --transition-normal: 180ms;
    --transition-medium: 250ms;
    --transition-slow: 350ms;

    --ease-default: ease-in-out;
}
~~~

### متغيرات التخطيط

~~~scss
:root {
    --sidebar-width: 260px;
    --sidebar-collapsed-width: 76px;
    --header-height: 64px;
    --page-padding: 24px;
    --card-padding: 24px;
    --control-height: 44px;
    --grid-gap: 24px;
}
~~~

## 10. قواعد استخدام المتغيرات

- استخدام المتغيرات المركزية في جميع المكونات.
- منع تكرار تعريف المتغير نفسه داخل عدة ملفات.
- استخدام أسماء دلالية تصف الغرض من القيمة.
- عدم كتابة الألوان الثابتة داخل المكونات عند توفر متغير مناسب.
- عدم إنشاء متغيرات متطابقة بأسماء مختلفة دون حاجة.
- تجنب تغيير المتغيرات العامة داخل نطاق مكون دون مبرر.
- تحديث ملف DESIGN-SYSTEM.md عند تعديل القيم المعتمدة.
- المحافظة على إمكانية تغيير الهوية البصرية من خلال مصدر مركزي.

### مثال معتمد

~~~scss
.employee-card {
    background-color: var(--color-surface);
    color: var(--color-text-primary);
    padding: var(--space-6);
    border-radius: var(--radius-lg);
    border: 1px solid var(--color-border);
    box-shadow: var(--shadow-sm);
}
~~~

### مثال يجب تجنبه عند توفر المتغيرات

~~~scss
.employee-card {
    background-color: #ffffff;
    color: #0f172a;
    padding: 24px;
    border-radius: 12px;
}
~~~

## 11. معايير تسمية CSS Classes

يعتمد المشروع أسلوب BEM عند ملاءمته لتنظيم أسماء الفئات.

BEM:

- Block.
- Element.
- Modifier.

### مثال

~~~scss
.employee-card {
    padding: var(--space-4);

    &__header {
        display: flex;
        align-items: center;
        gap: var(--space-2);
    }

    &__title {
        font-weight: var(--font-weight-semibold);
    }

    &__description {
        color: var(--color-text-secondary);
    }

    &--active {
        border-color: var(--color-primary);
    }

    &--disabled {
        background-color: var(--color-surface-muted);
    }
}
~~~

### أمثلة لأسماء الفئات

- employee-card
- employee-card__header
- employee-card__title
- employee-card__content
- employee-card--active
- evaluation-table
- evaluation-table__row
- evaluation-table__score
- kpi-badge
- kpi-badge--success
- kpi-badge--danger
- dashboard-summary
- dashboard-summary__value

القواعد:

- استخدام أسماء دلالية.
- تجنب الأسماء المرتبطة بلون أو موقع مؤقت.
- تجنب الأسماء المختصرة غير الواضحة.
- عدم استخدام أسماء عامة جداً قد تسبب تعارضات.
- المحافظة على نمط تسمية موحد.
- عدم فرض BEM على العناصر البسيطة عندما يزيد التعقيد دون فائدة.

## 12. التداخل داخل SCSS (Nesting)

- استخدام التداخل لتحسين تنظيم التنسيقات.
- يفضل عدم تجاوز ثلاثة مستويات من التداخل.
- تجنب التداخل المرتبط بهيكل HTML بصورة مفرطة.
- استخدام & للحالات والمعدلات.
- تجنب كتابة Selectors طويلة ومعقدة.
- تجنب رفع Specificity دون حاجة.
- فصل الأجزاء المستقلة إلى فئات واضحة.

### مثال معتمد

~~~scss
.app-button {
    background-color: var(--color-primary);
    color: var(--color-surface);

    &:hover:not(:disabled) {
        background-color: var(--color-primary-hover);
    }

    &:disabled {
        cursor: not-allowed;
        background-color: var(--color-surface-muted);
        color: var(--color-text-secondary);
    }

    &__icon {
        inline-size: 20px;
        block-size: 20px;
    }
}
~~~

### مثال يجب تجنبه

~~~scss
.page {
    .container {
        .content {
            .card {
                .header {
                    .title {
                        color: red;
                    }
                }
            }
        }
    }
}
~~~

## 13. استخدام Mixins

تستخدم Mixins لتجميع القواعد المتكررة التي تتطلب مرونة أو معاملات.

أمثلة:

- Flex Alignment.
- Text Ellipsis.
- Responsive Breakpoints.
- Focus Ring.
- Shared Layout Patterns.

### مثال للمحاذاة

~~~scss
@mixin flex-center {
    display: flex;
    align-items: center;
    justify-content: center;
}
~~~

### مثال لقص النصوص الطويلة

~~~scss
@mixin text-ellipsis {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
}
~~~

يجب توفير وسيلة لعرض النص الكامل عندما تكون المعلومات المقصوصة مهمة للمستخدم.

### مثال لمؤشر التركيز

~~~scss
@mixin focus-ring {
    outline: 2px solid var(--color-focus);
    outline-offset: 3px;
}
~~~

### مثال للاستخدام

~~~scss
@use "../abstracts/mixins" as mixins;

.app-icon-button {
    @include mixins.flex-center;

    &:focus-visible {
        @include mixins.focus-ring;
    }
}
~~~

القواعد:

- إنشاء Mixins للأنماط المتكررة فعلياً.
- منع إنشاء Mixins معقدة دون حاجة.
- عدم استخدام Mixins لتكرار كميات كبيرة من CSS.
- تفضيل المتغيرات عند الحاجة إلى مشاركة قيمة واحدة فقط.
- مراجعة ملفات CSS الناتجة للتأكد من عدم وجود تضخم غير ضروري.

## 14. استخدام Functions

تستخدم SCSS Functions للعمليات الحسابية المتكررة الخاصة بالتصميم.

### مثال لتحويل القيم الرقمية من px إلى rem

~~~scss
@use "sass:math";

@function rem($pixels) {
    @return math.div($pixels, 16) * 1rem;
}
~~~

### مثال للاستخدام

~~~scss
@use "../abstracts/functions" as functions;

.page-title {
    font-size: functions.rem(28);
}
~~~

القواعد:

- تحديد الغرض من كل دالة.
- تحديد نوع القيم المقبولة عند الحاجة.
- تجنب العمليات الحسابية غير الضرورية.
- منع استخدام SCSS Functions لتنفيذ قواعد العمل الخاصة بالنظام.
- استخدام الدوال للتنسيقات والحسابات البصرية فقط.

## 15. التنسيقات العامة (Global Styles)

تستخدم التنسيقات العامة للخصائص المشتركة على مستوى النظام.

### التنسيقات الأساسية المقترحة

~~~scss
*,
*::before,
*::after {
    box-sizing: border-box;
}

html {
    font-size: 100%;
    min-block-size: 100%;
}

body {
    margin: 0;
    min-block-size: 100vh;

    font-family: var(--font-family-arabic);
    font-size: var(--font-size-base);
    line-height: var(--line-height-body);

    color: var(--color-text-primary);
    background-color: var(--color-background);
}

button,
input,
select,
textarea {
    font: inherit;
}

img,
svg {
    max-inline-size: 100%;
}

a {
    color: var(--color-primary);
}

:focus-visible {
    outline: 2px solid var(--color-focus);
    outline-offset: 3px;
}
~~~

القواعد:

- عدم تطبيق قواعد عامة تؤثر على مكونات مستقلة دون داعٍ.
- عدم تعطيل خصائص المتصفح الافتراضية المتعلقة بإمكانية الوصول دون بديل مناسب.
- عدم إزالة مؤشرات التركيز.
- عدم التأثير على تنسيقات المكتبات الخارجية بصورة غير مقصودة.
- عدم استخدام overflow: hidden على الصفحة لإخفاء أخطاء التخطيط.

## 16. CSS Isolation في Blazor

يستخدم CSS Isolation لعزل التنسيقات الخاصة بكل مكون.

مثال:

EmployeeForm.razor
EmployeeForm.razor.cs
EmployeeForm.razor.scss
EmployeeForm.razor.css

آلية العمل المقترحة:

1. كتابة التنسيقات داخل EmployeeForm.razor.scss.
2. تحويل SCSS إلى EmployeeForm.razor.css.
3. تنفيذ التحويل قبل معالجة CSS Isolation في Blazor.
4. السماح لنظام البناء بمعالجة ملف CSS المعزول.
5. التأكد من تحميل حزمة التنسيقات الناتجة في التطبيق.

القواعد:

- التأكد من توفر آلية التحويل قبل إنشاء ملفات .razor.scss.
- عدم افتراض أن Blazor يحول SCSS تلقائياً.
- استخدام ملفات .razor.css مباشرة عند عدم توفر آلية SCSS إلى حين اعتمادها.
- منع تعديل ملفات CSS الناتجة يدوياً عند توليدها آلياً.
- عدم استيراد app.scss بالكامل داخل كل مكون.
- استخدام CSS Custom Properties المشتركة داخل المكونات المعزولة.
- تجنب تكرار التنسيقات العامة داخل الملفات المعزولة.
- استخدام ::deep عند الحاجة الفعلية إلى تنسيق عناصر داخل مكون فرعي.
- التأكد من وجود عنصر HTML أب مناسب عند استخدام ::deep.
- تجنب الاعتماد المفرط على ::deep.
- عدم الاعتماد على معرفات CSS Isolation المولدة آلياً داخل الكود.
- التحقق من تحميل تنسيقات QA.Web.Client داخل التطبيق المستضيف.

## 17. ترتيب خصائص CSS

يفضل ترتيب الخصائص داخل كل فئة وفق التسلسل التالي:

1. Positioning.
2. Display and Layout.
3. Dimensions.
4. Margin and Padding.
5. Borders.
6. Background.
7. Typography.
8. Colors.
9. Shadows.
10. Transform.
11. Transitions.
12. Interaction States.
13. Responsive Rules.

### مثال

~~~scss
.app-card {
    position: relative;

    display: flex;
    flex-direction: column;
    gap: var(--space-4);

    inline-size: 100%;
    min-inline-size: 0;

    padding: var(--space-6);

    border: 1px solid var(--color-border);
    border-radius: var(--radius-lg);

    background-color: var(--color-surface);

    font-size: var(--font-size-base);
    font-weight: var(--font-weight-regular);

    color: var(--color-text-primary);

    box-shadow: var(--shadow-sm);

    transition:
        border-color var(--transition-normal)
        var(--ease-default);
}
~~~

## 18. دعم اللغة العربية واتجاه RTL

يجب دعم اتجاه RTL بصورة أساسية في جميع التنسيقات.

يتم تحديد اللغة والاتجاه على مستوى HTML وفق اللغة المستخدمة.

~~~html
<html lang="ar" dir="rtl">
~~~

يفضل استخدام CSS Logical Properties بدلاً من الخصائص الاتجاهية الثابتة عندما يتعلق التنسيق باتجاه القراءة.

| الخاصية الاتجاهية | الخاصية المنطقية المقترحة |
|---|---|
| margin-left | margin-inline-start في LTR |
| margin-right | margin-inline-end في LTR |
| padding-left | padding-inline-start في LTR |
| padding-right | padding-inline-end في LTR |
| left | inset-inline-start في LTR |
| right | inset-inline-end في LTR |
| width | inline-size |
| height | block-size |
| text-align: left | text-align: start في LTR |
| text-align: right | text-align: end في LTR |

في اتجاه RTL تكون بداية السطر inline-start من الجهة اليمنى ونهايته inline-end من الجهة اليسرى.

يتم اختيار الخاصية المنطقية حسب الغرض من التنسيق.

### مثال

~~~scss
.form-field {
    padding-inline: var(--space-4);
    margin-block-end: var(--space-4);
    text-align: start;
}

.form-field__icon {
    margin-inline-end: var(--space-2);
}

.sidebar {
    inset-inline-start: 0;
}
~~~

### قواعد RTL

- دعم النصوص العربية بصورة صحيحة.
- المحافظة على اتجاه الأرقام والنسب المئوية.
- عدم عكس الصور والشعارات تلقائياً.
- عكس الأسهم الاتجاهية عند الحاجة.
- مراعاة محاذاة الأيقونات مع النصوص.
- استخدام text-align: start عند ملاءمته.
- استخدام gap بين العناصر بدلاً من الهوامش الاتجاهية المتكررة.
- استخدام dir="ltr" للحقول التي تتطلب ذلك.
- دعم النصوص المختلطة بين العربية والإنجليزية.
- عدم استخدام letter-spacing بصورة تؤثر على اتصال الحروف العربية.

## 19. التصميم المتجاوب (Responsive Design)

تعتمد التنسيقات على Mobile-First عند ملاءمة طبيعة المكون.

### نقاط التوقف المقترحة

~~~scss
$breakpoint-sm: 576px;
$breakpoint-md: 768px;
$breakpoint-lg: 992px;
$breakpoint-xl: 1200px;
$breakpoint-xxl: 1400px;
~~~

### مثال

~~~scss
@use "../abstracts/breakpoints" as bp;

.dashboard-grid {
    display: grid;
    grid-template-columns: minmax(0, 1fr);
    gap: var(--space-4);

    @media (min-width: bp.$breakpoint-md) {
        grid-template-columns:
            repeat(2, minmax(0, 1fr));
    }

    @media (min-width: bp.$breakpoint-lg) {
        grid-template-columns:
            repeat(3, minmax(0, 1fr));
    }

    @media (min-width: bp.$breakpoint-xl) {
        grid-template-columns:
            repeat(4, minmax(0, 1fr));
        gap: var(--space-6);
    }
}
~~~

قواعد التصميم المتجاوب:

- دعم الهواتف والأجهزة اللوحية والحاسوب.
- تجنب المساحات والأبعاد الثابتة غير الضرورية.
- استخدام Grid وFlexbox لتنظيم المحتوى.
- منع تجاوز العناصر لعرض الشاشة.
- استخدام min-inline-size: 0 عند الحاجة داخل عناصر Grid وFlex.
- دعم النصوص الطويلة.
- مراعاة تغيير حجم الخط.
- المحافظة على وضوح الإجراءات الرئيسية.
- دعم التمرير الداخلي للجداول الكبيرة.
- عدم إخفاء بيانات أساسية بسبب صغر الشاشة.
- استخدام Container Queries عند الحاجة إلى استجابة المكون لمساحته المتاحة.

## 20. تنسيق التخطيطات (Layout Styling)

### التخطيط الرئيسي

~~~scss
.app-layout {
    display: grid;

    grid-template-columns:
        var(--sidebar-width)
        minmax(0, 1fr);

    min-block-size: 100dvh;

    background-color: var(--color-background);

    &--collapsed {
        grid-template-columns:
            var(--sidebar-collapsed-width)
            minmax(0, 1fr);
    }
}
~~~

### منطقة المحتوى

~~~scss
.app-content {
    min-inline-size: 0;
    padding: var(--page-padding);
}
~~~

### الشريط العلوي

~~~scss
.app-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: var(--space-4);

    min-block-size: var(--header-height);

    padding-inline: var(--space-6);

    border-block-end:
        1px solid var(--color-border);

    background-color: var(--color-surface);
}
~~~

### القائمة الجانبية

~~~scss
.app-sidebar {
    display: flex;
    flex-direction: column;

    min-block-size: 100dvh;

    background-color: var(--color-sidebar);
    color: var(--color-sidebar-text);
}
~~~

يجب استكمال التنسيقات المتجاوبة للقائمة الجانبية والتحكم في حالتها وفق تصميم Layout المعتمد.

## 21. تنسيق الأزرار (Button Styling)

~~~scss
.app-button {
    display: inline-flex;
    align-items: center;
    justify-content: center;

    gap: var(--space-2);

    min-block-size: var(--control-height);

    padding-inline: var(--space-4);
    padding-block: var(--space-2);

    border: 1px solid transparent;
    border-radius: var(--radius-md);

    font-weight: var(--font-weight-semibold);

    cursor: pointer;

    transition:
        background-color var(--transition-normal),
        border-color var(--transition-normal),
        color var(--transition-normal);

    &--primary {
        background-color: var(--color-primary);
        color: var(--color-surface);

        &:hover:not(:disabled) {
            background-color:
                var(--color-primary-hover);
        }

        &:active:not(:disabled) {
            background-color:
                var(--color-primary-active);
        }
    }

    &--secondary {
        background-color: var(--color-surface);
        border-color: var(--color-border-control);
        color: var(--color-text-primary);
    }

    &--danger {
        background-color: var(--color-danger);
        color: var(--color-surface);
    }

    &:focus-visible {
        outline: 2px solid var(--color-focus);
        outline-offset: 3px;
    }

    &:disabled {
        background-color: var(--color-surface-muted);
        color: var(--color-text-secondary);
        cursor: not-allowed;
    }
}
~~~

القواعد:

- استخدام فئات موحدة للأزرار.
- دعم جميع حالات التفاعل.
- توحيد ارتفاع الأزرار.
- عدم تغيير شكل الزر عند التحميل بصورة تؤثر على التخطيط.
- المحافظة على وضوح النصوص.
- التحقق من التباين لكل نوع من أنواع الأزرار.

## 22. تنسيق حقول الإدخال (Form Styling)

~~~scss
.form-field {
    display: flex;
    flex-direction: column;

    gap: var(--space-2);

    &__label {
        color: var(--color-text-primary);

        font-size: var(--font-size-sm);
        font-weight: var(--font-weight-medium);
    }

    &__control {
        inline-size: 100%;
        min-block-size: var(--control-height);

        padding-inline: var(--space-3);
        padding-block: var(--space-2);

        border: 1px solid var(--color-border-control);
        border-radius: var(--radius-md);

        background-color: var(--color-surface);
        color: var(--color-text-primary);

        font-size: var(--font-size-base);

        &:focus {
            border-color: var(--color-focus);
            outline: 2px solid var(--color-focus);
            outline-offset: 2px;
        }

        &:disabled {
            background-color:
                var(--color-surface-muted);

            cursor: not-allowed;
        }
    }

    &__error {
        color: var(--color-danger);
        font-size: var(--font-size-xs);
    }

    &__helper {
        color: var(--color-text-secondary);
        font-size: var(--font-size-xs);
    }

    &--invalid &__control {
        border-color: var(--color-danger);
    }
}
~~~

القواعد:

- عرض عنوان الحقل بصورة واضحة.
- عرض رسالة الخطأ قرب الحقل.
- توحيد ارتفاع الحقول المتشابهة.
- دعم حالات Focus وDisabled وReadOnly وError.
- عدم استخدام اللون وحده لتوضيح الخطأ.
- دعم النصوص العربية الطويلة.
- المحافظة على توافق التنسيقات مع EditForm ومكونات Blazor.

## 23. تنسيق الجداول (Table Styling)

~~~scss
.table-container {
    inline-size: 100%;
    overflow-x: auto;

    border: 1px solid var(--color-border);
    border-radius: var(--radius-lg);

    background-color: var(--color-surface);
}

.data-table {
    inline-size: 100%;
    border-collapse: collapse;

    font-size: var(--font-size-sm);

    th,
    td {
        padding-block: var(--space-3);
        padding-inline: var(--space-4);

        text-align: start;
        vertical-align: middle;

        border-block-end:
            1px solid var(--color-border);
    }

    th {
        background-color: var(--color-surface-muted);

        color: var(--color-text-primary);

        font-weight: var(--font-weight-semibold);
    }

    tbody tr:hover {
        background-color: var(--color-background);
    }

    &__number {
        font-variant-numeric: tabular-nums;
        white-space: nowrap;
    }

    &__actions {
        display: flex;
        align-items: center;
        gap: var(--space-2);
    }
}
~~~

القواعد:

- توحيد تنسيق جداول النظام.
- المحافظة على وضوح رؤوس الأعمدة.
- دعم محاذاة القيم الرقمية.
- المحافظة على وضوح النسب المئوية.
- السماح بالتمرير داخل الجدول عند الحاجة.
- تجنب استخدام ارتفاع ثابت للصفوف التي تحتوي على نصوص طويلة.
- دعم الجداول الفارغة وحالات التحميل.
- عدم إخفاء البيانات المهمة على الشاشات الصغيرة.
- تجنب التأثير على الجداول الموجودة خارج نطاق المكون.

## 24. تنسيق حالات الالتزام والتقييم

يجب أن تعتمد حالات العرض على القيم المعتمدة من الباك إند.

~~~scss
.status-badge {
    display: inline-flex;
    align-items: center;
    justify-content: center;

    gap: var(--space-1);

    padding-block: var(--space-1);
    padding-inline: var(--space-3);

    border-radius: var(--radius-sm);

    font-size: var(--font-size-xs);
    font-weight: var(--font-weight-medium);

    &--compliant {
        background-color:
            var(--color-success-background);

        color: var(--color-success);
    }

    &--non-compliant {
        background-color:
            var(--color-danger-background);

        color: var(--color-danger);
    }

    &--not-evaluated {
        background-color:
            var(--color-surface-muted);

        color: var(--color-text-secondary);
    }

    &--warning {
        background-color:
            var(--color-warning-background);

        color: var(--color-warning);
    }
}
~~~

القواعد:

- استخدام أسماء الفئات للدلالة على الحالة.
- عدم تحديد قواعد حساب الالتزام داخل SCSS.
- عدم تثبيت حدود الدرجات أو المستهدفات داخل ملفات التنسيق.
- التمييز بين عدم الالتزام وعدم وجود تقييم.
- إظهار النص المناسب بجانب اللون.
- توحيد الألوان بين البطاقات والجداول والتقارير.

## 25. مستويات الطبقات (Z-Index System)

تستخدم مستويات مركزية لتنظيم العناصر المتداخلة.

القيم المقترحة:

~~~scss
$z-index-base: 0;
$z-index-dropdown: 100;
$z-index-sticky: 200;
$z-index-header: 300;
$z-index-sidebar: 400;
$z-index-backdrop: 500;
$z-index-modal: 600;
$z-index-popover: 700;
$z-index-tooltip: 800;
$z-index-toast: 900;
~~~

القواعد:

- توحيد مستويات الطبقات.
- عدم استخدام أرقام عشوائية مرتفعة.
- مراعاة Stacking Context.
- تجنب إنشاء طبقات غير ضرورية.
- اختبار النوافذ المنبثقة والقوائم المنسدلة معاً.
- التأكد من عدم ظهور عناصر خلف النوافذ بصورة غير مقصودة.
- عدم الاعتماد على زيادة Z-Index لعلاج أخطاء معمارية في التخطيط.

## 26. الحركة والانتقالات (Animations and Transitions)

تستخدم الحركة لتحسين تجربة التفاعل وتوضيح تغير حالة العناصر.

الاستخدامات المناسبة:

- فتح وإغلاق القائمة الجانبية.
- ظهور النوافذ المنبثقة.
- تغير حالات الأزرار.
- ظهور التنبيهات.
- مؤشرات التحميل.
- تحديث مؤشرات التقدم.

### مثال

~~~scss
@keyframes fade-in {
    from {
        opacity: 0;
        transform: translateY(4px);
    }

    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.fade-in {
    animation:
        fade-in
        var(--transition-normal)
        var(--ease-default);
}
~~~

### دعم تقليل الحركة

~~~scss
@media (prefers-reduced-motion: reduce) {
    .fade-in {
        animation: none;
    }

    .app-button,
    .app-sidebar,
    .app-card {
        transition: none;
    }
}
~~~

القواعد:

- استخدام حركات قصيرة وبسيطة.
- تجنب الحركات المبالغ فيها.
- عدم استخدام transition: all دون حاجة.
- تفضيل transform وopacity للحركات المناسبة.
- المحافظة على استقرار التخطيط.
- دعم prefers-reduced-motion في جميع المكونات المتحركة.
- عدم الاعتماد على الحركة وحدها لتوضيح الحالة.

## 27. الوضع الداكن (Dark Mode)

يتم تجهيز التنسيقات بحيث تسمح بإضافة الوضع الداكن مستقبلاً عند اعتماده.

القواعد:

- استخدام CSS Custom Properties للألوان.
- تجنب تثبيت الألوان داخل المكونات.
- فصل ألوان الهوية عن ألوان الحالات.
- استخدام متغيرات دلالية.
- المحافظة على إمكانية تغيير Theme من مصدر مركزي.
- اختبار جميع حالات المكونات عند إضافة الوضع الداكن.
- عدم تنفيذ الوضع الداكن قبل اعتماده.

## 28. تنسيقات الطباعة (Print Styles)

تجهز تنسيقات الطباعة عند اعتماد التقارير القابلة للطباعة.

### مثال

~~~scss
@media print {
    .app-sidebar,
    .app-header,
    .no-print,
    .table-actions {
        display: none;
    }

    .app-layout {
        display: block;
    }

    .app-content {
        padding: 0;
    }

    .app-card {
        box-shadow: none;
    }

    .table-container {
        overflow: visible;
    }

    .data-table {
        inline-size: 100%;
    }

    .data-table thead {
        display: table-header-group;
    }

    .data-table tr {
        break-inside: avoid;
    }
}
~~~

القواعد:

- إخفاء عناصر التنقل غير المطلوبة في الطباعة.
- المحافظة على اتجاه اللغة العربية.
- المحافظة على وضوح الجداول.
- منع قص البيانات عند الطباعة.
- إظهار عناوين التقارير والفترات الزمنية.
- المحافظة على وضوح الأرقام والنسب.
- تجنب الاعتماد على ألوان الخلفيات وحدها.
- اختبار التقارير متعددة الصفحات.
- مراعاة أحجام الورق المعتمدة لكل تقرير.

## 29. آلية تجميع SCSS (Build Process)

يجب اعتماد آلية واضحة لتحويل ملفات SCSS إلى CSS.

الأداة المقترحة:

- Dart Sass.

عند اعتماد Node.js وnpm يمكن تثبيت Sass كاعتمادية تطوير.

~~~bash
npm install --save-dev sass
~~~

مثال لتحويل ملف التنسيق العام من جذر المشروع:

~~~bash
npx sass QA.Web/Styles/app.scss QA.Web/wwwroot/css/app.css
~~~

مثال للمراقبة أثناء التطوير:

~~~bash
npx sass --watch QA.Web/Styles/app.scss:QA.Web/wwwroot/css/app.css
~~~

مثال لإنتاج ملف مضغوط:

~~~bash
npx sass QA.Web/Styles/app.scss QA.Web/wwwroot/css/app.css --style=compressed --no-source-map
~~~

هذه الأوامر مقترحة عند اعتماد الهيكل المذكور وتوفر الأدوات والملفات المطلوبة.

تحويل ملفات .razor.scss المعزولة يحتاج إلى خطوة إضافية مخصصة لتحويل كل ملف إلى .razor.css قبل معالجة CSS Isolation.

القواعد:

- مراجعة أدوات البناء الحالية قبل إضافة أدوات جديدة.
- عدم إنشاء آليتين مختلفتين لتحويل الملفات نفسها.
- توثيق أوامر التطوير والبناء والنشر.
- ضمان تنفيذ التجميع قبل نشر التطبيق.
- ضمان تنفيذ تحويل الملفات المعزولة قبل مرحلة CSS Isolation.
- التأكد من فشل عملية البناء عند حدوث أخطاء SCSS المؤثرة.
- التحقق من المسارات الناتجة.
- تثبيت إصدارات الاعتماديات من خلال ملفات إدارة الحزم المعتمدة.
- عدم إضافة node_modules إلى Git.
- تحديد سياسة واضحة لتتبع ملفات CSS المولدة داخل Git.
- التأكد من إمكانية بناء المشروع من نسخة نظيفة.

## 30. تحسين الأداء (Performance Optimization)

- تقليل حجم ملفات CSS الناتجة.
- ضغط ملفات CSS عند النشر.
- إزالة التنسيقات غير المستخدمة بعد التحقق من عدم الحاجة إليها.
- تجنب تكرار الكود الناتج عن Mixins.
- تجنب تحميل ملفات CSS غير ضرورية.
- تقليل تعقيد Selectors.
- تجنب استخدام Selectors واسعة التأثير دون حاجة.
- تحسين تحميل الخطوط.
- تقليل استخدام الصور كخلفيات كبيرة.
- تجنب المؤثرات البصرية المكلفة دون مبرر.
- استخدام Asset Versioning وفق آلية المشروع.
- تجنب تكرار ملفات التنسيقات بين Server وClient.
- مراجعة الأداء على الأجهزة ذات الإمكانيات المحدودة.
- التأكد من عدم حذف الفئات التي يتم توليد أسمائها ديناميكياً عند تحسين CSS.

## 31. إمكانية الوصول (Accessibility)

- المحافظة على وضوح النصوص.
- تحقيق التباين المستهدف وفق DESIGN-SYSTEM.md.
- دعم التنقل باستخدام لوحة المفاتيح.
- توفير Focus Indicators واضحة.
- عدم استخدام outline: none دون بديل مناسب.
- عدم الاعتماد على اللون وحده.
- دعم تكبير النصوص.
- مراعاة أحجام أهداف التفاعل.
- دعم تقليل الحركة.
- المحافظة على وضوح الحقول عند حدوث الأخطاء.
- دعم الحالات Disabled وReadOnly بصورة مفهومة.
- عدم إخفاء عناصر مهمة عن التقنيات المساعدة دون سبب.
- اختبار عرض المحتوى عند التكبير وعلى الشاشات الضيقة.
- دعم إعدادات التباين المرتفع عند توفرها في بيئة المستخدم.

## 32. المحظورات (Prohibited Practices)

يمنع استخدام الممارسات التالية:

- كتابة جميع تنسيقات النظام داخل ملف واحد ضخم.
- تكرار تعريف الألوان والخطوط داخل المكونات.
- استخدام !important بصورة متكررة.
- استخدام Inline Styles دون مبرر وظيفي.
- استخدام ID Selectors لتنسيق المكونات المشتركة دون حاجة.
- إنشاء تداخلات SCSS عميقة ومعقدة.
- كتابة Selectors تعتمد على هيكل HTML هش.
- تعديل ملفات CSS المولدة آلياً بصورة مباشرة.
- تعديل ملفات مكتبات خارجية بصورة مباشرة.
- تكرار استيراد التنسيقات العامة داخل المكونات.
- استخدام أرقام Z-Index عشوائية.
- استخدام ألوان خارج الهوية المعتمدة دون مراجعة.
- إزالة مؤشرات التركيز دون بديل.
- تعطيل التمرير العام لإخفاء أخطاء التخطيط.
- إنشاء ملفات تنسيق فارغة دون حاجة.
- استخدام SCSS لتنفيذ قواعد العمل والحسابات الوظيفية.
- افتراض تنفيذ تحويل SCSS تلقائياً داخل Blazor.
- إضافة مكتبات تنسيق جديدة دون مراجعة الحاجة إليها.
- استخدام تنسيقات تتعارض مع RTL.
- استخدام CSS لإخفاء بيانات غير مصرح بها بدلاً من تطبيق الصلاحيات.

## 33. معايير الاختبار (SCSS Testing Checklist)

قبل اعتماد أي تعديل على التنسيقات:

- [ ] الالتزام بالهيكل التنظيمي للملفات.
- [ ] الالتزام بمعايير تسمية الملفات.
- [ ] الالتزام بتسمية CSS Classes.
- [ ] استخدام Design Tokens.
- [ ] عدم تكرار المتغيرات.
- [ ] عدم تكرار التنسيقات.
- [ ] التحقق من صحة مسارات @use و@forward.
- [ ] عدم وجود استيراد دائري.
- [ ] نجاح تحويل SCSS إلى CSS.
- [ ] نجاح بناء المشروع.
- [ ] التحقق من تحميل CSS الناتج.
- [ ] التحقق من CSS Isolation.
- [ ] التحقق من دعم RTL.
- [ ] التحقق من عرض النصوص العربية.
- [ ] التحقق من الأرقام والنسب المئوية.
- [ ] اختبار العرض على الهاتف.
- [ ] اختبار العرض على الأجهزة اللوحية.
- [ ] اختبار العرض على الحاسوب.
- [ ] عدم وجود تمرير أفقي غير مقصود.
- [ ] عدم وجود تداخل بين العناصر.
- [ ] اختبار حالات Hover.
- [ ] اختبار حالات Focus.
- [ ] اختبار حالات Disabled.
- [ ] اختبار حالات ReadOnly.
- [ ] اختبار حالات Validation.
- [ ] اختبار حالات Loading.
- [ ] التحقق من التباين.
- [ ] التحقق من دعم تكبير النصوص.
- [ ] التحقق من دعم تقليل الحركة.
- [ ] التحقق من عدم التأثير على المكونات الأخرى.
- [ ] التحقق من عدم وجود أخطاء تحميل ملفات التنسيق.
- [ ] مراجعة التنسيقات بعد عملية النشر عند توفر بيئة مناسبة.

## 34. تعليمات وكيل الذكاء الاصطناعي (AI Agent)

قبل إنشاء أو تعديل أي ملف SCSS أو CSS داخل المشروع:

1. اقرأ ملف AGENTS.md.
2. راجع ملف .Docs/SKILLS-MAP.md.
3. حدد نطاق المهمة الحالية.
4. اقرأ المهارات المرتبطة بالمهمة فقط.
5. راجع ملف DESIGN-SYSTEM.md.
6. راجع ملف UI-UX.md.
7. راجع ملف COMPONENTS.md عند تعديل المكونات.
8. راجع ملف ARCHITECTURE.md الخاص بالواجهات.
9. افحص ملفات SCSS وCSS الموجودة فعلياً.
10. تحقق من آلية تحويل SCSS الحالية.
11. تحقق من إعدادات CSS Isolation.
12. لا تفترض وجود أدوات بناء غير مثبتة.
13. أعد استخدام المتغيرات الموجودة.
14. أعد استخدام Mixins وFunctions المناسبة.
15. لا تكرر التنسيقات الموجودة.
16. استخدم CSS Logical Properties لدعم RTL.
17. التزم بمعايير تسمية CSS Classes.
18. حافظ على بساطة Selectors.
19. لا تستخدم !important إلا عند وجود سبب تقني موضح.
20. لا تضف ألواناً أو خطوطاً خارج نظام التصميم دون مراجعة.
21. لا تغير الهوية البصرية المعتمدة دون موافقة.
22. لا تعدل الملفات المولدة آلياً بصورة مباشرة.
23. لا تضف أدوات بناء أو مكتبات خارجية دون توضيح الحاجة إليها.
24. لا تنشئ جميع ملفات الهيكل المقترح دفعة واحدة.
25. أنشئ الملفات المطلوبة للمهمة الحالية فقط.
26. تحقق من دعم الشاشات المختلفة.
27. تحقق من دعم اللغة العربية واتجاه RTL.
28. تحقق من إمكانية الوصول ووضوح التركيز.
29. تحقق من عدم وجود تعارضات بين التنسيقات العامة والمعزولة.
30. اختبر تحويل SCSS إلى CSS عند توفر الأدوات.
31. تحقق من نجاح بناء المشروع.
32. راجع النتيجة بصرياً عند توفر بيئة معاينة.
33. اذكر الملفات التي تم إنشاؤها أو تعديلها.
34. وضح أي تغييرات تمت على أدوات البناء.
35. وضح أي قرارات تصميمية تحتاج إلى اعتماد.
36. اذكر المشكلات أو القيود المتبقية.
37. لا تدّعِ نجاح أي اختبار لم يتم تنفيذه فعلياً.
38. لا تنفذ تعديلات خارج نطاق المهمة المطلوبة.

## 35. الوثائق المرتبطة (Related Documentation)

- ../ARCHITECTURE.md
- ../CODING-STANDARDS.md
- ../CODE-REVIEW.md
- ../DEVELOPMENT-WORKFLOW.md
- ../TESTING.md
- ../ACCEPTANCE-CRITERIA.md
- ../SKILLS-MAP.md
- ARCHITECTURE.md
- ASSETS.md
- CODING-STANDARDS.md
- COMPONENTS.md
- DESIGN-SYSTEM.md
- FEATURES.md
- UI-UX.md
- UX-WRITING.md

## 36. المهارات المرتبطة (Related Skills)

المسارات التالية نسبية إلى جذر المشروع:

- .Skills/ui-ux-pro-max/SKILL.md
- .Skills/impeccable/SKILL.md
- .Skills/unslop/SKILL.md
- .Skills/author-component/SKILL.md
- .Skills/clean-code/SKILL.md

يتم اختيار المهارات وفق طبيعة المهمة الحالية، مع إعطاء الأولوية لمعايير التصميم والتطوير المعتمدة داخل المشروع.
