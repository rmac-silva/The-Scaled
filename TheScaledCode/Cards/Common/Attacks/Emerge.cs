using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using TheScaled.TheScaledCode.Modifiers;

namespace TheScaled.TheScaledCode.Cards;

  
[Pool(typeof(TokenCardPool))]
public class Emerge : CustomCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar(10m, MegaCrit.Sts2.Core.ValueProps.ValueProp.Move),
        ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Submerge>(base.IsUpgraded)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override string CustomPortraitPath => "res://TheScaled/images/card_portraits/big/emerge.png";

    public Emerge()
        : base(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        ArgumentNullException.ThrowIfNull(base.CombatState);
        
        await DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this,cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        CardModel cardModel = base.CombatState.CreateCard<Submerge>(base.Owner);
        if(IsUpgraded)
        {
            CardCmd.Upgrade(cardModel);
        }
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Discard, Owner,CardPilePosition.Random));
    }

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if(card == this)
        {
            if(MuddiedMod.CanAfflictMuddied(card))
            {
                CardModifier.AddModifier<MuddiedMod>(card);
            }
        }


        return;
    }


    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }

    
}
