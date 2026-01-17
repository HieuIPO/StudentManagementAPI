using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        // Inject Service vào Controller (Đúng chuẩn Layered Architecture)
        public StudentsController(IStudentService service)
        {
            _service = service;
        }

       
        // GET: api/Students
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _service.GetAllStudents();
            return Ok(students);
        }

        
        // GET: api/Students/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetStudentById(id);
            if (student == null)
            {
                return NotFound(new { message = "Không tìm thấy sinh viên" });
            }
            return Ok(student);
        }

        
        // POST: api/Students
        [HttpPost]
        public IActionResult Create(Student student)
        {
            _service.CreateStudent(student);
            return Ok(new { message = "Thêm sinh viên thành công", data = student });
        }

 
        // PUT: api/Students/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest(new { message = "ID không khớp" });
            }

            var existingStudent = _service.GetStudentById(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = "Không tìm thấy sinh viên để sửa" });
            }

            _service.UpdateStudent(student);
            return Ok(new { message = "Cập nhật thành công" });
        }

       
        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingStudent = _service.GetStudentById(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = "Không tìm thấy sinh viên để xóa" });
            }

            _service.DeleteStudent(id);
            return Ok(new { message = "Xóa thành công" });
        }
    }
}