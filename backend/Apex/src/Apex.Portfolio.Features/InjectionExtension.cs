using Apex.Portfolio.Factories;
using Apex.Portfolio.Features.Modules.Bonds.Issuance;
using Apex.Portfolio.Features.Modules.Bonds.Operations;
using Apex.Portfolio.Features.Modules.Issuers;
using Apex.Portfolio.Features.Modules.Metadata;
using Apex.Shared.Core.Services;
using Apex.Shared.Core.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BondsIssuance = Apex.Portfolio.Features.Modules.Bonds.Issuance;
using BondsOperations = Apex.Portfolio.Features.Modules.Bonds.Operations;
using BondsCoupons = Apex.Portfolio.Features.Modules.Bonds.Coupons;
using IssuersDetails = Apex.Portfolio.Features.Modules.Issuers;
using MetadataDetails = Apex.Portfolio.Features.Modules.Metadata;
using Apex.Portfolio.Features.Modules.Bonds.Coupons;

namespace Apex.Portfolio.Features;

public static class InjectionExtension
{
    public static void AddFeaturesDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidationRunner, ValidationRunner>();

        services.AddSharedDependencies();

        RegisterMappers(services);
        RegisterBonds(services);
        RegisterMetadata(services);
        RegisterIssuers(services);
    }

    private static void RegisterMappers(IServiceCollection services)
    {
        services.AddSingleton<IMapperFactory>(sp =>
        {
            var factory = new MapperFactory();

            factory.RegisterMapper(() => new BondMapper());
            factory.RegisterMapper(() => new BondCreateMapper());
            factory.RegisterMapper(() => new BondUpdateMapper());
            factory.RegisterMapper(() => new BondListViewMapper());
            factory.RegisterMapper(() => new BondOperationMapper());
            factory.RegisterMapper(() => new BondOperationCreateMapper());
            factory.RegisterMapper(() => new BondOperationUpdateMapper());
            factory.RegisterMapper(() => new BondOperationListMapper());
            factory.RegisterMapper(() => new BondCouponListMapper());
            factory.RegisterMapper(() => new MetadataMapper());
            factory.RegisterMapper(() => new MetadataCreateMapper());
            factory.RegisterMapper(() => new MetadataUpdateMapper());
            factory.RegisterMapper(() => new MetadataListMapper());
            factory.RegisterMapper(() => new IssuerMapper());
            factory.RegisterMapper(() => new IssuerCreateMapper());
            factory.RegisterMapper(() => new IssuerUpdateMapper());
            factory.RegisterMapper(() => new IssuerListMapper());

            return factory;
        });
    }

    private static void RegisterBonds(IServiceCollection services)
    {
        services.AddScoped<BondsIssuance.GetHandler>();
        services.AddScoped<BondsIssuance.CreateHandler>();
        services.AddScoped<BondsIssuance.UpdateHandler>();
        services.AddScoped<BondsIssuance.DeleteHandler>();
        services.AddScoped<BondsIssuance.GetListHandler>();

        services.AddScoped<BondsOperations.GetHandler>();
        services.AddScoped<BondsOperations.CreateHandler>();
        services.AddScoped<BondsOperations.UpdateHandler>();
        services.AddScoped<BondsOperations.DeleteHandler>();
        services.AddScoped<BondsOperations.GetListHandler>();

        services.AddScoped<BondsCoupons.GetListHandler>();
        services.AddScoped<BondsCoupons.ImportHandler>();
    }

    private static void RegisterMetadata(IServiceCollection services)
    {
        services.AddScoped<MetadataDetails.GetHandler>();
        services.AddScoped<MetadataDetails.CreateHandler>();
        services.AddScoped<MetadataDetails.UpdateHandler>();
        services.AddScoped<MetadataDetails.DeleteHandler>();
        services.AddScoped<MetadataDetails.GetListHandler>();
        services.AddScoped<MetadataDetails.ReorderHandler>();
    }

    private static void RegisterIssuers(IServiceCollection services)
    {
        services.AddScoped<IssuersDetails.GetHandler>();
        services.AddScoped<IssuersDetails.CreateHandler>();
        services.AddScoped<IssuersDetails.UpdateHandler>();
        services.AddScoped<IssuersDetails.DeleteHandler>();
        services.AddScoped<IssuersDetails.GetListHandler>();
    }
}
