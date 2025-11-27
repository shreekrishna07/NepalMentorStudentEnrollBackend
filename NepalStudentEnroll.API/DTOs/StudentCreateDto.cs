// DTOs/StudentCreateDto.cs
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.DTOs
{
    public class StudentCreateDto
    {
        // ==================== PERSONAL CORE ====================
        [Required] public IFormFile? Photo { get; set; }
        [Required] public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        [Required] public string LastName { get; set; } = null!;
        [Required] public DateTime Dob { get; set; }
        public string? PlaceOfBirth { get; set; }

        [Required] public string Email { get; set; } = null!;
        public string? AltEmail { get; set; }
        [Required] public string PrimaryMobile { get; set; } = null!;
        public string? SecondaryMobile { get; set; }

        [Required] public string Gender { get; set; } = null!;
        public string? BloodGroup { get; set; }
        [Required] public string MaritalStatus { get; set; } = "Single";
        public string? Religion { get; set; }
        public string? EthnicityCast { get; set; }

        public bool IsHosteller { get; set; } = false;
        public string? TransportMethod { get; set; }

        // ==================== CITIZENSHIP (Alag Model) ====================
        public string? CitizenshipNo { get; set; }
        public DateTime? CitizenshipIssueDate { get; set; }
        public string? CitizenshipIssueDistrict { get; set; }
        public IFormFile? CitizenshipFront { get; set; }
        public IFormFile? CitizenshipBack { get; set; }

        // ==================== EMERGENCY DETAILS (Alag Model) ====================
        [Required] public string EmergencyName { get; set; } = null!;
        [Required] public string EmergencyRelation { get; set; } = null!;
        [Required] public string EmergencyMobile { get; set; } = null!;
        public string? EmergencyMobile2 { get; set; }
        public string? EmergencyEmail { get; set; }

        // ==================== FAMILY INCOME (Alag Model) ====================
        public string? FamilyIncomeRange { get; set; } = "<5 Lakh";
        public string? FatherOccupation { get; set; }
        public string? MotherOccupation { get; set; }

        // ==================== DISABILITY (Alag Model) ====================
        public string DisabilityStatus { get; set; } = "None"; // "None" or "Yes"
        public string? DisabilityType { get; set; }
        public int? DisabilityPercentage { get; set; }
        public IFormFile? DisabilityCard { get; set; }

        // ==================== COLLECTIONS ====================
        public List<AddressDto> Addresses { get; set; } = new();           // Permanent + Temporary
        public List<ParentDto> Parents { get; set; } = new();               // Father, Mother, Guardian
        public List<AcademicQualificationDto> AcademicQualifications { get; set; } = new();
        public List<StudentAwardDto> Awards { get; set; } = new();

        // ==================== ENROLLMENT ====================
        public EnrollmentDto Enrollment { get; set; } = null!;

        // ==================== DOCUMENTS (Extra Files) ====================
        public List<IFormFile> Documents { get; set; } = new(); // Marksheets, Character, etc.
    }

    // ==================== SUB DTOs (Sab Perfect) ====================
    public class AddressDto
    {
        [Required] public string AddressType { get; set; } = null!; // "Permanent" or "Temporary"
        [Required] public int ProvinceId { get; set; }
        [Required] public int DistrictId { get; set; }
        [Required] public int MunicipalityId { get; set; }
        public string? WardNo { get; set; }
        public string? Tole { get; set; }
        public string? HouseNo { get; set; }
    }

    public class ParentDto
    {
        [Required] public string Relation { get; set; } = null!; // "Father", "Mother", "Guardian"
        [Required] public string FullName { get; set; } = null!;
        public string? Occupation { get; set; }
        public string? Designation { get; set; }
        public string? Organization { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
    }

    public class AcademicQualificationDto
    {
        [Required] public string Qualification { get; set; } = null!;
        public string? BoardUniversity { get; set; }
        public string? InstitutionName { get; set; }
        public string? PassedYearBs { get; set; }
        public int? PassedYearAd { get; set; }
        public string? DivisionGpa { get; set; }
        public IFormFile? Marksheet { get; set; }
    }

    public class StudentAwardDto
    {
        [Required] public string Title { get; set; } = null!;
        public string? Organization { get; set; }
        public string? YearBs { get; set; }
        public IFormFile? Certificate { get; set; }
    }

    public class EnrollmentDto
    {
        [Required] public int FacultyId { get; set; }
        [Required] public int ProgramId { get; set; }
        [Required] public string Level { get; set; } = null!; // Bachelor, Master
        public string? AcademicYear { get; set; }
        public string? Semester { get; set; }
        public string? Section { get; set; }
        public string? RollNo { get; set; }
        public string? RegistrationNo { get; set; }
        [Required] public string FeeCategory { get; set; } = "Regular";

        public ScholarshipDto? Scholarship { get; set; }
    }

    public class ScholarshipDto
    {
        public string? Type { get; set; }
        public string? ProviderName { get; set; }
        public decimal? AmountPerYear { get; set; }
        public string? BankName { get; set; }
        public string? AccountHolder { get; set; }
        public string? AccountNumber { get; set; }
        public string? Branch { get; set; }
    }
}