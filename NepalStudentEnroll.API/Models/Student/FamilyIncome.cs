// Models/FamilyIncome.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NepalStudentEnroll.API.Models
{
    public class FamilyIncome
    {
        [Key]
        public long FamilyIncomeId { get; set; }

        public long StudentId { get; set; }

        [Required, StringLength(50)]
        public string IncomeRange { get; set; } = null!; // "<5 Lakh", "5-10 Lakh", etc.

        [StringLength(100)]
        public string? FatherOccupation { get; set; }

        [StringLength(100)]
        public string? MotherOccupation { get; set; }

        public decimal? AnnualIncome { get; set; }

        public bool HasScholarship { get; set; } = false;

        [StringLength(100)]
        public string? ScholarshipType { get; set; }

        // Navigation
        public Student Student { get; set; } = null!;
    }
}