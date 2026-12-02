using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheScaled.TheScaledCode.Cards;

  
public class MuckRain : TheScaledCard
{
    public MuckRain() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust),HoverTipFactory.FromCard<Mud>()];


    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(7m),
		new ExtraDamageVar(7m),
		new CalculatedDamageVar(ValueProp.Move).WithMultiplier(static (CardModel card, Creature? _) => CombatManager.Instance.History.CardPlaysFinished.Count(cardPlay => cardPlay.CardPlay.Card is Mud && cardPlay.CardPlay.Card.Owner == card.Owner)),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
		await DamageCmd
            .Attack(base.DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(base.CombatState!)
			.Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.CalculationBase.UpgradeValueBy(3);
        base.DynamicVars.ExtraDamage.UpgradeValueBy(3);
    }

    


}