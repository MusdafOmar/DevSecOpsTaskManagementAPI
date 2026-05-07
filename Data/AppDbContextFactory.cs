using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using DevSecOpsTaskManagementAPI.Data;

namespace DevSecOpsTaskManagementAPI.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlite("Data Source=DevSecOpsTaskManagement.db");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}