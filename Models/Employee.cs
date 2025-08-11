using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OristoApiTask.Models
{
    public class Employee
    {
        [Key]
        public int Employee_Id { get; set; }

        [StringLength(100)]
        public required string Name { get; set; }

        public int? DepartmentId { get; set; }

        [StringLength(100)]
        public required string Email { get; set; }

        [StringLength(10)]
        public required string Phone_Number { get; set; }

        public DateTime? CreateDate { get; set; } 
        public DateTime? UpdateDate { get; set; }

        [ForeignKey("DepartmentId")]
        public DepartmentMaster? Department { get; set; }
    }
}
