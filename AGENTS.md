# FlowForge

اقرأ [القواعد العامة](TEAM.md) و[خطة التسليم](MILESTONES.md) قبل البدء.

المحرك مستقل ويستهلك JSON مضبوطًا. تعريف واحد له إصدارات متعددة وكل طلب يشير لإصدار واحد. لا حلقات أو توازٍ في النسخة الأولى. اختبر الشراء والصيانة دون وصل قاعدة الورشة.

Draft → Validator → Version → Instance → Decision → History

## S08 • رسم صالح وإصدار لا يتغير

- [FF01 • تعريف دورة موافقات](BACKLOG.md#ff01)
- [FF02 • التحقق من الرسم](BACKLOG.md#ff02)
- [FF03 • النشر بإصدار ثابت](BACKLOG.md#ff03)

## S09 • تشغيل القواعد وحسم القرارات

- [FF04 • بدء طلب](BACKLOG.md#ff04)
- [FF05 • شروط التوجيه](BACKLOG.md#ff05)
- [FF06 • اتخاذ قرار متزامن](BACKLOG.md#ff06)

## S10 • محرر ومثالان مستقلان

- [FF07 • صندوق المراجعات](BACKLOG.md#ff07)
- [FF08 • محرر النماذج](BACKLOG.md#ff08)
- [FF09 • إثبات قابلية إعادة الاستخدام](BACKLOG.md#ff09)


Read [engineering rules](TEAM.md) before edits. Use [TRACKER.md](TRACKER.md) and update the evidence column after verification. The offline sample is not a completed backlog item.

## Delivery rules for v0.2

Use an immutable definition version per instance and a pure transition function. Store state, history and outgoing events together. Isolate time behind TimeProvider. Test two workers and a crash after commit. Parallel joins are v0.2 only.

Read [product](PRODUCT.md), [milestones](MILESTONES.md) and the task before coding. Keep controllers thin. Use EF Core LINQ projections and cancellation for reads. Put domain invariants in C# and database constraints. Include reviewed migration SQL and an upgrade/restore test. Use OpenAPI, typed errors and scoped authorization. Require idempotency keys for side effects and If-Match on mutable versions. Cover Angular loading, empty, denied and retry states. Run dotnet run --project PolicyChecks.csproj and the API smoke check. Record what actually ran in TRACKER. Never mark a story complete from a sample.

- [FF10 • مهل العمل والتصعيد](BACKLOG.md#ff10)
- [FF11 • التفويض وفصل الصلاحيات](BACKLOG.md#ff11)
- [FF12 • موافقات متوازية بنصاب](BACKLOG.md#ff12)
- [FF13 • إيقاف المثيل واستئنافه](BACKLOG.md#ff13)
- [FF14 • إعادة تسليم الأحداث الفاشلة](BACKLOG.md#ff14)
- [FF15 • محاكاة ترقية تعريف](BACKLOG.md#ff15)
