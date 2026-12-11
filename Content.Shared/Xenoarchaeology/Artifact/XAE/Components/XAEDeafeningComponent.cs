using Robust.Shared.Audio;

namespace Content.Shared.Xenoarchaeology.Artifact.XAE.Components;

/// <summary>
/// Temporarily deafens entities near an activated artifact.
/// </summary>
[RegisterComponent]
public sealed partial class XAEDeafeningComponent : Component
{
    [DataField]
    public float Radius = 10f;

    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(20);

    [DataField(required: true)]
    public SoundPathSpecifier EffectSound = new("/Audio/Magic/staff_change.ogg");
}
