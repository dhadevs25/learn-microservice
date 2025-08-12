using PlatformService.Models;

namespace PlatformService.Configurations;

public static class PrepDb
{
    public static void PrepPopulation(IApplicationBuilder app)
    {
        using (var serviceScope = app.ApplicationServices.CreateScope())
        {
            var context = serviceScope.ServiceProvider.GetService<AppDbContext>();
            if (context != null)
            {
                SeedData(context);
            }
        }
    }

    private static void SeedData(AppDbContext context)
    {
        if (!context.Platforms.Any())
        {
            Console.WriteLine("Seeding data...");

            context.Platforms.AddRange(
                new Platform()
                {
                    Name = "Dotnet",
                    Publisher = "Microsoft",
                    Cost = "Free"
                },
                new Platform()
                {
                    Name = "SQL Server",
                    Publisher = "Microsoft",
                    Cost = "Paid"
                },
                new Platform()
                {
                    Name = "Kubernetes",
                    Publisher = "CNCF",
                    Cost = "Free"
                },
                new Platform()
                {
                    Name = "Docker",
                    Publisher = "Docker Inc.",
                    Cost = "Free"
                },
                new Platform()
                {
                    Name = "Azure",
                    Publisher = "Microsoft",
                    Cost = "Varies"
                }
            );
            context.SaveChanges();
        }
        else
        {
            Console.WriteLine("We already have data!");
        }

    }
}