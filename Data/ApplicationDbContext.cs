using Befit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Befit.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Befit.Models.ExcerciseType> ExcerciseType { get; set; } = default!;
        public DbSet<Befit.Models.TrainingSession> TrainingSession { get; set; } = default!;
        public DbSet<Befit.Models.ExcerciseEntry> ExcerciseEntry { get; set; } = default!;
    }
}