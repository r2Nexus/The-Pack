using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ThePack.ThePackCode.Cards;

namespace ThePack.ThePackCode.Cards;

public class Ruminate() : ThePackCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    private const int BASE_DRAW = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(BASE_DRAW)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<SproutNecklace>(IsUpgraded)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Draw(this, choiceContext);
        
        if (CombatState != null)
        {
            var card = CombatState.CreateCard<SproutNecklace>(Owner);
            if (IsUpgraded) CardCmd.Upgrade(card);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand,Owner);
        }
    }

    protected override void OnUpgrade()
    {

    }
}