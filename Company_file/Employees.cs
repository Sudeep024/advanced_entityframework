using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    public class Employees
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }
   
        public int DepartmentId { get; set; }
        public Departments Department { get; set; }
        public int? ManagerId { get; set; }

        [InverseProperty("Subordinates")]
        public Employees Manager { get; set; }

        [InverseProperty("Manager")]
        public ICollection<Employees> Subordinates { get; set; } = new List<Employees>();
      
        public ICollection<mployee_Project> EmployeeProjects { get; set; } = new List<mployee_Project>();
    }
}
