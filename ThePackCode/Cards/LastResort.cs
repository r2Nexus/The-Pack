using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;

namespace ThePack.ThePackCode.Cards;

public class LastResort() : ThePackCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    private const decimal BASE_BLOCK = 12;
    private const decimal UPGRADE_BLOCK = 5;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new BlockVar(BASE_BLOCK,ValueProp.Move)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<Scar>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);

        if (CombatState != null)
        {
            var card = CombatState.CreateCard<Scar>(Owner);
            CardCmd.PreviewCardPileAdd(
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, Owner)
                );
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPGRADE_BLOCK);
    }
}