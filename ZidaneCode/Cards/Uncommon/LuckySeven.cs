using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class LuckySeven() : ZidaneCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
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

    // =============================================================
    // LUCKY HP
    // =============================================================

    private bool IsLuckyHp =>
        Owner?.Creature != null &&
        Owner.Creature.CurrentHp.ToString().Contains('7');

    protected override bool ShouldGlowGoldInternal =>
        CanActivateDyne || IsLuckyHp;

    // =============================================================
    // HOVER TIPS
    // =============================================================

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill,
        HoverTipFactory.FromCard<Solution>(IsUpgraded)
    ];

    // =============================================================
    // DYNAMIC VARS
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            7m,
            ValueProp.Unblockable |
            ValueProp.Unpowered |
            ValueProp.Move)
    ];

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // =========================================================
        // DYNE: SOLUTION 9
        // =========================================================

        if (CanActivateDyne)
        {
            var card =
                CombatState.CreateCard<Solution>(Owner);

            if (IsUpgraded)
                CardCmd.Upgrade(card);

            card.AddKeyword(CardKeyword.Exhaust);

            await CardCmd.AutoPlay(
                choiceContext,
                card,
                play.Target);

            return;
        }

        if (play.Target == null)
            return;

        var ownerCreature = Owner?.Creature;

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomPhrase();
                zidane.PlayAnimation(ownerCreature, "cast");
                SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
                SfxCmd.Play("res://Zidane/sfx/from_killia/fire_charge.wav");
                zidane.PlayVfxOnTarget(
                    play.Target,
                    "res://Zidane/scenes/vfx.tscn",
                    "lucky");
                await Task.Delay(400);
                SfxCmd.Play("res://Zidane/sfx/from_killia/fire_impact (2).wav", 1.1f);
                await Task.Delay(67);
            }

            // =====================================================
            // FIXED DAMAGE
            // =====================================================

            decimal damage =
                IsLuckyHp ? 17m : 7m;

            await DamageCmd.Attack(damage)
                .WithValueProp(ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move)
                .FromCard(this, play)
                .Targeting(play.Target)
                .Execute(choiceContext);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}