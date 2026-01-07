using AutoMapper;
using Meets.Data;
using Meets.Models;
using Meets.Models.Automapper;
using Meets.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SpaServices.ReactDevelopmentServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using System.Text.Json.Serialization;

namespace Meets.Extensions
{
    public static class AppExtensions
    {
        public static void AddAppServices(this WebApplicationBuilder builder)
        {
            // Todo: Check when it can be necessary
            //services.Configure<FormOptions>(options =>
            //{
            //    options.MultipartBodyLengthLimit = int.MaxValue; //268435456
            //});

            //services.Configure<IISServerOptions>(options =>
            //{
            //    options.AllowSynchronousIO = true;
            //    options.MaxRequestBodySize = int.MaxValue;
            //});
            //services.AddIdentityServer()
            //    .AddApiAuthorization<ApplicationUser, ApplicationDbContext>();

            //services.AddAuthentication()
            //    .AddIdentityServerJwt();
            //services.AddSession();
            //services.AddSession(options =>
            //{
            //    options.IdleTimeout = TimeSpan.FromSeconds(10);
            //    options.Cookie.HttpOnly = true;
            //    options.Cookie.IsEssential = true;
            //});

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                        .UseLazyLoadingProxies());

            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddDefaultUI();

            builder.AddJwtServices();

            builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
            {
                // ModelValidationError ExceptionHandlerMiddleware
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddScoped<NotificationService>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("SpaCors", policy =>
                {
                    policy
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials(); // only if you use cookies/auth
                });
            });
            builder.Services.AddSession();

            // Auto Mapper Configurations
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            builder.Services.AddSingleton(mapper);

            builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();


            builder.Services.AddControllers()
                .AddJsonOptions(x =>
                {
                    // serialize enums as strings in api responses (e.g. Role)
                    x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

                    //x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
                    //x.JsonSerializerOptions.WriteIndented = true;
                    // ignore omitted parameters on models to enable optional params (e.g. User update)
                    x.JsonSerializerOptions.IgnoreNullValues = true;
                });

            //services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
            //    .AddEntityFrameworkStores<ApplicationDbContext>();

            // Uncomment when need to access to scafolded identity razor pages (Areas/Identity/Pages)
            //builder.Services.AddControllersWithViews();
            //builder.Services.AddRazorPages()
            //    .AddRazorRuntimeCompilation();

            builder.Services.AddHttpContextAccessor();

            // https://docs.microsoft.com/ru-ru/aspnet/core/fundamentals/app-state?view=aspnetcore-5.0
            builder.Services.AddDistributedMemoryCache();

            // In production, the React files will be served from this directory
            if (!builder.Environment.IsDevelopment())
                builder.Services.AddSpaStaticFiles(configuration =>
                {
                    configuration.RootPath = "ClientApp/build";
                });
        }        
        
        public static void AddApp(this WebApplication app)
        {
            var env = app.Environment;
            var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
            UrlHelperExtensions.Configure(httpContextAccessor);

            app.UseCheckUnsupportedBrowser();
            
            Meets.Properties.Resources.Culture = System.Globalization.CultureInfo.CurrentCulture;
            // Response Content-Language
            // https://developer.mozilla.org/ru/docs/Web/HTTP/Headers/Accept-Language
            // https://developer.mozilla.org/ru/docs/Web/HTTP/Headers/Content-Language
            // https://developer.mozilla.org/en-US/docs/Web/HTTP/Content_negotiation
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                ApplyCurrentCultureToResponseHeaders = true
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/error");
                app.UseHsts();
            }
            app.UseStatusCodePagesWithReExecute("/statuscode/{0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles(); 
            if (!env.IsDevelopment())
            {
                app.UseSpaStaticFiles();
            }
            app.UseRouting();
            app.UseCors("SpaCors");
            app.UseCustomExceptionHandler();
            app.UseJwt();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
            app.UseSpa(spa =>
            {
                spa.Options.SourcePath = "ClientApp";
                if (env.IsDevelopment())
                {
                    spa.UseReactDevelopmentServer(npmScript: "start");
                }
            });
        }
    }
}