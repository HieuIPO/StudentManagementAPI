using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    public interface IClassService
    {
        List<Class> GetClasses();
        Class GetClassById(int id); // <--- Bổ sung dòng này
        void CreateClass(Class newClass);
    }

    public class ClassService : IClassService
    {
        private readonly IClassRepository _repository;

        public ClassService(IClassRepository repository)
        {
            _repository = repository;
        }

        public List<Class> GetClasses() => _repository.GetAll();


        public Class GetClassById(int id) => _repository.GetById(id);

        public void CreateClass(Class newClass) => _repository.Add(newClass);
    }
}