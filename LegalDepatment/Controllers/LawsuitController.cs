using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class LawsuitController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LawsuitController(ApplicationDbContext db) => _db = db;

        // ── Index ─────────────────────────────────────────────────
        public IActionResult Index(string? search, string? status, string? branch)
        {
            var q = _db.Lawsuits
                .Include(l => l.Plaintiff)
                .Include(l => l.Lawyer)
                .Include(l => l.LegalMember)
                .Include(l => l.Branch)
                .Include(l => l.Court)
                .Include(l => l.ConcernedEntity)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(l => l.IncidentNumber.Contains(search) ||
                                 (l.CaseNumber != null && l.CaseNumber.Contains(search)) ||
                                 (l.Plaintiff != null && l.Plaintiff.PlaintiffName.Contains(search)));

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(l => l.Status == status);

            if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                q = q.Where(l => l.BranchId == bId);

            ViewBag.Search   = search;
            ViewBag.Status   = status;
            ViewBag.Branch   = branch;
            ViewBag.Branches = new SelectList(_db.Branches.OrderBy(b => b.BranchName), "Id", "BranchName");
            ViewBag.Total    = q.Count();

            return View(q.OrderByDescending(l => l.RegistrationDate).ToList());
        }

        // ── Create GET ────────────────────────────────────────────
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new Lawsuit { RegistrationDate = DateTime.Today, CaseYear = DateTime.Today.Year });
        }

        // ── Create POST ───────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Lawsuit model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(model.CourtId); return View(model); }

            model.Id      = Guid.NewGuid();
            model.Created = DateTime.UtcNow;
            _db.Lawsuits.Add(model);
            _db.SaveChanges();
            TempData["Success"] = "تم تسجيل الدعوى بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // ── Edit GET ──────────────────────────────────────────────
        public IActionResult Edit(Guid id)
        {
            var m = _db.Lawsuits.Find(id);
            if (m == null) return NotFound();
            LoadDropdowns(m.CourtId);
            return View(m);
        }

        // ── Edit POST ─────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Lawsuit model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(model.CourtId); return View(model); }

            var existing = _db.Lawsuits.Find(model.Id);
            if (existing == null) return NotFound();

            // Update fields
            existing.IncidentNumber    = model.IncidentNumber;
            existing.CaseNumber        = model.CaseNumber;
            existing.RegistrationDate  = model.RegistrationDate;
            existing.CaseYear          = model.CaseYear;
            existing.PlaintiffId       = model.PlaintiffId;
            existing.LawyerId          = model.LawyerId;
            existing.LegalMemberId     = model.LegalMemberId;
            existing.BranchId          = model.BranchId;
            existing.CourtId           = model.CourtId;
            existing.LegalDivisionId   = model.LegalDivisionId;
            existing.ConcernedEntityId = model.ConcernedEntityId;
            existing.CaseType          = model.CaseType;
            existing.CourtLevel        = model.CourtLevel;
            existing.Status            = model.Status;
            existing.ClaimAmount       = model.ClaimAmount;
            existing.JudgmentAmount    = model.JudgmentAmount;
            existing.NextHearingDate   = model.NextHearingDate;
            existing.LastHearingResult = model.LastHearingResult;
            existing.Notes             = model.Notes;
            existing.Modified          = DateTime.UtcNow;

            _db.SaveChanges();
            TempData["Success"] = "تم تعديل الدعوى بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        // ── Details ───────────────────────────────────────────────
        public IActionResult Details(Guid id)
        {
            var m = _db.Lawsuits
                .Include(l => l.Plaintiff).Include(l => l.Lawyer)
                .Include(l => l.Branch).Include(l => l.Court)
                .Include(l => l.ConcernedEntity)
                .FirstOrDefault(l => l.Id == id);
            if (m == null) return NotFound();
            return View(m);
        }

        // ── Delete POST ───────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var m = _db.Lawsuits.Find(id);
            if (m != null)
            {
                TrashHelper.Log(_db, TrashTypes.Lawsuit, m.CaseNumber ?? m.IncidentNumber ?? m.Id.ToString(), User.Identity?.Name);
                _db.Lawsuits.Remove(m);
                _db.SaveChanges();
                TempData["Success"] = "تم حذف الدعوى بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Helpers ───────────────────────────────────────────────
        private void LoadDropdowns(Guid? selectedCourtId = null)
        {
            ViewBag.Plaintiffs        = new SelectList(_db.Plaintiffs.OrderBy(p => p.PlaintiffName),              "Id", "PlaintiffName");
            ViewBag.Lawyers           = new SelectList(_db.Lawyers.OrderBy(l => l.LawyerName),                    "Id", "LawyerName");
            ViewBag.LegalMembers      = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName),               "Id", "MemberName");
            ViewBag.Branches          = new SelectList(_db.Branches.OrderBy(b => b.BranchName),                   "Id", "BranchName");
            ViewBag.Courts            = new SelectList(_db.Courts.OrderBy(c => c.CourtName),                      "Id", "CourtName");
            ViewBag.ConcernedEntities = new SelectList(_db.ConcernedEntities.OrderBy(c => c.ConcernedEntityName), "Id", "ConcernedEntityName");

            // الدوائر المرتبطة بالمحكمة المختارة
            if (selectedCourtId.HasValue)
                ViewBag.LegalDivisions = new SelectList(
                    _db.LegalDivisions.Where(d => d.CourtId == selectedCourtId).OrderBy(d => d.DivisionName),
                    "Id", "DivisionName");
            else
                ViewBag.LegalDivisions = new SelectList(Enumerable.Empty<LegalDivision>(), "Id", "DivisionName");
        }

        // ── AJAX: الدوائر حسب المحكمة ─────────────────────────────
        [HttpGet]
        public IActionResult GetDivisionsByCourt(Guid courtId)
        {
            var divisions = _db.LegalDivisions
                .Where(d => d.CourtId == courtId)
                .OrderBy(d => d.DivisionName)
                .Select(d => new { d.Id, d.DivisionName })
                .ToList();
            return Json(divisions);
        }
    }
}
