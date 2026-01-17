using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Repositories
{
    // Interface quy định hành động
    public interface IClassRepository
    {
        List<Class> GetAll();
        Class GetById(int id);
        void Add(Class newClass);
    }

    // Thực thi hành động (truy cập DbContext)
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;

        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Class> GetAll() => _context.Classes.ToList();

        public Class GetById(int id) => _context.Classes.Find(id);

        public void Add(Class newClass)
        {
            _context.Classes.Add(newClass);
            _context.SaveChanges();
        }
    }
}