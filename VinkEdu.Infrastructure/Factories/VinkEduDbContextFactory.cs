
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VinkEdu.Infrastructure.Data;

namespace VinkEdu.Infrastructure.Factories
{
    public class VinkEduDbContextFactory
        : IDesignTimeDbContextFactory<VinkEduDbContext>
    {
        public VinkEduDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<VinkEduDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=VinkEduDB;Integrated Security=True;TrustServerCertificate=True;");

            return new VinkEduDbContext(optionsBuilder.Options);
        }
    }
}

