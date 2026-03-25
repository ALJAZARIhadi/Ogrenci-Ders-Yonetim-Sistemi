using Microsoft.AspNetCore.Mvc;
using EDUTRACK.Models;
using EDUTRACK.Data;
using System.Linq; 

namespace EDUTRACK.Controllers
{
    public class ModuleController : Controller
    {
        
        public IActionResult Index() => View();

        
        [HttpGet]
        public IActionResult GetAll()
        {
            
            var modules = DataStorage.Modules ?? new List<CourseModule>();
            return Json(modules);
        }

        
        [HttpPost]
        public IActionResult Add([FromBody] CourseModule module)
        {
            
            if (module == null || string.IsNullOrEmpty(module.ModuleCode))
            {
                return BadRequest(new { message = "Geçersiz modül verisi. Lütfen tüm alanlarý doldurun." });
            }

            
            bool exists = DataStorage.Modules.Any(m => m.ModuleCode == module.ModuleCode);
            if (exists)
            {
                return BadRequest(new { message = "Bu modül kodu zaten sistemde kayýtlý!" });
            }

          
            DataStorage.Modules.Add(module);

            
            return Json(new { success = true, data = module });
        }
    }
}