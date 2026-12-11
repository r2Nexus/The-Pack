using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Character;

namespace ThePack.ThePackCode.Cards;

[Pool(typeof(TokenCardPool))]
public class SproutNecklace() : ThePackCard(1,
    CardType.Skill, CardRarity.Token,
    TargetType.Self)
{
    private const int BASE_ENERGY = 1;
    private const decimal UPGRADE_ENERGY = 1;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new EnergyVar(BASE_ENERGY),
        new PowerVar<EnergyNextTurnPower>(BASE_ENERGY)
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
        await CommonActions.ApplySelf<EnergyNextTurnPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(UPGRADE_ENERGY);
        DynamicVars.Power<EnergyNextTurnPower>().UpgradeValueBy(UPGRADE_ENERGY);
    }
}