namespace SimpleTaskr.Models;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "SimpleTaskr";
    public string Audience { get; set; } = "SimpleTaskr";
    public string SigningKey { get; set; } = string.Empty;
}
