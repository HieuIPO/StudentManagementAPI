using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _service;

        // Inject Service vào Controller
        public ClassesController(IClassService service)
        {
            _service = service;
        }

        [HttpGet] // GET: api/classes 
        public IActionResult GetAll()
        {
            return Ok(_service.GetClasses());
        }


        [HttpPost]
        public IActionResult Create(Class newClass)
        {
            _service.CreateClass(newClass);
            return Ok(new { message = "Tạo lớp thành công!" });
        }

      
        
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var myClass = _service.GetClassById(id);
            if (myClass == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học này" });
            }
            return Ok(myClass);
        }
    }
}