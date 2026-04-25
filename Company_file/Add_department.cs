using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework.Company_file
{
    public class Add_department : IAdd_department
    {
        private readonly AppDbContextFactory _cotext;
        public Add_department(AppDbContextFactory AddDbContext)
        {
            _cotext = AddDbContext;
        }
        public void Add_departmentmethod()
        {
            Console.WriteLine("Please Enter Department");
            string departmentname = Convert.ToString(Console.ReadLine());
            Departments d = new Departments()
            {
                department_name = departmentname,

            };
            _cotext.Add(d);
            _cotext.SaveChanges();

        }

        public void delete_department()
        {
            //_cotext.Departments
            //  .Where(s => s.department_name == "")
            //  .ExecuteDelete();
            Console.WriteLine("eneter department which you want to delete");
            string departmentname = Console.ReadLine().ToString();
            var departmentsToDelete = _cotext.Departments
                                       .Where(s => s.department_name == departmentname)
                                       .ToList();
            if (departmentsToDelete.Any())
            {
                _cotext.Departments.RemoveRange(departmentsToDelete);
                _cotext.SaveChanges();
            }
            else
            {
                throw new custom_exception_folder.Custom_exception("Invalid entity which is not exist Data base");
            }

        }

        public void display_department()
        {
            var department = _cotext.Departments.ToList();
            foreach (var d in department)
            {
                Console.WriteLine(d.department_id + "  " + d.department_name);

            }
        }

        public void update_department()
        {
            Console.WriteLine("Enter department name to update:");
            string oldName = Console.ReadLine();

            Console.WriteLine("Enter new name:");
            string newName = Console.ReadLine();

            var department1 = _cotext.Departments
                                    .FirstOrDefault(s => s.department_name == oldName);

            if (department1 != null)
            {
                department1.department_name = newName;
                _cotext.SaveChanges();

                Console.WriteLine("Updated successfully");
            }
            else
            {
                Console.WriteLine("Department not found");
            }
        }
    }
}
