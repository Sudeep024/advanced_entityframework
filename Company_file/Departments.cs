using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    public  class Departments
    {
        [Key]
        public int department_id {  get; set; }
        public string department_name {  get; set; }
        public ICollection<Employees>Employees { get; set; } = new List<Employees>();
        public ICollection<Projects> Projects { get; set; }
    }
}
