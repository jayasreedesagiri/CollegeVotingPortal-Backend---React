using Microsoft.EntityFrameworkCore;
using College_Voting_Portal.Enum;

namespace College_Voting_Portal.Models
{
    public class VotingDbContext : DbContext
    {
        public VotingDbContext(DbContextOptions<VotingDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => 
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique College ID
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.CollegeId)
                .IsUnique();

            //One-to-One: User - Student
            modelBuilder.Entity<User>()
                .HasOne(u => u.Student)
                .WithOne(s => s.User)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // One-to-Many: Election - Candidate
            modelBuilder.Entity<Election>()
                .HasMany(e => e.Candidates)
                .WithOne(c => c.Election)
                .HasForeignKey(c => c.ElectionId)
                .OnDelete(DeleteBehavior.NoAction);

            //One-to-Many: Election - Vote
            modelBuilder.Entity<Election>()
                .HasMany(e => e.Votes)
                .WithOne(v => v.Election)
                .HasForeignKey(v => v.ElectionId)
                .OnDelete(DeleteBehavior.NoAction);

            //One-to-Many: Student - Vote
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Votes)
                .WithOne(v => v.Student)
                .HasForeignKey(v => v.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            //One-to-Many: Student - Candidate
            modelBuilder.Entity<Student>()
                .HasMany(s => s.CandidateRegistrations)
                .WithOne(c => c.Student)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            //One-to-Many: Candidate - Vote
            modelBuilder.Entity<Candidate>()
                .HasMany(c => c.Votes)
                .WithOne(v => v.Candidate)
                .HasForeignKey(v => v.CandidateId)
                .OnDelete(DeleteBehavior.NoAction);

            // Election created by Admin User
            modelBuilder.Entity<Election>()
                .HasOne(e => e.AdminUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(

                 new User
                 {
                     UserId = 1,
                     UserName = "Administrator",
                     Email = "admin@college.edu",
                     PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin", workFactor: 11),
                     Role = UserRole.Admin
                 }

            );

        }
    }
}
