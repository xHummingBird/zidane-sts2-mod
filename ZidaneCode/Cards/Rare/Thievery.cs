using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Thievery()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies),
        IThieveryCard
{
    private static int GetStealCount(CardModel card)
    {
        if (card.Owner == null)
            return 0;

        return CombatManager.Instance.History.CardPlaysFinished.Count(
            entry =>
                entry.CardPlay.Card.Owner == card.Owner &&
                entry.CardPlay.Card is IStealCard);
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill,
        HoverTipFactory.FromCard<GrandLethal>(IsUpgraded),
    ];
    

    private bool HasPlayedDyneThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IDyneCard);

    private bool CanActivateDyne =>
        !IsCanonical &&
        Owner?.Creature.HasPower<TrancePower>() == true &&
        !HasPlayedDyneThisTurn;

    protected override bool ShouldGlowGoldInternal =>
        CanActivateDyne;

    // =============================================================
    // DYNAMIC DAMAGE
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(10m),
        new ExtraDamageVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                static (CardModel card, Creature? target) =>
                    GetStealCount(card))
    ];

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CanActivateDyne)
        {
            var card = CombatState.CreateCard<GrandLethal>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(card);
            card.AddKeyword(CardKeyword.Exhaust);
            await CardCmd.AutoPlay(choiceContext, card, null);
            return;
        }

        var enemies = CombatState.HittableEnemies;
        var ownerCreature = Owner?.Creature;
        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(ownerCreature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            await Task.Delay(200);
            zidane.PlayVfxOnTarget(
                enemies[0],
                "res://Zidane/scenes/vfx.tscn",
                "thievery");
            await Task.Delay(300);
            SfxCmd.Play("res://Zidane/sfx/energy_hit.wav", 0.7f);
            await Task.Delay(250);
            SfxCmd.Play("res://Zidane/sfx/from_killia/fire_impact (1).wav", 1.1f);
            await Task.Delay(100);
        }
        await CommonActions.CardAttack(this, play.Target)
            .BeforeDamage(async delegate
            {
                var targets = base.CombatState.HittableEnemies;
                SfxCmd.Play("event:/sfx/characters/attack_fire");
                foreach (var target in targets)
                {
                    var vfx = NGroundFireVfx.Create(target);
                    if (vfx != null)
                    {
                        NCombatRoom.Instance.CombatVfxContainer.AddChildSafely(vfx);
                    }
                }
            })
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}