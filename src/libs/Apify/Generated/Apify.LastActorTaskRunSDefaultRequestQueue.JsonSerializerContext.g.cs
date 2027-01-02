
#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ErrorType), TypeInfoPropertyName = "ErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ErrorDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedErrorType), TypeInfoPropertyName = "UnauthorizedErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedErrorDetail), TypeInfoPropertyName = "UnauthorizedErrorDetail2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedErrorDetailVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RunOrigin), TypeInfoPropertyName = "RunOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.GeneralAccess), TypeInfoPropertyName = "GeneralAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueStats))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueResource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UpdateRequestQueueRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.HttpMethod), TypeInfoPropertyName = "HttpMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestUserData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestResource), TypeInfoPropertyName = "RequestResource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestResourceVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ListOfRequests))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.RequestResource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ListOfRequestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestWithoutId), TypeInfoPropertyName = "RequestWithoutId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestRegistration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.AddRequestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.AddedRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnprocessedRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.BatchAddResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.AddedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.UnprocessedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.BatchAddResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestToDeleteById))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestToDeleteByUniqueKey))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestToDelete), TypeInfoPropertyName = "RequestToDelete2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.DeletedRequestById))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.DeletedRequestByUniqueKey))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.DeletedRequest), TypeInfoPropertyName = "DeletedRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.BatchDeleteResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.DeletedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.BatchDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnlockRequestsResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnlockRequestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UpdateRequestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestLockInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ProlongRequestLockResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueHeadItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueHead))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.RequestQueueHeadItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestQueueHeadResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.LockedRequestQueueHeadItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.LockedRequestQueueHead))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.LockedRequestQueueHeadItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.LockedRequestQueueHeadResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.AllOf<global::Apify.UpdateRequestQueueRequest, object>), TypeInfoPropertyName = "AllOfUpdateRequestQueueRequestObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.RequestWithoutId>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.RequestToDelete>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem), TypeInfoPropertyName = "ActorTaskRunsLastRequestQueueRequestsGetFilterItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ErrorType?), TypeInfoPropertyName = "NullableErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedErrorType?), TypeInfoPropertyName = "NullableUnauthorizedErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.UnauthorizedErrorDetail?), TypeInfoPropertyName = "NullableUnauthorizedErrorDetail2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RunOrigin?), TypeInfoPropertyName = "NullableRunOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.GeneralAccess?), TypeInfoPropertyName = "NullableGeneralAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.HttpMethod?), TypeInfoPropertyName = "NullableHttpMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestResource?), TypeInfoPropertyName = "NullableRequestResource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestWithoutId?), TypeInfoPropertyName = "NullableRequestWithoutId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.RequestToDelete?), TypeInfoPropertyName = "NullableRequestToDelete2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.DeletedRequest?), TypeInfoPropertyName = "NullableDeletedRequest2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.AllOf<global::Apify.UpdateRequestQueueRequest, object>?), TypeInfoPropertyName = "NullableAllOfUpdateRequestQueueRequestObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem?), TypeInfoPropertyName = "NullableActorTaskRunsLastRequestQueueRequestsGetFilterItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.RequestResource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.AddedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.UnprocessedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.DeletedRequest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.RequestQueueHeadItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.LockedRequestQueueHeadItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.RequestWithoutId>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.RequestToDelete>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem>))]
    internal sealed partial class LastActorTaskRunSDefaultRequestQueueSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LastActorTaskRunSDefaultRequestQueueSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static LastActorTaskRunSDefaultRequestQueueSourceGenerationContext Default { get; } = new(DefaultOptions);

        private LastActorTaskRunSDefaultRequestQueueSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Apify.JsonConverters.UnauthorizedErrorDetailJsonConverter());
            options.Converters.Add(new global::Apify.JsonConverters.RequestResourceJsonConverter());
            options.Converters.Add(new global::Apify.JsonConverters.RequestWithoutIdJsonConverter());
            options.Converters.Add(new global::Apify.JsonConverters.RequestToDeleteJsonConverter());
            options.Converters.Add(new global::Apify.JsonConverters.DeletedRequestJsonConverter());
            options.Converters.Add(new global::Apify.JsonConverters.OneOfJsonConverter<string, long?>());
            options.Converters.Add(new global::Apify.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Apify.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Apify.JsonConverters.AllOfJsonConverter<global::Apify.UpdateRequestQueueRequest, object>());
            options.Converters.Add(new global::Apify.JsonConverters.AllOfJsonConverter<global::Apify.UpdateRequestQueueRequest, object>());
            options.Converters.Add(new global::Apify.JsonConverters.AllOfJsonConverter<global::Apify.UpdateRequestQueueRequest, object>());
            options.Converters.Add(new global::Apify.JsonConverters.AllOfJsonConverter<global::Apify.UpdateRequestQueueRequest, object>());
            options.Converters.Add(new global::Apify.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Apify.ErrorType)

                    || typeToConvert == typeof(global::Apify.ErrorType?)

                    || typeToConvert == typeof(global::Apify.UnauthorizedErrorType)

                    || typeToConvert == typeof(global::Apify.UnauthorizedErrorType?)

                    || typeToConvert == typeof(global::Apify.RunOrigin)

                    || typeToConvert == typeof(global::Apify.RunOrigin?)

                    || typeToConvert == typeof(global::Apify.GeneralAccess)

                    || typeToConvert == typeof(global::Apify.GeneralAccess?)

                    || typeToConvert == typeof(global::Apify.HttpMethod)

                    || typeToConvert == typeof(global::Apify.HttpMethod?)

                    || typeToConvert == typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem)

                    || typeToConvert == typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Apify.ErrorType))
                {
                    return new global::Apify.JsonConverters.ErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.ErrorType?))
                {
                    return new global::Apify.JsonConverters.ErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.UnauthorizedErrorType))
                {
                    return new global::Apify.JsonConverters.UnauthorizedErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.UnauthorizedErrorType?))
                {
                    return new global::Apify.JsonConverters.UnauthorizedErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.RunOrigin))
                {
                    return new global::Apify.JsonConverters.RunOriginJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.RunOrigin?))
                {
                    return new global::Apify.JsonConverters.RunOriginNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.GeneralAccess))
                {
                    return new global::Apify.JsonConverters.GeneralAccessJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.GeneralAccess?))
                {
                    return new global::Apify.JsonConverters.GeneralAccessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.HttpMethod))
                {
                    return new global::Apify.JsonConverters.HttpMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.HttpMethod?))
                {
                    return new global::Apify.JsonConverters.HttpMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem))
                {
                    return new global::Apify.JsonConverters.ActorTaskRunsLastRequestQueueRequestsGetFilterItemJsonConverter();
                }

                if (typeToConvert == typeof(global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem?))
                {
                    return new global::Apify.JsonConverters.ActorTaskRunsLastRequestQueueRequestsGetFilterItemNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new LastActorTaskRunSDefaultRequestQueueSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}