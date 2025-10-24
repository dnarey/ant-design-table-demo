using AntDemo.Core.ServiceContracts;
using AntDemo.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AntDemo.Core
{
    public static class DependencyInjectioncs
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddScoped<IAttachmentsService, AttachmentsService>();
            return services;
        }
    }
}
