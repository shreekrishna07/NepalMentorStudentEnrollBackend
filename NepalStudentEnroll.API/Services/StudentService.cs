// Services/StudentService.cs
using NepalStudentEnroll.API.DTOs;
using NepalStudentEnroll.API.Models;
using NepalStudentEnroll.API.Repositories;
using NepalStudentEnroll.API.Services.Interfaces;

namespace NepalStudentEnroll.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public StudentService(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<IEnumerable<object>> GetAllStudentsAsync()
        {
            var students = await _unitOfWork.Students.GetAllAsync();
            return students.Select(s => new
            {
                s.StudentId,
                FullName = $"{s.FirstName} {s.MiddleName} {s.LastName}".Trim(),
                s.Email,
                s.PrimaryMobile,
                s.Gender,
                s.ApplicationDate
            });
        }

        public async Task<object?> GetStudentByIdAsync(long id)
        {
            return await _unitOfWork.Students.GetByIdAsync(id);
        }

        public async Task<long> CreateStudentAsync(StudentCreateDto dto)
        {
            using var transaction = await _unitOfWork.DbContext.Database.BeginTransactionAsync();
            try
            {
                // 1. SIRF STUDENT SAVE KAR — ID GENERATE HONE DE
                var student = new Student
                {
                    FirstName = dto.FirstName,
                    MiddleName = dto.MiddleName,
                    LastName = dto.LastName,
                    Dob = dto.Dob,
                    PlaceOfBirth = dto.PlaceOfBirth,
                    Email = dto.Email,
                    AltEmail = dto.AltEmail,
                    PrimaryMobile = dto.PrimaryMobile,
                    SecondaryMobile = dto.SecondaryMobile,
                    Gender = dto.Gender,
                    BloodGroup = dto.BloodGroup,
                    MaritalStatus = dto.MaritalStatus,
                    Religion = dto.Religion,
                    EthnicityCast = dto.EthnicityCast,
                    IsHosteller = dto.IsHosteller,
                    TransportMethod = dto.TransportMethod,
                    ApplicationDate = DateTime.Today,
                    CreatedAt = DateTime.Now
                };

                if (dto.Photo != null)
                    student.PhotoPath = await SaveFile(dto.Photo, "photos");

                await _unitOfWork.Students.AddAsync(student);
                await _unitOfWork.SaveChangesAsync(); // ← YAHAN StudentId MIL GAYA!

                var studentId = student.StudentId;

                // 2. 1:1 MODELS (AB StudentId SAFE HAI)
                if (!string.IsNullOrEmpty(dto.CitizenshipNo))
                {
                    student.Citizenship = new Citizenship
                    {
                        StudentId = studentId,
                        CitizenshipNo = dto.CitizenshipNo,
                        IssueDate = dto.CitizenshipIssueDate,
                        IssueDistrict = dto.CitizenshipIssueDistrict
                    };
                    if (dto.CitizenshipFront != null)
                        student.Citizenship.CitizenshipFrontPath = await SaveFile(dto.CitizenshipFront, "citizenship");
                    if (dto.CitizenshipBack != null)
                        student.Citizenship.CitizenshipBackPath = await SaveFile(dto.CitizenshipBack, "citizenship");
                }

                student.EmergencyDetails = new EmergencyDetails
                {
                    StudentId = studentId,
                    EmergencyName = dto.EmergencyName,
                    EmergencyRelation = dto.EmergencyRelation,
                    EmergencyMobile = dto.EmergencyMobile,
                    EmergencyMobile2 = dto.EmergencyMobile2,
                    EmergencyEmail = dto.EmergencyEmail
                };

                student.FamilyIncome = new FamilyIncome
                {
                    StudentId = studentId,
                    IncomeRange = dto.FamilyIncomeRange ?? "<5 Lakh",
                    FatherOccupation = dto.FatherOccupation,
                    MotherOccupation = dto.MotherOccupation
                };

                student.Disability = new Disability
                {
                    StudentId = studentId,
                    Status = dto.DisabilityStatus,
                    Type = dto.DisabilityType,
                    Percentage = dto.DisabilityPercentage
                };
                if (dto.DisabilityCard != null && dto.DisabilityStatus == "Yes")
                    student.Disability.DisabilityCardPath = await SaveFile(dto.DisabilityCard, "disability");

                // 3. ADDRESSES
                foreach (var addr in dto.Addresses)
                {
                    await _unitOfWork.Addresses.AddAsync(new Address
                    {
                        StudentId = studentId,
                        AddressType = addr.AddressType,
                        ProvinceId = addr.ProvinceId,
                        DistrictId = addr.DistrictId,
                        MunicipalityId = addr.MunicipalityId,
                        WardNo = addr.WardNo,
                        Tole = addr.Tole,
                        HouseNo = addr.HouseNo
                    });
                }

                // 4. PARENTS
                foreach (var p in dto.Parents)
                {
                    var pg = new ParentGuardian
                    {
                        FullName = p.FullName,
                        Occupation = p.Occupation,
                        Designation = p.Designation,
                        Organization = p.Organization,
                        Mobile = p.Mobile,
                        Email = p.Email
                    };
                    await _unitOfWork.ParentGuardians.AddAsync(pg);
                    await _unitOfWork.SaveChangesAsync(); // PgId generate

                    await _unitOfWork.StudentParents.AddAsync(new StudentParent
                    {
                        StudentId = studentId,
                        PgId = pg.PgId,
                        Relation = p.Relation
                    });
                }

                // 5. ACADEMIC QUALIFICATIONS
                foreach (var q in dto.AcademicQualifications)
                {
                    var qual = new AcademicQualification
                    {
                        StudentId = studentId,
                        Qualification = q.Qualification,
                        BoardUniversity = q.BoardUniversity,
                        InstitutionName = q.InstitutionName,
                        PassedYearBs = q.PassedYearBs,
                        PassedYearAd = q.PassedYearAd,
                        DivisionGpa = q.DivisionGpa
                    };
                    if (q.Marksheet != null)
                        qual.MarksheetPath = await SaveFile(q.Marksheet, "marksheets");

                    await _unitOfWork.AcademicQualifications.AddAsync(qual);
                }

                // 6. AWARDS
                foreach (var a in dto.Awards)
                {
                    var award = new StudentAward
                    {
                        StudentId = studentId,
                        Title = a.Title,
                        Organization = a.Organization,
                        YearBs = a.YearBs
                    };
                    if (a.Certificate != null)
                        award.CertificatePath = await SaveFile(a.Certificate, "certificates");

                    await _unitOfWork.StudentAwards.AddAsync(award);
                }

                // 7. ENROLLMENT
                var enrollment = new StudentEnrollment
                {
                    StudentId = studentId,
                    FacultyId = dto.Enrollment.FacultyId,
                    ProgramId = dto.Enrollment.ProgramId,
                    Level = dto.Enrollment.Level,
                    AcademicYear = dto.Enrollment.AcademicYear,
                    Semester = dto.Enrollment.Semester,
                    Section = dto.Enrollment.Section,
                    RollNo = dto.Enrollment.RollNo,
                    RegistrationNo = dto.Enrollment.RegistrationNo,
                    FeeCategory = dto.Enrollment.FeeCategory,
                    EnrollDate = DateTime.Today
                };
                await _unitOfWork.StudentEnrollments.AddAsync(enrollment);
                await _unitOfWork.SaveChangesAsync();

                // 8. SCHOLARSHIP (if any)
                if (dto.Enrollment.Scholarship?.Type != null)
                {
                    await _unitOfWork.Scholarships.AddAsync(new Scholarship
                    {
                        EnrollmentId = enrollment.EnrollmentId,
                        Type = dto.Enrollment.Scholarship.Type,
                        ProviderName = dto.Enrollment.Scholarship.ProviderName,
                        AmountPerYear = dto.Enrollment.Scholarship.AmountPerYear,
                        BankName = dto.Enrollment.Scholarship.BankName,
                        AccountHolder = dto.Enrollment.Scholarship.AccountHolder,
                        AccountNumber = dto.Enrollment.Scholarship.AccountNumber,
                        Branch = dto.Enrollment.Scholarship.Branch
                    });
                }

                // 9. EXTRA DOCUMENTS
                foreach (var file in dto.Documents)
                {
                    await _unitOfWork.FileUploads.AddAsync(new FileUpload
                    {
                        StudentId = studentId,
                        FileType = "Document",
                        OriginalName = file.FileName,
                        StoredName = Guid.NewGuid().ToString(),
                        FilePath = await SaveFile(file, "documents"),
                        Extension = Path.GetExtension(file.FileName),
                        FileSize = file.Length,
                        UploadedAt = DateTime.Now
                    });
                }

                // FINAL SAVE — SAB EK SAATH
                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return studentId;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMsg = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Student creation failed: {innerMsg}");
            }
        }

        public async Task<bool> UpdateStudentAsync(long id, StudentCreateDto dto)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return false;

            // Update core fields
            student.FirstName = dto.FirstName;
            student.MiddleName = dto.MiddleName;
            student.LastName = dto.LastName;
            student.Email = dto.Email;
            student.PrimaryMobile = dto.PrimaryMobile;

            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStudentAsync(long id)
        {
            var student = await _unitOfWork.Students.GetByIdAsync(id);
            if (student == null) return false;

            _unitOfWork.Students.Delete(student);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", folder);
            Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploads, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{folder}/{fileName}";
        }
    }
}