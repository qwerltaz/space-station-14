using Content.Shared.Speech.Deafness;
using Content.Shared.StatusEffectNew;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Shared;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client.Speech.EntitySystems;

/// <summary>
/// Applies the local audio effects of deaf status effects.
/// </summary>
public sealed partial class ClientDeafStatusEffectSystem : DeafStatusEffectSystem
{
    private const float DeafVolumeMultiplier = 0.02f;
    private const float FadeDuration = 2.5f;
    private const float TinnitusInitialVolume = -32f;
    private const string TinnitusSoundPath = "/Audio/Effects/RingtoneNotes/a.ogg";

    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private AudioSystem _audioSystem = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    private bool _fadeAudio;
    private bool _isDeaf;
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
            _currentAttenuation = _fadeStartAttenuation +
                                  (_fadeTargetAttenuation - _fadeStartAttenuation) * _fadeProgress;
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


    [SubscribeLocalEvent]
    private void OnRemoved(Entity<DeafStatusEffectComponent> ent, ref StatusEffectRemovedEvent args)
    {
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
        SetAudioEffects(false, false, false, 1f);
    }

    private void OnMasterVolumeChanged(float value)
    {
        _masterVolume = value;
        ApplyMasterGain();
    }

    private void SetAudioEffects(bool deaf, bool fadeAudio, bool tinnitus, float targetAttenuation)
    {
        if (_isDeaf == deaf
            && _fadeAudio == fadeAudio
            && (_tinnitusStream is not null) == tinnitus
            && MathF.Abs(_fadeTargetAttenuation - targetAttenuation) < 0.0001f)
        {
            return;
        }

        if (fadeAudio)
        {
            if (_isDeaf != deaf || Math.Abs(_fadeTargetAttenuation - targetAttenuation) > 0.01 || !_fadeAudio)
            {
                _fadeStartAttenuation = _currentAttenuation;
                _fadeTargetAttenuation = targetAttenuation;
                _fadeProgress = 0f;
            }
        }
        else
        {
            _currentAttenuation = targetAttenuation;
            _fadeTargetAttenuation = targetAttenuation;
            _fadeProgress = 1f;
        }

        _isDeaf = deaf;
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
        var deaf = false;
        var targetAttenuation = 1f;
        if (_statusEffects.TryEffectsWithComp<DeafStatusEffectComponent>(target, out var effects))
        {
            foreach (var effect in effects)
            {
                if (!effect.Comp2.Applied && effect.Owner != newlyAppliedEffect)
                    continue;

                deaf = true;

                // The most severe effect wins.
                var isTemporaryVersion = effect.Comp1.FadeAudio || effect.Comp1.Tinnitus;
                var effectAttenuation = isTemporaryVersion
                    ? DeafVolumeMultiplier
                    : 0f;

                if (effectAttenuation < targetAttenuation)
                {
                    targetAttenuation = effectAttenuation;
                    fadeAudio = effect.Comp1.FadeAudio;
                    tinnitus = effect.Comp1.Tinnitus;
                }
                else if (MathF.Abs(effectAttenuation - targetAttenuation) < 0.0001f)
                {
                    fadeAudio |= effect.Comp1.FadeAudio;
                    tinnitus |= effect.Comp1.Tinnitus;
                }
            }
        }

        // Retain the previous fade setting after the last effect so its fade-out can complete.
        if (!deaf)
        {
            fadeAudio = _fadeAudio;
            targetAttenuation = 1f;
        }

        SetAudioEffects(deaf, fadeAudio, tinnitus, targetAttenuation);
    }

    private void ApplyMasterGain()
    {
        _audio.SetMasterGain(_masterVolume * _currentAttenuation);
    }

    private void StartTinnitus()
    {
        var sound = new SoundPathSpecifier(
            TinnitusSoundPath,
            AudioParams.Default.WithLoop(true).WithVolume(TinnitusInitialVolume).WithPitchScale(2.0f));
        _tinnitusStream = _audioSystem.PlayGlobal(sound, Filter.Local(), false);
    }

    private void StopTinnitus()
    {
        _audioSystem.Stop(_tinnitusStream);
        _tinnitusStream = null;
    }

    private void UpdateTinnitusVolume()
    {
        if (_tinnitusStream == null || _masterVolume <= 0f || _currentAttenuation <= 0f)
            return;

        var compensation = 10f * MathF.Log10(1f / _currentAttenuation);
        _audioSystem.SetVolume(_tinnitusStream, TinnitusInitialVolume + 3 * compensation);
    }
}
