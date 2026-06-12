using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class ReservationsSettlementController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ReservationsSettlementController(ApplicationDbContext db) => _db = db;

        public IActionResult Index(string? search, string? branch, string? status)
        {
            var q = _db.ReservationSettlements
                .Include(x => x.Branch).Include(x => x.LegalMember)
                .Include(x => x.Department).Include(x => x.Bank).Include(x => x.BankBranch)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.IncidentNumber.Contains(search) ||
                                 x.ReserveeName.Contains(search) ||
                                 (x.ReservationSource != null && x.ReservationSource.Contains(search)) ||
                                 (x.PrimaryCaseNumber != null && x.PrimaryCaseNumber.Contains(search)) ||
                                 (x.CheckNumber != null && x.CheckNumber.Contains(search)));

            if (!string.IsNullOrWhiteSpace(branch) && Guid.TryParse(branch, out var bId))
                q = q.Where(x => x.BranchId == bId);

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.Status == status);

            ViewBag.Search = search;
            ViewBag.Branch = branch;
            ViewBag.Status = status;
            ViewBag.Total         = q.Count();
            ViewBag.PendingCount  = _db.ReservationSettlements.Count(x => x.Status == "قيد المعالجة");
            ViewBag.SettledCount  = _db.ReservationSettlements.Count(x => x.Status == "تمت التسوية");
            ViewBag.TotalReserved = _db.ReservationSettlements.Sum(x => (decimal?)(x.ReservationAmount ?? 0)) ?? 0;
            ViewBag.TotalSettled  = _db.ReservationSettlements.Sum(x => (decimal?)(x.SettledAmount ?? 0)) ?? 0;
            LoadDropdowns();
            return View(q.OrderByDescending(x => x.ReservationDate).ToList());
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Save(ReservationSettlement model)
        {
            if (!ModelState.IsValid) { LoadDropdowns(); return View("Index", GetList()); }

            if (model.Id == Guid.Empty)
            {
                model.Id      = Guid.NewGuid();
                model.Created = DateTime.UtcNow;
                _db.ReservationSettlements.Add(model);
                TempData["Success"] = "تمت الإضافة بنجاح.";
            }
            else
            {
                var e = _db.ReservationSettlements.Find(model.Id);
                if (e == null) return NotFound();
                e.IncidentNumber    = model.IncidentNumber;
                e.ReserveeName      = model.ReserveeName;
                e.ReservationSource = model.ReservationSource;
                e.RegistrationDate  = model.RegistrationDate;
                e.ReservationDate   = model.ReservationDate;
                e.SettlementDate    = model.SettlementDate;
                e.BranchId          = model.BranchId;
                e.DepartmentId      = model.DepartmentId;
                e.BankId            = model.BankId;
                e.BankBranchId      = model.BankBranchId;
                e.LegalMemberId     = model.LegalMemberId;
                e.ReservationAmount = model.ReservationAmount;
                e.SettledAmount     = model.SettledAmount;
                e.Status            = model.Status;
                e.CourtOrderNumber  = model.CourtOrderNumber;
                e.PrimaryCaseNumber = model.PrimaryCaseNumber;
                e.CheckNumber       = model.CheckNumber;
                e.CaseNature        = model.CaseNature;
                e.Notes             = model.Notes;
                e.Modified          = DateTime.UtcNow;
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.ReservationSettlements.Find(id);
            if (e != null)
            {
                TrashHelper.Log(_db, TrashTypes.ReservationSettlement, e.ReserveeName, User.Identity?.Name);
                _db.ReservationSettlements.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── إضافة سريعة: جهة الحجز (اسم الحاجز) ──────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult AddReservingParty(string name)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrEmpty(name)) return BadRequest();
            var existing = _db.ReservingParties.FirstOrDefault(p => p.PartyName == name);
            if (existing != null) return Json(new { id = existing.Id, name = existing.PartyName });
            var p = new ReservingParty { Id = Guid.NewGuid(), PartyName = name, Created = DateTime.UtcNow };
            _db.ReservingParties.Add(p); _db.SaveChanges();
            return Json(new { id = p.Id, name = p.PartyName });
        }

        // ── إضافة سريعة: طبيعة الدعوى ────────────────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult AddLawsuitNature(string name)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrEmpty(name)) return BadRequest();
            var existing = _db.LawsuitNatures.FirstOrDefault(n => n.NatureName == name);
            if (existing != null) return Json(new { id = existing.Id, name = existing.NatureName });
            var n = new LawsuitNature { Id = Guid.NewGuid(), NatureName = name, Created = DateTime.UtcNow };
            _db.LawsuitNatures.Add(n); _db.SaveChanges();
            return Json(new { id = n.Id, name = n.NatureName });
        }

        // ── إضافة سريعة: مصرف (المحجوز لديه) ─────────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult AddBank(string name, string? code)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrEmpty(name)) return BadRequest();
            var existing = _db.Banks.FirstOrDefault(b => b.BankName == name);
            if (existing != null) return Json(new { id = existing.Id, name = existing.BankName, code = existing.Code });
            var b = new Bank { Id = Guid.NewGuid(), BankName = name, Code = code?.Trim(), Created = DateTime.UtcNow };
            _db.Banks.Add(b); _db.SaveChanges();
            return Json(new { id = b.Id, name = b.BankName, code = b.Code });
        }

        // ── إضافة سريعة: فرع مصرف (تحت المصرف المختار) ───────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult AddBankBranch(Guid bankId, string name, string? code)
        {
            name = (name ?? "").Trim();
            if (string.IsNullOrEmpty(name) || bankId == Guid.Empty) return BadRequest();
            if (!_db.Banks.Any(b => b.Id == bankId)) return BadRequest();
            var existing = _db.BankBranches.FirstOrDefault(x => x.BankId == bankId && x.BranchName == name);
            if (existing != null) return Json(new { id = existing.Id, bankId = existing.BankId, name = existing.BranchName, code = existing.Code });
            var br = new BankBranch { Id = Guid.NewGuid(), BankId = bankId, BranchName = name, Code = code?.Trim(), Created = DateTime.UtcNow };
            _db.BankBranches.Add(br); _db.SaveChanges();
            return Json(new { id = br.Id, bankId = br.BankId, name = br.BranchName, code = br.Code });
        }

        // ════════ تعديل وحذف عناصر القوائم (من نوافذ الإدارة السريعة) ════════

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult UpdateReservingParty(Guid id, string name)
        {
            name = (name ?? "").Trim();
            var e = _db.ReservingParties.Find(id);
            if (e == null || string.IsNullOrEmpty(name)) return BadRequest();
            var old = e.PartyName;
            e.PartyName = name; e.Modified = DateTime.UtcNow;
            // تحديث السجلات القديمة التي تحمل الاسم السابق
            foreach (var r in _db.ReservationSettlements.Where(x => x.ReservationSource == old))
                r.ReservationSource = name;
            _db.SaveChanges();
            return Json(new { id = e.Id, name = e.PartyName });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteReservingParty(Guid id)
        {
            var e = _db.ReservingParties.Find(id);
            if (e == null) return BadRequest();
            _db.ReservingParties.Remove(e); _db.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult UpdateLawsuitNature(Guid id, string name)
        {
            name = (name ?? "").Trim();
            var e = _db.LawsuitNatures.Find(id);
            if (e == null || string.IsNullOrEmpty(name)) return BadRequest();
            var old = e.NatureName;
            e.NatureName = name; e.Modified = DateTime.UtcNow;
            foreach (var r in _db.ReservationSettlements.Where(x => x.CaseNature == old))
                r.CaseNature = name;
            _db.SaveChanges();
            return Json(new { id = e.Id, name = e.NatureName });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteLawsuitNature(Guid id)
        {
            var e = _db.LawsuitNatures.Find(id);
            if (e == null) return BadRequest();
            _db.LawsuitNatures.Remove(e); _db.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult UpdateBank(Guid id, string name, string? code)
        {
            name = (name ?? "").Trim();
            var e = _db.Banks.Find(id);
            if (e == null || string.IsNullOrEmpty(name)) return BadRequest();
            e.BankName = name; e.Code = code?.Trim(); e.Modified = DateTime.UtcNow;
            _db.SaveChanges();
            return Json(new { id = e.Id, name = e.BankName, code = e.Code });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteBank(Guid id)
        {
            var e = _db.Banks.Find(id);
            if (e == null) return BadRequest();
            try
            {
                _db.Banks.Remove(e); _db.SaveChanges();
                return Json(new { ok = true });
            }
            catch (DbUpdateException)
            {
                return BadRequest("لا يمكن حذف المصرف لأنه مستخدم في سجلات موجودة.");
            }
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult UpdateBankBranch(Guid id, string name, string? code)
        {
            name = (name ?? "").Trim();
            var e = _db.BankBranches.Find(id);
            if (e == null || string.IsNullOrEmpty(name)) return BadRequest();
            e.BranchName = name; e.Code = code?.Trim(); e.Modified = DateTime.UtcNow;
            _db.SaveChanges();
            return Json(new { id = e.Id, bankId = e.BankId, name = e.BranchName, code = e.Code });
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteBankBranch(Guid id)
        {
            var e = _db.BankBranches.Find(id);
            if (e == null) return BadRequest();
            try
            {
                _db.BankBranches.Remove(e); _db.SaveChanges();
                return Json(new { ok = true });
            }
            catch (DbUpdateException)
            {
                return BadRequest("لا يمكن حذف الفرع لأنه مستخدم في سجلات موجودة.");
            }
        }

        private void LoadDropdowns()
        {
            ViewBag.Branches        = new SelectList(_db.Branches.OrderBy(b => b.BranchName),         "Id", "BranchName");
            ViewBag.LegalMembers    = new SelectList(_db.LegalMembers.OrderBy(m => m.MemberName),      "Id", "MemberName");
            ViewBag.Departments     = new SelectList(_db.Departments.OrderBy(d => d.Title),            "Id", "Title");
            ViewBag.Banks           = new SelectList(
                _db.Banks.OrderBy(b => b.Code).ThenBy(b => b.BankName)
                   .Select(b => new { b.Id, Display = (b.Code == null || b.Code == "") ? b.BankName : b.Code + " — " + b.BankName }),
                "Id", "Display");
            ViewBag.BankBranches    = _db.BankBranches.OrderBy(x => x.Code).ThenBy(x => x.BranchName)
                                         .Select(x => new { id = x.Id, bankId = x.BankId, name = x.BranchName, code = x.Code })
                                         .ToList<object>();
            ViewBag.BanksJs         = _db.Banks.OrderBy(b => b.Code).ThenBy(b => b.BankName)
                                         .Select(b => new { id = b.Id, name = b.BankName, code = b.Code })
                                         .ToList<object>();
            ViewBag.ReservingParties = _db.ReservingParties.OrderBy(p => p.PartyName).Select(p => p.PartyName).ToList();
            ViewBag.LawsuitNatures   = _db.LawsuitNatures.OrderBy(n => n.NatureName).Select(n => n.NatureName).ToList();
            ViewBag.ReservingPartiesJs = _db.ReservingParties.OrderBy(p => p.PartyName)
                                            .Select(p => new { id = p.Id, name = p.PartyName }).ToList<object>();
            ViewBag.LawsuitNaturesJs   = _db.LawsuitNatures.OrderBy(n => n.NatureName)
                                            .Select(n => new { id = n.Id, name = n.NatureName }).ToList<object>();
        }

        private List<ReservationSettlement> GetList() =>
            _db.ReservationSettlements.Include(x => x.Branch).Include(x => x.LegalMember)
               .Include(x => x.Department).Include(x => x.Bank).Include(x => x.BankBranch)
               .OrderByDescending(x => x.ReservationDate).ToList();
    }
}
