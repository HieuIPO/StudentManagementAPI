using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    // Interface
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student GetStudentById(int id);      
        void CreateStudent(Student student);
        void UpdateStudent(Student student); 
        void DeleteStudent(int id);          
    }

    // Class thực thi
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public List<Student> GetAllStudents() => _repo.GetAll();

        public Student GetStudentById(int id) => _repo.GetById(id); // Gọi xuống Repository

        public void CreateStudent(Student student) => _repo.Add(student);

        public void UpdateStudent(Student student) => _repo.Update(student); // Gọi xuống Repository

        public void DeleteStudent(int id) => _repo.Delete(id); // Gọi xuống Repository
    }
}