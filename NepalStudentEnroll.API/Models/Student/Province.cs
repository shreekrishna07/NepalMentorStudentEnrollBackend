// Models/Province.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class Province
    {
        [Key]
        public int ProvinceId { get; set; }
        [MaxLength(100)] public string NameEn { get; set; } = null!;
        [MaxLength(100)] public string NameNp { get; set; } = null!;

        public ICollection<Address> Addresses { get; set; } = new List<Address>();
        public ICollection<District> Districts { get; set; } 
    }
}