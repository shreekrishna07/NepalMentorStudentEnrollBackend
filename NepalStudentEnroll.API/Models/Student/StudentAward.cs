// Models/StudentAward.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class StudentAward
    {
        [Key]                       // YE LINE ADD KAR DE
        public long AwardId { get; set; }
        public long StudentId { get; set; }

        [Required][MaxLength(200)] public string Title { get; set; } = null!;
        [MaxLength(150)] public string? Organization { get; set; }
        [MaxLength(10)] public string? YearBs { get; set; }
        public string? CertificatePath { get; set; }

        public Student Student { get; set; } = null!;
    }
}