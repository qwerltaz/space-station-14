using Content.Shared.Research.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared.Lathe;

[RegisterComponent, NetworkedComponent]
public sealed partial class UniformPrinterComponent : Component
{
    /// <summary>
    /// How many saved outfits the printer can hold and the UI displays.
    /// </summary>
    public const int OutfitSaveSlotCount = 3;

    /// <summary>
    /// The recipe used for custom uniforms.
    /// </summary>
    [DataField]
    public ProtoId<LatheRecipePrototype> CustomUniformRecipe = "ClothingUniformCustom";

    /// <summary>
    /// Saved outfits, indexed by UI slot.
    /// </summary>
    [DataField]
    public List<UniformPrinterSavedOutfit> OutfitSaves = new() { new(), new(), new() };
}

[DataDefinition]
public sealed partial class UniformPrinterSavedOutfit
{
    [DataField]
    public bool Saved;

    [DataField]
    public UniformTopStyle TopStyle = UniformTopStyle.Standard;

    [DataField]
    public UniformPattern TopPattern;

    [DataField]
    public UniformBottomStyle BottomStyle = UniformBottomStyle.Pants;

    [DataField]
    public Color TopColor = Color.White;

    [DataField]
    public Color TopPatternColor = Color.White;

    [DataField]
    public Color BottomColor = Color.White;

    /// <summary>
    /// Gets the saved uniform settings, or null when the slot is empty.
    /// </summary>
    public UniformPrinterSettings? GetSettings()
    {
        return Saved
            ? new UniformPrinterSettings(TopStyle, TopPattern, BottomStyle, TopColor, TopPatternColor, BottomColor)
            : null;
    }

    /// <summary>
    /// Saves the selected uniform settings into this outfit slot.
    /// </summary>
    public void Save(UniformPrinterSettings settings)
    {
        Saved = true;
        TopStyle = settings.TopStyle;
        TopPattern = settings.TopPattern;
        BottomStyle = settings.BottomStyle;
        TopColor = settings.TopColor;
        TopPatternColor = settings.TopPatternColor;
        BottomColor = settings.BottomColor;
    }
}
