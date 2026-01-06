using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(Meets.Areas.Identity.IdentityHostingStartup))]
namespace Meets.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}