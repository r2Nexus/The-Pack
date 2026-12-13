using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Character;

namespace ThePack.ThePackCode.Cards;

[Pool(typeof(TokenCardPool))]
public class Scar() : ThePackCard(0, CardType.Attack,
    CardRarity.Token, TargetType.Self)
{
    private const decimal BASE_DAMAGE = 4;
    
    public override int MaxUpgradeLevel => 0;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DamageVar(BASE_DAMAGE,ValueProp.Move)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => 
    [
        CardKeyword.Retain,
        PackKeywords.Ward,
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_bloody_impact");
        var child = NScratchVfx.Create(Owner.Creature, false);
        if (child != null)
            NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(child);
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars.Damage, this, play);
    }

    protected override void OnUpgrade()
    {

    }
}