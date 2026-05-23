using Hospital_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options)
        {

        }


        public DbSet<Hospital> TblHospitals { get; set; }

        public DbSet<Staff> TblStaffs { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Separate Tables
            modelBuilder.Entity<Hospital>()
                .ToTable("TblHospitals");

            modelBuilder.Entity<Staff>()
                .ToTable("TblStaffs");


            // Hospital Unique Validation
            modelBuilder.Entity<Hospital>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Hospital>()
                .HasIndex(x => x.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<Hospital>()
                .HasIndex(x => x.RegistrationNumber)
                .IsUnique();

            modelBuilder.Entity<Hospital>()
                .HasIndex(x => x.LicenseNumber)
                .IsUnique();


            // Hospital Default Values
            modelBuilder.Entity<Hospital>()
                .Property(x => x.IsApproved)
                .HasDefaultValue(false);

            modelBuilder.Entity<Hospital>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<Hospital>()
                .Property(x => x.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");


            // Staff Relation
            modelBuilder.Entity<Staff>()
                .HasOne(x => x.Hospital)
                .WithMany(x => x.Staffs)
                .HasForeignKey(x => x.HospitalId)
                .OnDelete(DeleteBehavior.NoAction);


            // Staff Salary Precision
            modelBuilder.Entity<Staff>()
                .Property(x => x.Salary)
                .HasPrecision(18, 2);


            // Staff Unique Validation
            modelBuilder.Entity<Staff>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Staff>()
                .HasIndex(x => x.PhoneNumber)
                .IsUnique();
        }
    }
}