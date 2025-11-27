// Models/Citizenship.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NepalStudentEnroll.API.Models
{
    public class Citizenship
    {
        [Key]
        public long CitizenshipId { get; set; }

        public long StudentId { get; set; }

        [Required, StringLength(50)]
        public string CitizenshipNo { get; set; } = null!;

        public DateTime? IssueDate { get; set; }

        [StringLength(100)]
        public string? IssueDistrict { get; set; }

        [StringLength(255)]
        public string? CitizenshipFrontPath { get; set; }

        [StringLength(255)]
        public string? CitizenshipBackPath { get; set; }

        // Navigation
        public Student Student { get; set; } = null!;
    }
}