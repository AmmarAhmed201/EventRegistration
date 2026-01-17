using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EventRegistration.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class EventRegistrationDbContextFactory : IDesignTimeDbContextFactory<EventRegistrationDbContext>
{
    public EventRegistrationDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        EventRegistrationEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<EventRegistrationDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new EventRegistrationDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../EventRegistration.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
