// Models/AcademicProgram.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class AcademicProgram
    {
        [Key]                           // ← YE LINE ADD KAR DE (sabse important!)
        public int ProgramId { get; set; }

        public int FacultyId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public int DurationYears { get; set; } = 4;

        // Navigation
        public Faculty Faculty { get; set; } = null!;

        // ← YE LINE FIX KAR DE (new() likhna zaroori hai!)
        public ICollection<StudentEnrollment> Enrollments { get; set; } = new List<StudentEnrollment>();
    }
}