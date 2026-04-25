using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    public  class Projects
    {
        public int Id { get; set; }

        public string Name { get; set; }

        // ✅ Proper FK naming
        public int DepartmentId { get; set; }
        public Departments Department { get; set; }

        // ✅ Fixed naming + initialized
        public ICollection<mployee_Project> EmployeeProjects { get; set; } = new List<mployee_Project>();
    }
}
