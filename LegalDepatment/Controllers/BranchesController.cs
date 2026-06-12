using LegalDepatment.Classes;
using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    public class BranchesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BranchesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var branches = _context.Branches.OrderBy(b => b.BranchName).ToList();
            return View(branches);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string branchName)
        {
            if (!string.IsNullOrWhiteSpace(branchName))
            {
                _context.Branches.Add(new Branch { Id = Guid.NewGuid(), BranchName = branchName.Trim() });
                _context.SaveChanges();
                TempData["Success"] = "تم إضافة الفرع بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, string branchName)
        {
            var branch = _context.Branches.Find(id);
            if (branch != null && !string.IsNullOrWhiteSpace(branchName))
            {
                branch.BranchName = branchName.Trim();
                branch.Modified   = DateTime.UtcNow;
                _context.SaveChanges();
                TempData["Success"] = "تم تعديل الفرع بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var branch = _context.Branches.Find(id);
            if (branch != null)
            {
                TrashHelper.Log(_context, TrashTypes.Branch, branch.BranchName, User.Identity?.Name);
                _context.Branches.Remove(branch);
                _context.SaveChanges();
                TempData["Success"] = "تم حذف الفرع بنجاح.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
