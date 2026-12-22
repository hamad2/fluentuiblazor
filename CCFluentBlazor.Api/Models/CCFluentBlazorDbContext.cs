using Microsoft.EntityFrameworkCore;

namespace CCFluentBlazor.Api.Models
{
    public class CCFluentBlazorDbContext(DbContextOptions<CCFluentBlazorDbContext> options)
        : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
