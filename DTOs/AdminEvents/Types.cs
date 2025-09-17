using Encore.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Encore.DTOs.AdminEvents
{
    #region RequestObjects

    /// <summary>
    /// For information sent to POST /v1/admin/events
    /// </summary>
    /// <param name="VenueId"></param>
    /// <param name="Name"></param>
    /// <param name="Description"></param>
    /// <param name="StartsAtUtc"></param>
    /// <param name="EndsAtUtc"></param>
    /// <param name="SalesStartUtc"></param>
    /// <param name="SalesEndUtc"></param>
    /// <param name="Capacity"></param>
    public sealed record EventCreate(
        int VenueId,
        string Name,
        string? Description,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset EndsAtUtc,
        DateTimeOffset SalesStartUtc,
        DateTimeOffset SalesEndUtc,
        int? Capacity,
        EventStatus? Status
    );

    public sealed record EventUpdate(
        int? VenueId,
        string? Name,
        string? Description,
        DateTimeOffset? StartsAtUtc,
        DateTimeOffset? EndsAtUtc,
        DateTimeOffset? SalesStartUtc,
        DateTimeOffset? SalesEndUtc,
        int? Capacity,
        EventStatus? Status
    );

    #endregion

    #region ResponseObjects
    public sealed record EventSummary(
        int EventId,
        string Name,
        string? Description,
        int VenueId,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset SalesStartUtc,
        DateTimeOffset SalesEndUtc,
        EventStatus Status
    );

    public sealed record EventAvailability(
        int EventId,
        int? EventCapacity,
        int Paid,
        int Held,
        int Available,
        DateTimeOffset CalculatedAtUtc,
        IEnumerable<TicketTypeAvailability> TicketTypes
    );

    #endregion
}
