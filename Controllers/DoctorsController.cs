using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorsController(AppDbContext context)
        {
            _context = context;
        }


        //جلب كل الدكاترة المسجلين
        [HttpGet]
        public async Task<ActionResult> GetAllDoctors()
        {
            var doctors = await _context.Doctors.ToListAsync();
            return Ok(new { success = true, data = doctors });
        }



        //جلب بيانات دكتور معين
        [HttpGet("{email}")]
        public async Task<ActionResult> GetDoctor(string email)
        {
            var doctor = await _context.Doctors.FindAsync(email);
            if (doctor == null)
                return Ok(new { success = false, message = "Doctor not found" });

            return Ok(new
            {
                success = true,
                doctor = new
                {
                    email = doctor.Email,
                    name = doctor.Name,
                    lectures = doctor.Lectures,
                    lastLogin = doctor.LastLogin
                }
            });
        }


        //جلب الدكتور الحالي
        [HttpGet("current")]
        public async Task<ActionResult> GetCurrentDoctor([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
                return Ok(new { success = false, message = "Email is required" });

            var doctor = await _context.Doctors.FindAsync(email);
            if (doctor == null)
                return Ok(new { success = false, message = "Doctor not found" });

            return Ok(new
            {
                success = true,
                doctor = new
                {
                    email = doctor.Email,
                    name = doctor.Name,
                    pass = doctor.Pass,
                    lectures = doctor.Lectures,
                    lastLogin = doctor.LastLogin,
                    createdAt = doctor.CreatedAt
                }
            });
        }


        //تسجيل دكتور جديد
        [HttpPost("register")]
        public async Task<ActionResult> RegisterDoctor([FromBody] Doctor doctor)
        {
            if (string.IsNullOrEmpty(doctor.Name) || string.IsNullOrEmpty(doctor.Email) || string.IsNullOrEmpty(doctor.Pass))
                return Ok(new { success = false, message = "البيانات مطلوبة" });

            if (await _context.Doctors.FindAsync(doctor.Email) != null)
                return Ok(new { success = false, message = "الدكتور مسجل بالفعل" });

            doctor.CreatedAt = DateTime.Now;
            doctor.LastLogin = DateTime.Now;
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "تم تسجيل الدكتور بنجاح",
                doctor = new
                {
                    name = doctor.Name,
                    email = doctor.Email,
                    pass = doctor.Pass
                }
            });
        }


        //تسجيل دخول الدكتور
        [HttpPost("login")]
        public async Task<ActionResult> LoginDoctor([FromBody] DoctorLoginRequest request)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Email == request.Email && d.Pass == request.Pass);

            if (doctor == null)
                return Ok(new { success = false, message = "❌ Email or password incorrect" });

            doctor.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Login successful",
                doctor = new
                {
                    name = doctor.Name,
                    email = doctor.Email,
                    pass = doctor.Pass,
                    lectures = doctor.Lectures,
                    lastLogin = doctor.LastLogin
                }
            });
        }


        //تغيير كلمة مرور الدكتور
        [HttpPut("{email}/password")]
        public async Task<ActionResult> ChangePassword(string email, [FromBody] ChangePasswordRequest request)
        {
            var doctor = await _context.Doctors.FindAsync(email);
            if (doctor == null)
                return Ok(new { success = false, message = "Doctor not found" });

            doctor.Pass = request.NewPassword;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Password changed successfully" });
        }
    }
}