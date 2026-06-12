using LegalDepatment.Models;
using LegalDepatment.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LegalDepatment.Controllers
{
    /// <summary>
    /// نقطة موحّدة للإضافة السريعة من أي قائمة منسدلة في المنظومة.
    /// يُستدعى من المودال المشترك المعرّف في _LayoutDashboard (Partial/_QuickAdd).
    /// </summary>
    public class QuickAddController : Controller
    {
        private readonly ApplicationDbContext _db;
        public QuickAddController(ApplicationDbContext db) => _db = db;

        [HttpPost][ValidateAntiForgeryToken]
        public IActionResult Add(string type, string name, string? code)
        {
            name = (name ?? "").Trim();
            code = string.IsNullOrWhiteSpace(code) ? null : code.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type)) return BadRequest();

            switch (type)
            {
                case "Branch":
                {
                    var x = _db.Branches.FirstOrDefault(e => e.BranchName == name);
                    if (x != null) return Ok2(x.Id, x.BranchName);
                    var n = new Branch { Id = Guid.NewGuid(), BranchName = name };
                    _db.Branches.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.BranchName);
                }
                case "Court":
                {
                    var x = _db.Courts.FirstOrDefault(e => e.CourtName == name);
                    if (x != null) return Ok2(x.Id, x.CourtName);
                    var n = new Court { Id = Guid.NewGuid(), CourtName = name };
                    _db.Courts.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.CourtName);
                }
                case "LegalMember":
                {
                    var x = _db.LegalMembers.FirstOrDefault(e => e.MemberName == name);
                    if (x != null) return Ok2(x.Id, x.MemberName);
                    var n = new LegalMember { Id = Guid.NewGuid(), MemberName = name };
                    _db.LegalMembers.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.MemberName);
                }
                case "Plaintiff":
                {
                    var x = _db.Plaintiffs.FirstOrDefault(e => e.PlaintiffName == name);
                    if (x != null) return Ok2(x.Id, x.PlaintiffName);
                    var n = new Plaintiff { Id = Guid.NewGuid(), PlaintiffName = name };
                    _db.Plaintiffs.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.PlaintiffName);
                }
                case "Defendant":
                {
                    var x = _db.Defendants.FirstOrDefault(e => e.DefendantName == name);
                    if (x != null) return Ok2(x.Id, x.DefendantName);
                    var n = new Defendant { Id = Guid.NewGuid(), DefendantName = name };
                    _db.Defendants.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.DefendantName);
                }
                case "PrivateLawyer":
                {
                    var x = _db.PrivateLawyers.FirstOrDefault(e => e.LawyerName == name);
                    if (x != null) return Ok2(x.Id, x.LawyerName);
                    var n = new PrivateLawyer { Id = Guid.NewGuid(), LawyerName = name };
                    _db.PrivateLawyers.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.LawyerName);
                }
                case "Lawyer":
                {
                    var x = _db.Lawyers.FirstOrDefault(e => e.LawyerName == name);
                    if (x != null) return Ok2(x.Id, x.LawyerName);
                    var n = new Lawyer { Id = Guid.NewGuid(), LawyerName = name };
                    _db.Lawyers.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.LawyerName);
                }
                case "LegalDivision":
                {
                    var x = _db.LegalDivisions.FirstOrDefault(e => e.DivisionName == name);
                    if (x != null) return Ok2(x.Id, x.DivisionName);
                    var n = new LegalDivision { Id = Guid.NewGuid(), DivisionName = name };
                    _db.LegalDivisions.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.DivisionName);
                }
                case "ConcernedEntity":
                {
                    var x = _db.ConcernedEntities.FirstOrDefault(e => e.ConcernedEntityName == name);
                    if (x != null) return Ok2(x.Id, x.ConcernedEntityName);
                    var n = new ConcernedEntity { Id = Guid.NewGuid(), ConcernedEntityName = name };
                    _db.ConcernedEntities.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.ConcernedEntityName);
                }
                case "SendingParty":
                {
                    var x = _db.SendingParties.FirstOrDefault(e => e.PartyName == name);
                    if (x != null) return Ok2(x.Id, x.PartyName);
                    var n = new SendingParty { Id = Guid.NewGuid(), PartyName = name };
                    _db.SendingParties.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.PartyName);
                }
                case "ReceivingParty":
                {
                    var x = _db.ReceivingParties.FirstOrDefault(e => e.PartyName == name);
                    if (x != null) return Ok2(x.Id, x.PartyName);
                    var n = new ReceivingParty { Id = Guid.NewGuid(), PartyName = name };
                    _db.ReceivingParties.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.PartyName);
                }
                case "Bank":
                {
                    var x = _db.Banks.FirstOrDefault(e => e.BankName == name);
                    if (x != null) return Ok2(x.Id, x.BankName);
                    var n = new Bank { Id = Guid.NewGuid(), BankName = name, Code = code };
                    _db.Banks.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.BankName);
                }
                case "Department":
                {
                    var x = _db.Departments.FirstOrDefault(e => e.Title == name);
                    if (x != null) return Ok2(x.Id, x.Title);
                    var n = new Department { Id = Guid.NewGuid(), Title = name, Details = name };
                    _db.Departments.Add(n); _db.SaveChanges(); return Ok2(n.Id, n.Title);
                }
                default:
                    return BadRequest("نوع قائمة غير معروف.");
            }
        }

        private IActionResult Ok2(Guid id, string name) => Json(new { id, name });
    }
}
