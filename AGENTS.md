# QA Project Agent Instructions

هذا الملف هو الموجه الرئيسي للذكاء الاصطناعي في مشروع **QA** (`.NET 10`: `QA.Core`، `QA.EF`، `QA.Api`، `QA.Web`).

## آلية التوجيه والعمل

1. **حدد نوع المهمة أولاً** ثم راجع [.Docs/SKILLS-MAP.md](.Docs/SKILLS-MAP.md) لمعرفة المهارات والوثائق المرتبطة بالمهمة فقط.
2. **اقرأ عند الحاجة فقط (Token Efficiency):** لا تحمّل جميع المهارات أو الوثائق دفعة واحدة؛ افتح فقط ملفات `SKILL.md` والملفات المرجعية داخل `.Skills/` و`.Docs/` الخاصة بالمهمة الحالية.
3. **اكتشاف المهارات:** المهارات مثبتة في `.Skills/` ومفعّلة تلقائياً عبر [.agents/skills.json](.agents/skills.json) دون تكرار.
4. **مرجعية النطاق والمتطلبات:** عند الحاجة لمتطلبات النظام أو قواعد العمل، ارجع إلى [.Docs/requirements.md](.Docs/requirements.md) و[.Docs/Business Rules.md](.Docs/Business%20Rules.md) وتوجيه الطبقة المعنية (`API/`, `Core/`, `EF/`, `Web/`).
5. **أولوية المعايير:** عند أي تعارض بين توصية عامة في إحدى المهارات وبين معايير وقواعد المشروع المعتمدة في `.Docs/`، **تُقدَّم معايير المشروع في `.Docs/` دائماً**.

## خريطة مختصرة للمهام

- **تصميم الواجهات (UI/UX):** `.Skills/{ui-ux-pro-max,impeccable,unslop}/SKILL.md` ← `.Docs/Web/` (`UI-UX.md`, `DESIGN-SYSTEM.md`, `SCSS.md`)
- **برمجة الواجهات (Blazor):** `.Skills/{author-component,clean-code}/SKILL.md` ← `.Docs/Web/` (`FEATURES.md`, `CODING-STANDARDS.md`, `COMPONENTS.md`)
- **بناء API:** `.Skills/{dotnet-webapi,dotnet-patterns,api-design}/SKILL.md` ← `.Docs/API/` (`ARCHITECTURE.md`, `ENDPOINTS.md`)
- **بناء الكيانات (Core):** `.Skills/{dotnet-patterns,clean-code}/SKILL.md` ← `.Docs/Core/` (`ENTITIES.md`, `DOMAIN-LOGIC.md`)
- **قاعدة البيانات و EF Core:** `.Skills/{optimizing-ef-core-queries,database-schema-design}/SKILL.md` ← `.Docs/EF/` (`RELATIONSHIPS.md`, `DATABASE-DESIGN.md`)
- **مراجعة الكود:** `.Skills/{code-review-and-quality,clean-code}/SKILL.md` ← `.Docs/CODE-REVIEW.md`
- **الاختبارات:** `.Skills/test-authoring/SKILL.md` ← `.Docs/TESTING.md`
