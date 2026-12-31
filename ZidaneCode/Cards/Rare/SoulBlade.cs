using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Rare;

public class SoulBlade() : ZidaneCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy),
    IThieveryCard
{
    // =============================================================
    // DYNE CONDITION
    // =============================================================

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
    
    public override TargetType TargetType =>
        CanActivateDyne
            ? TargetType.AllEnemies
            : TargetType.AnyEnemy;

    // =============================================================
    // HOVER TIPS
    // =============================================================

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill,
        HoverTipFactory.FromCard<ShiftBreak>(IsUpgraded)
    ];

    // =============================================================
    // DYNAMIC VARS
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<TroublePower>(1)
    ];

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // DYNE: SHIFT BREAK
        if (CanActivateDyne)
        {
            var card =
                CombatState.CreateCard<ShiftBreak>(Owner);

            if (IsUpgraded)
                CardCmd.Upgrade(card);

            card.AddKeyword(CardKeyword.Exhaust);

            await CardCmd.AutoPlay(
                choiceContext,
                card,
                null);

            return;
        }

        var target = play.Target;
        if (target == null)
            return;
        var ownerCreature = Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;
        
        CenterCardCinematic.Start(netId);
        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(ownerCreature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            await Task.Delay(200);
            SfxCmd.Play("res://Zidane/sfx/trance_2.wav", 0.7f);
            zidane.PlayVfxOnTarget(
                target,
                "res://Zidane/scenes/vfx.tscn",
                "soul_blade");
            await Task.Delay(150);
            SfxCmd.Play("res://Zidane/sfx/hit_spin.wav", 0.7f);
            await Task.Delay(50);
        }
        await CommonActions.CardAttack(this, play)
            .WithNoAttackerAnim()
            .Execute(choiceContext);
            
        CenterCardCinematic.End(netId);
            
        if (target.HasPower<ArtifactPower>())
        {
            await PowerCmd.Remove<ArtifactPower>(
                target);
        }
            
        // RANDOM DEBUFF
        Rng rng =
            Owner.RunState.Rng.CombatTargets;

        int selection =
            rng.NextInt(0, 3);

        int amount =
            DynamicVars["TroublePower"].IntValue;

        switch (selection)
        {
            case 0:
                await PowerCmd.Apply<TroublePower>(
                    choiceContext,
                    target,
                    amount,
                    ownerCreature,
                    this);
                break;

            case 1:
                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    target,
                    amount,
                    ownerCreature,
                    this);
                break;

            case 2:
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    target,
                    amount,
                    ownerCreature,
                    this);
                break;
        }
        }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["TroublePower"].UpgradeValueBy(1m);
    }
    
}

