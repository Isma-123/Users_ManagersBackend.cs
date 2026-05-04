using System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.InteropServices;
using System.Text;
namespace e_CommerceBackend.cs.Dependecy.cs
{
    public static class JwtDependecyReferences 
    {
        public static IServiceCollection AddDependecyJwtToken(this IServiceCollection services,
            IConfiguration configuration)
        {
            // configurar validacion del token y token 
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer("Bearer", options =>
                {
                    // validaciones secret key validaciones del token 
                    var key = Encoding.UTF8.GetBytes(configuration.GetValue<string>("Jwt:Key")!);
                    var issuer = configuration.GetValue<string>("Jwt:Issuer");
                    var audience = configuration.GetValue<string>("Jwt:audience")!;


                    options.RequireHttpsMetadata = true;
                    options.SaveToken = true;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,

                        ValidIssuer = issuer, 
                        ValidAudience = audience,
                        IssuerSigningKey = new SymmetricSecurityKey(key)    
                        
                    };

                    // caputar la cookie 
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            context.Token = context.HttpContext.Request.Cookies["Authenticacion-Cookies"];
                            return Task.CompletedTask; 
                        }
                    };
                });

            return services; 

        }
    }
}
