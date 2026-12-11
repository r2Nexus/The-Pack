using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;

namespace ThePack.ThePackCode.Cards;

public class Cover() : ThePackCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    private const decimal BASE_BLOCK = 8;
    private const decimal UPGRADE_BLOCK = 3;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new BlockVar(BASE_BLOCK,ValueProp.Move)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<Totem>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);

        if (CombatState != null)
        {
            var card = CombatState.CreateCard<Totem>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand,Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPGRADE_BLOCK);
    }
}