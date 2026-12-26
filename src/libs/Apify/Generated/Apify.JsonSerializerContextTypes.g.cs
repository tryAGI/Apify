
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.PaginationResponse? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorStats? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorStatsPublicActorRunStats30Days? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorListItem? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActors? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorsVariant2? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorListItem>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorsResponse? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ErrorType? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ErrorDetail? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ErrorResponse? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnauthorizedErrorType? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnauthorizedErrorDetail? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnauthorizedErrorDetailVariant2? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnauthorizedError? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorPermissionLevel? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WritableVersionSourceType? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EnvVarRequest? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.SourceCodeFileFormat? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.SourceCodeFile? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.SourceCodeFolder? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.AnyOf<global::Apify.SourceCodeFile, global::Apify.SourceCodeFolder>>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.SourceCodeFile, global::Apify.SourceCodeFolder>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateVersionRequest? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.EnvVarRequest>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DefaultRunOptions? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorStandby? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorStandbyTenancy? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ExampleRunInput? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateActorRequest? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.CreateVersionRequest>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.VersionSourceType? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EnvVar? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Version? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.EnvVar>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CommonActorPricingInfo? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TieredPricingPerEventEntry? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.TieredPricingPerEventEntry>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorChargeEvent? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PayPerEventActorPricingInfo? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PayPerEventActorPricingInfoVariant2? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PayPerEventActorPricingInfoVariant2PricingPerEvent? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.ActorChargeEvent>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TieredPricingPerDatasetItemEntry? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.TieredPricingPerDatasetItemEntry>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PricePerDatasetItemActorPricingInfo? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PricePerDatasetItemActorPricingInfoVariant2? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.FlatPricePerMonthActorPricingInfo? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.FlatPricePerMonthActorPricingInfoVariant2? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.FreeActorPricingInfo? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.FreeActorPricingInfoVariant2? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunPricingInfo? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunPricingInfoDiscriminator? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunPricingInfoDiscriminatorPricingModel? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaggedBuildInfo? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaggedBuilds? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorNotice? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorResource? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.Version>? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorRunPricingInfo>? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorResponse? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdatedBuildProperty? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateActorRequest? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.UpdatedBuildProperty?>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfVersions? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfVersionsResponse? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.VersionResponse? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateVersionRequest? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateBuildOnPushRequest? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitIntegrationUnauthorizedErrorType? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitIntegrationUnauthorizedErrorDetail? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitIntegrationUnauthorizedError? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfEnvVars? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfEnvVarsResponse? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EnvVarResponse? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookEventType? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookCondition? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookSlackMessage? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDatasetTransformation? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookGoogleMail? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookGoogleDrive? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookGithubIssue? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatchStatus? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookLastDispatch? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookStats? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookResource? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.WebhookEventType>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookResources? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookResourcesVariant2? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.WebhookResource>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookResourcesResponse? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorOAuthConnection? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorOAuthConnectionOAuthProviderType? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorOAuthConnectionCredentials? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorOAuthConnections? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorOAuthConnection>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorOAuthConnectionsResponse? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorJobStatus? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunOrigin? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildMeta? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildListItem? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfBuilds? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfBuildsVariant2? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.BuildListItem>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfBuildsResponse? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildStats? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildOptions? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildUsage? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorDefinitionMeta? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorDefinition? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorDefinitionStorages? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.OneOf<string, long?>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Build? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildActVersion? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.SourceCodeFile>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BuildResponse? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunMeta? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStandby? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStandbyDeployment? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunListItem? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRuns? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRunsVariant2? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RunListItem>? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRunsResponse? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookRepresentation? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStats? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunEventUsage? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.IntegrationTracking? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunOptions? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GeneralAccess? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunUsage? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunUsageUsd? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunMetamorphEvent? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Run? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.RunEventUsage>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStorageIds? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStorageIdsDatasets? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStorageIdsKeyValueStores? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunStorageIdsRequestQueues? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RunMetamorphEvent>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RunResponse? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetStats? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetResource? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetResponse? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateDatasetRequest? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PutItemsRequest? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetItemValidationError? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.InvalidDatasetItem? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.DatasetItemValidationError>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetSchemaValidationErrorData? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.InvalidDatasetItem>? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetSchemaValidationError? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PutItemsErrorResponse? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetFieldStatistics? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetStatistics? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.DatasetFieldStatistics>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetStatisticsResponse? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreStats? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreResource? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreResponse? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateKeyValueStoreRequest? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreKey? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfKeys? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.KeyValueStoreKey>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfKeysResponse? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RecordResponse? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PutRecordRequest? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueStats? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueResource? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueResponse? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateRequestQueueRequest? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.HttpMethod? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestUserData? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestBase? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestResource? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestResourceVariant2? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRequests? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestResource>? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRequestsResponse? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestWithoutId? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestRegistration? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AddRequestResponse? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AddedRequest? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnprocessedRequest? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BatchAddResult? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.AddedRequest>? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.UnprocessedRequest>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BatchAddResponse? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestToDeleteById? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestToDeleteByUniqueKey? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestToDelete? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DeletedRequestById? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DeletedRequestByUniqueKey? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DeletedRequest? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BatchDeleteResult? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.DeletedRequest>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BatchDeleteResponse? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnlockRequestsResult? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnlockRequestsResponse? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestResponse? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateRequestResponse? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestLockInfo? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ProlongRequestLockResponse? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueHeadItem? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueHead? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestQueueHeadItem>? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueHeadResponse? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.LockedRequestQueueHeadItem? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.LockedRequestQueueHead? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.LockedRequestQueueHeadItem>? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.LockedRequestQueueHeadResponse? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskStats? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskListItem? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfTasks? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfTasksVariant2? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.TaskListItem>? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfTasksResponse? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskOptions? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskInput? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskPublicConfig? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.TaskPublicConfigFaqItem>? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskPublicConfigFaqItem? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateTaskRequest? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.TaskInput, global::System.Collections.Generic.IList<global::Apify.TaskInput>>? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.TaskInput>? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Task? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.TaskResponse? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateTaskRequest? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateRunRequest? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ChargeRunRequest? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorOAuthAccount? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorOAuthAccounts? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorOAuthAccount>? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfActorOAuthAccountsResponse? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorOAuthAccountResponse? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StorageOwnership? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreListStats? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreListItem? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfKeyValueStores? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfKeyValueStoresVariant2? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.KeyValueStoreListItem>? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfKeyValueStoresResponse? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetListItem? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfDatasets? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfDatasetsVariant2? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.DatasetListItem>? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfDatasetsResponse? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueListStats? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueListItem? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRequestQueues? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRequestQueuesVariant2? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestQueueListItem>? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfRequestQueuesResponse? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookListItem? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhooks? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhooksVariant2? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.WebhookListItem>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhooksResponse? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateWebhookRequest? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookResponse? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateWebhookRequest? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatchWebhookSummary? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatch? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatchEventData? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.WebhookDispatchCall>? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatchCall? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.WebhookDispatchResponse? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookDispatches? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookDispatchesVariant2? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.WebhookDispatch>? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfWebhookDispatchesResponse? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleBase? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleNotifications? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemActionRunActor? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemActionRunActorTask? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemAction? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemActionDiscriminator? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemActionDiscriminatorType? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItem? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleListItemVariant2? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ScheduleListItemAction>? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfSchedules? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfSchedulesVariant2? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ScheduleListItem>? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfSchedulesResponse? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleActionRunInput? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleCreateActionRunActor? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleCreateActionRunActorTask? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleCreateAction? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleCreateActionDiscriminator? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleCreateActionDiscriminatorType? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateOrUpdateScheduleRequest? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ScheduleCreateAction>? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleUiState? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleUiStateData? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleActionRunActor? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleActionRunActorTask? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleAction? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleActionDiscriminator? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleActionDiscriminatorType? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Schedule? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleVariant2? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ScheduleAction>? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleResponse? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleLogEntry? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ScheduleLogResponse? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ScheduleLogEntry>? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CurrentPricingInfo? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.CurrentPricingInfoTieredPricing2>? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CurrentPricingInfoTieredPricing2? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreActor? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreActorStats? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreActorInputSchema? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.StoreActorInputSchemaProperties2>? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreActorInputSchemaProperties2? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.OneOf<string, global::System.Collections.Generic.IList<string>>? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfStoreActors? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfStoreActorsVariant2? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.StoreActor>? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfStoreActorsResponse? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserProfile? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPublicInfo? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPublicInfoResponse? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ProxyGroup? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ProxyResource? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ProxyGroup>? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPlan? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPlanMonitoringLevel? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EffectivePlatformFeature? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EffectivePlatformFeatures? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPrivateInfo? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserPrivateInfoResponse? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserProxyInfo? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserProxyInfoPlan? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserProxyInfoResponse? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UsageCycle? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PriceTier? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UsageItem? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.PriceTier>? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Apify.UsageItem>? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DailyServiceUsage? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.MonthlyUsage? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.DailyServiceUsage>? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.MonthlyUsageResponse? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.Limits? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CurrentUsage? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AccountLimits? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AccountLimitsResponse? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UpdateLimitsRequest? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserIdentity? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.UserIdentityResponse? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitProviderWorkspace? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitProviderIntegration? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitProviderIntegrationProvider? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.GitProviderWorkspace>? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ListOfGitProviderIntegrationsResponse? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.GitProviderIntegration>? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitRepoFile? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitRepoFileEncoding? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.CreateGitRepoRequest? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.GitRepoFile>? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitRepo? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitRepoResponse? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RegisterDeploymentKeyRequest? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RegisterDeploymentKeyResponse? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RegisterDeploymentKeyResponseData? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.BrowserInfoResponse? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EncodeAndSignResult? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.EncodeAndSignResponse? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DecodeAndVerifyRequest? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DecodeAndVerifyResult? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DecodeAndVerifyResponse? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.OneOf<global::Apify.PutItemsRequest, global::System.Collections.Generic.IList<global::Apify.PutItemsRequest>>? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.PutItemsRequest>? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AllOf<global::Apify.UpdateRequestQueueRequest, object>? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestWithoutId>? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestToDelete>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AllOf<global::Apify.CreateTaskRequest, object>? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AllOf<global::Apify.UpdateRunRequest, object>? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorsGetSortBy? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorsRunsPostForcePermissionLevel? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunSyncPostForcePermissionLevel? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunSyncGetForcePermissionLevel? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunSyncGetDatasetItemsPostForcePermissionLevel? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunSyncGetDatasetItemsGetForcePermissionLevel? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunsLastDatasetItemsPostContentEncoding? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunsLastKeyValueStoreRecordPutContentEncoding? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunsLastKeyValueStoreRecordPostContentEncoding? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorRunsLastRequestQueueRequestsGetFilterItem>? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunsLastRequestQueueRequestsGetFilterItem? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsLastDatasetItemsPostContentEncoding? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsLastKeyValueStoreRecordPutContentEncoding? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsLastKeyValueStoreRecordPostContentEncoding? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem>? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunDatasetItemsPostContentEncoding? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunKeyValueStoreRecordPutContentEncoding? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunKeyValueStoreRecordPostContentEncoding? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.ActorRunRequestQueueRequestsGetFilterItem>? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorRunRequestQueueRequestsGetFilterItem? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreRecordPutContentEncoding? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.KeyValueStoreRecordPostContentEncoding? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.DatasetItemsPostContentEncoding? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Apify.RequestQueueRequestsGetFilterItem>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.RequestQueueRequestsGetFilterItem? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreGetPricingModel? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.StoreGetResponseFormat? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorValidateInputPostResponse? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.PutItemsErrorResponse, global::Apify.ErrorResponse>? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskGetResponse? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskPutResponse? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskWebhooksGetResponse? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AllOf<global::Apify.PaginationResponse, global::Apify.ActorTaskWebhooksGetResponseData>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskWebhooksGetResponseData? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsGetResponse? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AllOf<global::Apify.PaginationResponse, global::Apify.ActorTaskRunsGetResponseData>? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsGetResponseData? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsPostResponse? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.ActorTaskRunsLastGetResponse? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.PostChargeRunResponse? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.UserPublicInfoResponse, global::Apify.UserPrivateInfoResponse, global::Apify.UserProxyInfoResponse>? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.UserPrivateInfoResponse, global::Apify.UserProxyInfoResponse>? Type435 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorListItem>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.AnyOf<global::Apify.SourceCodeFile, global::Apify.SourceCodeFolder>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.EnvVarRequest>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.CreateVersionRequest>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.EnvVar>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.Version>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorRunPricingInfo>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.WebhookEventType>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.WebhookResource>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorOAuthConnection>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.BuildListItem>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.SourceCodeFile>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RunListItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RunMetamorphEvent>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.DatasetItemValidationError>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.InvalidDatasetItem>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.KeyValueStoreKey>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestResource>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.AddedRequest>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.UnprocessedRequest>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.DeletedRequest>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestQueueHeadItem>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.LockedRequestQueueHeadItem>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.TaskListItem>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.TaskPublicConfigFaqItem>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.AnyOf<global::Apify.TaskInput, global::System.Collections.Generic.List<global::Apify.TaskInput>>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.TaskInput>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorOAuthAccount>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.KeyValueStoreListItem>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.DatasetListItem>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestQueueListItem>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.WebhookListItem>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.WebhookDispatchCall>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.WebhookDispatch>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ScheduleListItemAction>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ScheduleListItem>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ScheduleCreateAction>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ScheduleAction>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ScheduleLogEntry>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.OneOf<string, global::System.Collections.Generic.List<string>>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.StoreActor>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ProxyGroup>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.PriceTier>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.DailyServiceUsage>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.GitProviderWorkspace>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.GitProviderIntegration>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.GitRepoFile>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Apify.OneOf<global::Apify.PutItemsRequest, global::System.Collections.Generic.List<global::Apify.PutItemsRequest>>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.PutItemsRequest>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestWithoutId>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestToDelete>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorRunsLastRequestQueueRequestsGetFilterItem>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorTaskRunsLastRequestQueueRequestsGetFilterItem>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.ActorRunRequestQueueRequestsGetFilterItem>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Apify.RequestQueueRequestsGetFilterItem>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType56 { get; set; }
    }
}