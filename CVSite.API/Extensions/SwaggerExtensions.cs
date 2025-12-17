using Microsoft.OpenApi.Models;

namespace CVSite.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo 
                { 
                    Title = "CVSite API", 
                    Version = "v1",
                    Description = "API for CV Site with GitHub integration"
                });
            });

            return services;
        }
    }
}
