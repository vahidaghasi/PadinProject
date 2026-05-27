using System.Reflection;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Padin.EndPoints.Web.Extentions;
using Padin.EndPoints.Web.Extentions.DependencyInjection;
using Padin.EndPoints.Web.Extentions.ModelBinding;
using Padin.Extensions.DependencyInjection;
using Padin.Extensions.ObjectMappers.AutoMapper.Extensions.DependencyInjection;

namespace WebHost.Extensions;

public static class HostingExtensions
{
    private static readonly Lazy<IReadOnlyList<Type>> ModuleHostingExtensionTypes = new(
        DiscoverModuleHostingExtensionTypes,
        LazyThreadSafetyMode.ExecutionAndPublication);

    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;

        builder.Services.AddControllers();

        // Module services are discovered dynamically from referenced endpoint assemblies.
        builder.RegisterModulesServices();

        builder.Services.AddPadinWebUserInfoService(configuration, "WebUserInfo", true);
        builder.Services.AddPadinParrotTranslator(configuration, "ParrotTranslator");
        builder.Services.AddNonValidatingValidator();
        builder.Services.AddPadinMicrosoftSerializer();
        builder.Services.AddPadinAutoMapperProfiles(configuration, "AutoMapper");
        builder.Services.AddPadinInMemoryCaching();

        builder.Services.AddPadinPollingPublisherDalSql(configuration, "PollingPublisherSqlStore");
        builder.Services.AddPadinMessageInboxDalSql(configuration, "MessageInboxSqlStore");

        // OpenAPI/Swagger is registered once in WebHost as a centralized, module-aware tool.
        builder.Services.AddPadinOpenApi(configuration);

        builder.Services.AddPadinAuthentication(builder.Configuration);

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UsePadinApiExceptionHandler();

        // OpenAPI/Swagger pipeline is controlled by configuration, not hard-coded environment checks.
        app.UsePadinOpenApi();

        app.UseStatusCodePages();

        app.UseCors(delegate (CorsPolicyBuilder builder)
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyHeader();
            builder.AllowAnyMethod();
        });

        app.UseHttpsRedirection();

        // app.UseAuthentication();
        // app.UseAuthorization();

        // Call this just before app.MapControllers();
        app.ConfigureModulesPipeline();
        app.MapControllers();

        return app;
    }

    public static void RegisterModulesServices(this WebApplicationBuilder builder)
    {
        foreach (var module in CreateModuleHostingExtensions())
        {
            module.ConfigureServices(builder);
        }
    }

    public static void ConfigureModulesPipeline(this WebApplication app)
    {
        foreach (var module in CreateModuleHostingExtensions())
        {
            module.ConfigurePipeline(app);
        }
    }

    private static IReadOnlyList<IPadinHostingExtensions> CreateModuleHostingExtensions()
    {
        return ModuleHostingExtensionTypes.Value
            .Select(type => (IPadinHostingExtensions)Activator.CreateInstance(type)!)
            .ToArray();
    }

    private static IReadOnlyList<Type> DiscoverModuleHostingExtensionTypes()
    {
        LoadEntryAssemblyReferences();

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => !assembly.IsDynamic)
            .SelectMany(GetLoadableTypes)
            .Where(type =>
                typeof(IPadinHostingExtensions).IsAssignableFrom(type) &&
                !type.IsInterface &&
                !type.IsAbstract &&
                type.GetConstructor(Type.EmptyTypes) is not null)
            .Distinct()
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToArray();
    }

    private static void LoadEntryAssemblyReferences()
    {
        var entryAssembly = Assembly.GetEntryAssembly();
        if (entryAssembly is null)
        {
            return;
        }

        foreach (var reference in entryAssembly.GetReferencedAssemblies())
        {
            if (reference.Name is null || IsAssemblyAlreadyLoaded(reference.Name))
            {
                continue;
            }

            try
            {
                Assembly.Load(reference);
            }
            catch
            {
                // Optional/runtime assemblies may not be loadable in every environment.
                // Module discovery is based on successfully loaded assemblies only.
            }
        }
    }

    private static bool IsAssemblyAlreadyLoaded(string assemblyName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Any(assembly => string.Equals(assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase));
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(type => type is not null)!;
        }
    }
}
