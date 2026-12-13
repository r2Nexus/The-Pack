using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Cards;

public class Echoes() : ThePackCard(-1, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<EchoPower>()
    ];

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int x = ResolveEnergyXValue();
        if (IsUpgraded) x++;
        await CommonActions.ApplySelf<EchoPower>(choiceContext, this, x);
    }

    protected override void OnUpgrade()
    {

    }
}