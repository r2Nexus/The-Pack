using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ThePack.ThePackCode.Character;

namespace ThePack.ThePackCode.SingletonModels;

public class WardSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if(player.PlayerCombatState == null || player.PlayerCombatState.Energy <= 0) return;

        var hand = PileType.Hand.GetPile(player);
        foreach (var card in hand.Cards.ToList())
        {
            if (card.Keywords.Contains(PackKeywords.Ward))
            {
                await CardCmd.AutoPlay(choiceContext, card, null);
            }
        }
    }
}