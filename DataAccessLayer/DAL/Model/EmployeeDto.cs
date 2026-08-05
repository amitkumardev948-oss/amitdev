using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.DAL.Model
{
    public class EmployeeDto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? EmpName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Mobile {  get; set; }
        
    }
}
