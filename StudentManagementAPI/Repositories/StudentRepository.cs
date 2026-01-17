using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repositories
{
    // Interface
    public interface IStudentRepository
    {
        List<Student> GetAll();
        Student GetById(int id);
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
    }

    // Class thực thi
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAll() => _context.Students.ToList();

        public Student GetById(int id) => _context.Students.Find(id);

        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Student student)
        {
            // BƯỚC 1: Kiểm tra xem DbContext có đang theo dõi thằng nào có ID giống thằng này không
            var existingStudent = _context.Students.Local.FirstOrDefault(e => e.Id == student.Id);
            if (existingStudent != null)
            {
                // BƯỚC 2: Nếu có, thì "đá" nó ra (Detach) để tránh xung đột
                if (existingStudent != null)
                {
                    _context.Entry(existingStudent).State = EntityState.Detached;
                }

                // BƯỚC 3: Cập nhật thằng mới vào
                _context.Students.Update(student);
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}