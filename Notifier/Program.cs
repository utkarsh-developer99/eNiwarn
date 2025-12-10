using eNiwarn.Domain.Entities.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notifier.Configuration;

static class Program
{
    public static IConfigurationRoot Configuration { get; private set; }

    static async Task Main(string[] args)
    {
        using IHost host = CreateHostBuilder(args).Build();

        await host.RunAsync();
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
      Host.CreateDefaultBuilder(args)
       .ConfigureAppConfiguration((hostingContext, configuration) =>
       {
           configuration.Sources.Clear();
           var PathD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
           configuration.AddJsonFile(PathD, optional: false, reloadOnChange: true);
           

           IConfigurationRoot configurationRoot = configuration.Build();

           Configuration = configurationRoot;
       }).ConfigureServices((services) =>
       {
           services.Configure<EmailSettings>(Configuration.GetSection("EmailApiSettings"));
           services.RegisterServices();
          

       });
}