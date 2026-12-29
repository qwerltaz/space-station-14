using Content.Shared.Speech.Deafness;
using Content.Shared.StatusEffectNew;
using Robust.Client.Audio;
using Robust.Client.Player;
using Robust.Shared;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Configuration;
using Robust.Shared.Player;

namespace Content.Client.Speech.EntitySystems;

/// <summary>
/// Applies the local audio effects of deaf status effects.
/// </summary>
public sealed partial class ClientDeafStatusEffectSystem : DeafStatusEffectSystem
{
    private const float DeafVolumeMultiplier = 0.3f;
    private const float DeafLowpassAmount = 0.85f;
    private const float TinnitusInitialVolume = -10f;
    private const string TinnitusSoundPath = "/Audio/Effects/RingtoneNotes/a.ogg";

    [Dependency] private IAudioManager _audio = default!;
    [Dependency] private AudioSystem _audioSystem = default!;
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private StatusEffectsSystem _statusEffects = default!;

    private bool _fadeAudio;
    private float _fadeAudioDuration = 5f;
    private bool _fadeTinnitus;
    private float _tinnitusFadeDuration = 10f;
    private bool _isDeaf;
    private float _masterVolume = 1f;
    private float _attenuation = 1f;
    private float _attenuationStart = 1f;
    private float _attenuationTarget = 1f;
    private float _deafFadeProgress = 1f;
    private float _lowpass;
    private float _lowpassStart;
    private float _lowpassTarget;
    private float _tinnitusFade;
    private float _tinnitusFadeTarget;
    private Entity<AudioComponent>? _tinnitusStream;

    public override void Initialize()
    {
        base.Initialize();

        Subs.CVar(_configuration, CVars.AudioMasterVolume, OnMasterVolumeChanged, true);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        UpdateDeafFade(frameTime);
        UpdateTinnitusFade(frameTime);

        if (MathF.Abs(_audio.BaseGain - _masterVolume * _attenuation) > 0.0001f)
            ApplyMasterGain();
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
        SetAudioEffects(false, false, 0f, false, 0f, false, 1f);
    }

    private void OnMasterVolumeChanged(float value)
    {
        _masterVolume = value;
        ApplyMasterGain();
    }

    private void SetAudioEffects(
        bool deaf,
        bool fadeAudio,
        float fadeAudioDuration,
        bool fadeTinnitus,
        float tinnitusFadeDuration,
        bool tinnitus,
        float targetAttenuation)
    {
        var lowpassTarget = deaf && targetAttenuation > 0f ? DeafLowpassAmount : 0f;

        if (fadeAudio)
        {
            if (_isDeaf != deaf || MathF.Abs(_attenuationTarget - targetAttenuation) > 0.01f || !_fadeAudio)
            {
                _attenuationStart = _attenuation;
                _attenuationTarget = targetAttenuation;
                _lowpassStart = _lowpass;
                _lowpassTarget = lowpassTarget;
                _deafFadeProgress = 0f;
            }
        }
        else
        {
            _attenuation = targetAttenuation;
            _attenuationTarget = targetAttenuation;
            _lowpass = lowpassTarget;
            _lowpassTarget = lowpassTarget;
            _deafFadeProgress = 1f;
        }

        _isDeaf = deaf;
        _fadeAudio = fadeAudio;
        _fadeAudioDuration = fadeAudioDuration;
        _fadeTinnitus = fadeTinnitus;
        _tinnitusFadeDuration = tinnitusFadeDuration;

        if (tinnitus)
        {
            if (_tinnitusStream is null)
                StartTinnitus();

            _tinnitusFadeTarget = 1f;
        }
        else if (_tinnitusStream is not null)
        {
            if (fadeTinnitus)
                _tinnitusFadeTarget = 0f;
            else
                StopTinnitus();
        }

        ApplyMasterGain();
        _audio.SetMasterLowpass(_lowpass);
        UpdateTinnitusVolume();
    }

