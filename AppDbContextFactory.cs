
using advanced_entityframework.Company_file;
using advanced_entityframework.inheritance_concept;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_entityframework
{
    public  class AppDbContextFactory: DbContext
    {
        public DbSet<employee_inheritance> employee_inheritance { get; set; }
        public DbSet<Product> Product { get; set; }

        public DbSet<Company_file.Departments> Departments {  get; set; }
        public DbSet<Company_file.Employees> Employees { get; set; }
        public DbSet<Company_file.mployee_Project> mployee_Project { get; set; }
        public DbSet<Company_file.Projects> Projects { get; set; }

        public DbSet<CardPayment> CardPayment { get; set; }
        public DbSet<CTC_UpiPayment> CTC_UpiPayment {  get; set; }
        public AppDbContextFactory(DbContextOptions<AppDbContextFactory> options)
       : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        var connectionString =
        //            "server=localhost;port=3306;database=advanced_entity;user=root;password=root";

        //        optionsBuilder.UseMySql(
        //            connectionString,
        //            ServerVersion.AutoDetect(connectionString)
        //        );
        //    }
        //    optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<CTC_Payment>().UseTpcMappingStrategy();
            modelBuilder.Entity<CardPayment>().ToTable("CardPayment");
            modelBuilder.Entity<CTC_UpiPayment>().ToTable("CTC_UpiPayment");


            modelBuilder.Entity<Tpt_vehilce>().ToTable("Tpt_vehilce");
            modelBuilder.Entity<Motorcycle>().ToTable("Motorcycle");
            modelBuilder.Entity<Tpt_Car>().ToTable("Tpt_Car");


            modelBuilder.Entity<mployee_Project>().HasKey(x => new
            {
                x.project_id,x.emp_id
            });

            modelBuilder.Entity<employee_inheritance>()
                .HasDiscriminator<string>("Employee_Type")
                .HasValue<FullTimeEmployee>("FullTime")
                .HasValue<PartTimeEmployee>("PartTime");



            //modelBuilder.HasDefaultSchema("admin");

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var decimal_entity = entity.GetProperties().
                    Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

                foreach (var d in decimal_entity)
                {
                    d.SetPrecision(18);
                    d.SetScale(2);
                }

                var string_entity = entity.GetProperties().Where(p => p.ClrType == typeof(string));

                foreach (var d in string_entity)
                {
                    if (d.GetMaxLength() == null)
                    {
                        d.SetMaxLength(100);
                    }
                }
            }

            foreach (var entity in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                entity.DeleteBehavior = DeleteBehavior.Restrict;
            }

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var enumpro = entity.GetProperties().Where(s => s.ClrType.IsEnum);
                foreach (var d in enumpro)
                {
                    var enumval = Nullable.GetUnderlyingType(d.ClrType) ?? d.ClrType;

                    var converterType = typeof(EnumToStringConverter<>)
                        .MakeGenericType(enumval);

                    var converter = Activator.CreateInstance(converterType) as ValueConverter;

                    if (converter != null)
                    {
                        d.SetValueConverter(converter);
                    }
                }
            }

            foreach(var entity in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ITimestampedEntity).IsAssignableFrom(entity.ClrType))
                {
                    modelBuilder.Entity<Product>()
       .Property(p => p.CreatedAt)
       .HasColumnType("datetime")
       .ValueGeneratedOnAdd();

                    modelBuilder.Entity<Product>()
                        .Property(p => p.UpdatedAt)
                        .HasColumnType("datetime")
                        .ValueGeneratedOnAddOrUpdate();

                }


            }
        }
    }
}
