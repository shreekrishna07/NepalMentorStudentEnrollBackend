// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using NepalStudentEnroll.API.Models;

namespace NepalStudentEnroll.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // =================== ALL DBSETS ===================
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Province> Provinces => Set<Province>();
        public DbSet<District> Districts => Set<District>();
        public DbSet<Municipality> Municipalities => Set<Municipality>();
        public DbSet<ParentGuardian> ParentGuardians => Set<ParentGuardian>();
        public DbSet<StudentParent> StudentParents => Set<StudentParent>();
        public DbSet<Faculty> Faculties => Set<Faculty>();
        public DbSet<AcademicProgram> AcademicPrograms => Set<AcademicProgram>();
        public DbSet<StudentEnrollment> StudentEnrollments => Set<StudentEnrollment>();
        public DbSet<Scholarship> Scholarships => Set<Scholarship>();
        public DbSet<AcademicQualification> AcademicQualifications => Set<AcademicQualification>();
        public DbSet<StudentAward> StudentAwards => Set<StudentAward>();
        public DbSet<FileUpload> FileUploads => Set<FileUpload>();

        // NEW 1:1 MODELS
        public DbSet<Citizenship> Citizenship => Set<Citizenship>();
        public DbSet<FamilyIncome> FamilyIncomes => Set<FamilyIncome>();
        public DbSet<Disability> Disabilities => Set<Disability>();
        public DbSet<EmergencyDetails> EmergencyDetails => Set<EmergencyDetails>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =============== FIX CASCADE DELETE CYCLES (SABSE UPAR) ===============
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // =============== 1:1 RELATIONSHIPS (SAFE CASCADE) ===============
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Citizenship)
                .WithOne(c => c.Student)
                .HasForeignKey<Citizenship>(c => c.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.FamilyIncome)
                .WithOne(f => f.Student)
                .HasForeignKey<FamilyIncome>(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Disability)
                .WithOne(d => d.Student)
                .HasForeignKey<Disability>(d => d.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.EmergencyDetails)
                .WithOne(e => e.Student)
                .HasForeignKey<EmergencyDetails>(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // =============== COLLECTIONS (CASCADE FROM STUDENT) ===============
            modelBuilder.Entity<Address>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Addresses)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentParent>()
                .HasOne(sp => sp.Student)
                .WithMany(s => s.StudentParents)
                .HasForeignKey(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // YE DO LINES ADD KAR DE — SHADOW PROPERTY KHATAM!
            modelBuilder.Entity<StudentEnrollment>()
                .HasOne(se => se.Faculty)
                .WithMany()
                .HasForeignKey(se => se.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentEnrollment>()
                .HasOne(se => se.Program)
                .WithMany()
                .HasForeignKey(se => se.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AcademicQualification>()
                .HasOne(aq => aq.Student)
                .WithMany(s => s.AcademicQualifications)
                .HasForeignKey(aq => aq.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentAward>()
                .HasOne(sa => sa.Student)
                .WithMany(s => s.Awards)
                .HasForeignKey(sa => sa.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FileUpload>()
                .HasOne(fu => fu.Student)
                .WithMany(s => s.FileUploads)
                .HasForeignKey(fu => fu.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // =============== COMPOSITE & UNIQUE KEYS ===============
            modelBuilder.Entity<StudentParent>()
                .HasKey(sp => new { sp.StudentId, sp.PgId });

            modelBuilder.Entity<Citizenship>()
                .HasIndex(c => c.CitizenshipNo)
                .IsUnique()
                .HasFilter("[CitizenshipNo] IS NOT NULL");

            modelBuilder.Entity<StudentEnrollment>()
                .HasIndex(se => se.RollNo)
                .IsUnique()
                .HasFilter("[RollNo] IS NOT NULL");

            // =============== DECIMAL PRECISION FIX ===============
            modelBuilder.Entity<FamilyIncome>()
                .Property(f => f.AnnualIncome)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Scholarship>()
                .Property(s => s.AmountPerYear)
                .HasColumnType("decimal(18,2)");

            // =============== SEED DATA (FULL) ===============
            modelBuilder.Entity<Province>().HasData(
                new Province { ProvinceId = 1, NameEn = "Koshi Province", NameNp = "कोशी प्रदेश" },
                new Province { ProvinceId = 2, NameEn = "Madhesh Province", NameNp = "मधेश प्रदेश" },
                new Province { ProvinceId = 3, NameEn = "Bagmati Province", NameNp = "बागमती प्रदेश" },
                new Province { ProvinceId = 4, NameEn = "Gandaki Province", NameNp = "गण्डकी प्रदेश" },
                new Province { ProvinceId = 5, NameEn = "Lumbini Province", NameNp = "लुम्बिनी प्रदेश" },
                new Province { ProvinceId = 6, NameEn = "Karnali Province", NameNp = "कर्णाली प्रदेश" },
                new Province { ProvinceId = 7, NameEn = "Sudurpashchim Province", NameNp = "सुदूरपश्चिम प्रदेश" }
            );

            modelBuilder.Entity<District>().HasData(
                new District { DistrictId = 1, ProvinceId = 1, NameEn = "Morang", NameNp = "मोरङ" },
                new District { DistrictId = 2, ProvinceId = 1, NameEn = "Sunsari", NameNp = "सुनसरी" },
                new District { DistrictId = 3, ProvinceId = 3, NameEn = "Kathmandu", NameNp = "काठमाण्डौ" }
            );

            modelBuilder.Entity<Municipality>().HasData(
                new Municipality { MunicipalityId = 1, DistrictId = 1, NameEn = "Biratnagar", NameNp = "विराटनगर", Type = "Metropolitan" },
                new Municipality { MunicipalityId = 2, DistrictId = 3, NameEn = "Kathmandu", NameNp = "काठमाण्डौ", Type = "Metropolitan" }
            );

            // AppDbContext.cs → OnModelCreating mein ye already hona chahiye
            modelBuilder.Entity<Faculty>().HasData(
                new Faculty { FacultyId = 1, Name = "Science" },
                new Faculty { FacultyId = 2, Name = "Management" },
                new Faculty { FacultyId = 3, Name = "Humanities" },
                new Faculty { FacultyId = 4, Name = "Education" }
            );

            modelBuilder.Entity<AcademicProgram>().HasData(
                new AcademicProgram { ProgramId = 1, FacultyId = 1, Name = "B.Sc. CSIT", DurationYears = 4 },
                new AcademicProgram { ProgramId = 2, FacultyId = 1, Name = "BCA", DurationYears = 4 },
                new AcademicProgram { ProgramId = 3, FacultyId = 2, Name = "BBA", DurationYears = 4 },
                new AcademicProgram { ProgramId = 4, FacultyId = 2, Name = "BBS", DurationYears = 4 },
                new AcademicProgram { ProgramId = 5, FacultyId = 3, Name = "BA", DurationYears = 4 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}