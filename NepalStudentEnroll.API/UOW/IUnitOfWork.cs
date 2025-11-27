// Repositories/IUnitOfWork.cs
using Microsoft.EntityFrameworkCore.Storage;
using NepalStudentEnroll.API.Data;  // ← YE ADD KIYA (AppDbContext ke liye)
using NepalStudentEnroll.API.Models;

namespace NepalStudentEnroll.API.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Address> Addresses { get; }
        IGenericRepository<ParentGuardian> ParentGuardians { get; }
        IGenericRepository<StudentParent> StudentParents { get; }
        IGenericRepository<StudentEnrollment> StudentEnrollments { get; }
        IGenericRepository<Scholarship> Scholarships { get; }
        IGenericRepository<AcademicQualification> AcademicQualifications { get; }
        IGenericRepository<StudentAward> StudentAwards { get; }
        IGenericRepository<FileUpload> FileUploads { get; }
        IGenericRepository<Citizenship> Citizenships { get; }
        IGenericRepository<Disability> Disabilitys { get; }
        IGenericRepository<FamilyIncome> FamilyIncomes { get; }
        IGenericRepository<EmergencyDetails> EmergencyDetails { get; }

        // YE ADD KIYA — Transaction ke liye bahut zaruri hai!
        AppDbContext DbContext { get; }

        Task<int> SaveChangesAsync();
    }
}