// Models/AcademicQualification.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class AcademicQualification
    {
        [Key]                       // YE LINE ADD KAR DE
        public long QualId { get; set; }
        public long StudentId { get; set; }

        [Required][MaxLength(50)] public string Qualification { get; set; } = null!;
        [MaxLength(100)] public string? BoardUniversity { get; set; }
        [MaxLength(150)] public string? InstitutionName { get; set; }
        [MaxLength(10)] public string? PassedYearBs { get; set; }
        public int? PassedYearAd { get; set; }
        [MaxLength(10)] public string? DivisionGpa { get; set; }
        public string? MarksheetPath { get; set; }

        public Student Student { get; set; } = null!;
    }
}