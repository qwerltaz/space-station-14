using Robust.Shared.GameStates;

namespace Content.Shared.Speech.Deafness;

/// <summary>
/// Applies deafness to the target of a status effect.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class DeafStatusEffectComponent : Component
{
    /// <summary>
    /// Whether to show the sudden loss of sound popup when applied.
    /// </summary>
    [DataField]
    public bool ShowPopup = true;

    /// <summary>
    /// Whether the deafness tinnitus sound fades in and out, instead of starting and stopping instantly.
    /// </summary>
    [DataField]
    public bool FadeAudio = true;

    /// <summary>
    /// Whether deafness plays a local tinnitus sound.
    /// </summary>
    [DataField]
    public bool Tinnitus = true;
}
