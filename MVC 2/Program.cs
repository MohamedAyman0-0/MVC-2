namespace MVC_2
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.AspNetCore.Routing.Constraints;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Runtime.InteropServices;
    using System.Threading.Tasks;

    
    
        public class Program
        {
            public static void Main(string[] args)
            {
                //CreateHostBuilder(args).Build().Run();
                /*.net >=5 */
                var webapplicationbuilder = WebApplication.CreateBuilder(args);
                /*//don't need to startup class   start from .Net 6.0*/
                #region how to  configure services :
                //services
                webapplicationbuilder.Services.AddControllersWithViews();
                #endregion

                var app = webapplicationbuilder.Build();

                #region configure
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }

                app.UseRouting();

                #region routing [variablle // mixed]
                app.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Hello world!");
                });

            //variable
            //app.MapGet("/{name}", async context =>
            //   {
            //       var name = context.GetRouteValue("name"); 
            //       await context.Response.WriteAsync($"Hello {name}");
            //   });


            ////mixed
            //app.MapGet("/X{name}", async context =>
            //{
            //    var name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello {name}");
            //});
            //// anouther way of routing 
            //app.MapGet("/{name}", async context =>
            //{
            //    var name = context.GetRouteValue("name");
            //    await context.Response.WriteAsync($"Hello {context.Request.RouteValues["name"]} ");
            //});
            //app.MapGet("/index ", () => "hello from index");
            #endregion

            #region controller

            app.MapControllerRoute
                (
                name: "default",
                pattern: "{Controlle=Movies}/{action=Index}/{ID:regex(\\d{2})?}/{name:alpha}"
                //defaults: new { action = "Index", Controller = "Movies" },
               //constraints:new  {  ID  = new IntRouteConstraint() }
                ); 
            #endregion


            #endregion
            app.Run();


            }

            //public static IHostBuilder CreateHostBuilder(string[] args) =>
            //    Host.CreateDefaultBuilder(args)
            //        .ConfigureWebHostDefaults(webBuilder =>
            //        {
            //            webBuilder.UseStartup<Startup>();
            //        });
        }
    }
