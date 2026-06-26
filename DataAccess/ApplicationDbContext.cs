using EnrollmentSystem.Models;
 
using Microsoft.EntityFrameworkCore;
 
namespace EnrollmentSystem.DataAccess
{
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            public DbSet<Participant> Participants { get; set; }
            public DbSet<Programs> Programs { get; set; }
            public DbSet<Enrollment> Enrollments { get; set; }
            public DbSet<EnrollmentListItem> EnrollmentListItems { get; set; }
            public DbSet<EnrollmentSummary> EnrollmentSummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Participant>().ToTable("Participants").HasKey(p => p.ParticipantID);
            modelBuilder.Entity<Programs>().ToTable("Programs").HasKey(p => p.ProgramID);
            modelBuilder.Entity<Enrollment>().ToTable("Enrollments").HasKey(e => e.EnrollmentID);
            modelBuilder.Entity<EnrollmentListItem>().HasNoKey();
            modelBuilder.Entity<EnrollmentSummary>().HasNoKey();

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Participant)
                .WithMany(p => p.Enrollments)
                .HasForeignKey(e => e.ParticipantID);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Program)
                .WithMany(p => p.Enrollments)
                .HasForeignKey(e => e.ProgramID);
        }
    }
}
 
