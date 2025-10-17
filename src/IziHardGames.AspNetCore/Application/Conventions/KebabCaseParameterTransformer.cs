using Microsoft.AspNetCore.Routing;
using System.Text.RegularExpressions;

namespace IziHardGames.AspNetCore.Application.Conventions;

public class KebabCaseParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
    {
        if (value == null) return null;

        // Convert PascalCase or camelCase to kebab-case
        string s = value.ToString()!;
        return Regex.Replace(s, "([a-z])([A-Z])", "$1-$2").ToLower();
    }
}
