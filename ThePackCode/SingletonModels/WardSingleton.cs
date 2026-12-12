using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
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
                var node = NCard.FindOnTable(card);

                if (node != null)
                {
                    var vfx = NCardTransformShineVfx.Create(node, card, null);

                    if (vfx != null)
                        TaskHelper.RunSafely(vfx.PlayShineAndReveal());
                }
                await CardCmd.AutoPlay(choiceContext, card, null);
            }
        }
    }
}