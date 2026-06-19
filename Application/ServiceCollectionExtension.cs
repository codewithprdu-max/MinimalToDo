
using Microsoft.Extensions.DependencyInjection;


namespace Application
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection withApplicationService(this IServiceCollection services)
        {
            return services;
        }
    }
}
