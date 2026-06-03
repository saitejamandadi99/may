using Microsoft.VisualBasic;
using Middleware_mvc_Custom_middleware.Models;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Middleware_mvc_Custom_middleware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //add total users service/class to singleton
            //only one object will be created and shared to entrie application.
            builder.Services.AddSingleton<TotalUsers>();
            builder.Services.AddSingleton<VisitCounterService>();
            //builder.Services.AddScoped<VisitCounterService>();

            //this is very important for the sessions it's mandatory
            builder.Services.AddDistributedMemoryCache();

            //set session configuration

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(1);
                options.Cookie.IsEssential = true;
                options.Cookie.HttpOnly = true;
            });

            //add the service to inject the http accessor 
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseSession(); //uses sessions in the applications

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            //app.Use(async (context, next) =>
            //{
            //    await context.Response.WriteAsync("\nBefore Invoke - 1st app use()\n");
            //    await next();
            //    await context.Response.WriteAsync("\nAfter Invoke - 1st app use()\n");

            //});

            //app.Use(async (context, next) =>
            //{
            //    await context.Response.WriteAsync("\n Before Invoke - 2nd app use()\n");
            //    await next();
            //    await context.Response.WriteAsync("\n After Invoke - 2nd app use()\n");
            //});

            app.Map("/m1", HandleMap1);
            app.Map("/m2", (appMap) =>
            {
                appMap.Run(async (context) =>
                {
                    await context.Response.WriteAsync("\nHello from Map2\n");
                });

            });


            void HandleMap1(IApplicationBuilder app)
            {
                app.Run(async context =>
                {
                    await context.Response.WriteAsync("Hello from HandleMap1");
                });
            }

            //app.Run(async (context) => //terminal method
            //{
            //    await context.Response.WriteAsync("\n Hello from 1st app.Run() \n");
            //});
            ////this is not going to run because of no next() in previous middleware
            //app.Run(async (context) =>
            //{
            //    await context.Response.WriteAsync("\n Hello from 2nd app.Rn()\n");
            //});
            app.Run();
        }
    }
}
