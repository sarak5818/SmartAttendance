using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }


        //جلب كل الطلاب المسجلين في النظام
                [HttpGet]
        public async Task<ActionResult> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(new { success = true, data = students });
        }


        //جلب بيانات طالب معين
        [HttpGet("{id}")]
        public async Task<ActionResult> GetStudent(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return Ok(new { success = false, message = "Student not found" });

            return Ok(new { success = true, student = student });
        }


        //تسجيل طالب جديد
        [HttpPost]
        public async Task<ActionResult> RegisterStudent([FromBody] Student student)
        {
            if (student.Id.Length != 7 || !student.Id.All(char.IsDigit))
                return Ok(new { success = false, message = "ID يجب أن يكون 7 أرقام" });

            if (student.Pass != $"{student.Id}@natchue.com")
                return Ok(new { success = false, message = "كلمة المرور خاطئة" });

            if (string.IsNullOrEmpty(student.Group))
                return Ok(new { success = false, message = "الفرقه مطلوبة" });

            if (await _context.Students.FindAsync(student.Id) != null)
                return Ok(new { success = false, message = "الطالب مسجل بالفعل" });

            student.CreatedAt = DateTime.Now;
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "تم تسجيل الطالب بنجاح",
                student = new
                {
                    id = student.Id,
                    pass = student.Pass,
                    group = student.Group,
                    name = student.Name
                }
            });
        }


        //تسجيل دخول الطالب
        [HttpPost("login")]
        public async Task<ActionResult> LoginStudent([FromBody] StudentLoginRequest request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.Pass == request.Pass);

            if (student == null)
                return Ok(new { success = false, message = "❌ Incorrect ID or Password" });

            return Ok(new
            {
                success = true,
                message = "Login successful",
                student = new
                {
                    id = student.Id,
                    name = student.Name,
                    group = student.Group,
                    pass = student.Pass
                }
            });
        }
    }
}