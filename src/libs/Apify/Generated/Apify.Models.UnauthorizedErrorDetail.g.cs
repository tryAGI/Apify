#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct UnauthorizedErrorDetail : global::System.IEquatable<UnauthorizedErrorDetail>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Apify.ErrorDetail? ErrorDetail { get; init; }
#else
        public global::Apify.ErrorDetail? ErrorDetail { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ErrorDetail))]
#endif
        public bool IsErrorDetail => ErrorDetail != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickErrorDetail(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Apify.ErrorDetail? value)
        {
            value = ErrorDetail;
            return IsErrorDetail;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.ErrorDetail PickErrorDetail() => ErrorDetail is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ErrorDetail' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Apify.UnauthorizedErrorDetailVariant2? UnauthorizedErrorDetailVariant2 { get; init; }
#else
        public global::Apify.UnauthorizedErrorDetailVariant2? UnauthorizedErrorDetailVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UnauthorizedErrorDetailVariant2))]
#endif
        public bool IsUnauthorizedErrorDetailVariant2 => UnauthorizedErrorDetailVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnauthorizedErrorDetailVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Apify.UnauthorizedErrorDetailVariant2? value)
        {
            value = UnauthorizedErrorDetailVariant2;
            return IsUnauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.UnauthorizedErrorDetailVariant2 PickUnauthorizedErrorDetailVariant2() => UnauthorizedErrorDetailVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UnauthorizedErrorDetailVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UnauthorizedErrorDetail(global::Apify.ErrorDetail value) => new UnauthorizedErrorDetail((global::Apify.ErrorDetail?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.ErrorDetail?(UnauthorizedErrorDetail @this) => @this.ErrorDetail;

        /// <summary>
        ///
        /// </summary>
        public UnauthorizedErrorDetail(global::Apify.ErrorDetail? value)
        {
            ErrorDetail = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UnauthorizedErrorDetail FromErrorDetail(global::Apify.ErrorDetail? value) => new UnauthorizedErrorDetail(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UnauthorizedErrorDetail(global::Apify.UnauthorizedErrorDetailVariant2 value) => new UnauthorizedErrorDetail((global::Apify.UnauthorizedErrorDetailVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.UnauthorizedErrorDetailVariant2?(UnauthorizedErrorDetail @this) => @this.UnauthorizedErrorDetailVariant2;

        /// <summary>
        ///
        /// </summary>
        public UnauthorizedErrorDetail(global::Apify.UnauthorizedErrorDetailVariant2? value)
        {
            UnauthorizedErrorDetailVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UnauthorizedErrorDetail FromUnauthorizedErrorDetailVariant2(global::Apify.UnauthorizedErrorDetailVariant2? value) => new UnauthorizedErrorDetail(value);

        /// <summary>
        ///
        /// </summary>
        public UnauthorizedErrorDetail(
            global::Apify.ErrorDetail? errorDetail,
            global::Apify.UnauthorizedErrorDetailVariant2? unauthorizedErrorDetailVariant2
            )
        {
            ErrorDetail = errorDetail;
            UnauthorizedErrorDetailVariant2 = unauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UnauthorizedErrorDetailVariant2 as object ??
            ErrorDetail as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ErrorDetail?.ToString() ??
            UnauthorizedErrorDetailVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsErrorDetail && IsUnauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Apify.ErrorDetail, TResult>? errorDetail = null,
            global::System.Func<global::Apify.UnauthorizedErrorDetailVariant2, TResult>? unauthorizedErrorDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorDetail is { } __value0 && errorDetail != null)
            {
                return errorDetail(__value0);
            }
            else if (UnauthorizedErrorDetailVariant2 is { } __value1 && unauthorizedErrorDetailVariant2 != null)
            {
                return unauthorizedErrorDetailVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Apify.ErrorDetail>? errorDetail = null,

            global::System.Action<global::Apify.UnauthorizedErrorDetailVariant2>? unauthorizedErrorDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorDetail is { } __value0)
            {
                errorDetail?.Invoke(__value0);
            }
            else if (UnauthorizedErrorDetailVariant2 is { } __value1)
            {
                unauthorizedErrorDetailVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Apify.ErrorDetail>? errorDetail = null,
            global::System.Action<global::Apify.UnauthorizedErrorDetailVariant2>? unauthorizedErrorDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorDetail is { } __value0)
            {
                errorDetail?.Invoke(__value0);
            }
            else if (UnauthorizedErrorDetailVariant2 is { } __value1)
            {
                unauthorizedErrorDetailVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ErrorDetail,
                typeof(global::Apify.ErrorDetail),
                UnauthorizedErrorDetailVariant2,
                typeof(global::Apify.UnauthorizedErrorDetailVariant2),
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
        public bool Equals(UnauthorizedErrorDetail other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Apify.ErrorDetail?>.Default.Equals(ErrorDetail, other.ErrorDetail) &&
                global::System.Collections.Generic.EqualityComparer<global::Apify.UnauthorizedErrorDetailVariant2?>.Default.Equals(UnauthorizedErrorDetailVariant2, other.UnauthorizedErrorDetailVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UnauthorizedErrorDetail obj1, UnauthorizedErrorDetail obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UnauthorizedErrorDetail>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UnauthorizedErrorDetail obj1, UnauthorizedErrorDetail obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UnauthorizedErrorDetail o && Equals(o);
        }
    }
}
