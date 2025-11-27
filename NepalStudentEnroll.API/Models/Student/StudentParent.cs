// Models/StudentParent.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class StudentParent
    {
        [Key]
        public long StudentId { get; set; }
        public int PgId { get; set; }
        public string Relation { get; set; } = null!;

        public Student Student { get; set; } = null!;
        public ParentGuardian ParentGuardian { get; set; } = null!;
    }
}