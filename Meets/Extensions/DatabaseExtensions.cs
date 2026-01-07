using AutoMapper;
using Meets.Data;
using Meets.Models;
using Meets.Models.Automapper;
using Meets.Services;
using Meets.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using System.Text.Json.Serialization;

namespace Meets.Extensions
{
    public static class DatabaseExtensions
    {       
        public static void SeedDatabase(this WebApplication app)
        {
            using var serviceScope = app.Services.CreateScope();
            var mainContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            mainContext.Database.Migrate();
        }

        private static DatabaseFacade ThrowIfUnavailable(this DbContext context) => context.Database.CanConnect()
            ? context.Database
            : throw new InvalidOperationException(context.Database.GetConnectionString());
    }
}