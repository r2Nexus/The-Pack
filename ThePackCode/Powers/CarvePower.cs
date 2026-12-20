using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Powers;

public class CarvePower() : ThePackPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ..HoverTipFactory.FromCardWithCardHoverTips<Totem>()
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner.Player) return;
        Flash();
        var card = CombatState.CreateCard<Totem>(Owner.Player);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand,Owner.Player);
    }
}