using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using razor_page.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactDev", builder =>
    {
        builder.WithOrigins("http://localhost:3000", "http://localhost:3001")
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

// Entity Framework Core - SQLite
builder.Services.AddDbContext<razor_page.Data.AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

var app = builder.Build();

// Ensure database is created and apply migrations, then seed initial data if needed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        logger.LogInformation("Creating database if it doesn't exist...");
        db.Database.EnsureCreated();
        logger.LogInformation("Database created successfully.");

        var agentCount = db.Agents.Count();
        logger.LogInformation($"Current agents in database: {agentCount}");

        if (agentCount == 0)
        {
            logger.LogInformation("Seeding initial agent data...");
            db.Agents.AddRange(new[]
            {
                new razor_page.Models.Agent
                {
                    Name = "John Smith",
                    Title = "Senior Real Estate Agent",
                    Image = "https://randomuser.me/api/portraits/men/1.jpg",
                    Description = "Specializing in luxury properties with over 10 years of experience in the real estate market.",
                    Phone = "(855) 123-4567",
                    Email = "john.smith@mekongrealtor.com"
                },
                new razor_page.Models.Agent
                {
                    Name = "Sarah Johnson",
                    Title = "Residential Property Specialist",
                    Image = "https://randomuser.me/api/portraits/women/1.jpg",
                    Description = "Expert in finding the perfect family homes with a focus on suburban properties.",
                    Phone = "(855) 234-5678",
                    Email = "sarah.j@mekongrealtor.com"
                },
                new razor_page.Models.Agent
                {
                    Name = "Michael Chen",
                    Title = "Commercial Property Expert",
                    Image = "https://randomuser.me/api/portraits/men/2.jpg",
                    Description = "Specialized in commercial real estate and investment properties with extensive market knowledge.",
                    Phone = "(855) 345-6789",
                    Email = "michael.c@mekongrealtor.com"
                }
            });
            int savedCount = db.SaveChanges();
            logger.LogInformation($"Seeded {savedCount} agents to the database.");
        }
        else
        {
            logger.LogInformation("Database already contains agents. Skipping seed.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred creating or migrating the DB.");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Use CORS
app.UseCors("AllowReactDev");

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

// For the SPA - serve index.html for any unknown paths
app.MapFallbackToFile("index.html");

app.Run();
