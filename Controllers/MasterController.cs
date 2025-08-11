using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OristoApiTask.Data;
using static OristoApiTask.Controllers.EmpController;

namespace OristoApiTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<MasterController> _logger;
        public MasterController(AppDbContext db, ILogger<MasterController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet("GetDepartments")]
        public async Task<IActionResult> GetDepartments()
        {
            try
            {
                var departments = await _db.DepartmentMasters
                    .Where(d => d.isActive == true)
                    .OrderBy(d => d.OrderBy)
                    .ToListAsync();
                return Ok(new
                {
                    message = "Success",
                    departments
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching in GetEmployee");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

    }
}
