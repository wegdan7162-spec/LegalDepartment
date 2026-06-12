using LegalDepatment.Models;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashboardController(ApplicationDbContext db) => _db = db;

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Registers()
        {
            ViewBag.LawsuitsCount         = _db.Lawsuits.Count();
            ViewBag.AnnouncedCount        = _db.AnnouncedSessions.Count();
            ViewBag.ExecutedCount         = _db.ExecutedJudgments.Count();
            ViewBag.VerdictCount          = _db.CompanyVerdicts.Count();
            ViewBag.VerdictWinCount       = _db.CompanyVerdicts.Count(x => x.VerdictType == "لصالح الشركة");
            ViewBag.VerdictLoseCount      = _db.CompanyVerdicts.Count(x => x.VerdictType == "ضد الشركة");
            ViewBag.OutgoingCount         = _db.MailRecords.Count(x => x.Direction == "صادر");
            ViewBag.IncomingCount         = _db.MailRecords.Count(x => x.Direction == "وارد");
            return View();
        }
    }
}