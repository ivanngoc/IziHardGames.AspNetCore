using System.Text.Json;
using IziHardGames.AspNetCore.Application.Conventions;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.DependencyInjection;

namespace IziHardGames.AspNetCore.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static IMvcBuilder AddControllersWithIziSpecifics(this IServiceCollection config,
                                                                 Action<JsonSerializerOptions>? configureOptions = null)
        {
            return config.AddControllers(options =>
            {
                options.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseParameterTransformer()));
            }).AddJsonOptions(x =>
            {
                x.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                if (configureOptions is not null) configureOptions(x.JsonSerializerOptions);
            });
        }
    }
}
