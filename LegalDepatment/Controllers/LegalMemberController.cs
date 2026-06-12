using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class LegalMemberController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public LegalMemberController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ======================================================
        // قائمة الأعضاء
        // ======================================================
        public async Task<IActionResult> Index()
        {
            var members = await _db.LegalMembers
                .Include(m => m.CourtDivisions)
                .Include(m => m.SessionAttendances)
                .OrderBy(m => m.MemberName)
                .ToListAsync();

            return View(members);
        }

        // ======================================================
        // إضافة عضو
        // ======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string memberName, string? phoneNumber,
            string? specialization, int casesWon, int casesLost, string? divisionNames)
        {
            if (string.IsNullOrWhiteSpace(memberName))
            {
                TempData["Error"] = "اسم العضو مطلوب.";
                return RedirectToAction(nameof(Index));
            }

            var member = new LegalMember
            {
                Id             = Guid.NewGuid(),
                MemberName     = memberName.Trim(),
                PhoneNumber    = phoneNumber?.Trim(),
                Specialization = specialization?.Trim(),
                CasesWon       = casesWon,
                CasesLost      = casesLost,
            };

            _db.LegalMembers.Add(member);
            await _db.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(divisionNames))
            {
                foreach (var d in divisionNames.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    var name = d.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                        _db.MemberCourtDivisions.Add(new MemberCourtDivision
                        {
                            Id = Guid.NewGuid(), LegalMemberId = member.Id, DivisionName = name
                        });
                }
                await _db.SaveChangesAsync();
            }

            TempData["Success"] = "تم إضافة العضو بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // ======================================================
        // تعديل عضو
        // ======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, string memberName, string? phoneNumber,
            string? specialization, int casesWon, int casesLost, string? divisionNames)
        {
            var member = await _db.LegalMembers
                .Include(m => m.CourtDivisions)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null || string.IsNullOrWhiteSpace(memberName))
            {
                TempData["Error"] = "البيانات غير صحيحة.";
                return RedirectToAction(nameof(Index));
            }

            member.MemberName      = memberName.Trim();
            member.PhoneNumber     = phoneNumber?.Trim();
            member.Specialization  = specialization?.Trim();
            member.CasesWon        = casesWon;
            member.CasesLost       = casesLost;
            member.Modified        = DateTime.UtcNow;

            _db.MemberCourtDivisions.RemoveRange(member.CourtDivisions);

            if (!string.IsNullOrWhiteSpace(divisionNames))
            {
                foreach (var d in divisionNames.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    var name = d.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                        _db.MemberCourtDivisions.Add(new MemberCourtDivision
                        {
                            Id = Guid.NewGuid(), LegalMemberId = member.Id, DivisionName = name
                        });
                }
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "تم التعديل بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // ======================================================
        // حذف عضو
        // ======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var member = await _db.LegalMembers.FindAsync(id);
            if (member != null)
            {
                TrashHelper.Log(_db, TrashTypes.LegalMember, member.MemberName, User.Identity?.Name);
                _db.LegalMembers.Remove(member); await _db.SaveChangesAsync(); TempData["Success"] = "تم الحذف.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ======================================================
        // يومية الجلسات
        // ======================================================
        public async Task<IActionResult> Sessions(Guid memberId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            var member = await _db.LegalMembers
                .Include(m => m.SessionAttendances.OrderByDescending(s => s.SessionDate))
                .FirstOrDefaultAsync(m => m.Id == memberId);

            if (member == null) return View("NotFound");

            bool isManager = await _userManager.IsInRoleAsync(currentUser, "Admin") ||
                             await _userManager.IsInRoleAsync(currentUser, "Prog")  ||
                             currentUser.JobTitle == JobTitle.مدير                  ||
                             currentUser.JobTitle == JobTitle.مدير_عام              ||
                             currentUser.JobTitle == JobTitle.رئيس_مجلس_الإدارة;

            if (!isManager && member.UserId != currentUser.Id)
                return View("AccessDenied");

            ViewBag.MemberId   = memberId;
            ViewBag.MemberName = member.MemberName;
            ViewBag.IsManager  = isManager;

            return View(member);
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSession(Guid memberId, DateTime sessionDate,
            SessionType sessionType, string? notes, string? caseReference)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            var member = await _db.LegalMembers.FindAsync(memberId);
            if (member == null) return View("NotFound");

            bool isManager = await _userManager.IsInRoleAsync(currentUser, "Admin") ||
                             await _userManager.IsInRoleAsync(currentUser, "Prog")  ||
                             currentUser.JobTitle == JobTitle.مدير                  ||
                             currentUser.JobTitle == JobTitle.مدير_عام              ||
                             currentUser.JobTitle == JobTitle.رئيس_مجلس_الإدارة;

            if (!isManager && member.UserId != currentUser.Id) return Forbid();

            _db.SessionAttendances.Add(new SessionAttendance
            {
                Id = Guid.NewGuid(), LegalMemberId = memberId,
                SessionDate = sessionDate, SessionType = sessionType,
                Notes = notes?.Trim(), CaseReference = caseReference?.Trim()
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "تمت إضافة الجلسة بنجاح.";
            return RedirectToAction(nameof(Sessions), new { memberId });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSession(Guid sessionId, Guid memberId,
            DateTime sessionDate, SessionType sessionType, string? notes, string? caseReference)
        {
            var session = await _db.SessionAttendances.FindAsync(sessionId);
            if (session != null)
            {
                session.SessionDate = sessionDate; session.SessionType = sessionType;
                session.Notes = notes?.Trim(); session.CaseReference = caseReference?.Trim();
                session.Modified = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["Success"] = "تم تعديل الجلسة بنجاح.";
            }
            return RedirectToAction(nameof(Sessions), new { memberId });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSession(Guid sessionId, Guid memberId)
        {
            var session = await _db.SessionAttendances.FindAsync(sessionId);
            if (session != null) { _db.SessionAttendances.Remove(session); await _db.SaveChangesAsync(); TempData["Success"] = "تم الحذف."; }
            return RedirectToAction(nameof(Sessions), new { memberId });
        }
    }
}
