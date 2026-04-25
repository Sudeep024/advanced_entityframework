using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace advanced_entityframework.Company_file
{



    internal class Add_employee : IAdd_Employee
    {
        private readonly AppDbContextFactory _cotext;
        public Add_employee(AppDbContextFactory AddDbContext)
        {
            _cotext = AddDbContext;
        }
        public async Task<int> Addemployee()
        {
            try
            {
                //List<Employees> li=new List<Employees>();
                //Employees e = new Employees()
                //{
                //    Name = "Sujay",
                //    Email = "hallollisudeep@gmail.com",
                //    Salary = 28000,
                //    DepartmentId=1

                //};
                //Employees e1 = new Employees()
                //{
                //    Name = "Sunil",
                //    Email = "hallollisunil@gmail.com",
                //    Salary = 30000,
                //    DepartmentId = 1

                //};
                //Employees e2 = new Employees()
                //{
                //    Name = "sumit",
                //    Email = "hallollisumit@gmail.com",
                //    Salary = 35000,
                //    DepartmentId = 1

                //};
                //Employees e3 = new Employees()
                //{
                //    Name = "Arun",
                //    Email = "Arun@gmail.com",
                //    Salary = 35000,
                //    DepartmentId = 1

                //};
                //li.Add(e);
                //li.Add(e1);
                //li.Add(e2);
                //li.Add(e3);


                //await _cotext .AddRangeAsync(li);
                //int i = await _cotext.SaveChangesAsync();
                //return i;
                Employees e1 = new Employees()
                {
                    Name = "harsha",
                    Email = "harsha2000@gmail.com",
                    Salary = 40000,
                    DepartmentId = 2,
                };
                await _cotext.AddAsync(e1);
                return await _cotext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task delete()
        {
            //Console.Write("enter the name of employee who you want to delete");
            //string name 
            //    =Console.ReadLine().ToString();
            //var deleteemployee= await _cotext.Employees.Where(s=>s.name == name).ToListAsync();
            //if (deleteemployee.Any())
            //{
            //   await _cotext.Employees.RemoveRange(deleteemployee);
            //    _cotext.SaveChangesAsync();
            //}
            //throw new NotImplementedException();
            Console.Write("enter the name of employee who you want to delete");
            string name
                = Console.ReadLine().ToString();
            var deleteemployee = await _cotext.Employees.Where(s => s.Name == name).ToListAsync();
            if (deleteemployee.Any())
            {
                _cotext.Employees.RemoveRange(deleteemployee);
                await _cotext.SaveChangesAsync();
            }
            throw new NotImplementedException();
        }

        public async Task display()
        {
            //var result=await _cotext.Employees.Include(s => s.Manager).
            //    Include(s=>s.Department).ToListAsync();

            //foreach (var r in result)
            //{
            //    Console.Write(
            //        $"name:{r.Name}, " +
            //        $"Email:{r.Email}, " +
            //        $"salary:{r.Salary}, " +
            //        $"Department:{(r.Department?.department_name ?? "")}, " +
            //        $"Manager:{(r.Manager?.Name ?? "No Manager")}"
            //    );
            //}

            var result = await _cotext.Employees.ToListAsync();
            foreach (var r in result)
            {
                await _cotext.Entry(r).Reference(e => e.Manager).LoadAsync();
                await _cotext.Entry(r).Reference(e => e.Department).LoadAsync();

                Console.Write(
     $"name:{r.Name}, " +
     $"Email:{r.Email}, " +
     $"salary:{r.Salary}, " +
     $"Department:{(r.Department?.department_name ?? "")}, " +
     $"Manager:{(r.Manager?.Name ?? "No Manager")}"
 );
            }

        }

        public async Task<int> modifie()
        {
            Console.WriteLine("enter  manager name");
            string name = Console.ReadLine();

            var id = await _cotext.Employees
           .Where(e => e.Name == name)
                 .Select(e => e.Id)
              .FirstOrDefaultAsync();

            Console.WriteLine("ENter name of employee");
            string employyename = Console.ReadLine();

            var emp_name = await _cotext.Employees.Where(e
                => e.Name == employyename).FirstOrDefaultAsync();

            if (emp_name != null)
            {
                emp_name.ManagerId = id;
                int result = await _cotext.SaveChangesAsync();
                return result;
            }



            throw new NotImplementedException();
        }


        public  void bulkinsert()
        {
            List<Employees> li=new List<Employees>()
            {
                new Employees()
                {
                    Name = "amit",
                    Email = "amit2000@gmail.com",
                    Salary = 35000,
                    DepartmentId = 2,
                },
                    new Employees()  {
                    Name = "sunil kumar",
                    Email = "sunil2000@gmail.com",
                    Salary = 45000,
                    DepartmentId = 2,
                },  new Employees()
                {
                    Name = "Lohit",
                    Email = "Lohit2000@gmail.com",
                    Salary = 45000,
                    DepartmentId = 2,
                 },         new Employees()
                {
                    Name = "Lokesh",
                    Email = "Lokesh2000@gmail.com",
                    Salary = 50000,
                    DepartmentId = 2,
                 },
                 new Employees()
                {
                    Name = "kumar",
                    Email = "kumar2000@gmail.com",
                    Salary = 50000,
                    DepartmentId = 2,

                }
            };
            _cotext.BulkInsert(li);


        }
        public void bulkupdate()
        {
            var emp =  _cotext.Employees.ToList();
            foreach (var e in emp)
            {
                e.ManagerId = 20;
            }

            _cotext.BulkUpdate(emp);
        }

        public async Task insert_stored_proc()
        {
            var nameParam = new MySqlParameter("@p_Name", "praveen");
            var emailParam = new MySqlParameter("@p_Email", "praveen@gmail.com");
            var salaryParam = new MySqlParameter("@p_Salary", 55550);
            var deptParam = new MySqlParameter("@p_DepartmentId", 1);
            var mgrParam = new MySqlParameter("@p_ManagerId", 20);

            await _cotext.Database.ExecuteSqlRawAsync(
                "CALL spInsertEmployeeSimple(@p_Name, @p_Email, @p_Salary, @p_DepartmentId, @p_ManagerId)",
                nameParam,
                emailParam,
                salaryParam,
                deptParam,
                mgrParam
            );
        }
    }

  
}
