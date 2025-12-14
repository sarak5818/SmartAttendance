using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Lecture> Lectures { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<SavedAttendance> SavedAttendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Student Configuration
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(7);
                entity.Property(e => e.Group).HasMaxLength(10).IsRequired();
                entity.Property(e => e.Pass).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // Doctor Configuration
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.Email);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Pass).IsRequired();
                entity.Property(e => e.LecturesJson).IsRequired().HasDefaultValue("[]");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // Lecture Configuration
            modelBuilder.Entity<Lecture>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).HasMaxLength(6);
                entity.Property(e => e.LectureName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.DoctorEmail).HasMaxLength(100);
                entity.Property(e => e.DurationJson).IsRequired().HasDefaultValue("{\"Hours\":0,\"Minutes\":0}");
                entity.Property(e => e.LocationJson).IsRequired().HasDefaultValue("{\"Lat\":0,\"Lng\":0}");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.EndTime).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // Attendance Configuration
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.StuID).HasMaxLength(7);
                entity.Property(e => e.LectureCode).HasMaxLength(6);
                entity.Property(e => e.Group).HasMaxLength(10);
                entity.Property(e => e.LocationJson).IsRequired().HasDefaultValue("{\"Lat\":0,\"Lng\":0}");
                entity.Property(e => e.Time).HasDefaultValueSql("GETDATE()");

                // Create indexes
                entity.HasIndex(e => e.LectureCode);
                entity.HasIndex(e => e.StuID);
                entity.HasIndex(e => new { e.StuID, e.LectureCode }).IsUnique(); // Prevent duplicate attendance
            });

            // SavedAttendance Configuration
            modelBuilder.Entity<SavedAttendance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.LectureCode).HasMaxLength(6);
                entity.Property(e => e.LectureName).HasMaxLength(200);
                entity.Property(e => e.RecordsJson).IsRequired().HasDefaultValue("[]");
                entity.Property(e => e.SavedAt).HasDefaultValueSql("GETDATE()");
            });
        }
    }
}