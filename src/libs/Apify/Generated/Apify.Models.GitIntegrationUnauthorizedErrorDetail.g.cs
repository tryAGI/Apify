#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Apify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct GitIntegrationUnauthorizedErrorDetail : global::System.IEquatable<GitIntegrationUnauthorizedErrorDetail>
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
        public global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? GitIntegrationUnauthorizedErrorDetailVariant2 { get; init; }
#else
        public global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? GitIntegrationUnauthorizedErrorDetailVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GitIntegrationUnauthorizedErrorDetailVariant2))]
#endif
        public bool IsGitIntegrationUnauthorizedErrorDetailVariant2 => GitIntegrationUnauthorizedErrorDetailVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGitIntegrationUnauthorizedErrorDetailVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? value)
        {
            value = GitIntegrationUnauthorizedErrorDetailVariant2;
            return IsGitIntegrationUnauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2 PickGitIntegrationUnauthorizedErrorDetailVariant2() => GitIntegrationUnauthorizedErrorDetailVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GitIntegrationUnauthorizedErrorDetailVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator GitIntegrationUnauthorizedErrorDetail(global::Apify.ErrorDetail value) => new GitIntegrationUnauthorizedErrorDetail((global::Apify.ErrorDetail?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.ErrorDetail?(GitIntegrationUnauthorizedErrorDetail @this) => @this.ErrorDetail;

        /// <summary>
        ///
        /// </summary>
        public GitIntegrationUnauthorizedErrorDetail(global::Apify.ErrorDetail? value)
        {
            ErrorDetail = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GitIntegrationUnauthorizedErrorDetail FromErrorDetail(global::Apify.ErrorDetail? value) => new GitIntegrationUnauthorizedErrorDetail(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator GitIntegrationUnauthorizedErrorDetail(global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2 value) => new GitIntegrationUnauthorizedErrorDetail((global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2?(GitIntegrationUnauthorizedErrorDetail @this) => @this.GitIntegrationUnauthorizedErrorDetailVariant2;

        /// <summary>
        ///
        /// </summary>
        public GitIntegrationUnauthorizedErrorDetail(global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? value)
        {
            GitIntegrationUnauthorizedErrorDetailVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GitIntegrationUnauthorizedErrorDetail FromGitIntegrationUnauthorizedErrorDetailVariant2(global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? value) => new GitIntegrationUnauthorizedErrorDetail(value);

        /// <summary>
        ///
        /// </summary>
        public GitIntegrationUnauthorizedErrorDetail(
            global::Apify.ErrorDetail? errorDetail,
            global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2? gitIntegrationUnauthorizedErrorDetailVariant2
            )
        {
            ErrorDetail = errorDetail;
            GitIntegrationUnauthorizedErrorDetailVariant2 = gitIntegrationUnauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            GitIntegrationUnauthorizedErrorDetailVariant2 as object ??
            ErrorDetail as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ErrorDetail?.ToString() ??
            GitIntegrationUnauthorizedErrorDetailVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsErrorDetail && IsGitIntegrationUnauthorizedErrorDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Apify.ErrorDetail, TResult>? errorDetail = null,
            global::System.Func<global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2, TResult>? gitIntegrationUnauthorizedErrorDetailVariant2 = null,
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
            else if (GitIntegrationUnauthorizedErrorDetailVariant2 is { } __value1 && gitIntegrationUnauthorizedErrorDetailVariant2 != null)
            {
                return gitIntegrationUnauthorizedErrorDetailVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Apify.ErrorDetail>? errorDetail = null,

            global::System.Action<global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2>? gitIntegrationUnauthorizedErrorDetailVariant2 = null,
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
            else if (GitIntegrationUnauthorizedErrorDetailVariant2 is { } __value1)
            {
                gitIntegrationUnauthorizedErrorDetailVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Apify.ErrorDetail>? errorDetail = null,
            global::System.Action<global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2>? gitIntegrationUnauthorizedErrorDetailVariant2 = null,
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
            else if (GitIntegrationUnauthorizedErrorDetailVariant2 is { } __value1)
            {
                gitIntegrationUnauthorizedErrorDetailVariant2?.Invoke(__value1);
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
                GitIntegrationUnauthorizedErrorDetailVariant2,
                typeof(global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2),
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
        public bool Equals(GitIntegrationUnauthorizedErrorDetail other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Apify.ErrorDetail?>.Default.Equals(ErrorDetail, other.ErrorDetail) &&
                global::System.Collections.Generic.EqualityComparer<global::Apify.GitIntegrationUnauthorizedErrorDetailVariant2?>.Default.Equals(GitIntegrationUnauthorizedErrorDetailVariant2, other.GitIntegrationUnauthorizedErrorDetailVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GitIntegrationUnauthorizedErrorDetail obj1, GitIntegrationUnauthorizedErrorDetail obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GitIntegrationUnauthorizedErrorDetail>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GitIntegrationUnauthorizedErrorDetail obj1, GitIntegrationUnauthorizedErrorDetail obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GitIntegrationUnauthorizedErrorDetail o && Equals(o);
        }
    }
}
