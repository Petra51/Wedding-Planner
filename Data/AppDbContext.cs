using Microsoft.EntityFrameworkCore;
using WeddingP.Models;

namespace WeddingP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
          DbContextOptions<AppDbContext> opt)
          : base(opt) { }

        public DbSet<PartnerCategory> PartnerCategories => Set<PartnerCategory>();

        public DbSet<Partner> Partners => Set<Partner>();
    }

}
