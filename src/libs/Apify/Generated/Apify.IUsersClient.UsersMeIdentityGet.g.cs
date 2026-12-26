#nullable enable

namespace Apify
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// Get user identity<br/>
        /// Returns the ID of the user account that the provided authentication token acts for.<br/>
        /// For a token of an organization, it is the ID of the organization.<br/>
        /// Unlike [Get private user data](/api/v2/users-me-get), this endpoint also works<br/>
        /// with API tokens that have limited permissions.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Apify.UserIdentityResponse> UsersMeIdentityGetAsync(
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get user identity<br/>
        /// Returns the ID of the user account that the provided authentication token acts for.<br/>
        /// For a token of an organization, it is the ID of the organization.<br/>
        /// Unlike [Get private user data](/api/v2/users-me-get), this endpoint also works<br/>
        /// with API tokens that have limited permissions.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Apify.AutoSDKHttpResponse<global::Apify.UserIdentityResponse>> UsersMeIdentityGetAsResponseAsync(
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}