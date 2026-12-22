using System;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneAttackAnimations
{
    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }
    
    public static async Task<AttackCommand> DashThrough(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play,
        decimal damage)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                var enemies = card.CombatState.HittableEnemies;

                if (enemies.Count > 0)
                {
                    var lastEnemy = enemies[^1];

                    AudioHelper.PlayRandomAttack();

                    // 0.00s: Start dash through last enemy.
                    _ = zidane.DashTo(
                        creature,
                        lastEnemy,
                        durationSeconds: 0.3f,
                        distance: -250f,
                        overrideAnim: "dash");

                    // 0.10s: Switch to attack animation.
                    await Task.Delay(100);

                    zidane.PlayAnimation(
                        creature,
                        "attack");

                    // 0.25s: Swing sound.
                    await Task.Delay(150);

                    zidane.PlaySwingSfx(creature);

                    // 0.30s: Hit VFX and damage.
                    await Task.Delay(50);

                    foreach (var enemy in enemies)
                    {
                        zidane.PlayHitVfx(
                            creature,
                            enemy);
                    }

                    AttackCommand attack =
                        await DamageCmd.Attack(damage)
                            .WithValueProp(ValueProp.Move)
                            .FromCard(card, play)
                            .TargetingAllOpponents(card.CombatState)
                            .WithNoAttackerAnim()
                            .Execute(context);

                    await Task.Delay(50);

                    await zidane.Retreat(
                        creature,
                        duration: 0.2f);

                    await Task.Delay(50);

                    return attack;
                }
            }

            // Fallback
            return await DamageCmd.Attack(damage)
                .WithValueProp(ValueProp.Move)
                .FromCard(card, play)
                .TargetingAllOpponents(card.CombatState)
                .WithNoAttackerAnim()
                .Execute(context);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    public static async Task<AttackCommand> Strike(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play,
        int hitCount = 1,
        bool stealVfx = false)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            AttackCommand attack;

            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomAttack();

                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 250f;

                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    0.2f,
                    distance,
                    false,
                    "attack");

                await Task.Delay(150);

                zidane.PlaySwingSfx(creature);

                await Task.Delay(50);

                zidane.PlayHitVfx(
                    creature,
                    play.Target);

                if (stealVfx)
                {
                    SfxCmd.Play(PlayerCmd.goldMediumSfx);

                    VfxCmd.PlayOnCreatureCenter(
                        play.Target,
                        VfxCmd.coinExplosionRegularPath);
                }

                attack = await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: hitCount)
                    .Execute(context);

                await Task.Delay(50);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);
            }
            else
            {
                attack = await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: hitCount)
                    .Execute(context);
            }

            return attack;
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    public static async Task Swift(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomAttack();

                int hitIndex = 0;
                Creature? currentTarget = null;

                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 200f;

                var timer = Stopwatch.StartNew();

                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "swift");

                Task sounds = PlaySwiftSounds(
                    timer,
                    zidane,
                    creature);

                await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: 2)
                    .WithNoAttackerAnim()
                    .WithWaitBeforeHit(0f, 0f)
                    .WithHitVfxNode(target =>
                    {
                        currentTarget = target;
                        return null;
                    })
                    .BeforeDamage(async () =>
                    {
                        hitIndex++;

                        await WaitUntil(
                            timer,
                            hitIndex == 1 ? 200 : 400);

                        if (currentTarget != null)
                        {
                            zidane.PlayVfxOnTarget(
                                currentTarget,
                                "res://Zidane/scenes/vfx.tscn",
                                "hit_trance");
                        }
                    })
                    .Execute(context);

                await sounds;

                await WaitUntil(timer, 600);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);
            }
            else
            {
                await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: 2)
                    .Execute(context);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task<AttackCommand> Rumble(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                bool isTrance =
                    creature.HasPower<TrancePower>();

                float distance =
                    isTrance ? 350f : 250f;

                int[] swingTimes =
                    isTrance
                        ? [150, 367, 617]
                        : [150, 350, 800];

                int[] hitTimes =
                    isTrance
                        ? [200, 417, 667]
                        : [200, 400, 850];

                int phraseTime =
                    isTrance ? 550 : 750;

                int retreatTime =
                    isTrance ? 950 : 1100;

                int hitIndex = 0;
                Creature? currentTarget = null;

                var timer = Stopwatch.StartNew();

                AudioHelper.PlayRandomAttack();

                // DASH WITH RUMBLE ANIMATION
                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "rumble");

                // SWING SOUNDS AND PHRASE
                Task sounds = PlayRumbleSounds(
                    timer,
                    zidane,
                    creature,
                    swingTimes,
                    phraseTime);

                // THREE-HIT ATTACK
                AttackCommand attack =
                    await CommonActions.CardAttack(
                            card,
                            play,
                            hitCount: 3)
                        .WithNoAttackerAnim()
                        .WithWaitBeforeHit(0f, 0f)
                        .WithHitVfxNode(target =>
                        {
                            currentTarget = target;
                            return null;
                        })
                        .BeforeDamage(async () =>
                        {
                            hitIndex++;

                            int index = Math.Min(
                                hitIndex - 1,
                                hitTimes.Length - 1);

                            await WaitUntil(
                                timer,
                                hitTimes[index]);

                            if (currentTarget != null)
                            {
                                zidane.PlayHitVfx(
                                    creature,
                                    currentTarget);
                            }
                        })
                        .Execute(context);

                await sounds;

                await WaitUntil(
                    timer,
                    retreatTime);

                // RETREAT
                if (isTrance)
                {
                    await zidane.Retreat(
                        creature,
                        duration: 0.2f);
                }
                else
                {
                    await zidane.Retreat(
                        creature,
                        duration: 0.25f,
                        animation: "rumble");
                }

                await Task.Delay(50);

                return attack;
            }

            // FALLBACK
            return await CommonActions.CardAttack(
                    card,
                    play,
                    hitCount: 3)
                .Execute(context);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    private static async Task PlaySwiftSounds(
        Stopwatch timer,
        Character.Zidane zidane,
        Creature creature)
    {
        await WaitUntil(timer, 150);
        zidane.PlaySwingSfx(creature);

        await WaitUntil(timer, 350);
        zidane.PlaySwingSfx(creature);
    }
    
    private static async Task PlayRumbleSounds(
        Stopwatch timer,
        Character.Zidane zidane,
        Creature creature,
        int[] swingTimes,
        int phraseTime)
    {
        await WaitUntil(timer, swingTimes[0]);
        zidane.PlaySwingSfx(creature);

        await WaitUntil(timer, swingTimes[1]);
        zidane.PlaySwingSfx(creature);

        await WaitUntil(timer, phraseTime);
        AudioHelper.PlayRandomPhrase();

        await WaitUntil(timer, swingTimes[2]);
        zidane.PlaySwingSfx(creature);
    }
    
    public static async Task<AttackCommand> Combo(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                bool isTrance =
                    creature.HasPower<TrancePower>();

                float distance =
                    isTrance ? 350f : 200f;

                int[] swingTimes =
                    isTrance
                        ? [150, 367, 617, 1017]
                        : [150, 350, 583, 1133];

                int[] hitTimes =
                    isTrance
                        ? [200, 417, 667, 1067]
                        : [200, 400, 633, 1183];

                int phraseTime =
                    isTrance ? 867 : 1017;

                int retreatTime =
                    isTrance ? 1250 : 1450;

                int hitIndex = 0;
                Creature? currentTarget = null;

                var timer = Stopwatch.StartNew();

                AudioHelper.PlayRandomAttack();

                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "combo");

                Task sounds = PlayComboSounds(
                    timer,
                    zidane,
                    creature,
                    swingTimes,
                    phraseTime);

                AttackCommand attack =
                    await CommonActions.CardAttack(
                            card,
                            play,
                            hitCount: 4)
                        .WithNoAttackerAnim()
                        .WithWaitBeforeHit(0f, 0f)
                        .WithHitVfxNode(target =>
                        {
                            currentTarget = target;
                            return null;
                        })
                        .BeforeDamage(async () =>
                        {
                            hitIndex++;

                            int index = Math.Min(
                                hitIndex - 1,
                                hitTimes.Length - 1);

                            await WaitUntil(
                                timer,
                                hitTimes[index]);

                            if (currentTarget != null)
                            {
                                zidane.PlayVfxOnTarget(
                                    currentTarget,
                                    "res://Zidane/scenes/vfx.tscn",
                                    "hit_trance");
                            }
                        })
                        .Execute(context);

                await sounds;

                await WaitUntil(
                    timer,
                    retreatTime);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);

                return attack;
            }

            return await CommonActions.CardAttack(
                    card,
                    play,
                    hitCount: 4)
                .Execute(context);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    private static async Task PlayComboSounds(
        Stopwatch timer,
        Character.Zidane zidane,
        Creature creature,
        int[] swingTimes,
        int phraseTime)
    {
        Task swings = PlayComboSwings(
            timer,
            zidane,
            creature,
            swingTimes);

        Task phrase = PlayComboPhrase(
            timer,
            phraseTime);

        await Task.WhenAll(swings, phrase);
    }

    private static async Task PlayComboSwings(
        Stopwatch timer,
        Character.Zidane zidane,
        Creature creature,
        int[] swingTimes)
    {
        foreach (int time in swingTimes)
        {
            await WaitUntil(timer, time);
            zidane.PlaySwingSfx(creature);
        }
    }

    private static async Task PlayComboPhrase(
        Stopwatch timer,
        int phraseTime)
    {
        await WaitUntil(timer, phraseTime);
        AudioHelper.PlayRandomPhrase();
    }
    
    public static async Task<AttackCommand?> Storm(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play,
        int hitCount)
    {
        if (hitCount <= 0)
            return null;

        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                play.Target != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomPhrase();
                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 200f;

                int hitIndex = 0;
                Creature? currentTarget = null;

                var timer = Stopwatch.StartNew();

                AudioHelper.PlayRandomAttack();

                // DEFAULT DASH ANIMATION
                Task dash = zidane.DashTo(
                    creature,
                    play.Target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "dash");

                // MULTI-HIT ATTACK
                AttackCommand attack =
                    await CommonActions.CardAttack(
                            card,
                            play,
                            hitCount: hitCount)
                        .WithNoAttackerAnim()
                        .WithWaitBeforeHit(0f, 0f)
                        .WithHitVfxNode(target =>
                        {
                            currentTarget = target;
                            return null;
                        })
                        .BeforeDamage(async () =>
                        {
                            hitIndex++;

                            int hitTime =
                                200 + (hitIndex - 1) * 200;

                            // SWING SFX: 50ms before impact
                            await WaitUntil(
                                timer,
                                hitTime - 50);

                            zidane.PlaySwingSfx(creature);

                            // IMPACT: animation, VFX, damage
                            await WaitUntil(
                                timer,
                                hitTime);
                            if (hitIndex == 1)
                                await dash;
                            zidane.PlayAnimation(
                                creature,
                                hitIndex % 2 == 1
                                    ? "storm1"
                                    : "storm2");

                            if (currentTarget != null)
                            {
                                zidane.PlayVfxOnTarget(
                                    currentTarget,
                                    "res://Zidane/scenes/vfx.tscn",
                                    "hit_trance");
                            }
                        })
                        .Execute(context);

                // RETREAT AFTER FINAL HIT
                int finalHitTime =
                    200 + (hitIndex - 1) * 200;

                await WaitUntil(
                    timer,
                    finalHitTime + 250);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);

                return attack;
            }

            return await CommonActions.CardAttack(
                    card,
                    play,
                    hitCount: hitCount)
                .Execute(context);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task<AttackCommand?> StormRandom(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play,
        int hitCount)
    {
        if (hitCount <= 0)
            return null;

        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {
                AudioHelper.PlayRandomPhrase();

                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 200f;

                int hitIndex = 0;
                Creature? currentTarget = null;

                var timer = Stopwatch.StartNew();

                AudioHelper.PlayRandomPhrase();

                // Initial 200ms dash toward the first enemy.
                Task dash = zidane.DashTo(
                    creature,
                    card.CombatState.HittableEnemies[0],
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "dash");

                AttackCommand attack =
                    await DamageCmd.Attack(
                            card.DynamicVars.Damage.BaseValue)
                        .WithHitCount(hitCount)
                        .FromCard(card, play)
                        .TargetingRandomOpponents(card.CombatState)
                        .WithNoAttackerAnim()
                        .WithWaitBeforeHit(0f, 0f)
                        .WithHitVfxNode(target =>
                        {
                            currentTarget = target;
                            hitIndex++;
                            return null;
                        })
                        .BeforeDamage(async () =>
                        {
                            int hitTime =
                                200 + (hitIndex - 1) * 200;

                            // Swing SFX: 50ms before impact.
                            await WaitUntil(
                                timer,
                                hitTime - 50);

                            zidane.PlaySwingSfx(creature);

                            // Subsequent hits: 10ms dash immediately before impact.
                            if (hitIndex > 1 && currentTarget != null)
                            {
                                await WaitUntil(
                                    timer,
                                    hitTime - 10);

                                await zidane.DashTo(
                                    creature,
                                    currentTarget,
                                    durationSeconds: 0.01f,
                                    distance: distance,
                                    overrideAnim: "dash");
                            }

                            // Impact.
                            await WaitUntil(
                                timer,
                                hitTime);

                            if (hitIndex == 1)
                                await dash;

                            zidane.PlayAnimation(
                                creature,
                                hitIndex % 2 == 1
                                    ? "storm1"
                                    : "storm2");

                            if (currentTarget != null)
                            {
                                zidane.PlayVfxOnTarget(
                                    currentTarget,
                                    "res://Zidane/scenes/vfx.tscn",
                                    "hit_trance");
                            }
                        })
                        .Execute(context);

                // Retreat 250ms after the final hit.
                int finalHitTime =
                    200 + (hitIndex - 1) * 200;

                await WaitUntil(
                    timer,
                    finalHitTime + 250);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);

                return attack;
            }

            // Fallback without custom animation.
            return await DamageCmd.Attack(
                    card.DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(card, play)
                .TargetingRandomOpponents(card.CombatState)
                .Execute(context);
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
}