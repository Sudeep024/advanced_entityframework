using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace advanced_entityframework
{
    public class AppDbContextFactoryDesign : IDesignTimeDbContextFactory<AppDbContextFactory>
    {
        public AppDbContextFactory CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContextFactory>();

            string connectionString = "server=localhost;port=3306;database=advanced_entity;user=root;password=root";

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );

            return new AppDbContextFactory(optionsBuilder.Options);
        }
    }
}