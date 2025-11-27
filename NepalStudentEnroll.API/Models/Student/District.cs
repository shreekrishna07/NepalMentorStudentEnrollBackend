// Models/District.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class District
    {
        [Key]
        public int DistrictId { get; set; }
        public int ProvinceId { get; set; }
        [MaxLength(100)] public string NameEn { get; set; } = null!;
        [MaxLength(100)] public string NameNp { get; set; } = null!;

        public Province Province { get; set; } = null!;
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<Municipality> Municipalities { get; set; }
    }
}