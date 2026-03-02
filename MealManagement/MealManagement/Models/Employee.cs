using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MealManagement.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public string FullName { get; set; }
        public string Password { get; set; }
    }
}
