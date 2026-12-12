using Content.Shared.Inventory;

namespace Content.Shared.Speech.Deafness;

/// <summary>
/// Raised on an entity before it is deafened to check if it is protected from loud noises.
/// Raised on the target and its inventory items.
/// </summary>
[ByRefEvent]
public record struct DeafeningAttemptEvent(EntityUid Target, EntityUid? Source, bool Cancelled = false)
    : IInventoryRelayEvent
{
    public SlotFlags TargetSlots => SlotFlags.HEAD | SlotFlags.EARS | SlotFlags.EYES | SlotFlags.NECK;
}
