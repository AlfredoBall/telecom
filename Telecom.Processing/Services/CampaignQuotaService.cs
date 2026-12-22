using System.Data;
using Microsoft.EntityFrameworkCore;
using Telecom.Data;
using Telecom.Data.Entity.Campaign;

namespace Telecom.Processing.Services;

public sealed class CampaignQuotaExceededException(
    int quotaId,
    CampaignQuotaMetric metric,
    int maximumUnits)
    : InvalidOperationException(
        $"Campaign quota {quotaId} for {metric} would exceed its limit of {maximumUnits} units.")
{
    public int QuotaId { get; } = quotaId;
}

public sealed class CampaignQuotaService(TelecomDbContext db)
{
    public async Task ConsumeAsync(
        int campaignId,
        int? searchSourceConfigId,
        CampaignQuotaMetric metric,
        int units,
        DateTime perRunWindowStart,
        CancellationToken cancellationToken)
    {
        if (units <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(units), "Quota consumption must be positive.");
        }

        var quotas = await db.CampaignQuotas
            .Where(quota =>
                quota.SearchCampaignId == campaignId &&
                quota.Metric == metric &&
                (quota.SearchSourceConfigId == null ||
                 quota.SearchSourceConfigId == searchSourceConfigId))
            .OrderBy(quota => quota.SearchSourceConfigId)
            .ToArrayAsync(cancellationToken);

        if (quotas.Length == 0)
        {
            return;
        }

        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);
        var consumptions = new List<(CampaignQuota Quota, CampaignQuotaUsage? Usage, DateTime WindowStart)>();
        foreach (var quota in quotas)
        {
            var windowStart = GetWindowStart(quota.Window, perRunWindowStart);
            var usage = await db.CampaignQuotaUsages
                .SingleOrDefaultAsync(
                    item => item.CampaignQuotaId == quota.Id &&
                            item.WindowStartsAt == windowStart,
                    cancellationToken);

            if ((usage?.UnitsConsumed ?? 0) + units > quota.MaximumUnits)
            {
                throw new CampaignQuotaExceededException(
                    quota.Id,
                    quota.Metric,
                    quota.MaximumUnits);
            }

            consumptions.Add((quota, usage, windowStart));
        }

        foreach (var (quota, usage, windowStart) in consumptions)
        {
            if (usage is null)
            {
                db.CampaignQuotaUsages.Add(new CampaignQuotaUsage
                {
                    CampaignQuotaId = quota.Id,
                    WindowStartsAt = windowStart,
                    UnitsConsumed = units,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                usage.UnitsConsumed += units;
                usage.UpdatedAt = DateTime.UtcNow;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static DateTime GetWindowStart(CampaignQuotaWindow window, DateTime runStartedAt)
    {
        var utc = runStartedAt.Kind == DateTimeKind.Utc
            ? runStartedAt
            : runStartedAt.ToUniversalTime();

        return window switch
        {
            CampaignQuotaWindow.PerRun => utc,
            CampaignQuotaWindow.Hourly => new DateTime(
                utc.Year, utc.Month, utc.Day, utc.Hour, 0, 0, DateTimeKind.Utc),
            CampaignQuotaWindow.Daily => utc.Date,
            CampaignQuotaWindow.Weekly => utc.Date.AddDays(
                -(((int)utc.DayOfWeek + 6) % 7)),
            _ => throw new ArgumentOutOfRangeException(nameof(window), window, "Unsupported quota window.")
        };
    }
}
