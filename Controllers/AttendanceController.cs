using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        //  جلب كل سجلات الحضور لمحاضرة معينة
        [HttpGet("lecture/{code}")]
        public async Task<ActionResult> GetAttendanceByLecture(string code)
        {
            // البحث عن جميع سجلات الحضور الخاصة بالمحاضرة
            var attendances = await _context.Attendances
                .Where(a => a.LectureCode == code)
                .ToListAsync();

            // إرجاع البيانات بنفس format باقي الـ APIs
            return Ok(new
            {
                success = true,
                data = attendances,
                count = attendances.Count
            });
        }

        //  تسجيل حضور طالب لمحاضرة
        [HttpPost("mark")]
        public async Task<ActionResult> MarkAttendance([FromBody] MarkAttendanceRequest request)
        {
            // البحث عن محاضرة بنفس الكود وتكون نشطة
            var lecture = await _context.Lectures
                .FirstOrDefaultAsync(l => l.Code == request.LectureCode && l.IsActive);

            if (lecture == null)
                return Ok(new
                {
                    success = false,
                    message = "❌ Lecture code incorrect"
                });

            // البحث عن الطالب في قاعدة البيانات
            var student = await _context.Students.FindAsync(request.StuID);
            if (student == null)
                return Ok(new
                {
                    success = false,
                    message = "الطالب غير مسجل"
                });

            // التأكد أن الطالب ما سجلش حضور قبل كده لنفس المحاضرة
            var existing = await _context.Attendances
                .AnyAsync(a => a.StuID == request.StuID && a.LectureCode == request.LectureCode);

            if (existing)
                return Ok(new
                {
                    success = false,
                    message = "❌ You already registered for this lecture"
                });

            // التأكد أن المحاضرة لسه ما خلصتش
            if (DateTime.Now > lecture.EndTime)
                return Ok(new
                {
                    success = false,
                    message = "Lecture ended, registration closed."
                });

            // التأكد أن الطالب قريب من موقع المحاضرة (ضمن 150 متر)
            if (request.Location != null && lecture.Location != null)
            {
                // حساب المسافة بين موقع الطالب وموقع المحاضرة
                var distance = CalculateDistance(
                    request.Location.Lat, request.Location.Lng,
                    lecture.Location.Lat, lecture.Location.Lng
                );

                // إذا المسافة أكثر من 150 متر
                if (distance > 150)
                {
                    return Ok(new
                    {
                        success = false,
                        message = "❌ You are too far from lecture location"
                    });
                }
            }

            // إنشاء سجل حضور جديد
            var attendance = new Attendance
            {
                Name = request.Name,
                StuID = request.StuID,
                LectureCode = request.LectureCode,
                Group = request.Group,
                Time = DateTime.Now, // وقت التسجيل الحالي
                LocationJson = System.Text.Json.JsonSerializer.Serialize(request.Location)
            };

            // إضافة السجل لقاعدة البيانات
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "✔ Attendance submitted successfully",
                attendance = new
                {
                    name = attendance.Name,
                    stuID = attendance.StuID,
                    lectureCode = attendance.LectureCode,
                    group = attendance.Group,
                    time = attendance.Time,
                    location = request.Location
                }
            });
        }

        // الوظيفةحساب المسافة بالمتر بين موقعين 
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000; 
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; 
        }
    }
}