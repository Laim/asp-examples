using Hangfire;
using Hangfire.LiteDB;
using HangfireExample.Data;
using Laim.Backup.ProtonDrive;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProtonDriveCliExample.ExampleData;

namespace HangfireExample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options
                    .UseSqlite($"Data Source=app.db", sqlite =>
                    {
                        sqlite.CommandTimeout(30);
                        sqlite.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                    });
            });

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();

            // REQUIRED: Register our backup Service 
            builder.Services.AddScoped<IBackupService, BackupService>();

            // REQUIRED: Register the ProtonDrive CLI
            builder.Services.AddProtonDriveBackup(builder.Configuration);

            // REQUIRED: Register Hangfire
            builder.Services.AddHangfire(config =>
            {
                config.UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseLiteDbStorage("hangfire.db"); // You can make this whatever you want and store the string however you want, i.e appsettings.json 
            });

            builder.Services.AddHangfireServer();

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
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // REQUIRED: Add Job
            var jobManager = app.Services.GetRequiredService<IRecurringJobManager>();

            // REQUIRED: configure your job
            jobManager.AddOrUpdate<IBackupService>(
                "weekly-db-backup",
                service => service.CreateBackup(),
                "0 6 * * 5",
                new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London") }
            );

            // REQUIRED: Add Hangfire Dashboard
            app.UseHangfireDashboard("/hangfire/dashboard", new DashboardOptions
            {
                Authorization = new[] { new HangfireAuthorizationFilter() }
            });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            // ignore this; this is just to migrate the default migration so you can login
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var pending = db.Database.GetPendingMigrations();

                if (pending.Any())
                {
                    // migrate
                    db.Database.Migrate();
                }

            }

            app.Run();
        }
    }
}
