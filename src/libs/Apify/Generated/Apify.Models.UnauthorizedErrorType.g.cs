
#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public enum UnauthorizedErrorType
    {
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
    public static class UnauthorizedErrorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UnauthorizedErrorType value)
        {
            return value switch
            {
                UnauthorizedErrorType.TokenNotProvided => "token-not-provided",
                UnauthorizedErrorType.UserOrTokenNotFound => "user-or-token-not-found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UnauthorizedErrorType? ToEnum(string value)
        {
            return value switch
            {
                "token-not-provided" => UnauthorizedErrorType.TokenNotProvided,
                "user-or-token-not-found" => UnauthorizedErrorType.UserOrTokenNotFound,
                _ => null,
            };
        }
    }
}