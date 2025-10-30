using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EbadApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => 
            cfg.RegisterServicesFromAssemblies(
                typeof(ApplicationAssemblyMarker).Assembly 
            ));
        
        return services;
    }
}