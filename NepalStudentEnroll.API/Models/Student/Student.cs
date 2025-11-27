// Models/Student.cs — FINAL CLEAN VERSION
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NepalStudentEnroll.API.Models
{
    public class Student
    {
        public long StudentId { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; } = null!;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; } = null!;

        public DateTime Dob { get; set; }

        [StringLength(100)]
        public string? PlaceOfBirth { get; set; }

        [Required, Column(TypeName = "varchar(100)")]
        public string Email { get; set; } = null!;

        [Column(TypeName = "varchar(100)")]
        public string? AltEmail { get; set; }

        [Required, Column(TypeName = "varchar(15)")]
        public string PrimaryMobile { get; set; } = null!;

        [Column(TypeName = "varchar(15)")]
        public string? SecondaryMobile { get; set; }

        [Required, Column(TypeName = "varchar(10)")]
        public string Gender { get; set; } = null!;

        [Column(TypeName = "varchar(10)")]
        public string? BloodGroup { get; set; }

        [Required, Column(TypeName = "varchar(20)")]
        public string MaritalStatus { get; set; } = "Single";

        [Column(TypeName = "varchar(50)")]
        public string? Religion { get; set; }

        public string? EthnicityCast { get; set; }

        public bool IsHosteller { get; set; } = false;

        [Column(TypeName = "varchar(30)")]
        public string? TransportMethod { get; set; }

        [StringLength(255)]
        public string? PhotoPath { get; set; }

        public DateTime ApplicationDate { get; set; } = DateTime.Today;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 1:1 Relationships (Clean & Separate)
        public Citizenship? Citizenship { get; set; }
        public FamilyIncome? FamilyIncome { get; set; }
        public Disability? Disability { get; set; }
        public EmergencyDetails? EmergencyDetails { get; set; }  // ← YE ADD KIYA

        // Collections
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
        public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
        public ICollection<FileUpload> FileUploads { get; set; } = new List<FileUpload>();
        public ICollection<AcademicQualification> AcademicQualifications { get; set; } = new List<AcademicQualification>();
        public ICollection<StudentAward> Awards { get; set; } = new List<StudentAward>();
    }
}