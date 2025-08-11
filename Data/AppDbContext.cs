using Microsoft.EntityFrameworkCore;
using OristoApiTask.Models;

namespace OristoApiTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<DepartmentMaster> DepartmentMasters { get; set; }

    }
}
