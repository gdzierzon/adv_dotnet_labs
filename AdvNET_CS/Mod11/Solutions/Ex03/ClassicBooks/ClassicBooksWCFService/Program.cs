using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

namespace ClassicBooksWCFService
{
    // .NET Framework version: a WCF Service Application (BookService.svc) hosted by
    // IIS Express on port 55630. .NET 10 version: a CoreWCF service hosted by
    // ASP.NET Core (Kestrel) on the same port and the same address.
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.WebHost.UseUrls("http://localhost:55630");
            builder.Services.AddServiceModelServices();
            builder.Services.AddServiceModelMetadata();

            WebApplication app = builder.Build();

            app.UseServiceModel(serviceBuilder =>
            {
                serviceBuilder.AddService<BookService>();
                serviceBuilder.AddServiceEndpoint<BookService, IBookService>(
                    new BasicHttpBinding(), "/BookService.svc");
            });

            ServiceMetadataBehavior metadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
            metadata.HttpGetEnabled = true;

            app.Run();
        }
    }
}
