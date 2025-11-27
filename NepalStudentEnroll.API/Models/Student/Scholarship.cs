// Models/Scholarship.cs → Pura file replace kar de
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class Scholarship
    {
        [Key]
        public int ScholarshipId { get; set; }
        public long? EnrollmentId { get; set; }

        [MaxLength(50)] public string? Type { get; set; }
        [MaxLength(100)] public string? ProviderName { get; set; }
        public decimal? AmountPerYear { get; set; }
        [MaxLength(100)] public string? BankName { get; set; }
        [MaxLength(100)] public string? AccountHolder { get; set; }
        [MaxLength(50)] public string? AccountNumber { get; set; }
        [MaxLength(100)] public string? Branch { get; set; }

        // ← Ye naam "Enrollment" hona chahiye (pehle "StudentEnrollment" likha tha kabhi kabhi)
        public StudentEnrollment? Enrollment { get; set; }
    }
}