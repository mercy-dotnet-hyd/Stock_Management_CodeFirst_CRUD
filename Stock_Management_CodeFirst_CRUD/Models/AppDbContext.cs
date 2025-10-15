using Microsoft.EntityFrameworkCore;

namespace Stock_Management_CodeFirst_CRUD.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
