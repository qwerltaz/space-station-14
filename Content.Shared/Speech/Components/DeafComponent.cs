using Robust.Shared.GameStates;

namespace Content.Shared.Speech.Components;

/// <summary>
/// Deaf. Unable to hear speech, announcements, or any other sound.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class DeafComponent : Component;
