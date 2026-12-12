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
public class Blight() : ThePackCard(1, CardType.Skill,
    CardRarity.Token, TargetType.AnyEnemy)
{
    private const int BASE_WEAK = 2;
    private const int UPGRADE_WEAK = 1;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new PowerVar<WeakPower>(BASE_WEAK)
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
        await CommonActions.Apply<WeakPower>(choiceContext,this,play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(UPGRADE_WEAK);
    }
}