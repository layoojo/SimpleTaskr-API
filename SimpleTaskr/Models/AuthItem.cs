using System.ComponentModel.DataAnnotations;

namespace SimpleTaskr.Models
{
    public sealed record RegisterRequest
    {
        [Required, StringLength(64, MinimumLength = 1), RegularExpression("^[a-zA-Z0-9._-]+$")]
        public required string? Name { get; init; }

        [Required, StringLength(64, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9._-]+$")]
        public required string Username { get; init; }

        [Required, StringLength(128, MinimumLength = 12)]
        public required string Password { get; init; }
    }

    /// <summary>Credentials used to authenticate an account.</summary>
    public sealed record LoginRequest
    {
        [Required, StringLength(64, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9._-]+$")]
        public required string Username { get; init; }

        [Required, StringLength(128)]
        public required string Password { get; init; }
    }

    /// <summary>A bearer token issued to an authenticated user.</summary>
    public sealed record AuthTokenResponse(
        int UserId,
        string Username,
        string AccessToken,
        string TokenType,
        DateTimeOffset ExpiresAtUtc);
}

