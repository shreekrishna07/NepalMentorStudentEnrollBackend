// Models/Municipality.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class Municipality
    {
        [Key]
        public int MunicipalityId { get; set; }
        public int DistrictId { get; set; }
        [MaxLength(150)] public string NameEn { get; set; } = null!;
        [MaxLength(200)] public string NameNp { get; set; } = null!;
        [MaxLength(50)] public string Type { get; set; } = null!;

        public District District { get; set; } = null!;
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}