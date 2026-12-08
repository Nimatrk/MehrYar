using System.ComponentModel.DataAnnotations;
namespace MehrYar.Api.Modules.Organization.Endpoints;

internal static class InputValidation
{
    internal static string? Clean(string? value, bool digits = false)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (!digits) return value;
        return string.Concat(value.Select(c => c switch
        {
            >= '\u06F0' and <= '\u06F9' => (char)('0' + c - '\u06F0'),
            >= '\u0660' and <= '\u0669' => (char)('0' + c - '\u0660'),
            _ => c
        }));
    }

    internal static void Text(Dictionary<string, string[]> errors, string name, string? value, bool required, int max)
    {
        if (required && value is null) errors[name] = ["این فیلد الزامی است."];
        else if (value is not null && value.Length > max) errors[name] = [$"حداکثر {max} نویسه مجاز است."];
    }

    internal static void Number(Dictionary<string, string[]> errors, string name, int? value, int min, int max)
    {
        if (value is null || value < min || value > max) errors[name] = [$"عدد باید بین {min} و {max} باشد."];
    }

    internal static bool IsPostalCode(string value) => value.Length == 10 && value.All(c => c is >= '0' and <= '9');
    internal static bool IsEmail(string value) => new EmailAddressAttribute().IsValid(value);
    internal static bool IsWebsite(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) && !string.IsNullOrWhiteSpace(uri.Host);
}
