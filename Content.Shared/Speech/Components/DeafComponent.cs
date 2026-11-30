using Content.Shared.Alert;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared.Speech.Components;

/// <summary>
/// Deaf. Unable to hear speech, announcements, or any other sound.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class DeafComponent : Component
{
    [DataField]
    public ProtoId<AlertPrototype> DeafAlert = "Deaf";
}
