using BasicFormAppFeb1426.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicFormAppFeb1426.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options) 
        {
        }

        public DbSet<Joiners> Application { get; set; }

    }
}
