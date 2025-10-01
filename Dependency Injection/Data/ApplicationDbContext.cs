using Dependency_Injection.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dependency_Injection.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CreditApplicaton> CreditApplicatonModel { get; set; }
        //public DbSet<CreditResult> CreditResultModel{ get; set; }
    }
}
