// See https://aka.ms/new-console-template for more information
using advanced_entityframework;
using advanced_entityframework.Company_file;
using advanced_entityframework.inheritance_concept;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using Unity;

Console.WriteLine("Hello, World!");
var container = new UnityContainer();

string connectionString = "server=localhost;port=3306;database=advanced_entity;user=root;password=root";
var optionsBuilder = new DbContextOptionsBuilder<AppDbContextFactory>();
optionsBuilder.UseMySql(
    connectionString,
    ServerVersion.AutoDetect(connectionString)
);
container.RegisterFactory<AppDbContextFactory>(c =>
{
    return new AppDbContextFactory(optionsBuilder.Options);
});
//container.RegisterType<IAddproducts, Addproducts>();
//var resolve= container.Resolve<IAddproducts>();
//resolve.addprouct();
container.RegisterType<Iterface_Add_employee, IaddEmpoyee_details>();
var resolve= container.Resolve<Iterface_Add_employee>();
resolve.Add_employee();
//container.RegisterType<IAdd_department, Add_department>();
//var resolve1 = container.Resolve<IAdd_department>();
////resolve1.Add_departmentmethod();
////resolve1.delete_department();
////resolve1.display_department();

//container.RegisterType<IAdd_Employee, Add_employee>();
//var resolve2 = container.Resolve<IAdd_Employee>();
////resolve2.display().GetAwaiter().GetResult();
//resolve2.insert_stored_proc().GetAwaiter().GetResult();

//resolve2.display().GetAwaiter().GetResult();
//Console.Write(resolve2.modifie().GetAwaiter().GetResult());