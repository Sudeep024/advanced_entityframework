using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.inheritance_concept
{
    public class PartTimeEmployee:employee_inheritance
    {
        public decimal HourlyRate { get; set; }
    }
}
