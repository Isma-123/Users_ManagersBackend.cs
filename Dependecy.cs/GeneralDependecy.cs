
using ECommerceBackend.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace e_CommerceBackend.cs.Dependecy.cs
{
    public static class GeneralDependecy 
    {
        public static IServiceCollection AddDependency<TContext>(this IServiceCollection services,
            IConfiguration configuration) where TContext : DbContext
        {
             
            services.AddDbContext<TContext>(options =>
            {
                options.UseSqlServer
                (configuration.GetConnectionString("ConnectionDataBase")!);
            });
           
            // llamo mi dependecias del token 
            JwtDependecyReferences.AddDependecyJwtToken(services, configuration); 
            return services;
        }
        public static IApplicationBuilder AppServicesRegister(this IApplicationBuilder app)
        { 

            app.UseDeveloperExceptionPage();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseMiddleware<MiddlewareApiGateway>(); 
            return app; 

        }
    }
}
