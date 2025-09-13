namespace ADOTTA.Backend.Shared.Extensions;

public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value)
    {
        return string.IsNullOrEmpty(value);
    }

    public static bool IsNullOrWhiteSpace(this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static string ToCamelCase(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        if (value.Length == 1)
            return value.ToLowerInvariant();

        return char.ToLowerInvariant(value[0]) + value[1..];
    }

    public static string ToPascalCase(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        if (value.Length == 1)
            return value.ToUpperInvariant();

        return char.ToUpperInvariant(value[0]) + value[1..];
    }

    public static string Truncate(this string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        return value[..maxLength];
    }

    public static string RemoveSpecialCharacters(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return new string(value.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
    }

    public static string GenerateSlug(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value
            .ToLowerInvariant()
            .Replace(" ", "-")
            .RemoveSpecialCharacters()
            .Replace("--", "-")
            .Trim('-');
    }

    public static bool IsValidEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public static string MaskEmail(this string email)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            return email;

        var parts = email.Split('@');
        if (parts[0].Length <= 2)
            return email;

        var masked = parts[0][..2] + new string('*', parts[0].Length - 2);
        return $"{masked}@{parts[1]}";
    }

    public static string MaskPhone(this string phone)
    {
        if (string.IsNullOrEmpty(phone) || phone.Length < 4)
            return phone;

        var start = phone[..2];
        var end = phone[^2..];
        var middle = new string('*', phone.Length - 4);
        return $"{start}{middle}{end}";
    }
}
