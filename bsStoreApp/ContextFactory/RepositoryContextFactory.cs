using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Repositories.EfCore;

namespace bsStoreApp.ContextFactory
{
    public class RepositoryContextFactory
        : IDesignTimeDbContextFactory<RepositoryContext>
    {
        public RepositoryContext CreateDbContext(string[] args)
        {
            // appsettings.json dosyasını okur
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: true)
                .Build();

            // DbContext ayarlarını oluşturur
            var builder =
                new DbContextOptionsBuilder<RepositoryContext>();

            var connectionString =
           configuration.GetConnectionString("sqlConnection");

            builder.UseSqlServer(
                connectionString,
                options => options.MigrationsAssembly("bsStoreApp")
            );

            return new RepositoryContext(builder.Options);
        }
    }
}