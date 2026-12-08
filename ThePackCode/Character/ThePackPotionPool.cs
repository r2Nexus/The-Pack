using BaseLib.Abstracts;
using ThePack.ThePackCode.Extensions;
using Godot;

namespace ThePack.ThePackCode.Character;

public class ThePackPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => ThePack.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}