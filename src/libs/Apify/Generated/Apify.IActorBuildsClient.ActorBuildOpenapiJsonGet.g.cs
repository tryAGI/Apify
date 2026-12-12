#nullable enable

namespace Apify
{
    public partial interface IActorBuildsClient
    {
        /// <summary>
        /// Get OpenAPI definition of Actor build<br/>
        /// Get the OpenAPI definition for Actor builds. Two similar endpoints are available:<br/>
        /// - [Get OpenAPI definition of Actor build](/api/v2/actor-openapi-json-get) (`/v2/actors/{actorId}/builds/{buildId}/openapi.json`): Requires both `actorId` and `buildId`. Use `default` as the `buildId` to get the OpenAPI schema for the default Actor build.<br/>
        /// - [Get OpenAPI definition of Actor build](/api/v2/actor-build-openapi-json-get) (`/v2/actor-builds/{buildId}/openapi.json`): Requires only `buildId`.<br/>
        /// Get the OpenAPI definition for a specific Actor build.<br/>
        /// This endpoint doesn't require the authentication token if the Actor is public or if the build's owner has<br/>
        /// [general resource access](https://docs.apify.com/account/collaboration/general-resource-access) set to<br/>
        /// **Anyone with ID can read**. Otherwise, the token must have access to the build.<br/>
        /// :::note<br/>
        /// You can also use the [Get OpenAPI definition of Actor build](/api/v2/actor-openapi-json-get) endpoint (`/v2/actors/{actorId}/builds/{buildId}/openapi.json`) to get the OpenAPI definition for a build.<br/>
        /// :::
        /// </summary>
        /// <param name="buildId">
        /// Example: soSkq9ekdmfOslopH
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ActorBuildOpenapiJsonGetAsync(
            string buildId,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get OpenAPI definition of Actor build<br/>
        /// Get the OpenAPI definition for Actor builds. Two similar endpoints are available:<br/>
        /// - [Get OpenAPI definition of Actor build](/api/v2/actor-openapi-json-get) (`/v2/actors/{actorId}/builds/{buildId}/openapi.json`): Requires both `actorId` and `buildId`. Use `default` as the `buildId` to get the OpenAPI schema for the default Actor build.<br/>
        /// - [Get OpenAPI definition of Actor build](/api/v2/actor-build-openapi-json-get) (`/v2/actor-builds/{buildId}/openapi.json`): Requires only `buildId`.<br/>
        /// Get the OpenAPI definition for a specific Actor build.<br/>
        /// This endpoint doesn't require the authentication token if the Actor is public or if the build's owner has<br/>
        /// [general resource access](https://docs.apify.com/account/collaboration/general-resource-access) set to<br/>
        /// **Anyone with ID can read**. Otherwise, the token must have access to the build.<br/>
        /// :::note<br/>
        /// You can also use the [Get OpenAPI definition of Actor build](/api/v2/actor-openapi-json-get) endpoint (`/v2/actors/{actorId}/builds/{buildId}/openapi.json`) to get the OpenAPI definition for a build.<br/>
        /// :::
        /// </summary>
        /// <param name="buildId">
        /// Example: soSkq9ekdmfOslopH
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Apify.AutoSDKHttpResponse<string>> ActorBuildOpenapiJsonGetAsResponseAsync(
            string buildId,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}