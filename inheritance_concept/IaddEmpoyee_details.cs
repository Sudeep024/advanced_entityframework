using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.inheritance_concept
{
    public class IaddEmpoyee_details: Iterface_Add_employee
    {
        AppDbContextFactory _cotext;
      public   IaddEmpoyee_details(AppDbContextFactory cotext)
        {
            _cotext= cotext;
        }
        public  void Add_employee()
        {

            PartTimeEmployee p = new PartTimeEmployee()
            {
                Name = "sudeep",
                HourlyRate = 400.50m
            };

            FullTimeEmployee f = new FullTimeEmployee()
            {
                Name = "Prdeep",
                Salary = 40000.50m
            };

            _cotext.employee_inheritance.Add(p);
            _cotext.employee_inheritance.Add(f);

            _cotext.SaveChanges();
        }
    }
}
