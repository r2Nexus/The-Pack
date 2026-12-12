using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;

namespace ThePack.ThePackCode.Cards;

public class Empower() : ThePackCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    private const decimal BASE_DAMAGE = 4;
    private const decimal UPGRADE_DAMAGE = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BASE_DAMAGE,ValueProp.Move)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VigorPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var attack = await CommonActions.CardAttack(this, play)
            .Execute(choiceContext);

        var damageDealt = attack.Results
            .SelectMany(r => r)
            .Sum(r => r.TotalDamage);

        await CommonActions.ApplySelf<VigorPower>(choiceContext, this, damageDealt);
    }

    protected override void OnUpgrade()
    {
        
    }
}