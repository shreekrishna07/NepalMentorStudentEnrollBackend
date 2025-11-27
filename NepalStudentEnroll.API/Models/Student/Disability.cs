// Models/Disability.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NepalStudentEnroll.API.Models
{
    public class Disability
    {
        [Key]
        public long DisabilityId { get; set; }

        public long StudentId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "None"; // "None", "Yes"

        [StringLength(100)]
        public string? Type { get; set; } // Physical, Visual, Hearing, etc.

        public int? Percentage { get; set; } // 0-100

        [StringLength(255)]
        public string? DisabilityCardPath { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        // Navigation
        public Student Student { get; set; } = null!;
    }
}