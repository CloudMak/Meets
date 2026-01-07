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
    public static class JwtExtensions
    {
        public static void AddJwtServices(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;
            });
            builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("JwtConfiguration"));
            builder.Services.AddScoped<Services.TokenManager>();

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
        }
        
        
        public static void UseJwt(this WebApplication app)
        {
            app.UseMiddleware<JwtMiddleware>();
        }
    }
}