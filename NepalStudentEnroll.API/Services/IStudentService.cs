// Services/Interfaces/IStudentService.cs
using NepalStudentEnroll.API.DTOs;

namespace NepalStudentEnroll.API.Services.Interfaces
{
    public interface IStudentService
    {
        /// <summary>
        /// Get list of all students (summary view)
        /// </summary>
        Task<IEnumerable<object>> GetAllStudentsAsync();

        /// <summary>
        /// Get complete details of a student by ID
        /// </summary>
        Task<object?> GetStudentByIdAsync(long id);

        /// <summary>
        /// Create new student with all details + files + relations
        /// </summary>
        Task<long> CreateStudentAsync(StudentCreateDto dto);

        /// <summary>
        /// Update existing student (core info + files)
        /// </summary>
        Task<bool> UpdateStudentAsync(long id, StudentCreateDto dto);

        /// <summary>
        /// Delete student (with cascade)
        /// </summary>
        Task<bool> DeleteStudentAsync(long id);
    }
}