    private void UpdateDeafStatus(EntityUid target, EntityUid? newlyAppliedEffect = null)
    {
        if (_player.LocalEntity != target)
            return;

        var fadeAudio = false;
        var fadeAudioDuration = 0f;
        var fadeTinnitus = false;
        var tinnitusFadeDuration = 0f;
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
                var isTemporaryVersion = effect.Comp1.FadeAudio || effect.Comp1.FadeTinnitus || effect.Comp1.Tinnitus;
                var effectAttenuation = isTemporaryVersion
                    ? DeafVolumeMultiplier
                    : 0f;

                if (effectAttenuation < targetAttenuation)
                {
                    targetAttenuation = effectAttenuation;
                    fadeAudio = effect.Comp1.FadeAudio;
                    fadeAudioDuration = effect.Comp1.FadeDuration;
                    fadeTinnitus = effect.Comp1.FadeTinnitus;
                    tinnitusFadeDuration = effect.Comp1.TinnitusFadeDuration;
                    tinnitus = effect.Comp1.Tinnitus;
                }
                else if (MathF.Abs(effectAttenuation - targetAttenuation) < 0.0001f)
                {
                    fadeAudio |= effect.Comp1.FadeAudio;
                    fadeAudioDuration = MathF.Max(fadeAudioDuration, effect.Comp1.FadeDuration);
                    fadeTinnitus |= effect.Comp1.FadeTinnitus;
                    tinnitusFadeDuration = MathF.Max(tinnitusFadeDuration, effect.Comp1.TinnitusFadeDuration);
                    tinnitus |= effect.Comp1.Tinnitus;
                }
            }
        }

        // Retain the previous fade settings after the last effect so its fade-out can complete.
        if (!deaf)
        {
            fadeAudio = _fadeAudio;
            fadeAudioDuration = _fadeAudioDuration;
            fadeTinnitus = _fadeTinnitus;
            tinnitusFadeDuration = _tinnitusFadeDuration;
            targetAttenuation = 1f;
        }

        SetAudioEffects(deaf,
            fadeAudio,
            fadeAudioDuration,
            fadeTinnitus,
            tinnitusFadeDuration,
            tinnitus,
            targetAttenuation);
    }

    private void UpdateDeafFade(float frameTime)
    {
        if (_deafFadeProgress >= 1f)
            return;

        var step = _fadeAudioDuration <= 0f ? 1f : frameTime / _fadeAudioDuration;
        _deafFadeProgress = MathF.Min(1f, _deafFadeProgress + step);
        _attenuation = _attenuationStart + (_attenuationTarget - _attenuationStart) * _deafFadeProgress;
        _lowpass = _lowpassStart + (_lowpassTarget - _lowpassStart) * _deafFadeProgress;
        ApplyMasterGain();
        _audio.SetMasterLowpass(_lowpass);
        UpdateTinnitusVolume();
    }

    private void ApplyMasterGain()
    {
        _audio.SetMasterGain(_masterVolume * _attenuation);
    }

    private void StartTinnitus()
    {
        var sound = new SoundPathSpecifier(
            TinnitusSoundPath,
            AudioParams.Default.WithLoop(true).WithVolume(TinnitusInitialVolume).WithPitchScale(4.0f));
        _tinnitusStream = _audioSystem.PlayGlobal(sound, Filter.Local(), false);
        _tinnitusStream?.Comp.IgnoreMasterLowpass = true;

        _tinnitusFade = _fadeTinnitus ? 0f : 1f;
        UpdateTinnitusVolume();
    }

    private void StopTinnitus()
    {
        _audioSystem.Stop(_tinnitusStream);
        _tinnitusStream = null;
        _tinnitusFade = 0f;
        _tinnitusFadeTarget = 0f;
    }

    private void UpdateTinnitusFade(float frameTime)
    {
        if (_tinnitusStream is null || Math.Abs(_tinnitusFade - _tinnitusFadeTarget) < 0.0001)
            return;

        var step = _tinnitusFadeDuration <= 0f ? 1f : frameTime / _tinnitusFadeDuration;
        if (_tinnitusFade < _tinnitusFadeTarget)
            _tinnitusFade = MathF.Min(_tinnitusFadeTarget, _tinnitusFade + step);
        else
            _tinnitusFade = MathF.Max(_tinnitusFadeTarget, _tinnitusFade - step);

        if (_tinnitusFade <= 0f)
        {
            StopTinnitus();
            return;
        }

        UpdateTinnitusVolume();
    }

    private void UpdateTinnitusVolume()
    {
        if (_tinnitusStream is null || _masterVolume <= 0f || _attenuation <= 0f)
            return;

        var volume = TinnitusInitialVolume - SharedAudioSystem.GainToVolume(_attenuation);

        if (_tinnitusFade < 1f)
            volume += SharedAudioSystem.GainToVolume(_tinnitusFade);

        _audioSystem.SetVolume(_tinnitusStream, volume);
    }
}
