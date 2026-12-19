#nullable enable

using System.CommandLine;

namespace Apify.CLI.Commands;

internal sealed record UpdateLimitsRequestOptionSet(
    Option<double?> MaxMonthlyUsageUsd,
                     Option<int?> DataRetentionDays)
{
    public static UpdateLimitsRequestOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new UpdateLimitsRequestOptionSet(
                        MaxMonthlyUsageUsd: new Option<double?>($"--{normalizedPrefix}max-monthly-usage-usd")
                {
                    Description = @"If your platform usage in the billing period exceeds the prepaid usage, you will be charged extra. Setting this property you can update your hard limit on monthly platform usage to prevent accidental overage or to limit the extra charges.
",
                },
                DataRetentionDays: new Option<int?>($"--{normalizedPrefix}data-retention-days")
                {
                    Description = @"Unnamed storages and Actor runs are automatically deleted after the retention period. On the Free plan, the 10 most recent runs are kept for up to 4 months. On paid plans, you can keep data for longer or limit your usage. For details, see [Data retention](https://docs.apify.com/storage#data-retention).
",
                }
        );
    }
}