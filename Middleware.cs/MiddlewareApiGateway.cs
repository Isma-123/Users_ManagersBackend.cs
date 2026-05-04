using Microsoft.AspNetCore.Http;

namespace ECommerceBackend.Middleware
{
    public class MiddlewareApiGateway
    {
        private readonly RequestDelegate _next;

        public MiddlewareApiGateway(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var header = context.Request.Headers["x-ApiGateway"].ToString(); 

            if(string.IsNullOrEmpty(header))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("usuario has not been found it!");
                return;
            }


            await _next(context);
        }
    }
}