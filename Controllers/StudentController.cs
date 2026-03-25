using Microsoft.AspNetCore.Mvc;
using EDUTRACK.Models;
using EDUTRACK.Data;
using System.Linq;

namespace EDUTRACK.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Add() => View();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(DataStorage.Students);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Student student)
        {
            if (student == null || string.IsNullOrEmpty(student.FullName))
            {
                return BadRequest(new { message = "Öðrenci bilgileri eksik veya hatalý." });
            }

            student.Id = DataStorage.Students.Count + 1;
            DataStorage.Students.Add(student);
            return Json(student);
        }

        [HttpGet]
        public IActionResult GetPerformance(int id)
        {
            var student = DataStorage.Students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Öðrenci bulunamadý.");

         
            if (DataStorage.Performances.ContainsKey(id))
            {
                return Json(DataStorage.Performances[id]);
            }

            
            return Json(new Performance
            {
                AverageGrade = 0,
                AttendancePercentage = 0,
                SuccessLevel = DataStorage.PerformanceLevels[0] 
            });
        }

        [HttpPost]
        public IActionResult EnrollToModule([FromBody] Enrollment enrollment)
        {
            if (enrollment == null || enrollment.StudentId == 0 || string.IsNullOrEmpty(enrollment.ModuleCode))
            {
                return BadRequest(new { message = "Geçersiz kayýt bilgisi!" });
            }

            
            var alreadyEnrolled = DataStorage.Enrollments.Any(e =>
                e.StudentId == enrollment.StudentId && e.ModuleCode == enrollment.ModuleCode);

            if (alreadyEnrolled)
            {
                return BadRequest(new { message = "Bu öðrenci bu modüle zaten kayýtlý!" });
            }

            DataStorage.Enrollments.Add(enrollment);
            return Json(new { success = true, message = "Kayýt baþarýyla tamamlandý." });
        }

        [HttpGet]
        public IActionResult GetStudentModules(int id)
        {
            var studentEnrollments = DataStorage.Enrollments
                .Where(e => e.StudentId == id)
                .Select(e => e.ModuleCode)
                .ToList();

            var modules = DataStorage.Modules
                .Where(m => studentEnrollments.Contains(m.ModuleCode))
                .ToList();

            return Json(modules);
        }
    }
}