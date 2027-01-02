#nullable enable

namespace Apify
{
    public partial interface ILastActorRunSDefaultKeyValueStoreClient
    {
        /// <summary>
        /// Get record from the default key-value store of an Actor's last run<br/>
        /// Gets a value stored under a specific key in the default key-value store of the last Actor run.<br/>
        /// This endpoint is a shortcut for getting the last run's `defaultKeyValueStoreId` and then using the<br/>
        /// [Get key-value store record](/api/v2/key-value-store-record-get) endpoint.
        /// </summary>
        /// <param name="actorId">
        /// Example: compass~google-maps-extractor
        /// </param>
        /// <param name="status">
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="origin"></param>
        /// <param name="recordKey">
        /// Example: someKey
        /// </param>
        /// <param name="signature">
        /// Example: 2wTI46Bg8qWQrV7tavlPI
        /// </param>
        /// <param name="attachment">
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ActorRunsLastKeyValueStoreRecordGetAsBytesAsync(
            string actorId,
            string recordKey,
            string? status = default,
            global::Apify.RunOrigin? origin = default,
            string? signature = default,
            bool? attachment = default,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get record from the default key-value store of an Actor's last run<br/>
        /// Gets a value stored under a specific key in the default key-value store of the last Actor run.<br/>
        /// This endpoint is a shortcut for getting the last run's `defaultKeyValueStoreId` and then using the<br/>
        /// [Get key-value store record](/api/v2/key-value-store-record-get) endpoint.
        /// </summary>
        /// <param name="actorId">
        /// Example: compass~google-maps-extractor
        /// </param>
        /// <param name="status">
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="origin"></param>
        /// <param name="recordKey">
        /// Example: someKey
        /// </param>
        /// <param name="signature">
        /// Example: 2wTI46Bg8qWQrV7tavlPI
        /// </param>
        /// <param name="attachment">
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ActorRunsLastKeyValueStoreRecordGetAsBytesAsStreamAsync(
            string actorId,
            string recordKey,
            string? status = default,
            global::Apify.RunOrigin? origin = default,
            string? signature = default,
            bool? attachment = default,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get record from the default key-value store of an Actor's last run<br/>
        /// Gets a value stored under a specific key in the default key-value store of the last Actor run.<br/>
        /// This endpoint is a shortcut for getting the last run's `defaultKeyValueStoreId` and then using the<br/>
        /// [Get key-value store record](/api/v2/key-value-store-record-get) endpoint.
        /// </summary>
        /// <param name="actorId">
        /// Example: compass~google-maps-extractor
        /// </param>
        /// <param name="status">
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="origin"></param>
        /// <param name="recordKey">
        /// Example: someKey
        /// </param>
        /// <param name="signature">
        /// Example: 2wTI46Bg8qWQrV7tavlPI
        /// </param>
        /// <param name="attachment">
        /// Example: true
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Apify.AutoSDKHttpResponse<global::System.IO.Stream>> ActorRunsLastKeyValueStoreRecordGetAsBytesAsStreamAsResponseAsync(
            string actorId,
            string recordKey,
            string? status = default,
            global::Apify.RunOrigin? origin = default,
            string? signature = default,
            bool? attachment = default,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get record from the default key-value store of an Actor's last run<br/>
        /// Gets a value stored under a specific key in the default key-value store of the last Actor run.<br/>
        /// This endpoint is a shortcut for getting the last run's `defaultKeyValueStoreId` and then using the<br/>
        /// [Get key-value store record](/api/v2/key-value-store-record-get) endpoint.
        /// </summary>
        /// <param name="actorId">
        /// Example: compass~google-maps-extractor
        /// </param>
        /// <param name="status">
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="origin"></param>
        /// <param name="recordKey">
        /// Example: someKey
        /// </param>
        /// <param name="signature">
        /// Example: 2wTI46Bg8qWQrV7tavlPI
        /// </param>
        /// <param name="attachment">
        /// Example: true
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ActorRunsLastKeyValueStoreRecordGetAsBytesWriteToAsync(
            string actorId,
            string recordKey,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? status = default,
            global::Apify.RunOrigin? origin = default,
            string? signature = default,
            bool? attachment = default,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get record from the default key-value store of an Actor's last run<br/>
        /// Gets a value stored under a specific key in the default key-value store of the last Actor run.<br/>
        /// This endpoint is a shortcut for getting the last run's `defaultKeyValueStoreId` and then using the<br/>
        /// [Get key-value store record](/api/v2/key-value-store-record-get) endpoint.
        /// </summary>
        /// <param name="actorId">
        /// Example: compass~google-maps-extractor
        /// </param>
        /// <param name="status">
        /// Example: SUCCEEDED
        /// </param>
        /// <param name="origin"></param>
        /// <param name="recordKey">
        /// Example: someKey
        /// </param>
        /// <param name="signature">
        /// Example: 2wTI46Bg8qWQrV7tavlPI
        /// </param>
        /// <param name="attachment">
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Apify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Apify.AutoSDKHttpResponse<byte[]>> ActorRunsLastKeyValueStoreRecordGetAsBytesAsResponseAsync(
            string actorId,
            string recordKey,
            string? status = default,
            global::Apify.RunOrigin? origin = default,
            string? signature = default,
            bool? attachment = default,
            global::Apify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}