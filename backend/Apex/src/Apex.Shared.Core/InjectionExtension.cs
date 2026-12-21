using Apex.Shared.Core.Exceptions.Extensions;
using Apex.Shared.Core.Extensions;
using Apex.Shared.Core.Services;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using System.Text.Json;
using System.Text.Json.Serialization;
using static Apex.Shared.Core.Helpers.SerializationHelper;

namespace Apex.Shared.Core.Shared;

public static class InjectionExtension
{
    public static void AddSharedDependencies(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblies(AssemblyExtension.GetSolutionAssemblies());

        services.AddTransient<IDateTime, Services.DateTime>();
    }

    public static void AddSharedControllers(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ExceptionHandlerAttribute>();
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        })
        .AddJsonOptions(options =>
        {
            JsonSerializerOptions serializer = options.JsonSerializerOptions;

            serializer.Converters.Add(new JsonStringEnumConverter());
            serializer.Converters.Add(new UtcDateTimeConverter());
            serializer.Converters.Add(new UtcDateTimeOffsetConverter());
            serializer.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            serializer.DictionaryKeyPolicy = null;
            serializer.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            serializer.WriteIndented = true;
        });
    }

    public static void AddSharedCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(
                builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
        });
    }

    public static void AddSharedSwagger(this IServiceCollection services, string title, string description)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = title,
                Version = "v1",
                Description = description,
                Contact = new OpenApiContact
                {
                    Name = "Andrey"
                },
            });

            options.CustomSchemaIds(type => type.ToString());
            options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

            options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });



            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("bearer", document)] = []
                });

        });
    }

    public static void UseSharedCors(this WebApplication app)
    {
        app.UseCors();
    }

    public static void UseSharedSwagger(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
}
