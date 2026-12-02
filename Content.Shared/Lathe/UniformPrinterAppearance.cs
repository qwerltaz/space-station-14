namespace Content.Shared.Lathe;

/// <summary>
/// Maps uniform printer options to the procedural clothing sprite states.
/// </summary>
public static class UniformPrinterAppearance
{
    /// <summary>Sprite map key for the top base layer.</summary>
    public const string TorsoLayer = "torso";

    /// <summary>Sprite map key for the bottom base layer.</summary>
    public const string LegLayer = "leg";

    /// <summary>Sprite map key for the top decoration layer.</summary>
    public const string DecorLayer = "decor";

    /// <summary>Sprite map key for the top overlay layer.</summary>
    public const string OverlayLayer = "overlay";

    /// <summary>Procedural sprite state used to hide a layer.</summary>
    public const string NoLayerState = "mask_null";

    /// <summary>
    /// Returns the number of patterns available for a top style.
    /// </summary>
    public static int GetTopPatternCount(UniformTopStyle style)
    {
        return style switch
        {
            UniformTopStyle.Sleeveless => (int)UniformPattern.Pattern10,
            UniformTopStyle.Standard => (int)UniformPattern.Pattern9,
            UniformTopStyle.Bra => (int)UniformPattern.Pattern5,
            UniformTopStyle.Shirt => (int)UniformPattern.Pattern3,
            _ => 0,
        };
    }

    /// <summary>
    /// Gets the sprite states for a uniform and rejects option combinations without matching sprites.
    /// </summary>
    public static bool TryGetLayerStates(
        UniformPrinterSettings settings,
        out string torso,
        out string leg,
        out string decor,
        out string overlay)
    {
        torso = NoLayerState;
        leg = string.Empty;
        decor = NoLayerState;
        overlay = NoLayerState;

        switch (settings.TopStyle)
        {
            case UniformTopStyle.None when settings.TopPattern == UniformPattern.None:
                break;
            case UniformTopStyle.Sleeveless:
                torso = "base_torso_armless";
                if (!TryGetPatternState(settings, "decor_torso_armless", out decor))
                    return false;
                break;
            case UniformTopStyle.Standard:
                torso = "base_torso_standard";
                if (!TryGetPatternState(settings, "decor_torso_standard", out decor))
                    return false;
                break;
            case UniformTopStyle.Bra:
                torso = "base_torso_bra";
                if (!TryGetPatternState(settings, "decor_torso_bra", out decor))
                    return false;
                break;
            case UniformTopStyle.Shirt:
                decor = "base_torso_shirt";
                if (settings.TopPattern != UniformPattern.None
                    && !TryGetPatternState(settings, "decor_torso_shirt", out overlay))
                    return false;
                break;
            default:
                return false;
        }

        leg = settings.BottomStyle switch
        {
            UniformBottomStyle.Pants => "base_leg_standard",
            UniformBottomStyle.Shorts => "base_leg_short",
            UniformBottomStyle.Skirt => "base_leg_skirt",
            UniformBottomStyle.LongSkirt => "base_leg_skirt_long",
            _ => string.Empty,
        };

        return leg.Length > 0;
    }

    /// <summary>
    /// Gets the color applied to the top's base decorative layer.
    /// </summary>
    public static Color? GetDecorColor(UniformPrinterSettings settings)
    {
        return settings.TopStyle switch
        {
            UniformTopStyle.None => null,
            UniformTopStyle.Shirt => settings.TopColor,
            _ => settings.TopPatternColor,
        };
    }

    /// <summary>
    /// Returns whether all selected colors are finite and use normalized RGBA channels.
    /// </summary>
    public static bool HasValidColors(UniformPrinterSettings settings)
    {
        return IsValidColor(settings.TopColor)
               && IsValidColor(settings.TopPatternColor)
               && IsValidColor(settings.BottomColor);
    }

    private static bool TryGetPatternState(UniformPrinterSettings settings, string prefix, out string state)
    {
        var pattern = (int)settings.TopPattern;
        if (pattern == (int)UniformPattern.None)
        {
            state = NoLayerState;
            return true;
        }

        if (pattern > GetTopPatternCount(settings.TopStyle))
        {
            state = string.Empty;
            return false;
        }

        state = $"{prefix}{pattern}";
        return true;
    }

    private static bool IsValidColor(Color color)
    {
        return float.IsFinite(color.R)
               && color.R is >= 0 and <= 1
               && float.IsFinite(color.G) && color.G is >= 0 and <= 1
               && float.IsFinite(color.B) && color.B is >= 0 and <= 1
               && float.IsFinite(color.A) && color.A is >= 0 and <= 1;
    }
}
