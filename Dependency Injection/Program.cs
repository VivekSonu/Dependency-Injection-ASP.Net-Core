using Dependency_Injection.Data;
using Dependency_Injection.Middleware;
using Dependency_Injection.Models;
using Dependency_Injection.Service;
using Dependency_Injection.Service.LifeTimeExample;
using Dependency_Injection.Utility.AppSettingsClasses;
using Dependency_Injection.Utility.DI_Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog;

namespace Dependency_Injection
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            //builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            
            //different ways of registering services
            builder.Services.AddTransient<IMarketForecaster, MarketForecaster>();
            //this only works with singleton
            //builder.Services.AddSingleton<IMarketForecaster>(new MarketForecaster());
            //builder.Services.AddTransient<MarketForecaster>();
            //builder.Services.AddSingleton(new MarketForecaster());
            //builder.Services.AddTransient(typeof(MarketForecaster));
            //builder.Services.AddTransient(typeof(IMarketForecaster),typeof(MarketForecaster));

            builder.Services.AddAppSettingsConfig(builder.Configuration);

            //builder.Services.AddScoped<IValidationChecker, AddressValidationChecker>();
            //builder.Services.AddScoped<IValidationChecker, CreditValidationChecker>();
            //builder.Services.TryAddEnumerable(ServiceDescriptor.Scoped<IValidationChecker, AddressValidationChecker>());
            //builder.Services.TryAddEnumerable(ServiceDescriptor.Scoped<IValidationChecker, CreditValidationChecker>());

            //using all implementation of a dependecy
            builder.Services.TryAddEnumerable(new[]
            {
               ServiceDescriptor.Scoped<IValidationChecker,AddressValidationChecker>(),
               ServiceDescriptor.Scoped<IValidationChecker,CreditValidationChecker>()
            });

            builder.Services.AddScoped<ICreditValidator, CreditValidator>();

            builder.Services.AddTransient<TransientService>();
            builder.Services.AddScoped<ScopedService>();
            builder.Services.AddSingleton<SingletonService>();


            // conditional imlementation of dependecies
            builder.Services.AddScoped<CreditApproveHigh>();
            builder.Services.AddScoped<CreditApproveLow>();

            builder.Services.AddScoped<Func<CreditApprovedEnum, ICreditApproved>>(ServiceProvider => range =>
            {
                switch(range)
                {
                    case CreditApprovedEnum.High:return ServiceProvider.GetService<CreditApproveHigh>();
                    case CreditApprovedEnum.Low:return ServiceProvider.GetService<CreditApproveLow>();
                    default:return ServiceProvider.GetService<CreditApproveLow>();
                }
            });

            //By default it will return the last registered dependency injection
            //builder.Services.TryAddTransient<IMarketForecaster, MarketForecaster>();

            //To replace the previously injected dependency
            //builder.Services.Replace(ServiceDescriptor.Transient<IMarketForecaster,MarketForecaster>());

            //To remove all implementaion of particular dependency
            //builder.Services.RemoveAll<IMarketForecaster>();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.UseMigrationsEndPoint();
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
            app.UseMiddleware<CustomMiddleware>();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}