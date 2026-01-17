using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Class
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Quan hệ 1-Nhiều
        public ICollection<Student> Students { get; set; }
    }
}