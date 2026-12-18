using System.Security.Cryptography;
using System.Text;

namespace JobHuntApi.Security
{
    public class ApiKeyFilter(IConfiguration config) : IEndpointFilter
    {
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var expected = config["JobHuntApi:ApiKey"]!;
            var provided = context.HttpContext.Request.Headers["X-Api-Key"].ToString();

            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(provided), Encoding.UTF8.GetBytes(expected)))
                return Results.Unauthorized();

            return await next(context);

        }
    }
}
