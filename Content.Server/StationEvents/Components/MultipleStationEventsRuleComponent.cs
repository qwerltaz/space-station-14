using Content.Shared.EntityTable.EntitySelectors;

namespace Content.Server.StationEvents.Components;

/// <summary>
/// Starts several random events at once from a shared pool.
/// </summary>
[RegisterComponent]
public sealed partial class MultipleStationEventsRuleComponent : Component
{
    /// <summary>
    /// The minimum number of events to select.
    /// </summary>
    [DataField]
    public int MinimumEvents = 2;

    /// <summary>
    /// The maximum number of events to select.
    /// </summary>
    [DataField]
    public int MaximumEvents = 5;

    /// <summary>
    /// Whether the same event can be selected more than once.
    /// </summary>
    [DataField]
    public bool PickWithReplacement;

    /// <summary>
    /// The pool of events to select from.
    /// </summary>
    [DataField(required: true)]
    public EntityTableSelector Table = default!;
}
