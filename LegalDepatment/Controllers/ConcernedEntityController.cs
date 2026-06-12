using LegalDepatment.Classes;
using Microsoft.AspNetCore.Mvc;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;

namespace LegalDepatment.Controllers
{
    public class ConcernedEntityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConcernedEntityController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.ConcernedEntities.OrderBy(c => c.ConcernedEntityName).ToList();
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string entityName)
        {
            if (!string.IsNullOrWhiteSpace(entityName))
            {
                _context.ConcernedEntities.Add(new ConcernedEntity
                {
                    Id = Guid.NewGuid(),
                    ConcernedEntityName = entityName.Trim()
                });
                _context.SaveChanges();
                TempData["Success"] = "تم إضافة الجهة المعنية بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string entityName)
        {
            var entity = _context.ConcernedEntities.Find(id);
            if (entity != null && !string.IsNullOrWhiteSpace(entityName))
            {
                entity.ConcernedEntityName = entityName.Trim();
                entity.Modified            = DateTime.UtcNow;
                _context.SaveChanges();
                TempData["Success"] = "تم تعديل الجهة المعنية بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var entity = _context.ConcernedEntities.Find(id);
            if (entity != null)
            {
                TrashHelper.Log(_context, TrashTypes.ConcernedEntity, entity.ConcernedEntityName, User.Identity?.Name);
                _context.ConcernedEntities.Remove(entity);
                _context.SaveChanges();
                TempData["Success"] = "تم حذف الجهة المعنية بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
