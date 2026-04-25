using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.inheritance_concept
{
    public class FullTimeEmployee:employee_inheritance
    {
        public decimal Salary { get; set; }
    }
}
