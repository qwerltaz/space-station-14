using Content.Shared.Research.Prototypes;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared.Lathe;

[RegisterComponent, NetworkedComponent]
public sealed partial class UniformPrinterComponent : Component
{
    /// <summary>
    /// The recipe used for custom uniforms.
    /// </summary>
    [DataField]
    public ProtoId<LatheRecipePrototype> CustomUniformRecipe = "ClothingUniformCustom";
}
