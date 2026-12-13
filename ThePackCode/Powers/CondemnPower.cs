using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Powers;

namespace ThePack.ThePackCode.Powers;

public class CondemnPower:TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<Condemn>();
    protected override bool IsPositive => false;
    
}