using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using ThePack.ThePackCode.Character;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Powers;

public class EchoPower() : ThePackPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override int ModifyCardPlayCount(
        CardModel card,
        Creature? target,
        int playCount)
    {
        return card.Owner.Creature != Owner || !IsWard(card) ? playCount : playCount + Amount;
    }

    public override async Task AfterModifyingCardPlayCount(CardModel card)
    {
        Flash();
        await PowerCmd.Remove(this);
    }

    private static bool IsWard(CardModel card)
    {
        return card.Keywords.Contains(PackKeywords.Ward);
    }
}