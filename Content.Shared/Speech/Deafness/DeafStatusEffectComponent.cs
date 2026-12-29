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
    /// Whether deafness fades the local player's audio attenuation and low-pass in and out.
    /// </summary>
    [DataField]
    public bool FadeAudio = true;

    /// <summary>
    /// How long the deafness audio fade takes, in seconds.
    /// </summary>
    [DataField]
    public float FadeDuration = 2.5f;

    /// <summary>
    /// Whether the deafness tinnitus sound fades in and out, instead of starting and stopping instantly.
    /// </summary>
    [DataField]
    public bool FadeTinnitus = true;

    /// <summary>
    /// How long the tinnitus sound fades in and out, in seconds.
    /// </summary>
    [DataField]
    public float TinnitusFadeDuration = 5f;

    /// <summary>
    /// Whether deafness plays a local tinnitus sound.
    /// </summary>
    [DataField]
    public bool Tinnitus = true;
}
