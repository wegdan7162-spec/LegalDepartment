using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    [ViewLayout("_LayoutDashboard")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ReportsController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(DateTime? dateFrom, DateTime? dateTo, string? branchId)
        {
            // ── فلتر التواريخ الافتراضي: بداية السنة الحالية حتى اليوم
            var from = dateFrom ?? new DateTime(DateTime.Today.Year, 1, 1);
            var to   = dateTo   ?? DateTime.Today;
            Guid? bId = Guid.TryParse(branchId, out var parsedBranch) ? parsedBranch : null;

            ViewBag.DateFrom = from.ToString("yyyy-MM-dd");
            ViewBag.DateTo   = to.ToString("yyyy-MM-dd");
            ViewBag.BranchId = branchId;
            ViewBag.Branches = new SelectList(_db.Branches.OrderBy(b => b.BranchName), "Id", "BranchName");

            // ════════════════════════════════════════════════
            // 1. الدعاوي الابتدائية
            // ════════════════════════════════════════════════
            var lawsuits = _db.Lawsuits.Include(l => l.Branch)
                .Where(l => l.RegistrationDate >= from && l.RegistrationDate <= to)
                .Where(l => bId == null || l.BranchId == bId)
                .ToList();

            ViewBag.TotalLawsuits       = lawsuits.Count;
            ViewBag.ActiveLawsuits      = lawsuits.Count(l => l.Status == "نشطة");
            ViewBag.ClosedLawsuits      = lawsuits.Count(l => l.Status != "نشطة");
            ViewBag.TotalClaimAmount    = lawsuits.Sum(l => l.ClaimAmount ?? 0);
            ViewBag.TotalJudgmentAmount = lawsuits.Sum(l => l.JudgmentAmount ?? 0);

            // توزيع حسب الحالة
            var lawsuitsByStatus = lawsuits
                .GroupBy(l => string.IsNullOrEmpty(l.Status) ? "غير محدد" : l.Status)
                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.LawsuitsByStatus = lawsuitsByStatus;

            // توزيع حسب درجة التقاضي
            var lawsuitsByLevel = lawsuits
                .GroupBy(l => string.IsNullOrEmpty(l.CourtLevel) ? "غير محدد" : l.CourtLevel)
                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.LawsuitsByLevel = lawsuitsByLevel;

            // توزيع حسب الفرع (أعلى 7)
            var lawsuitsByBranch = lawsuits
                .Where(l => l.Branch != null)
                .GroupBy(l => l.Branch!.BranchName)
                .OrderByDescending(g => g.Count())
                .Take(7)
                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.LawsuitsByBranch = lawsuitsByBranch;

            // ════════════════════════════════════════════════
            // 2. القضايا الاستئنافية
            // ════════════════════════════════════════════════
            var appeals = _db.AppealCases
                .Where(a => a.RegistrationDate >= from && a.RegistrationDate <= to)
                .Where(a => bId == null || a.BranchId == bId)
                .ToList();

            ViewBag.TotalAppeals  = appeals.Count;
            ViewBag.ActiveAppeals = appeals.Count(a => a.Status == "نشطة");

            // ════════════════════════════════════════════════
            // 3. المحكمة العليا
            // ════════════════════════════════════════════════
            var supreme = _db.SupremeCourtCases
                .Where(s => s.RegistrationDate >= from && s.RegistrationDate <= to)
                .Where(s => bId == null || s.BranchId == bId)
                .ToList();

            ViewBag.TotalSupreme  = supreme.Count;
            ViewBag.ActiveSupreme = supreme.Count(s => s.Status == "نشطة");

            // ════════════════════════════════════════════════
            // 4. أحكام الشركة
            // ════════════════════════════════════════════════
            var verdicts = _db.CompanyVerdicts
                .Where(v => v.RegistrationDate >= from && v.RegistrationDate <= to)
                .Where(v => bId == null || v.BranchId == bId)
                .ToList();

            ViewBag.TotalVerdicts       = verdicts.Count;
            ViewBag.VerdictForCompany   = verdicts.Count(v => v.VerdictType == "لصالح الشركة");
            ViewBag.VerdictAgainstComp  = verdicts.Count(v => v.VerdictType == "ضد الشركة");
            ViewBag.VerdictSettled      = verdicts.Count(v => v.VerdictType == "تسوية");
            ViewBag.VerdictForAmount    = verdicts.Where(v => v.VerdictType == "لصالح الشركة").Sum(v => v.JudgmentAmount ?? 0);
            ViewBag.VerdictAgainstAmt   = verdicts.Where(v => v.VerdictType == "ضد الشركة").Sum(v => v.JudgmentAmount ?? 0);

            // ════════════════════════════════════════════════
            // 5. أتعاب المحامين الخواص
            // ════════════════════════════════════════════════
            var fees = _db.PrivateLawyerFees
                .Where(f => f.FeeDate >= from && f.FeeDate <= to)
                .Where(f => bId == null || f.BranchId == bId)
                .ToList();

            ViewBag.TotalFeeFiles    = fees.Count;
            ViewBag.TotalFees        = fees.Sum(f => f.TotalFees);
            ViewBag.TotalPaid        = fees.Sum(f => f.PaidAmount);
            ViewBag.TotalRemaining   = fees.Sum(f => f.TotalFees) - fees.Sum(f => f.PaidAmount);
            ViewBag.FeeWinCount      = fees.Count(f => f.VerdictType == "لصالح الشركة");
            ViewBag.FeeLoseCount     = fees.Count(f => f.VerdictType == "ضد الشركة");
            ViewBag.FeeSettleCount   = fees.Count(f => f.VerdictType == "تسوية");
            ViewBag.FeeActiveCount   = fees.Count(f => f.FileStatus == "تحت التداول");
            ViewBag.FeeAdjournCount  = fees.Count(f => f.FileStatus == "مواجل");
            ViewBag.FeeJudgedCount   = fees.Count(f => f.FileStatus == "محكوم");
            ViewBag.FeeClosedCount   = fees.Count(f => f.FileStatus == "مغلق");

            // ════════════════════════════════════════════════
            // 6. أتعاب إدارة القضايا
            // ════════════════════════════════════════════════
            var caseMgmt = _db.CaseManagementFees
                .Where(c => c.RegistrationDate >= from && c.RegistrationDate <= to)
                .Where(c => bId == null || c.BranchId == bId)
                .ToList();

            ViewBag.TotalCaseMgmt      = caseMgmt.Count;
            ViewBag.TotalAppealFees    = caseMgmt.Sum(c => c.AppealFees ?? 0);
            ViewBag.TotalSupremeFees   = caseMgmt.Sum(c => c.SupremeFees ?? 0);

            // ════════════════════════════════════════════════
            // 7. الخزينة (شهرياً للسنة الحالية)
            // ════════════════════════════════════════════════
            var treasury = _db.Treasuries
                .Where(t => t.RegistrationDate >= from && t.RegistrationDate <= to)
                .Where(t => bId == null || t.BranchId == bId)
                .ToList();

            ViewBag.TotalTreasury = treasury.Sum(t => t.CheckAmount ?? 0);
            ViewBag.TotalChecks   = treasury.Count;

            // شهرياً (12 شهر من السنة الحالية)
            int curYear = DateTime.Today.Year;
            var monthlyTreasury = Enumerable.Range(1, 12)
                .Select(m => new {
                    Month = m,
                    Amount = treasury
                        .Where(t => t.RegistrationDate.Year == curYear && t.RegistrationDate.Month == m)
                        .Sum(t => t.CheckAmount ?? 0)
                })
                .ToList();

            ViewBag.TreasuryMonths  = monthlyTreasury.Select(x => GetMonthName(x.Month)).ToList();
            ViewBag.TreasuryAmounts = monthlyTreasury.Select(x => x.Amount).ToList();

            // ════════════════════════════════════════════════
            // 8. الاستشارات
            // ════════════════════════════════════════════════
            var consultations = _db.Consultations
                .Where(c => c.RequestDate >= from && c.RequestDate <= to)
                .ToList();

            ViewBag.TotalConsultations   = consultations.Count;
            ViewBag.PendingConsultations = consultations.Count(c => c.Status == "قيد الدراسة");
            ViewBag.DoneConsultations    = consultations.Count(c => c.Status == "منجزة");
            ViewBag.RejectedConsultations= consultations.Count(c => c.Status == "مرفوضة");

            // ════════════════════════════════════════════════
            // 9. سجل المراسلات
            // ════════════════════════════════════════════════
            var mails = _db.MailRecords
                .Where(m => m.MailDate >= from && m.MailDate <= to)
                .ToList();

            ViewBag.TotalMails    = mails.Count;
            ViewBag.OutgoingMails = mails.Count(m => m.Direction == "صادر");
            ViewBag.IncomingMails = mails.Count(m => m.Direction == "وارد");

            // شهرياً للمراسلات
            var monthlyMails = Enumerable.Range(1, 12).Select(m => new {
                Out = mails.Count(x => x.MailDate.Year == curYear && x.MailDate.Month == m && x.Direction == "صادر"),
                In  = mails.Count(x => x.MailDate.Year == curYear && x.MailDate.Month == m && x.Direction == "وارد"),
            }).ToList();
            ViewBag.MailMonthsOut = monthlyMails.Select(x => x.Out).ToList();
            ViewBag.MailMonthsIn  = monthlyMails.Select(x => x.In).ToList();

            // ════════════════════════════════════════════════
            // 10. التسويات
            // ════════════════════════════════════════════════
            var reservations = _db.ReservationSettlements
                .Where(r => r.ReservationDate >= from && r.ReservationDate <= to)
                .ToList();
            ViewBag.TotalReservations = reservations.Count;

            // ════════════════════════════════════════════════
            // ملخص KPI إجمالي
            // ════════════════════════════════════════════════
            ViewBag.GrandTotalCases = lawsuits.Count + appeals.Count + supreme.Count;
            ViewBag.GrandTotalFees  = (decimal)ViewBag.TotalFees + (decimal)ViewBag.TotalAppealFees + (decimal)ViewBag.TotalSupremeFees;

            return View();
        }

        private static string GetMonthName(int m) => m switch {
            1 => "يناير", 2 => "فبراير", 3 => "مارس", 4 => "أبريل",
            5 => "مايو",  6 => "يونيو",  7 => "يوليو", 8 => "أغسطس",
            9 => "سبتمبر",10 => "أكتوبر",11 => "نوفمبر",12 => "ديسمبر",
            _ => ""
        };
    }
}
