namespace MVCDZ1.Models
{
    using Microsoft.EntityFrameworkCore;

    public class AplicationDBContext : DbContext
    {
        public AplicationDBContext(DbContextOptions<AplicationDBContext> opitions) : base(opitions) { }

        public DbSet<Product> Products { get; set; }
    }
}
