using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Character;

namespace ThePack.ThePackCode.Cards;

public class Savagery() : ThePackCard(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    private const string CALCULATED_HITS_KEY = "CalculatedHits";

    private const decimal BASE_DAMAGE = 6m;
    private const decimal UPGRADE_DAMAGE = 2m;

    private const int BASE_HITS = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BASE_DAMAGE, ValueProp.Move),
        new CalculationBaseVar(BASE_HITS),
        new CalculationExtraVar(1m),
        new CalculatedHitCountVar(CALCULATED_HITS_KEY)
            .WithMultiplier((card, _) =>
                CountWards(card.Owner))
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this,play)
            .WithHitCount(BASE_HITS + CountWards(play.Player))
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPGRADE_DAMAGE);
    }

    private static int CountWards(Player player)
    {
        int count = 0;
        
        var hand = PileType.Hand.GetPile(player).Cards;
        foreach (var card in hand)
        {
            if (card.Keywords.Contains(PackKeywords.Ward)) count++;
        }
        return count;
    }
}