using Microsoft.EntityFrameworkCore;
using StudendMVC.Models;

namespace StudendMVC.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) { }

        public DbSet<Student> students { get; set; }
        public DbSet<Gender> Genders { get; set; }

        public DbSet<SiteContent> SiteContents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Gender>().HasData(
                new Gender { GenderID = 1, Name = "male" },
                new Gender { GenderID = 2, Name = "Female" }
                );
            modelBuilder.Entity<SiteContent>().HasData(
                new SiteContent { Id=1,Key="HomeTitle", Value="Welcome to student MVC"}
                );
            base.OnModelCreating(modelBuilder);
        }
         
    }
}
