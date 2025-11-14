using Azure.AI.OpenAI;
using Azure;
using LectureWebApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //Add services to the container.
       var configConnectionString = builder.Configuration.GetConnectionString("AzureSqlServerConnection") ?? throw new InvalidOperationException("Connection string 'AzureSqlServerConnection' not found.");
        var conStrBuilder = new SqlConnectionStringBuilder(configConnectionString)
        {
            Password = builder.Configuration["Db:Password"]
        };
        string connectionString = conStrBuilder.ConnectionString;

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        //if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        //{
        //    var connectionString = builder.Configuration.GetConnectionString("AzureSqlServerConnection") ?? throw new InvalidOperationException("Connection string 'SqlServerConnection' not found.");
        //    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        //        options.UseSqlServer(connectionString));
        //}
        //else
        //{
        //    var connectionString = builder.Configuration.GetConnectionString("SqliteConnection") ?? throw new InvalidOperationException("Connection string 'SqliteConnection' not found.");
        //    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        //        options.UseSqlite(connectionString));
        //}

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddEntityFrameworkStores<ApplicationDbContext>();
        builder.Services.AddControllersWithViews();

        builder.Services.AddSingleton(provider =>
        {
            var endpoint = new Uri(builder.Configuration["Ai:Endpoint"]);
            var key = new AzureKeyCredential(builder.Configuration["Ai:ApiKey"]);
            var deployment = builder.Configuration["Ai:Deployment"];

            return new AzureOpenAIClient(endpoint, key).GetChatClient(deployment);
        });

        builder.Services.AddScoped<TwitterSimulationService>();
        builder.Services.AddScoped<MovieReview>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.MapRazorPages()
           .WithStaticAssets();

        app.Run();
    }
}