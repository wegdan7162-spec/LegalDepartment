using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [Authorize]
    [ViewLayout("_LayoutDashboard")]
    public class CourtPermissionsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CourtPermissionsController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: قائمة الطلبات
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? status, string? search)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge(); // يرجّع المستخدم لصفحة تسجيل الدخول

            var roles = await _userManager.GetRolesAsync(user);

            var q = _db.CourtPermissions
                .Include(x => x.LegalMember)
                .Include(x => x.Court)
                .Include(x => x.Lawsuit)
                .AsQueryable();

            // الفلترة بالصلاحية:
            // رئيس القسم: يرى PendingHead + كل ما بعدها
            // مدير الإدارة: يرى PendingManager + كل ما بعدها
            // العضو القانوني: يرى طلباته فقط
            if (roles.Contains(AppRoles.DepartmentHead))
            {
                // يرى ما يحتاج مراجعته + ما تمت مراجعته
            }
            else if (roles.Contains(AppRoles.AdministrationManager) ||
                     roles.Contains(AppRoles.GeneralManager) ||
                     roles.Contains(AppRoles.Admin) ||
                     roles.Contains(AppRoles.SuperAdmin))
            {
                // يرى الكل
            }
            else
            {
                // عضو قانوني: طلباته فقط
                var member = await _db.LegalMembers
                    .FirstOrDefaultAsync(m => m.UserId == user.Id);
                if (member != null)
                    q = q.Where(x => x.LegalMemberId == member.Id);
                else
                    q = q.Where(x => false);
            }

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x =>
                    x.RequestNumber.Contains(search) ||
                    x.LegalMember.MemberName.Contains(search) ||
                    (x.Lawsuit != null && x.Lawsuit.CaseNumber != null && x.Lawsuit.CaseNumber.Contains(search)));

            ViewBag.StatusFilter = status;
            ViewBag.Search = search;
            ViewBag.UserRoles = roles;

            // إحصائيات سريعة
            var all = await _db.CourtPermissions.ToListAsync();
            ViewBag.StatDraft    = all.Count(x => x.Status == CourtPermissionStatus.Draft);
            ViewBag.StatPending  = all.Count(x => x.Status is "PendingHead" or "PendingManager");
            ViewBag.StatApproved = all.Count(x => x.Status == CourtPermissionStatus.ApprovedPending);
            ViewBag.StatDone     = all.Count(x => x.Status == CourtPermissionStatus.Completed);

            return View(await q.OrderByDescending(x => x.Created).ToListAsync());
        }

        // ─────────────────────────────────────────────────────────────
        // GET: إنشاء طلب جديد
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new CourtPermission { SessionDate = DateTime.Today });
        }

        // ─────────────────────────────────────────────────────────────
        // POST: حفظ الطلب
        // ─────────────────────────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourtPermission model)
        {
            ModelState.Remove(nameof(model.RequestNumber));
            ModelState.Remove(nameof(model.Status));
            ModelState.Remove("LegalMember");
            ModelState.Remove("Court");
            ModelState.Remove("Lawsuit");
            ModelState.Remove("HeadReviewer");
            ModelState.Remove("ManagerReviewer");
            ModelState.Remove("CreatedByUser");
            ModelState.Remove("AttendanceExitLog");

            // رقم الملف إجباري (يُكتب يدوياً)
            if (string.IsNullOrWhiteSpace(model.FileNumber))
                ModelState.AddModelError(nameof(model.FileNumber), "رقم الملف مطلوب.");

            // تفاصيل السبب إجبارية عند اختيار "أخرى"
            if (model.PermitReason == "أخرى" && string.IsNullOrWhiteSpace(model.ReasonDetails))
                ModelState.AddModelError(nameof(model.ReasonDetails), "يرجى كتابة تفاصيل السبب.");

            // ── منع التكرار والتلاعب: نفس العضو ونفس الملف ──────────────
            if (!string.IsNullOrWhiteSpace(model.FileNumber))
            {
                var fn = model.FileNumber.Trim();

                // 1) طلب مفتوح لنفس الملف (بأي تاريخ) — يمنع تكرار البيانات أو تغيير الموعد
                var openReq = await _db.CourtPermissions
                    .Where(x => x.LegalMemberId == model.LegalMemberId &&
                                x.FileNumber == fn &&
                                (x.Status == CourtPermissionStatus.PendingHead ||
                                 x.Status == CourtPermissionStatus.PendingManager ||
                                 x.Status == CourtPermissionStatus.ApprovedPending))
                    .OrderByDescending(x => x.Created)
                    .FirstOrDefaultAsync();

                if (openReq != null)
                {
                    ModelState.AddModelError(nameof(model.FileNumber),
                        $"لديك طلب إذن قيد الإجراء لهذا الملف ({openReq.RequestNumber} — " +
                        $"{CourtPermissionStatus.GetArabic(openReq.Status)} بتاريخ جلسة {openReq.SessionDate:yyyy/MM/dd}). " +
                        "لا يمكن تقديم طلب جديد أو تغيير موعد الجلسة لنفس الملف حتى إغلاق الطلب الحالي.");
                }

                // 2) جلسة سبق حضورها بنفس التاريخ لنفس الملف
                var attended = await _db.CourtPermissions
                    .Where(x => x.LegalMemberId == model.LegalMemberId &&
                                x.FileNumber == fn &&
                                x.SessionDate.Date == model.SessionDate.Date &&
                                x.Status == CourtPermissionStatus.Completed)
                    .FirstOrDefaultAsync();

                if (attended != null)
                {
                    ModelState.AddModelError(nameof(model.SessionDate),
                        $"سبق تقديم إذن وحضور جلسة لهذا الملف بنفس التاريخ {model.SessionDate:yyyy/MM/dd} " +
                        $"(الإذن {attended.RequestNumber}). لا يمكن تكرار نفس البيانات.");
                }

                // 3) موعد أسبق من موعد الجلسة القادمة الذي ذكره العضو نفسه في تقريره
                var myPrevReport = await _db.CourtPermissions
                    .Where(x => x.LegalMemberId == model.LegalMemberId &&
                                x.FileNumber == fn &&
                                x.Status == CourtPermissionStatus.Completed &&
                                x.NextSessionDate != null)
                    .OrderByDescending(x => x.ReportSubmittedAt)
                    .FirstOrDefaultAsync();

                if (myPrevReport != null && model.SessionDate.Date < myPrevReport.NextSessionDate!.Value.Date)
                {
                    ModelState.AddModelError(nameof(model.SessionDate),
                        $"موعد الجلسة غير صحيح — في تقريرك السابق ({myPrevReport.RequestNumber}) " +
                        $"ذكرت أن موعد الجلسة القادمة لهذا الملف هو {myPrevReport.NextSessionDate:yyyy/MM/dd}، " +
                        $"ولا يمكن تقديم إذن بتاريخ أسبق منه ({model.SessionDate:yyyy/MM/dd}). " +
                        "راجع تقريرك السابق المرسل بالخصوص.");
                }
            }

            // ── فحص: الملف حضره عضو آخر وموعد جلسته القادمة لم يحن بعد ──
            if (model.PermitReason == "جلسة" && !string.IsNullOrWhiteSpace(model.FileNumber))
            {
                var fileNum = model.FileNumber.Trim();
                var prevOther = await _db.CourtPermissions
                    .Include(x => x.LegalMember)
                    .Where(x => x.FileNumber == fileNum &&
                                x.LegalMemberId != model.LegalMemberId &&
                                x.Status == CourtPermissionStatus.Completed &&
                                x.NextSessionDate != null)
                    .OrderByDescending(x => x.ReportSubmittedAt)
                    .FirstOrDefaultAsync();

                if (prevOther != null && model.SessionDate.Date < prevOther.NextSessionDate!.Value.Date)
                {
                    ModelState.AddModelError(nameof(model.SessionDate),
                        $"هذا الملف حضر من قبل العضو {prevOther.LegalMember?.MemberName} — " +
                        $"آخر جلسة حضرها بتاريخ {prevOther.SessionDate:yyyy/MM/dd}، " +
                        $"وموعد الجلسة القادمة حسب تقريره {prevOther.NextSessionDate:yyyy/MM/dd}. " +
                        "لا يمكن تقديم إذن لهذا الملف بتاريخ أسبق من موعد الجلسة القادمة.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(model);
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            model.Id              = Guid.NewGuid();
            model.RequestNumber   = await GenerateRequestNumber();
            model.Status          = CourtPermissionStatus.PendingHead;
            model.CreatedByUserId = user?.Id;
            model.Created         = DateTime.UtcNow;

            // ربط تلقائي بالقضية لو رقم الملف يطابق قضية مسجلة (لعدّاد الجلسات)
            model.FileNumber = model.FileNumber.Trim();
            var matchedLawsuit = await _db.Lawsuits.FirstOrDefaultAsync(l =>
                l.CaseNumber == model.FileNumber || l.IncidentNumber == model.FileNumber);
            model.LawsuitId = matchedLawsuit?.Id;

            _db.CourtPermissions.Add(model);
            await _db.SaveChangesAsync(); // حفظ أولاً قبل إرسال الإشعار

            // تحميل اسم العضو للإشعار
            var memberName = (await _db.LegalMembers.FindAsync(model.LegalMemberId))?.MemberName ?? "عضو";

            // إشعار لرؤساء الأقسام
            await SendApprovalNotification(model, AppRoles.DepartmentHead,
                "طلب إذن محكمة يحتاج مراجعتك",
                $"أرسل العضو {memberName} طلب إذن محكمة بتاريخ {model.SessionDate:yyyy/MM/dd}",
                Url.Action("ReviewHead", "CourtPermissions", new { id = model.Id }));

            await _db.SaveChangesAsync(); // حفظ الإشعارات
            TempData["Success"] = $"تم إرسال الطلب {model.RequestNumber} بنجاح وهو في انتظار موافقة رئيس القسم.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: مراجعة رئيس القسم
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> ReviewHead(Guid id)
        {
            var perm = await GetPermissionFull(id);
            if (perm == null) return NotFound();
            return View(perm);
        }

        // POST: قرار رئيس القسم
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewHead(Guid id, bool approve, string? notes)
        {
            var perm = await _db.CourtPermissions.FindAsync(id);
            if (perm == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            perm.HeadReviewerId = user?.Id;
            perm.HeadApprovedAt = DateTime.UtcNow;
            perm.HeadNotes      = notes;
            perm.Modified       = DateTime.UtcNow;

            // إخفاء إشعار "يحتاج مراجعتك" من رئيس القسم بمجرد اتخاذ قراره
            await DeactivateNotifications(perm.Id, NotificationType.ApprovalNeeded, AppRoles.DepartmentHead);

            if (approve)
            {
                perm.Status = CourtPermissionStatus.PendingManager;
                await SendApprovalNotification(perm,
                    $"{AppRoles.AdministrationManager},{AppRoles.GeneralManager}",
                    "طلب إذن محكمة يحتاج اعتمادك",
                    $"وافق رئيس القسم على طلب {perm.RequestNumber} ويحتاج اعتمادك النهائي.",
                    Url.Action("ReviewManager", "CourtPermissions", new { id = perm.Id }));
                TempData["Success"] = "تمت الموافقة وأُحيل الطلب لمدير الإدارة.";
            }
            else
            {
                perm.Status = CourtPermissionStatus.RejectedByHead;
                await NotifyMemberRejection(perm, "رُفض طلب إذن المحكمة من رئيس القسم");
                TempData["Error"] = "تم رفض الطلب وتم إشعار العضو.";
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>تعطيل إشعارات مرتبطة بطلب معيّن حسب النوع والدور المستهدف</summary>
        private async Task DeactivateNotifications(Guid refId, NotificationType type, string roleContains)
        {
            var list = await _db.Notifications
                .Where(n => n.RefId == refId && n.Type == type && n.IsActive &&
                            n.TargetRoles.Contains(roleContains))
                .ToListAsync();
            foreach (var n in list) n.IsActive = false;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: مراجعة مدير الإدارة
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> ReviewManager(Guid id)
        {
            var perm = await GetPermissionFull(id);
            if (perm == null) return NotFound();

            // فحص تطابق موعد الجلسة مع التقرير السابق لنفس الملف
            var prev = await GetPreviousReport(perm);
            if (prev != null && perm.SessionDate.Date != prev.NextSessionDate!.Value.Date)
            {
                ViewBag.DateMismatch = true;
                ViewBag.ExpectedDate = prev.NextSessionDate.Value.ToString("yyyy/MM/dd");
                ViewBag.PrevRequest  = prev.RequestNumber;
            }
            return View(perm);
        }

        /// <summary>
        /// آخر تقرير جلسة مكتمل لنفس العضو ونفس الملف فيه موعد الجلسة القادمة
        /// </summary>
        private async Task<CourtPermission?> GetPreviousReport(CourtPermission perm)
        {
            if (perm.PermitReason != "جلسة" || string.IsNullOrWhiteSpace(perm.FileNumber))
                return null;

            return await _db.CourtPermissions
                .Where(x => x.Id != perm.Id &&
                            x.LegalMemberId == perm.LegalMemberId &&
                            x.FileNumber == perm.FileNumber &&
                            x.Status == CourtPermissionStatus.Completed &&
                            x.NextSessionDate != null)
                .OrderByDescending(x => x.ReportSubmittedAt)
                .FirstOrDefaultAsync();
        }

        // POST: قرار مدير الإدارة
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewManager(Guid id, bool approve, string? notes)
        {
            var perm = await _db.CourtPermissions
                .Include(x => x.LegalMember)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (perm == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            perm.ManagerReviewerId = user?.Id;
            perm.ManagerApprovedAt = DateTime.UtcNow;
            perm.ManagerNotes      = notes;
            perm.Modified          = DateTime.UtcNow;

            // إخفاء إشعار "يحتاج اعتمادك" بمجرد اتخاذ القرار
            await DeactivateNotifications(perm.Id, NotificationType.ApprovalNeeded, AppRoles.AdministrationManager);

            // ── فحص موعد الجلسة مقابل التقرير السابق لنفس الملف ──
            if (approve)
            {
                var prev = await GetPreviousReport(perm);
                if (prev != null && perm.SessionDate.Date != prev.NextSessionDate!.Value.Date)
                {
                    perm.Status = CourtPermissionStatus.RejectedByManager;
                    perm.ManagerNotes =
                        $"موعد الجلسة غير صحيح — حسب التقرير السابق ({prev.RequestNumber}) " +
                        $"موعد الجلسة القادمة لهذا الملف هو {prev.NextSessionDate:yyyy/MM/dd} " +
                        $"بينما الطلب بتاريخ {perm.SessionDate:yyyy/MM/dd}. " +
                        "يرجى مراجعة التقرير السابق المرسل بالخصوص." +
                        (string.IsNullOrWhiteSpace(notes) ? "" : $" | ملاحظة المدير: {notes}");

                    await NotifyMemberRejection(perm,
                        "رُفض طلب إذن المحكمة — موعد الجلسة غير صحيح، راجع التقرير السابق المرسل بالخصوص");

                    await _db.SaveChangesAsync();
                    TempData["Error"] =
                        $"موعد الجلسة غير صحيح: التقرير السابق يحدد {prev.NextSessionDate:yyyy/MM/dd}. " +
                        "رُفض الطلب تلقائياً مع ملاحظة بمراجعة التقرير السابق.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (approve)
            {
                perm.Status = CourtPermissionStatus.ApprovedPending;

                // ── تسجيل ساعة الخروج تلقائياً ──────────────────
                var exitLog = new AttendanceExitLog
                {
                    Id                = Guid.NewGuid(),
                    CourtPermissionId = perm.Id,
                    LegalMemberId     = perm.LegalMemberId,
                    ExitTime          = perm.SessionDate,
                    Source            = "CourtPermission",
                    Created           = DateTime.UtcNow
                };
                _db.AttendanceExitLogs.Add(exitLog);
                await _db.SaveChangesAsync(); // حفظ أولاً للحصول على ID
                perm.AttendanceExitLogId = exitLog.Id;

                // ── إشعار معلق للعضو ─────────────────────────────
                await CreateStickyNotification(perm);

                // ── إشعار أحمر للمدير والمدير العام (يبقى حتى تقديم التقرير) ──
                await NotifyManagersPendingReport(perm);

                TempData["Success"] = "اعتُمد الطلب وتم تسجيل ساعة الخروج تلقائياً.";
            }
            else
            {
                perm.Status = CourtPermissionStatus.RejectedByManager;
                await NotifyMemberRejection(perm, "رُفض طلب إذن المحكمة من مدير الإدارة");
                TempData["Error"] = "تم رفض الطلب وتم إشعار العضو.";
            }

            perm.Modified = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: تقرير ما بعد الجلسة
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> SubmitReport(Guid id)
        {
            var perm = await GetPermissionFull(id);
            if (perm == null || perm.Status != CourtPermissionStatus.ApprovedPending)
                return NotFound();
            return View(perm);
        }

        // POST: حفظ تقرير الجلسة
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitReport(Guid id, string sessionReport,
            bool attendanceConfirmed, DateTime? nextSessionDate)
        {
            var perm = await _db.CourtPermissions
                .Include(x => x.LegalMember)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (perm == null) return NotFound();

            perm.SessionReport       = sessionReport;
            perm.AttendanceConfirmed = attendanceConfirmed;
            perm.NextSessionDate     = nextSessionDate;
            perm.ReportSubmittedAt   = DateTime.UtcNow;
            perm.Status              = CourtPermissionStatus.Completed;
            perm.Modified            = DateTime.UtcNow;

            // ── تسجيل وقت العودة في سجل الخروج ──────────────────
            if (perm.AttendanceExitLogId.HasValue)
            {
                var log = await _db.AttendanceExitLogs.FindAsync(perm.AttendanceExitLogId.Value);
                if (log != null) log.ReturnTime = DateTime.Now;
            }

            // ── زيادة عداد الجلسات ───────────────────────────────
            if (attendanceConfirmed && perm.LawsuitId.HasValue)
            {
                var counter = await _db.MemberFileSessions
                    .FirstOrDefaultAsync(x =>
                        x.LegalMemberId == perm.LegalMemberId &&
                        x.LawsuitId == perm.LawsuitId);

                if (counter == null)
                    _db.MemberFileSessions.Add(new MemberFileSession
                    {
                        Id            = Guid.NewGuid(),
                        LegalMemberId = perm.LegalMemberId,
                        LawsuitId     = perm.LawsuitId,
                        SessionCount  = 1,
                        LastSession   = DateTime.UtcNow
                    });
                else
                {
                    counter.SessionCount++;
                    counter.LastSession = DateTime.UtcNow;
                }
            }

            // ── إغلاق الإشعار المعلق تلقائياً ───────────────────
            var memberUserId = perm.LegalMember?.UserId;
            if (memberUserId != null)
            {
                var stickyNotif = await _db.NotificationUsers
                    .Include(x => x.Notification)
                    .FirstOrDefaultAsync(x =>
                        x.UserId == memberUserId &&
                        !x.IsRead &&
                        x.Notification.Type == NotificationType.CourtPermReport &&
                        x.Notification.RefId == perm.Id);

                if (stickyNotif != null)
                {
                    stickyNotif.IsRead  = true;
                    stickyNotif.ReadAt  = DateTime.UtcNow;
                }
            }

            // ── إخفاء الإشعار الأحمر عند المدير والمدير العام ────
            var managerNotifs = await _db.Notifications
                .Where(n => n.RefId == perm.Id &&
                            n.Type == NotificationType.CourtPermReport &&
                            n.IsActive &&
                            n.TargetRoles.Contains(AppRoles.AdministrationManager))
                .ToListAsync();
            foreach (var n in managerNotifs) n.IsActive = false;

            // ── إشعار أخضر بديل: التقرير قُدِّم ──────────────────
            _db.Notifications.Add(new Notification
            {
                Id          = Guid.NewGuid(),
                Title       = $"✅ قُدِّم تقرير الجلسة — {perm.LegalMember?.MemberName}",
                Message     = $"العضو {perm.LegalMember?.MemberName} قدّم تقرير جلسة {perm.SessionDate:yyyy/MM/dd} " +
                              $"للإذن {perm.RequestNumber}" +
                              (nextSessionDate.HasValue
                                  ? $"، وموعد الجلسة القادمة: {nextSessionDate:yyyy/MM/dd}."
                                  : ".") +
                              (attendanceConfirmed ? " (الحضور مؤكَّد)" : ""),
                Type        = NotificationType.CourtPermReport,
                Priority    = NotificationPriority.Normal,
                TargetRoles = $"{AppRoles.AdministrationManager},{AppRoles.GeneralManager}",
                ActionUrl   = Url.Action("Details", "CourtPermissions", new { id = perm.Id }),
                Icon        = "bi-check-circle-fill",
                IconColor   = "#27ae60",
                RefId       = perm.Id,
                Created     = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "تم تقديم تقرير الجلسة وإغلاق الطلب بنجاح.";
            return RedirectToAction(nameof(MemberDashboard));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: لوحة تحكم العضو
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> MemberDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var member = await _db.LegalMembers
                .FirstOrDefaultAsync(m => m.UserId == user!.Id);

            if (member == null)
            {
                TempData["Error"] = "لا يوجد عضو قانوني مرتبط بحسابك.";
                return RedirectToAction(nameof(Index));
            }

            // الملفات المحالة + عداد الجلسات
            var fileSessions = await _db.MemberFileSessions
                .Include(x => x.Lawsuit)
                    .ThenInclude(l => l!.Court)
                .Where(x => x.LegalMemberId == member.Id)
                .OrderByDescending(x => x.LastSession)
                .ToListAsync();

            // الطلبات
            var permissions = await _db.CourtPermissions
                .Include(x => x.Court)
                .Include(x => x.Lawsuit)
                .Where(x => x.LegalMemberId == member.Id)
                .OrderByDescending(x => x.Created)
                .ToListAsync();

            // الإشعارات المعلقة
            var stickyCount = await _db.NotificationUsers
                .Include(x => x.Notification)
                .CountAsync(x =>
                    x.UserId == user!.Id &&
                    !x.IsRead &&
                    x.Notification.Type == NotificationType.CourtPermReport);

            ViewBag.Member       = member;
            ViewBag.FileSessions = fileSessions;
            ViewBag.StickyCount  = stickyCount;
            ViewBag.TotalFiles   = fileSessions.Count;
            ViewBag.TotalSessions = fileSessions.Sum(x => x.SessionCount);

            return View(permissions);
        }

        // ─────────────────────────────────────────────────────────────
        // GET: تفاصيل طلب
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(Guid id)
        {
            var perm = await GetPermissionFull(id);
            if (perm == null) return NotFound();
            return View(perm);
        }

        // ─────────────────────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────────────────────
        private async Task<CourtPermission?> GetPermissionFull(Guid id) =>
            await _db.CourtPermissions
                .Include(x => x.LegalMember)
                .Include(x => x.Court)
                .Include(x => x.Lawsuit)
                .Include(x => x.HeadReviewer)
                .Include(x => x.ManagerReviewer)
                .Include(x => x.AttendanceExitLog)
                .FirstOrDefaultAsync(x => x.Id == id);

        private async Task<string> GenerateRequestNumber()
        {
            var year  = DateTime.Now.Year;
            var count = await _db.CourtPermissions
                .CountAsync(x => x.Created.Year == year);
            return $"CP-{year}-{(count + 1):D5}";
        }

        private async Task PopulateDropdowns(CourtPermission? model = null)
        {
            ViewBag.Members = new SelectList(
                await _db.LegalMembers.OrderBy(m => m.MemberName).ToListAsync(),
                "Id", "MemberName", model?.LegalMemberId);

            ViewBag.Courts = new SelectList(
                await _db.Courts.OrderBy(c => c.CourtName).ToListAsync(),
                "Id", "CourtName", model?.CourtId);

            ViewBag.Lawsuits = new SelectList(
                await _db.Lawsuits.OrderByDescending(l => l.Created)
                    .Select(l => new { l.Id, Display = (l.CaseNumber ?? l.IncidentNumber) })
                    .ToListAsync(),
                "Id", "Display", model?.LawsuitId);
        }

        private async Task SendApprovalNotification(
            CourtPermission perm, string targetRole,
            string title, string message, string? url)
        {
            // جلب المستخدمين من الدور/الأدوار المستهدفة (مفصولة بفاصلة)
            var usersInRole = new List<ApplicationUser>();
            foreach (var role in targetRole.Split(',', StringSplitOptions.RemoveEmptyEntries))
                foreach (var u in await _userManager.GetUsersInRoleAsync(role.Trim()))
                    if (!usersInRole.Any(x => x.Id == u.Id))
                        usersInRole.Add(u);
            if (!usersInRole.Any()) return;

            var notif = new Notification
            {
                Id            = Guid.NewGuid(),
                Title         = title,
                Message       = message,
                Type          = NotificationType.ApprovalNeeded,
                Priority      = NotificationPriority.High,
                TargetRoles   = targetRole,
                ActionUrl     = url,
                Icon          = "bi-clipboard-check",
                IconColor     = "#6c3483",
                IsPersistent  = false,
                RefId         = perm.Id,
                Created       = DateTime.UtcNow
            };
            _db.Notifications.Add(notif);

            foreach (var u in usersInRole)
                _db.NotificationUsers.Add(new NotificationUser
                {
                    Id             = Guid.NewGuid(),
                    NotificationId = notif.Id,
                    UserId         = u.Id,
                    IsRead         = false,
                    CreatedAt      = DateTime.UtcNow
                });
        }

        private async Task CreateStickyNotification(CourtPermission perm)
        {
            var member = perm.LegalMember
                ?? await _db.LegalMembers.FindAsync(perm.LegalMemberId);
            if (member?.UserId == null) return;

            var notif = new Notification
            {
                Id           = Guid.NewGuid(),
                Title        = "⚠️ مطلوب: تقرير جلسة معلق",
                Message      = $"اعتُمد طلب الإذن {perm.RequestNumber}. " +
                               $"يجب تعبئة تقرير جلسة {perm.SessionDate:yyyy/MM/dd} — " +
                               $"هذا الإشعار لا يُغلق إلا بعد تقديم التقرير.",
                Type         = NotificationType.CourtPermReport,
                Priority     = NotificationPriority.Critical,
                TargetRoles  = AppRoles.Employee,
                ActionUrl    = Url.Action("SubmitReport", "CourtPermissions", new { id = perm.Id }),
                Icon         = "bi-exclamation-triangle-fill",
                IconColor    = "#e74c3c",
                IsPersistent = true,
                RefId        = perm.Id,
                Created      = DateTime.UtcNow
            };
            _db.Notifications.Add(notif);
            _db.NotificationUsers.Add(new NotificationUser
            {
                Id             = Guid.NewGuid(),
                NotificationId = notif.Id,
                UserId         = member.UserId,
                IsRead         = false,
                CreatedAt      = DateTime.UtcNow
            });
        }

        /// <summary>
        /// إشعار أحمر معلق للمدير والمدير العام باسم العضو —
        /// يبقى ظاهراً ما دام تقرير الجلسة لم يُقدَّم، ويتحول أخضر عند التقديم.
        /// </summary>
        private async Task NotifyManagersPendingReport(CourtPermission perm)
        {
            var member = perm.LegalMember
                ?? await _db.LegalMembers.FindAsync(perm.LegalMemberId);
            if (member == null) return;

            _db.Notifications.Add(new Notification
            {
                Id           = Guid.NewGuid(),
                Title        = $"🔴 إذن خروج معتمد — {member.MemberName}",
                Message      = $"العضو: {member.MemberName} | تاريخ الخروج: {perm.SessionDate:yyyy/MM/dd} | " +
                               $"سبب الخروج: {perm.PermitReason}" +
                               (string.IsNullOrWhiteSpace(perm.ReasonDetails) ? "" : $" ({perm.ReasonDetails})") +
                               $" — الإذن {perm.RequestNumber}. " +
                               "لم يُقدِّم بعد تقرير ما تم في الجلسة وموعد الجلسة القادمة وتأكيد الحضور.",
                Type         = NotificationType.CourtPermReport,
                Priority     = NotificationPriority.Critical,
                TargetRoles  = $"{AppRoles.AdministrationManager},{AppRoles.GeneralManager}",
                ActionUrl    = Url.Action("Details", "CourtPermissions", new { id = perm.Id }),
                Icon         = "bi-hourglass-split",
                IconColor    = "#e74c3c",
                IsPersistent = true,
                RefId        = perm.Id,
                Created      = DateTime.UtcNow
            });
        }

        private async Task NotifyMemberRejection(CourtPermission perm, string title)
        {
            var member = perm.LegalMember
                ?? await _db.LegalMembers.FindAsync(perm.LegalMemberId);
            if (member?.UserId == null) return;

            var notif = new Notification
            {
                Id          = Guid.NewGuid(),
                Title       = title,
                Message     = $"تم رفض طلب الإذن {perm.RequestNumber}. يمكنك إنشاء طلب جديد.",
                Type        = NotificationType.SystemAlert,
                Priority    = NotificationPriority.High,
                TargetRoles = AppRoles.Employee,
                ActionUrl   = Url.Action("Create", "CourtPermissions"),
                Icon        = "bi-x-circle-fill",
                IconColor   = "#c0392b",
                Created     = DateTime.UtcNow
            };
            _db.Notifications.Add(notif);
            _db.NotificationUsers.Add(new NotificationUser
            {
                Id             = Guid.NewGuid(),
                NotificationId = notif.Id,
                UserId         = member.UserId,
                IsRead         = false,
                CreatedAt      = DateTime.UtcNow
            });
        }
    }
}
