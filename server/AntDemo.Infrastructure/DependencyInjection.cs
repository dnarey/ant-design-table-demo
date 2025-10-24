using AntDemo.Core.RepositoryContracts;
using AntDemo.Infrastructure.DbContext;
using AntDemo.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace AntDemo.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<DapperDbContext>();
            services.AddScoped<IAttachmentsRepository, AttachmentsRepository>();
            return services;
        }
    }
}
