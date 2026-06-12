using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LegalDepatment.Controllers
{
    public class MailRecordController : Controller
    {
        private readonly ApplicationDbContext _db;
        public MailRecordController(ApplicationDbContext db) => _db = db;

        // ── الصفحة الرئيسية ───────────────────────────────────────
        public IActionResult Index(string? direction, string? search)
        {
            var q = _db.MailRecords
                .Include(x => x.SendingParty)
                .Include(x => x.ReceivingParty)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(direction)) q = q.Where(x => x.Direction == direction);
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Subject.Contains(search) ||
                                 x.MailNumber.Contains(search) ||
                                 (x.SendingParty  != null && x.SendingParty.PartyName.Contains(search)) ||
                                 (x.ReceivingParty != null && x.ReceivingParty.PartyName.Contains(search)));

            ViewBag.Filter   = direction;
            ViewBag.Search   = search;
            ViewBag.OutCount = _db.MailRecords.Count(x => x.Direction == "صادر");
            ViewBag.InCount  = _db.MailRecords.Count(x => x.Direction == "وارد");
            LoadDropdowns();
            return View(q.OrderByDescending(x => x.MailDate).ToList());
        }

        // ── سجل الصادر ───────────────────────────────────────────
        public IActionResult Outgoing(string? search)
        {
            var q = _db.MailRecords
                .Include(x => x.ReceivingParty)
                .Where(x => x.Direction == "صادر").AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Subject.Contains(search) ||
                                 x.MailNumber.Contains(search) ||
                                 (x.ReceivingParty != null && x.ReceivingParty.PartyName.Contains(search)));
            ViewBag.Search = search;
            ViewBag.Total  = q.Count();
            LoadDropdowns();
            return View(q.OrderByDescending(x => x.MailDate).ToList());
        }

        // ── سجل الوارد ───────────────────────────────────────────
        public IActionResult Incoming(string? search)
        {
            var q = _db.MailRecords
                .Include(x => x.SendingParty)
                .Where(x => x.Direction == "وارد").AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.Subject.Contains(search) ||
                                 x.MailNumber.Contains(search) ||
                                 (x.SendingParty != null && x.SendingParty.PartyName.Contains(search)));
            ViewBag.Search = search;
            ViewBag.Total  = q.Count();
            LoadDropdowns();
            return View(q.OrderByDescending(x => x.MailDate).ToList());
        }

        // ── إضافة ─────────────────────────────────────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Create(string mailNumber, DateTime mailDate,
            string direction, string subject,
            Guid? sendingPartyId, Guid? receivingPartyId,
            string? handledBy, string? notes)
        {
            if (string.IsNullOrWhiteSpace(mailNumber) || string.IsNullOrWhiteSpace(subject))
            {
                TempData["Error"] = "رقم البريد والموضوع مطلوبان.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _db.MailRecords.Add(new MailRecord
                {
                    Id              = Guid.NewGuid(),
                    MailNumber      = mailNumber.Trim(),
                    MailDate        = mailDate,
                    Direction       = direction,
                    Subject         = subject.Trim(),
                    SendingPartyId  = sendingPartyId,
                    ReceivingPartyId = receivingPartyId,
                    HandledBy       = handledBy?.Trim(),
                    Notes           = notes?.Trim()
                });
                _db.SaveChanges();
                TempData["Success"] = "تم تسجيل البريد بنجاح.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        // ── تعديل ─────────────────────────────────────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string mailNumber, DateTime mailDate,
            string direction, string subject,
            Guid? sendingPartyId, Guid? receivingPartyId,
            string? handledBy, string? notes)
        {
            if (string.IsNullOrWhiteSpace(mailNumber) || string.IsNullOrWhiteSpace(subject))
            {
                TempData["Error"] = "رقم البريد والموضوع مطلوبان.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var e = _db.MailRecords.Find(id);
                if (e == null)
                {
                    TempData["Error"] = "لم يتم العثور على السجل.";
                    return RedirectToAction(nameof(Index));
                }
                e.MailNumber       = mailNumber.Trim();
                e.MailDate         = mailDate;
                e.Direction        = direction;
                e.Subject          = subject.Trim();
                e.SendingPartyId   = sendingPartyId;
                e.ReceivingPartyId = receivingPartyId;
                e.HandledBy        = handledBy?.Trim();
                e.Notes            = notes?.Trim();
                e.Modified         = DateTime.UtcNow;
                _db.SaveChanges();
                TempData["Success"] = "تم التعديل بنجاح.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        // ── حذف ──────────────────────────────────────────────────
        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var e = _db.MailRecords.Find(id);
            if (e != null)
            {
                try
                {
                    TrashHelper.Log(_db, TrashTypes.MailRecord,
                        e.MailNumber ?? e.Subject ?? e.Id.ToString(), User.Identity?.Name);
                    _db.MailRecords.Remove(e);
                    _db.SaveChanges();
                    TempData["Success"] = "تم الحذف بنجاح.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "فشل الحذف: " + (ex.InnerException?.Message ?? ex.Message);
                }
            }
            else
            {
                TempData["Error"] = "لم يتم العثور على السجل.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── جدول الجهات المرسِلة (CRUD بسيط) ────────────────────
        public IActionResult SendingParties() =>
            View(_db.SendingParties.OrderBy(x => x.PartyName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult CreateSendingParty(string partyName, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(partyName))
            {
                try
                {
                    _db.SendingParties.Add(new SendingParty { Id = Guid.NewGuid(), PartyName = partyName.Trim(), Notes = notes?.Trim() });
                    _db.SaveChanges();
                    TempData["Success"] = "تمت الإضافة بنجاح.";
                }
                catch (Exception ex) { TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message); }
            }
            return RedirectToAction(nameof(SendingParties));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteSendingParty(Guid id)
        {
            var e = _db.SendingParties.Find(id);
            if (e != null) { try { _db.SendingParties.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف."; } catch (Exception ex) { TempData["Error"] = ex.InnerException?.Message ?? ex.Message; } }
            return RedirectToAction(nameof(SendingParties));
        }

        // ── جدول الجهات المستلِمة (CRUD بسيط) ───────────────────
        public IActionResult ReceivingParties() =>
            View(_db.ReceivingParties.OrderBy(x => x.PartyName).ToList());

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult CreateReceivingParty(string partyName, string? notes)
        {
            if (!string.IsNullOrWhiteSpace(partyName))
            {
                try
                {
                    _db.ReceivingParties.Add(new ReceivingParty { Id = Guid.NewGuid(), PartyName = partyName.Trim(), Notes = notes?.Trim() });
                    _db.SaveChanges();
                    TempData["Success"] = "تمت الإضافة بنجاح.";
                }
                catch (Exception ex) { TempData["Error"] = "فشل الحفظ: " + (ex.InnerException?.Message ?? ex.Message); }
            }
            return RedirectToAction(nameof(ReceivingParties));
        }

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult DeleteReceivingParty(Guid id)
        {
            var e = _db.ReceivingParties.Find(id);
            if (e != null) { try { _db.ReceivingParties.Remove(e); _db.SaveChanges(); TempData["Success"] = "تم الحذف."; } catch (Exception ex) { TempData["Error"] = ex.InnerException?.Message ?? ex.Message; } }
            return RedirectToAction(nameof(ReceivingParties));
        }

        // ── مساعد ─────────────────────────────────────────────────
        private void LoadDropdowns()
        {
            ViewBag.SendingParties  = new SelectList(_db.SendingParties.OrderBy(x => x.PartyName),  "Id", "PartyName");
            ViewBag.ReceivingParties = new SelectList(_db.ReceivingParties.OrderBy(x => x.PartyName), "Id", "PartyName");
        }
    }
}
