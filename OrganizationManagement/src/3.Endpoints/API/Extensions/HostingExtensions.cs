using Microsoft.EntityFrameworkCore;
using Padin.EndPoints.Web.Extentions;
using Padin.EndPoints.Web.Extentions.DependencyInjection;
using Padin.Extensions.DynamicSettings.Abstractions.Options;
using Padin.Extensions.DynamicSettings.AspNetCore.EndpointMapping;
using Padin.Extensions.DynamicSettings.DependencyInjection;
using Padin.Extensions.DynamicSettings.EFCore.DependencyInjection;
using Padin.Extensions.ObjectMappers.AutoMapper.Extensions.DependencyInjection;
using Padin.Infra.Data.Sql.Commands.Extensions;
using Padin.Infra.Data.Sql.Commands.Interceptors;
using OrganizationManagement.Infra.Data.Sql.Commands.Common;
using OrganizationManagement.Infra.Data.Sql.Queries.Common;

namespace OrganizationManagement.Endpoints.API.Extensions;

public sealed class HostingExtensions : IPadinHostingExtensions
{
    public void ConfigureServices(WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;

        builder.Services.AddPadinApiCore("OrganizationManagement");

        builder.Services.AddDbContext<OrganizationManagementCommandDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("OrganizationManagement_CommandDb_ConnectionString"))
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(new SetPersianYeKeInterceptor(), new AddAuditDataInterceptor()));

        builder.Services.AddDbContext<OrganizationManagementQueryDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("OrganizationManagement_QueryDb_ConnectionString"))
                .UseSnakeCaseNamingConvention());

        builder.Services.AddPadinAutoMapperProfiles(options =>
        {
            options.AssmblyNamesForLoadProfiles = "OrganizationManagement";
        });

        builder.Services.AddPadinJsonSeeds<OrganizationManagementCommandDbContext>(
            builder.Environment,
            "OrganizationManagement",
            typeof(OrganizationManagementCommandDbContext).Assembly);

        builder.Services.AddPadinDynamicSettings(options =>
        {
            options.ModuleName = "OrganizationManagement";
            options.UseMemoryCache = true;
            options.CacheDuration = TimeSpan.FromMinutes(5);
        });

        builder.Services.AddPadinDynamicSettingsEfCoreModuleStore<OrganizationManagementCommandDbContext>();
        builder.Services.AddPadinDynamicSettingsNullSharedStore();
    }

    public void ConfigurePipeline(WebApplication app)
    {
        app.MapPadinModuleDynamicSettingsApi(new PadinModuleDynamicSettingsApiOptions
        {
            ModuleName = "OrganizationManagement",
            RoutePrefix = "api/OrganizationManagement/dynamic-settings"
        });
    }
}
