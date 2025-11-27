// Repositories/UnitOfWork.cs
using NepalStudentEnroll.API.Data;
using NepalStudentEnroll.API.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace NepalStudentEnroll.API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public IGenericRepository<Student> Students { get; private set; }
        public IGenericRepository<Address> Addresses { get; private set; }
        public IGenericRepository<ParentGuardian> ParentGuardians { get; private set; }
        public IGenericRepository<StudentParent> StudentParents { get; private set; }
        public IGenericRepository<StudentEnrollment> StudentEnrollments { get; private set; }
        public IGenericRepository<Scholarship> Scholarships { get; private set; }
        public IGenericRepository<AcademicQualification> AcademicQualifications { get; private set; }
        public IGenericRepository<StudentAward> StudentAwards { get; private set; }
        public IGenericRepository<FileUpload> FileUploads { get; private set; }

        //Adding new 4 models
        public IGenericRepository<Citizenship> Citizenships { get; }
        public IGenericRepository<Disability> Disabilitys { get; }
        public  IGenericRepository<FamilyIncome> FamilyIncomes { get; }
        public IGenericRepository<EmergencyDetails> EmergencyDetails { get; }

        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            Students = new GenericRepository<Student>(_db);
            Addresses = new GenericRepository<Address>(_db);
            ParentGuardians = new GenericRepository<ParentGuardian>(_db);
            StudentParents = new GenericRepository<StudentParent>(_db);
            StudentEnrollments = new GenericRepository<StudentEnrollment>(_db);
            Scholarships = new GenericRepository<Scholarship>(_db);
            AcademicQualifications = new GenericRepository<AcademicQualification>(_db);
            StudentAwards = new GenericRepository<StudentAward>(_db);
            FileUploads = new GenericRepository<FileUpload>(_db);
            Citizenships = new GenericRepository<Citizenship>(_db);
            EmergencyDetails = new GenericRepository<EmergencyDetails>(_db);
            Disabilitys = new GenericRepository<Disability>(_db);
            FamilyIncomes = new GenericRepository<FamilyIncome>(_db);

        }

        // YE LINE ADD KI HAI — AB TRANSACTION ERROR KABHI NAHI AAYEGA!
        public AppDbContext DbContext => _db;

        public async Task<int> SaveChangesAsync()
            => await _db.SaveChangesAsync();

        public void Dispose()
            => _db.Dispose();
    }
}