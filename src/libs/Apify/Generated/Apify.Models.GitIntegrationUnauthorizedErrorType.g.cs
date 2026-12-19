
#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public enum GitIntegrationUnauthorizedErrorType
    {
        /// <summary>
        ///
        /// </summary>
        InvalidGitAuthToken,
        /// <summary>
        ///
        /// </summary>
        TokenNotProvided,
        /// <summary>
        ///
        /// </summary>
        UserOrTokenNotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GitIntegrationUnauthorizedErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GitIntegrationUnauthorizedErrorType value)
        {
            return value switch
            {
                GitIntegrationUnauthorizedErrorType.InvalidGitAuthToken => "invalid-git-auth-token",
                GitIntegrationUnauthorizedErrorType.TokenNotProvided => "token-not-provided",
                GitIntegrationUnauthorizedErrorType.UserOrTokenNotFound => "user-or-token-not-found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GitIntegrationUnauthorizedErrorType? ToEnum(string value)
        {
            return value switch
            {
                "invalid-git-auth-token" => GitIntegrationUnauthorizedErrorType.InvalidGitAuthToken,
                "token-not-provided" => GitIntegrationUnauthorizedErrorType.TokenNotProvided,
                "user-or-token-not-found" => GitIntegrationUnauthorizedErrorType.UserOrTokenNotFound,
                _ => null,
            };
        }
    }
}