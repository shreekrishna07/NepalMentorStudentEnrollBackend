// Models/StudentEnrollment.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class StudentEnrollment
    {
        [Key]
        public long EnrollmentId { get; set; }
        public long StudentId { get; set; }

        // YE DO PROPERTIES RAKH — NAVIGATION BHI
        public int FacultyId { get; set; }
        public int ProgramId { get; set; }

        public string Level { get; set; } = null!;
        public string? AcademicYear { get; set; }
        public string? Semester { get; set; }
        public string? Section { get; set; }
        public string? RollNo { get; set; }
        public string? RegistrationNo { get; set; }
        public string FeeCategory { get; set; } = "Regular";
        public DateTime EnrollDate { get; set; }

        // NAVIGATION PROPERTIES — YE JARURI HAIN!
        public Student Student { get; set; } = null!;
        public Faculty Faculty { get; set; } = null!;
        public AcademicProgram Program { get; set; } = null!;
    }
}