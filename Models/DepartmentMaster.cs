using System.ComponentModel.DataAnnotations;

namespace OristoApiTask.Models
{
    public class DepartmentMaster
    {
        [Key]
        public int DeptId { get; set; }

        [StringLength(50)]
        public required string Name { get; set; }
        public int? OrderBy { get; set; }
        public bool isActive { get; set; }
    }
}
