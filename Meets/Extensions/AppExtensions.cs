using AutoMapper;
using Meets.Data;
using Meets.Middlewares;
using Meets.Models;
using Meets.Models.Automapper;
using Meets.Services;
using Meets.Settings;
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
            //services.Configure<FormOptions>(options =>
            //{
            //    options.MultipartBodyLengthLimit = int.MaxValue; //268435456
            //});

            //services.Configure<IISServerOptions>(options =>
            //{
            //    options.AllowSynchronousIO = true;
            //    options.MaxRequestBodySize = int.MaxValue;
            //});

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                        .UseLazyLoadingProxies());

            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddDefaultUI();

            builder.Services.Configure<IdentityOptions>(options =>
            {
                // Default Password settings.
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;
            });

            builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("JwtConfiguration"));

            builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
            {
                // ��������� �������� ����������� ������ ModelValidationError � ExceptionHandlerMiddleware
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddScoped<Services.TokenManager>();

            builder.Services.AddScoped<NotificationService>();

            //services.AddScoped<IUserService, UserService>();

            //services.AddScoped<IJwtUtils, JwtUtils>();

            //services.AddIdentityServer()
            //    .AddApiAuthorization<ApplicationUser, ApplicationDbContext>();

            //services.AddAuthentication()
            //    .AddIdentityServerJwt();


            builder.Services.AddSession();


            // Auto Mapper Configurations
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            builder.Services.AddSingleton(mapper);

            builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();



            builder.Services.AddMvc(option => option.EnableEndpointRouting = false)
                .AddJsonOptions(opt => opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
            // .AddJsonOptions(x => x.JsonSerializerOptions.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore); ;

            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters()
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtConfiguration:AccessTokenSecret"])),
                        ValidIssuer = builder.Configuration["JwtConfiguration:Issuer"],
                        ValidAudience = builder.Configuration["JwtConfiguration:Audience"],
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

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

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages()
                .AddRazorRuntimeCompilation();

            // ��������� ������
            builder.Services.AddHttpContextAccessor();

            // ��������� ������ � �������
            // https://docs.microsoft.com/ru-ru/aspnet/core/fundamentals/app-state?view=aspnetcore-5.0
            builder.Services.AddDistributedMemoryCache();
            //services.AddSession();
            //services.AddSession(options =>
            //{
            //    options.IdleTimeout = TimeSpan.FromSeconds(10);
            //    options.Cookie.HttpOnly = true;
            //    options.Cookie.IsEssential = true;
            //});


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
            // ������ ��������� ���������� Response ��������� Content-Language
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
                app.UseDeveloperExceptionPage();
                //app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

            app.UseCustomExceptionHandler();

            app.UseMiddleware<JwtMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllerRoute(
            //        name: "default",
            //        pattern: "{controller=Home}/{action=Index}/{id?}");
            //    endpoints.MapRazorPages();
            //});

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                   name: "area",
                   template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                //routes.MapRoute(
                //   name: "main",
                //   template: "{controller}/{action}/{id?}");

                //routes.MapRoute(
                //    name: "default",
                //    template: "{controller=Event}/{action=Search}/{id?}");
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