using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using ThePack.ThePackCode.Cards;
using ThePack.ThePackCode.Character;

namespace ThePack.ThePackCode.Cards;

[Pool(typeof(TokenCardPool))]
public class Spine() : ThePackCard(1, CardType.Attack,
    CardRarity.Token, TargetType.AnyEnemy)
{
    private const decimal BASE_DAMAGE = 5;
    private const decimal UPGRADE_DAMAGE = 2;
    
    private const decimal BASE_INCREASE = 3;
    private const decimal UPGRADE_INCREASE = 1;
    
    private decimal _extraDamage;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_DAMAGE,ValueProp.Move),
        new DynamicVar("Increase",BASE_INCREASE)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Retain,
        PackKeywords.Ward
    ];


    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play)
            .WithHitVfxNode(target =>
                NShivThrowVfx.Create(Owner.Creature, target, Colors.Yellow))
            .Execute(choiceContext);
        if (Owner.PlayerCombatState != null)
        {
            var spines = Owner.PlayerCombatState.AllCards.OfType<Spine>();
            foreach (var spine in spines)
            {
                spine.BuffFromSpinePlay(DynamicVars["Increase"].BaseValue);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPGRADE_DAMAGE);
        DynamicVars["Increase"].UpgradeValueBy(UPGRADE_INCREASE);
    }

    private void BuffFromSpinePlay(Decimal extraDamage)
    {
        DamageVar damage = DynamicVars.Damage;
        damage.BaseValue += extraDamage;
        _extraDamage += extraDamage;
    }
}