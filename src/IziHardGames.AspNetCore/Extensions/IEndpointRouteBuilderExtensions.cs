using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;

namespace IziHardGames.AspNetCore.Extensions
{
    public static class IEndpointRouteBuilderExtensions
    {
        public static void MapIziWebApi(this IEndpointRouteBuilder app)
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
            app.MapGet("/", () => Results.Redirect("scalar/v1"));
        }
    }
}
