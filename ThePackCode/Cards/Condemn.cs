using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Cards;

public class Condemn() : ThePackCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private const int BASE_CONDEMN = 4;
    private const int UPGRADE_CONDEMN = 3;
    
    private const int BASE_BLIGHT = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<CondemnPower>(BASE_CONDEMN)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<Blight>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<CondemnPower>(choiceContext,this,play);
        
        if (CombatState != null)
        {
            for (int i = 0; i < BASE_BLIGHT; i++)
            {
                var card = CombatState.CreateCard<Blight>(Owner);
                CardCmd.PreviewCardPileAdd(
                    await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Random)
                );
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<CondemnPower>().UpgradeValueBy(UPGRADE_CONDEMN);
    }
}