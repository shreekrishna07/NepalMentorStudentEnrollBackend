// Controllers/StudentsController.cs
using Microsoft.AspNetCore.Mvc;
using NepalStudentEnroll.API.DTOs;
using NepalStudentEnroll.API.Services.Interfaces;
using NepalStudentEnroll.API.Data;

namespace NepalStudentEnroll.API.Controllers
{
    [Route("api/students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly AppDbContext _context; // <-- YE ADD KIYA HAI

        public StudentsController(IStudentService studentService, AppDbContext context)
        {
            _studentService = studentService;
            _context = context; // <-- YE INJECT KIYA
        }

        // 1. GET: api/students/options → SAB DROPDOWNS KA DATA EK HI CALL MEIN!
        [HttpGet("options")]
        public IActionResult GetAllDropdownOptions()
        {
            var data = new
            {
                provinces = _context.Provinces
                    .Select(p => new { p.ProvinceId, p.NameEn, p.NameNp })
                    .OrderBy(p => p.NameEn),

                districts = _context.Districts
                    .Select(d => new { d.DistrictId, d.ProvinceId, d.NameEn, d.NameNp })
                    .OrderBy(d => d.NameEn),

                municipalities = _context.Municipalities
                    .Select(m => new { m.MunicipalityId, m.DistrictId, m.NameEn, m.NameNp, m.Type })
                    .OrderBy(m => m.NameEn),

                faculties = _context.Faculties
                    .Select(f => new { f.FacultyId, f.Name })
                    .OrderBy(f => f.Name),

                programs = _context.AcademicPrograms
                    .Select(p => new { p.ProgramId, p.FacultyId, p.Name, p.DurationYears })
                    .OrderBy(p => p.Name)
            };

            return Ok(data);
        }

        // 2. GET: api/students → List of all students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAllStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        // 3. GET: api/students/{id} → Single student details
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetStudentById(long id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound(new { message = "Student not found" });
            return Ok(student);
        }

        // 4. POST: api/students → Submit form + files
        [HttpPost]
        public async Task<ActionResult> CreateStudent([FromForm] StudentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var studentId = await _studentService.CreateStudentAsync(dto);
                return CreatedAtAction(
                    nameof(GetStudentById),
                    new { id = studentId },
                    new { message = "Student enrolled successfully!", studentId }
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to create student", details = ex.Message });
            }
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(long id, [FromForm] StudentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _studentService.UpdateStudentAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Student not found" });

            return Ok(new { message = "Student updated successfully!" });
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(long id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            if (!result)
                return NotFound(new { message = "Student not found" });

            return Ok(new { message = "Student deleted successfully!" });
        }
    }
}