using Example.AWS.S3.Bucket;
using Example.Domain.Core.Interfaces.Services.Aws;
using Example.Domain.Entities.AWS;
using Microsoft.Extensions.DependencyInjection;

namespace Example.API.Extensions
{
    public static class CredentialsExtensions
    {
        public static IServiceCollection AddCredentialsAws(this IServiceCollection services)
        {
            return services.AddSingleton<IBuckets3AWS, Bucket>();
        }

        public static IServiceCollection AddCredentialsAws(this IServiceCollection services, Settings settings)
        {
            return services.AddSingleton<IBuckets3AWS, Bucket>(serviceProvider =>
            {
                return new Bucket(settings);
            });
        }
    }
}
