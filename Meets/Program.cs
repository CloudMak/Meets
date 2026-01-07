using Meets.Extensions;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
builder.AddAppServices();

var app = builder.Build();
app.AddApp();
app.SeedDatabase();
app.Run();
