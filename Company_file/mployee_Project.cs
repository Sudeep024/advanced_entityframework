using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    public  class mployee_Project
    {

        public int project_id {  get; set; }

        public Projects projects { get; set; }
        public int emp_id {  get; set; }
        public Employees employees { get; set; }
    }
}
