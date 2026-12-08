using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using ThePack.ThePackCode.Character;
using ThePack.ThePackCode.Extensions;

namespace ThePack.ThePackCode.Potions;

[Pool(typeof(ThePackPotionPool))]
public abstract class ThePackPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}