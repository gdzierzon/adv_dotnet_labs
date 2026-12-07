using System;
using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ProductSelectorHost
{
    class Program
    {
        static void Main(string[] args)
        {
            // .NET Framework version: ServiceHost host = new ServiceHost(typeof(ProductSelector),
            //                             new Uri[] { new Uri("http://localhost:9876") });
            // .NET 10 version: the service is hosted by ASP.NET Core (Kestrel) using CoreWCF.
            // Kestrel needs no administrator rights or URL reservation for localhost.
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.WebHost.UseUrls("http://localhost:9876");
            builder.Logging.SetMinimumLevel(LogLevel.Warning);

            builder.Services.AddServiceModelServices();   // CoreWCF itself
            builder.Services.AddServiceModelMetadata();   // WSDL support

            WebApplication host = builder.Build();

            // Same ABCs as before: address "ProductService", BasicHttpBinding, IProductSelector contract
            host.UseServiceModel(serviceBuilder =>
            {
                serviceBuilder.AddService<ProductSelector>();
                serviceBuilder.AddServiceEndpoint<ProductSelector, IProductSelector>(
                    new BasicHttpBinding(), "/ProductService");
            });

            // Expose the metadata (WSDL) - same ServiceMetadataBehavior as before,
            // but it is obtained from the host's services instead of being added.
            ServiceMetadataBehavior met = host.Services.GetRequiredService<ServiceMetadataBehavior>();
            met.HttpGetEnabled = true;

            host.Start();

            Console.WriteLine("Press any key to terminate service host...");
            Console.ReadKey();

            host.StopAsync().Wait();
        }
    }
}
