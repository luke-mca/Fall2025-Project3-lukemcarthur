using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LectureWebApp.Models;

namespace LectureWebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<LectureWebApp.Models.Actor> Actor { get; set; } = default!;
        public DbSet<LectureWebApp.Models.Movie> Movie { get; set; } = default!;
        public DbSet<LectureWebApp.Models.MovieActor> MovieActor { get; set; } = default!;
    }
}
