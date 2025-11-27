// Models/ParentGuardian.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class ParentGuardian
    {
        [Key]
        public int PgId { get; set; }
        [MaxLength(100)] public string FullName { get; set; } = null!;
        [MaxLength(50)] public string? Occupation { get; set; }
        [MaxLength(50)] public string? Designation { get; set; }
        [MaxLength(100)] public string? Organization { get; set; }
        [MaxLength(15)] public string? Mobile { get; set; }
        [MaxLength(100)] public string? Email { get; set; }

        public ICollection<StudentParent> StudentParents { get; set; } 
    }
}