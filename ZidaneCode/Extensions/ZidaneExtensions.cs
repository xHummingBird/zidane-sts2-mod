using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneExtensions
{
    public static bool IsTrance(this Creature creature)
        => creature.HasPower<TrancePower>();
    
    public static class CombatHelpers
    {
        private const string DefaultHitVfxScene =
            "res://Zidane/scenes/vfx.tscn";

        private const string DefaultHitVfx = "hit";

        public const string NoHitVfx = "__NONE__";

        public static async Task ZidaneFakeHit(
            Creature attacker,
            Creature target,
            string? attackSfx = null,
            string? hitSfx = null,
            string? hitVfx = null,
            bool playHitVfx = true)
        {
            if (target == null)
                return;

            if (attackSfx != null)
                SfxCmd.Play(attackSfx);

            if (hitSfx != null)
                SfxCmd.Play(hitSfx);

            var zidane = attacker.Player.Character as Character.Zidane;

            if (playHitVfx)
            {
                zidane.PlayVfxOnTarget(
                    target,
                    DefaultHitVfxScene,
                    hitVfx ?? DefaultHitVfx);
            }

            await CreatureCmd.TriggerAnim(target, "Hit", 0f);

            if (target.Monster?.HasHurtSfx == true)
                SfxCmd.Play(target.Monster.HurtSfx);
        }
    }
}