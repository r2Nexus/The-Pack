using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Cards;

public class Pouch() : ThePackCard(1, CardType.Power,
    CardRarity.Uncommon, TargetType.Self)
{
    private const int BASE_HAND = 2;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<PouchPower>(BASE_HAND)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<PouchPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}