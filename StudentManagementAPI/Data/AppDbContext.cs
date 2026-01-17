using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        // ghi chu
        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}