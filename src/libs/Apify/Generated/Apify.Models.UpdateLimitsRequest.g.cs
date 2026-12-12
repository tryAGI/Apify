
#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateLimitsRequest
    {
        /// <summary>
        /// If your platform usage in the billing period exceeds the prepaid usage, you will be charged extra. Setting this property you can update your hard limit on monthly platform usage to prevent accidental overage or to limit the extra charges.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxMonthlyUsageUsd")]
        public double? MaxMonthlyUsageUsd { get; set; }

        /// <summary>
        /// Unnamed storages and Actor runs are automatically deleted after the retention period. On the Free plan, the 10 most recent runs are kept for up to 4 months. On paid plans, you can keep data for longer or limit your usage. For details, see [Data retention](https://docs.apify.com/storage#data-retention).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataRetentionDays")]
        public int? DataRetentionDays { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateLimitsRequest" /> class.
        /// </summary>
        /// <param name="maxMonthlyUsageUsd">
        /// If your platform usage in the billing period exceeds the prepaid usage, you will be charged extra. Setting this property you can update your hard limit on monthly platform usage to prevent accidental overage or to limit the extra charges.
        /// </param>
        /// <param name="dataRetentionDays">
        /// Unnamed storages and Actor runs are automatically deleted after the retention period. On the Free plan, the 10 most recent runs are kept for up to 4 months. On paid plans, you can keep data for longer or limit your usage. For details, see [Data retention](https://docs.apify.com/storage#data-retention).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateLimitsRequest(
            double? maxMonthlyUsageUsd,
            int? dataRetentionDays)
        {
            this.MaxMonthlyUsageUsd = maxMonthlyUsageUsd;
            this.DataRetentionDays = dataRetentionDays;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateLimitsRequest" /> class.
        /// </summary>
        public UpdateLimitsRequest()
        {
        }

    }
}