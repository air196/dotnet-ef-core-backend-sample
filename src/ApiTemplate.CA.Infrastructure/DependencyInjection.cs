using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using ApiTemplate.CA.Infrastructure.Configuration;

namespace ApiTemplate.CA.Infrastructure;

public static class DependencyInjection
{
    private const string PolicyName = "CorsPolicy";
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var corsSettings = configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? null;

        if (corsSettings is not null)
        {
            services.AddCors(opt => opt.AddPolicy(PolicyName, policy =>
            {
                if (corsSettings.AnyOrigins)
                    policy.AllowAnyOrigin();
                else
                    policy.WithOrigins(corsSettings.Origins);
                
                if (corsSettings.AnyHeaders)
                    policy.AllowAnyHeader();
                else
                    policy.WithHeaders(corsSettings.Headers);
                
                if (corsSettings.AnyMethods)
                    policy.AllowAnyMethod();
                else
                    policy.WithMethods(corsSettings.Methods);

                if (corsSettings.AllowCredentials)
                    policy.AllowCredentials();
                else
                    policy.DisallowCredentials();
            }));
        }

        return services;
    }

    public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app)
    {
        return app.UseCors(PolicyName);
    }
}