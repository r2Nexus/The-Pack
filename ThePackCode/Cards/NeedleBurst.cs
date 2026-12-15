using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using ThePack.ThePackCode.Cards;

namespace ThePack.ThePackCode.Cards;

public class NeedleBurst() : ThePackCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    private const int BASE_SPINE = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<Spine>(IsUpgraded)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState != null)
        {
            for (int i = 0; i < BASE_SPINE; i++)
            {
                var card = CombatState.CreateCard<Blight>(Owner);
                if (IsUpgraded) CardCmd.Upgrade(card);
                CardCmd.PreviewCardPileAdd(
                    await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Random)
                );
            }
        }
        
        var draw = PileType.Draw.GetPile(Owner);
        foreach (var card in draw.Cards.ToList())
        {
            if (card is Spine)
            {
                await CardCmd.AutoPlay(choiceContext, card, null);
            }
        }
    }

    protected override void OnUpgrade()
    {

    }
}