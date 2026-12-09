using Content.Shared.Speech.Deafness;
using Content.Shared.StatusEffectNew;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Shared;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client.Speech;

/// <summary>
/// Applies the local audio effects of deaf status effects.
/// </summary>
public sealed partial class ClientDeafStatusEffectSystem : DeafStatusEffectSystem
{
    private const float DeafVolumeMultiplier = 0.02f;
    private const float FadeDuration = 5f;
    private const float TinnitusVolume = -32f;
    private const string TinnitusSoundPath = "/Audio/Effects/RingtoneNotes/a.ogg";

    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private AudioSystem _audioSystem = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    private bool _fadeAudio;
    private float _masterVolume = 1f;
    private float _currentAttenuation = 1f;
    private float _fadeStartAttenuation = 1f;
    private float _fadeTargetAttenuation = 1f;
    private float _fadeProgress;
    private Entity<AudioComponent>? _tinnitusStream;

    public override void Initialize()
    {
        base.Initialize();

        Subs.CVar(_configuration, CVars.AudioMasterVolume, OnMasterVolumeChanged, true);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_fadeProgress < 1f)
        {
            _fadeProgress = MathF.Min(1f, _fadeProgress + frameTime / FadeDuration);
            _currentAttenuation = _fadeStartAttenuation *
                                  MathF.Pow(_fadeTargetAttenuation / _fadeStartAttenuation, _fadeProgress);
            ApplyMasterGain();
            UpdateTinnitusVolume();
        }
        else if (_fadeAudio && MathF.Abs(_audio.BaseGain - _masterVolume * _currentAttenuation) > 0.0001f)
        {
            ApplyMasterGain();
        }
    }

    protected override void OnApplied(Entity<DeafStatusEffectComponent> ent, ref StatusEffectAppliedEvent args)
    {
        base.OnApplied(ent, ref args);

        UpdateDeafStatus(args.Target, ent.Owner);
    }

    protected override void OnRemoved(Entity<DeafStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
        base.OnRemoved(ent, ref args);

        UpdateDeafStatus(args.Target);
    }

    [SubscribeLocalEvent]
    private void OnPlayerAttached(LocalPlayerAttachedEvent args)
    {
        UpdateDeafStatus(args.Entity);
    }

    [SubscribeLocalEvent]
    private void OnPlayerDetached(LocalPlayerDetachedEvent args)
    {
        SetAudioEffects(false, false);
    }

    private void OnMasterVolumeChanged(float value)
    {
        _masterVolume = value;
        ApplyMasterGain();
    }

    private void SetAudioEffects(bool fadeAudio, bool tinnitus)
    {
        if (_fadeAudio == fadeAudio && (_tinnitusStream is not null) == tinnitus)
            return;

        if (_fadeAudio != fadeAudio || _fadeTargetAttenuation != (fadeAudio ? DeafVolumeMultiplier : 1f))
        {
            _fadeStartAttenuation = _currentAttenuation;
            _fadeTargetAttenuation = fadeAudio ? DeafVolumeMultiplier : 1f;
            _fadeProgress = 0f;
        }

        _fadeAudio = fadeAudio;

        if (tinnitus && _tinnitusStream == null)
            StartTinnitus();
        else if (!tinnitus && _tinnitusStream != null)
            StopTinnitus();

        ApplyMasterGain();
        UpdateTinnitusVolume();
    }

    private void UpdateDeafStatus(EntityUid target, EntityUid? newlyAppliedEffect = null)
    {
        if (_player.LocalEntity != target)
            return;

        var fadeAudio = false;
        var tinnitus = false;
        if (_statusEffects.TryEffectsWithComp<DeafStatusEffectComponent>(target, out var effects))
        {
            foreach (var effect in effects)
            {
                if (!effect.Comp2.Applied && effect.Owner != newlyAppliedEffect)
                    continue;

                fadeAudio |= effect.Comp1.FadeAudio;
                tinnitus |= effect.Comp1.Tinnitus;
            }
        }

        SetAudioEffects(fadeAudio, tinnitus);
    }

    private void ApplyMasterGain()
    {
        _audio.SetMasterGain(_masterVolume * _currentAttenuation);
    }

    private void StartTinnitus()
    {
        var sound = new SoundPathSpecifier(
            TinnitusSoundPath,
            AudioParams.Default.WithLoop(true).WithVolume(TinnitusVolume).WithPitchScale(2.0f));
        _tinnitusStream = _audioSystem.PlayGlobal(sound, Filter.Local(), false);
    }

    private void StopTinnitus()
    {
        _audioSystem.Stop(_tinnitusStream);
        _tinnitusStream = null;
    }

    private void UpdateTinnitusVolume()
    {
        if (_tinnitusStream == null || _masterVolume <= 0f)
            return;

        var compensation = 10f * MathF.Log10(1f / _currentAttenuation);
        _audioSystem.SetVolume(_tinnitusStream, TinnitusVolume + 3 * compensation);
    }
}
