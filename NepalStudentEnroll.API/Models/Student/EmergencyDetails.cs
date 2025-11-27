// Models/EmergencyDetails.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NepalStudentEnroll.API.Models
{
    public class EmergencyDetails
    {
        [Key]
        public long EmergencyId { get; set; }

        public long StudentId { get; set; }

        [Required, StringLength(100)]
        public string EmergencyName { get; set; } = null!;

        [Required, StringLength(50)]
        public string EmergencyRelation { get; set; } = null!; // Father, Mother, Spouse, etc.

        [Required, Column(TypeName = "varchar(15)")]
        public string EmergencyMobile { get; set; } = null!;

        [Column(TypeName = "varchar(15)")]
        public string? EmergencyMobile2 { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? EmergencyEmail { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }

        // Navigation
        public Student Student { get; set; } = null!;
    }
}