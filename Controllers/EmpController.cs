using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OristoApiTask.Data;
using Microsoft.EntityFrameworkCore;
using OristoApiTask.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace OristoApiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<EmpController> _logger;
        public EmpController(AppDbContext db, ILogger<EmpController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public class EmployeeRequest
        {
            public int pageSize { get; set; }
            public int pageNo { get; set; }
            public string? searchTerm { get; set; }
        }
        [HttpPost("GetEmployee")]
        public async Task<IActionResult> GetEmployee([FromBody] EmployeeRequest obj)
        {
            try
            {
                var query = _db.Employees.Include(d => d.Department).AsQueryable();

                if (!string.IsNullOrEmpty(obj.searchTerm))
                {
                    string term = obj.searchTerm.ToLower();

                    query = query.Where(emp =>
                        emp.Name.ToLower().Contains(term) ||
                        (emp.Department != null && emp.Department.Name.ToLower().Contains(term)) ||
                        emp.Email.ToLower().Contains(term) ||
                        emp.Phone_Number.ToLower().Contains(term)
                    );
                }

                var totalCount = await query.CountAsync();

                var employees = await query
                   .Skip((obj.pageNo - 1) * obj.pageSize)
                   .Take(obj.pageSize)
                   .Select(emp => new
                   {
                     emp.Employee_Id,
                     emp.Name,
                     emp.Email,
                     emp.Phone_Number,
                     emp.DepartmentId,
                     //emp.CreateDate,
                     //emp.UpdateDate,
                     DepartmentName = emp.Department != null ? emp.Department.Name : null
                   }).ToListAsync();

                var response = new
                {
                    TotalCount = totalCount,
                    PageSize = obj.pageSize,
                    PageNo = obj.pageNo,
                    Employees = employees
                };

                return Ok(new
                {
                    message = "Success",
                    response
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching in GetEmployee");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployee([FromBody] Employee employee)
        {
            if (employee == null)
            {
                return BadRequest(new { message = "Invalid employee data" });
            }
            try
            {
                await _db.Employees.AddAsync(employee);
                //employee.Department = null;
                employee.CreateDate = DateTime.Now;
               // employee.UpdateDate = null;
                await _db.SaveChangesAsync();
                return Ok(new { message = "Employee added successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpPost("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] Employee employee)
        {
            if (employee == null || employee.Employee_Id != employee.Employee_Id)
            {
                return BadRequest(new { message = "Invalid employee data" });
            }
            try
            {
                var existingEmployee = await _db.Employees.FindAsync(employee.Employee_Id);
                if (existingEmployee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }
                existingEmployee.Name = employee.Name;
                existingEmployee.DepartmentId = employee.DepartmentId;
               // existingEmployee.Department = employee.Department;
                existingEmployee.Email = employee.Email;
                existingEmployee.Phone_Number = employee.Phone_Number;
                existingEmployee.UpdateDate = DateTime.Now;
                _db.Employees.Update(existingEmployee);
                await _db.SaveChangesAsync();
                return Ok(new { message = "Employee updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }
        [HttpPost("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee([FromBody] int emp)
        {
            if (emp == null || emp <= 0)
            {
                return BadRequest(new { message = "Invalid employee ID" });
            }
            try
            {
               // var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Employee_Id == emp);
                var employee = await _db.Employees.FindAsync(emp);
                if (employee == null)
                {
                    return NotFound(new { message = "Employee not found" });
                }
                _db.Employees.Remove(employee);
                await _db.SaveChangesAsync();
                return Ok(new { message = "Employee deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

    }
}
