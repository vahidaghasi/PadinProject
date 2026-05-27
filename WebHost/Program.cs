using Padin.Extensions.DependencyInjection;
using Padin.Utilities.SerilogRegistration.Extensions;
using WebHost.Extensions;

SerilogExtensions.RunWithSerilogExceptionHandling(() =>
{
    var builder = WebApplication.CreateBuilder(args);
    var app = builder.AddPadinSerilog(options =>
    {
        options.ApplicationName = builder.Configuration.GetValue<string>("ApplicationName");
        options.ServiceId = builder.Configuration.GetValue<string>("ServiceId");
        options.ServiceName = builder.Configuration.GetValue<string>("ServiceName");
        options.ServiceVersion = builder.Configuration.GetValue<string>("ServiceVersion");
    }).ConfigureServices().ConfigurePipeline();

    try
    {
        app.Run();
    }
    catch (Exception exception)
    {
        Console.WriteLine(exception);
        throw;
    }
});
