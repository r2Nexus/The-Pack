using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Powers;

public class PouchPower() : ThePackPower, IMaxHandSizeModifier
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public int ModifyMaxHandSize(Player player, int amount)
    {
        if (player != Owner.Player)
            return amount;
        return amount + Amount;
    }
}