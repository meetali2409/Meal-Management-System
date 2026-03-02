using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MealManagement.Data;
using MealManagement.Models;

namespace MealManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealController : ControllerBase
    {
        private readonly MealManagerDbContext _context;

        public MealController(MealManagerDbContext context)
        {
            _context = context;
        }
        [HttpPost("Add")]
        public IActionResult Add(AddMealDto dto)
        {
            try
            {
                var today = DateTime.Today;

                var employee = _context.Employees
                    .FirstOrDefault(e => e.EmployeeId == dto.EmployeeId);

                if (employee == null)
                    return BadRequest("Employee does not exist");

                var mealType = _context.MealTypes
                    .FirstOrDefault(m => m.MealTypeId == dto.MealTypeId);

                if (mealType == null)
                    return BadRequest("Meal type does not exist");

                var record = new MealRecord
                {
                    EmployeeId = dto.EmployeeId,
                    MealTypeId = dto.MealTypeId,
                    MealDate = today
                };

                _context.MealRecords.Add(record);
                _context.SaveChanges();

                return Ok("Meal Added Successfully");
            }
            catch (DbUpdateException)
            {
                return BadRequest("Meal already added today");
            }
        }
        [HttpGet("CheckTodayMeal/{employeeId}/{mealTypeId}")]
        public IActionResult CheckTodayMeal(int employeeId, int mealTypeId)
        {
            var today = DateTime.Today;

            bool exists = _context.MealRecords.Any(r =>
                r.EmployeeId == employeeId &&
                r.MealTypeId == mealTypeId &&
                r.MealDate.Date == today);

            return Ok(exists);
        }
        [HttpGet("TodayTotalPlates")]
        public IActionResult TodayTotalPlates()
        {
            var today = DateTime.Today;

            var total = _context.MealRecords
                .Count(r => r.MealDate.Date == today);

            return Ok(total);
        }
        [HttpGet("TodayTotalAmount")]
        public IActionResult TodayTotalAmount()
        {
            var today = DateTime.Today;

            var total = _context.MealRecords
                .Where(r => r.MealDate.Date == today)
                .Join(_context.MealTypes,
                      r => r.MealTypeId,
                      m => m.MealTypeId,
                      (r, m) => m.FixedPrice)
                .Sum();

            return Ok(total);
        }
        [HttpGet("History")]
        public IActionResult GetHistory(DateTime? fromDate,DateTime? toDate,string? name,int? mealTypeId)
        {
            var query = _context.MealRecords
                .Include(r => r.MealType)
                .Include(r => r.Employee)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(r => r.MealDate >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(r => r.MealDate < toDate.Value.Date.AddDays(1));
            }

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(r => r.Employee.FullName.Contains(name));
            }

            if (mealTypeId.HasValue)
            {
                query = query.Where(r => r.MealTypeId == mealTypeId.Value);
            }

            var data = query.Select(r => new
            {
                fullName = r.Employee.FullName,
                mealDate = r.MealDate,
                mealName = r.MealType.MealName,
                fixedPrice = r.MealType.FixedPrice
            }).ToList();

            var totalAmount = data.Sum(x => x.fixedPrice);

            return Ok(new
            {
                records = data,
                totalAmount = totalAmount
            });
        }
    }
}