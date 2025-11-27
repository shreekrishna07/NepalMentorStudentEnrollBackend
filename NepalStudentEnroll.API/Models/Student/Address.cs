// Models/Address.cs — PURA FILE REPLACE KAR DE
using System.ComponentModel.DataAnnotations;
using NepalStudentEnroll.API.Models;

namespace NepalStudentEnroll.API.Models
{
    public class Address
    {
     
        public long AddressId { get; set; }
        public long StudentId { get; set; }

        public string AddressType { get; set; } = null!; // Permanent / Temporary

        // YE TEENO NAVIGATION PROPERTIES BANAYE
        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public int MunicipalityId { get; set; }

        public string? WardNo { get; set; }
        public string? Tole { get; set; }
        public string? HouseNo { get; set; }

        // Navigation
        public Student Student { get; set; } = null!;
        public Province Province { get; set; } = null!;
        public District District { get; set; } = null!;
        public Municipality Municipality { get; set; } = null!;
    }
}