#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Apify
{
    /// <summary>
    /// Rental pricing model, which is no longer supported. Use `PAY_PER_EVENT`<br/>
    /// (PayPerEventActorPricingInfo), `PRICE_PER_DATASET_ITEM`<br/>
    /// (PricePerDatasetItemActorPricingInfo) or `FREE` (FreeActorPricingInfo)<br/>
    /// instead.
    /// </summary>
    public readonly partial struct FlatPricePerMonthActorPricingInfo : global::System.IEquatable<FlatPricePerMonthActorPricingInfo>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Apify.CommonActorPricingInfo? CommonActorPricingInfo { get; init; }
#else
        public global::Apify.CommonActorPricingInfo? CommonActorPricingInfo { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CommonActorPricingInfo))]
#endif
        public bool IsCommonActorPricingInfo => CommonActorPricingInfo != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCommonActorPricingInfo(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Apify.CommonActorPricingInfo? value)
        {
            value = CommonActorPricingInfo;
            return IsCommonActorPricingInfo;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.CommonActorPricingInfo PickCommonActorPricingInfo() => CommonActorPricingInfo is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CommonActorPricingInfo' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Apify.FlatPricePerMonthActorPricingInfoVariant2? FlatPricePerMonthActorPricingInfoVariant2 { get; init; }
#else
        public global::Apify.FlatPricePerMonthActorPricingInfoVariant2? FlatPricePerMonthActorPricingInfoVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FlatPricePerMonthActorPricingInfoVariant2))]
#endif
        public bool IsFlatPricePerMonthActorPricingInfoVariant2 => FlatPricePerMonthActorPricingInfoVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFlatPricePerMonthActorPricingInfoVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Apify.FlatPricePerMonthActorPricingInfoVariant2? value)
        {
            value = FlatPricePerMonthActorPricingInfoVariant2;
            return IsFlatPricePerMonthActorPricingInfoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.FlatPricePerMonthActorPricingInfoVariant2 PickFlatPricePerMonthActorPricingInfoVariant2() => FlatPricePerMonthActorPricingInfoVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FlatPricePerMonthActorPricingInfoVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator FlatPricePerMonthActorPricingInfo(global::Apify.CommonActorPricingInfo value) => new FlatPricePerMonthActorPricingInfo((global::Apify.CommonActorPricingInfo?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.CommonActorPricingInfo?(FlatPricePerMonthActorPricingInfo @this) => @this.CommonActorPricingInfo;

        /// <summary>
        ///
        /// </summary>
        public FlatPricePerMonthActorPricingInfo(global::Apify.CommonActorPricingInfo? value)
        {
            CommonActorPricingInfo = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FlatPricePerMonthActorPricingInfo FromCommonActorPricingInfo(global::Apify.CommonActorPricingInfo? value) => new FlatPricePerMonthActorPricingInfo(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator FlatPricePerMonthActorPricingInfo(global::Apify.FlatPricePerMonthActorPricingInfoVariant2 value) => new FlatPricePerMonthActorPricingInfo((global::Apify.FlatPricePerMonthActorPricingInfoVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.FlatPricePerMonthActorPricingInfoVariant2?(FlatPricePerMonthActorPricingInfo @this) => @this.FlatPricePerMonthActorPricingInfoVariant2;

        /// <summary>
        ///
        /// </summary>
        public FlatPricePerMonthActorPricingInfo(global::Apify.FlatPricePerMonthActorPricingInfoVariant2? value)
        {
            FlatPricePerMonthActorPricingInfoVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FlatPricePerMonthActorPricingInfo FromFlatPricePerMonthActorPricingInfoVariant2(global::Apify.FlatPricePerMonthActorPricingInfoVariant2? value) => new FlatPricePerMonthActorPricingInfo(value);

        /// <summary>
        ///
        /// </summary>
        public FlatPricePerMonthActorPricingInfo(
            global::Apify.CommonActorPricingInfo? commonActorPricingInfo,
            global::Apify.FlatPricePerMonthActorPricingInfoVariant2? flatPricePerMonthActorPricingInfoVariant2
            )
        {
            CommonActorPricingInfo = commonActorPricingInfo;
            FlatPricePerMonthActorPricingInfoVariant2 = flatPricePerMonthActorPricingInfoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            FlatPricePerMonthActorPricingInfoVariant2 as object ??
            CommonActorPricingInfo as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CommonActorPricingInfo?.ToString() ??
            FlatPricePerMonthActorPricingInfoVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCommonActorPricingInfo && IsFlatPricePerMonthActorPricingInfoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Apify.CommonActorPricingInfo, TResult>? commonActorPricingInfo = null,
            global::System.Func<global::Apify.FlatPricePerMonthActorPricingInfoVariant2, TResult>? flatPricePerMonthActorPricingInfoVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CommonActorPricingInfo is { } __value0 && commonActorPricingInfo != null)
            {
                return commonActorPricingInfo(__value0);
            }
            else if (FlatPricePerMonthActorPricingInfoVariant2 is { } __value1 && flatPricePerMonthActorPricingInfoVariant2 != null)
            {
                return flatPricePerMonthActorPricingInfoVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Apify.CommonActorPricingInfo>? commonActorPricingInfo = null,

            global::System.Action<global::Apify.FlatPricePerMonthActorPricingInfoVariant2>? flatPricePerMonthActorPricingInfoVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CommonActorPricingInfo is { } __value0)
            {
                commonActorPricingInfo?.Invoke(__value0);
            }
            else if (FlatPricePerMonthActorPricingInfoVariant2 is { } __value1)
            {
                flatPricePerMonthActorPricingInfoVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Apify.CommonActorPricingInfo>? commonActorPricingInfo = null,
            global::System.Action<global::Apify.FlatPricePerMonthActorPricingInfoVariant2>? flatPricePerMonthActorPricingInfoVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CommonActorPricingInfo is { } __value0)
            {
                commonActorPricingInfo?.Invoke(__value0);
            }
            else if (FlatPricePerMonthActorPricingInfoVariant2 is { } __value1)
            {
                flatPricePerMonthActorPricingInfoVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CommonActorPricingInfo,
                typeof(global::Apify.CommonActorPricingInfo),
                FlatPricePerMonthActorPricingInfoVariant2,
                typeof(global::Apify.FlatPricePerMonthActorPricingInfoVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(FlatPricePerMonthActorPricingInfo other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Apify.CommonActorPricingInfo?>.Default.Equals(CommonActorPricingInfo, other.CommonActorPricingInfo) &&
                global::System.Collections.Generic.EqualityComparer<global::Apify.FlatPricePerMonthActorPricingInfoVariant2?>.Default.Equals(FlatPricePerMonthActorPricingInfoVariant2, other.FlatPricePerMonthActorPricingInfoVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(FlatPricePerMonthActorPricingInfo obj1, FlatPricePerMonthActorPricingInfo obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<FlatPricePerMonthActorPricingInfo>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(FlatPricePerMonthActorPricingInfo obj1, FlatPricePerMonthActorPricingInfo obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is FlatPricePerMonthActorPricingInfo o && Equals(o);
        }
    }
}
