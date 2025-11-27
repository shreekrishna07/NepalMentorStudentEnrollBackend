// Models/Faculty.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class Faculty
    {
        [Key]
        public int FacultyId { get; set; }
        [MaxLength(50)] public string Name { get; set; } = null!;

        // Models/Faculty.cs → ye line fix kar de
        public ICollection<AcademicProgram> AcademicPrograms { get; set; } = new List<AcademicProgram>();
    }
}