
#nullable enable

namespace Apify
{
    /// <summary>
    /// Price of a single charge event, keyed by discount tier. The response always includes `FREE`, `BRONZE`, `SILVER`,<br/>
    /// and `GOLD`. `PLATINUM` and `DIAMOND` are included only if you own the Actor, have permission to modify the prices, or are on one of those tiers.
    /// </summary>
    public sealed partial class TieredPricingPerEvent
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}