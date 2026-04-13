using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EfCoreNContext.Models;

public class AppDbContext : DbContext
{
    // public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        
        //1. Load the Configuration file
        var configBuilder = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        //Get the "ConnectionStrings" section from the configuration.
        var configSection = configBuilder.GetSection("ConnectionStrings");

        //Retrieve the connection string using it's key.
        var connectionString = configSection["SQLServerConnection"] ?? null;

        //4. Configure the DBContext to use SQL Server with the retrieved connection string.
        optionsBuilder.UseSqlServer(connectionString);
        // optionsBuilder.UseSqlServer("Server=KSYNCLAPN-5414;Database=EFCoreDB1;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Branch> Branches { get; set; }
}
