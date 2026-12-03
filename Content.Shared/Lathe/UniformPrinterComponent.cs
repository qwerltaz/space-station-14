using Content.Shared.Research.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared.Lathe;

[RegisterComponent, NetworkedComponent]
public sealed partial class UniformPrinterComponent : Component
{
    /// <summary>
    /// The recipe used for custom uniforms.
    /// </summary>
    [DataField]
    public ProtoId<LatheRecipePrototype> CustomUniformRecipe = "ClothingUniformCustom";

    [DataField]
    public UniformPrinterSavedOutfit OutfitSave1 = new();

    [DataField]
    public UniformPrinterSavedOutfit OutfitSave2 = new();

    [DataField]
    public UniformPrinterSavedOutfit OutfitSave3 = new();
}

[DataDefinition]
[Serializable, NetSerializable]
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

    public UniformPrinterSettings? GetSettings()
    {
        return Saved
            ? new UniformPrinterSettings(TopStyle, TopPattern, BottomStyle, TopColor, TopPatternColor, BottomColor)
            : null;
    }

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
