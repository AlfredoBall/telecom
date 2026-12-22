using Telecom.Data;
using Telecom.Data.Entity.Listing;

namespace Telecom.Processing.Services;

internal static class ListingStatusTransitions
{
    public static void SetStatus(
        TelecomDbContext db,
        DiscoveredListing listing,
        ListingIntakeStatus status,
        string reason)
    {
        if (listing.Status == status)
        {
            return;
        }

        var changedAt = DateTime.UtcNow;
        db.ListingStatusHistory.Add(new ListingStatusHistory
        {
            DiscoveredListingId = listing.Id,
            PreviousStatus = listing.Status,
            Status = status,
            Reason = reason,
            ChangedAt = changedAt
        });
        listing.Status = status;
        listing.StatusChangedAt = changedAt;
    }
}
