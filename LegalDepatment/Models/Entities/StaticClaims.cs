using System.Security.Claims;

namespace LegalDepatment.Models.Entities
{
    public class StaticClaims
    {
        public static readonly IReadOnlyList<Claim> All = new List<Claim>
      {
          new Claim("Create", "true"),
          new Claim("Edit", "true"),
          new Claim("Delete", "true"),
          new Claim("EditUser", "true"),
          new Claim("SiteState", "true"),
          new Claim("UserProfile", "true")

      };

    }
}
