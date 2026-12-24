using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using Zidane.ZidaneCode.Cards;
using Zidane.ZidaneCode.Cards.Rare;

namespace Zidane.ZidaneCode.Extensions;

public static class YouAreNotAloneAttacks
{
    private static void PlayPartyVoice(string fileName)
    {
        if (!ZidaneConfig.EnableVoice ||
            ZidaneConfig.Voice != VoiceLanguage.Japanese)
            return;

        SfxCmd.Play(
            $"res://Zidane/sounds/{fileName}",
            0.7f);
    }
    
    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    public static async Task Vivi(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("vivi.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "vivi");
                SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);

                // 333ms: Energy sound.
                await WaitUntil(timer, 333);

                SfxCmd.Play(
                    "res://Zidane/sfx/free_energy.wav",
                    0.7f);

                // 900ms: Fire impact.
                await WaitUntil(timer, 900);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/meteostrike_3.wav");

                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .BeforeDamage(async () =>
                    {
                        foreach (var target in
                                 card.CombatState.HittableEnemies)
                        {
                            var vfx =
                                NGroundFireVfx.Create(target);

                            if (vfx != null)
                            {
                                NCombatRoom.Instance
                                    .CombatVfxContainer
                                    .AddChildSafely(vfx);
                            }
                        }

                        await Task.CompletedTask;
                    })
                    .Execute(context);
                
                await WaitUntil(timer, 1600);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Freya(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("freya.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "freya");

                // 333ms: Energy sound.
                await WaitUntil(timer, 100);

                SfxCmd.Play(
                    "res://Zidane/sfx/sword_swing.wav");

                // 900ms: Fire impact.
                await WaitUntil(timer, 133);
                SfxCmd.Play("res://Zidane/sfx/cloud_hit.wav");
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);

                await WaitUntil(timer, 617);
                SfxCmd.Play("res://Zidane/sfx/hit_special.wav", 0.7f);
                
                await WaitUntil(timer, 667);
                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .Execute(context);
                
                await WaitUntil(timer, 1300);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Amarant(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("amarant.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "amarant");

                // 333ms: Energy sound.
                await WaitUntil(timer, 150);
                SfxCmd.Play("res://Zidane/sfx/from_tifa/punch_swing_1.wav");
                SfxCmd.Play("res://Zidane/sfx/hit_spin.wav");
                await WaitUntil(timer, 200);
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 483);
                SfxCmd.Play("res://Zidane/sfx/hit_spin.wav");
                await WaitUntil(timer, 533);
                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .Execute(context);
                
                await WaitUntil(timer, 900);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Garnet(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;
        CenterCardCinematic.Start(netId);
        try
        {
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("garnet.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "garnet");
                SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
                SfxCmd.Play("res://Zidane/sfx/from_killia/fire_charge.wav");
                // 333ms: Energy sound.
                await WaitUntil(timer, 500);
                
                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (1).wav",
                    1.1f);
                
                foreach (var target in card.CombatState.HittableEnemies)
                    await CreatureCmd.TriggerAnim(target, "Hit", 0f);
                
                await WaitUntil(timer, 1000);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/meteostrike_1.wav");

                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .BeforeDamage(async () =>
                    {
                        foreach (var target in
                                 card.CombatState.HittableEnemies)
                        {
                            var vfx =
                                NGroundFireVfx.Create(target);

                            if (vfx != null)
                            {
                                NCombatRoom.Instance
                                    .CombatVfxContainer
                                    .AddChildSafely(vfx);
                            }
                        }

                        await Task.CompletedTask;
                    })
                    .Execute(context);
                
                await WaitUntil(timer, 1800);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Quina(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("quina.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "quina");
                SfxCmd.Play("res://Zidane/sfx/wind.wav", 0.6f);

                // 333ms: Energy sound.
                await WaitUntil(timer, 400);
                SfxCmd.Play("res://Zidane/sfx/cloud_hit.wav");
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                // 900ms: Fire impact.
                await WaitUntil(timer, 700);
                SfxCmd.Play("res://Zidane/sfx/cloud_hit.wav");
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 1000);
                SfxCmd.Play("res://Zidane/sfx/cloud_hit.wav");
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 1300);
                SfxCmd.Play("res://Zidane/sfx/cloud_hit.wav");
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 1533);
                SfxCmd.Play("res://Zidane/sfx/imported/booster_8_swing.wav");

                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .Execute(context);
                
                await WaitUntil(timer, 2200);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Steiner(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;
        CenterCardCinematic.Start(netId);
        try
        {
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("steiner.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "steiner");
                SfxCmd.Play("res://Zidane/sfx/from_killia/charge_thunder (2).wav");
                await WaitUntil(timer, 367);
                
                SfxCmd.Play(
                    "res://Zidane/sfx/sword_swing.wav");
                await WaitUntil(timer, 400);
                foreach (var target in card.CombatState.HittableEnemies)
                    await CreatureCmd.TriggerAnim(target, "Hit", 0f);
                SfxCmd.Play("res://Zidane/sfx/from_tifa/chi_sfx.wav");
                
                await WaitUntil(timer, 800);
                foreach (var target in card.CombatState.HittableEnemies)
                    await CreatureCmd.TriggerAnim(target, "Hit", 0f);
                SfxCmd.Play("res://Zidane/sfx/energy_hit.wav", 0.7f);
                
                await WaitUntil(timer, 1300);
                SfxCmd.Play("res://Zidane/sfx/from_tifa/chi_sfx_2.wav");
                
                await WaitUntil(timer, 1400);
                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .BeforeDamage(async () =>
                    {
                        foreach (var target in
                                 card.CombatState.HittableEnemies)
                        {
                            var vfx =
                                NGroundFireVfx.Create(target);

                            if (vfx != null)
                            {
                                NCombatRoom.Instance
                                    .CombatVfxContainer
                                    .AddChildSafely(vfx);
                            }
                        }

                        await Task.CompletedTask;
                    })
                    .Execute(context);
                
                await WaitUntil(timer, 2500);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
    
    public static async Task Eiko(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        ulong netId = RunManager.Instance.NetService.NetId;
        CenterCardCinematic.Start(netId);
        try
        {
            if (card.CombatState.HittableEnemies.Count == 0)
                return;
            
            var firstEnemy =
                card.CombatState.HittableEnemies[0];

            var timer = Stopwatch.StartNew();

            if (card.Owner?.Character is Character.Zidane zidane &&
                card.CombatState.HittableEnemies.Count > 0)
            {

                PlayPartyVoice("eiko.wav");
                zidane.PlayVfxOnTarget(firstEnemy, "res://Zidane/scenes/vfx.tscn", "eiko");
                SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
                // 333ms: Energy sound.
                await WaitUntil(timer, 100);
                
                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/final_heaven_swing_2.wav");
                
                await WaitUntil(timer, 367);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/kick_hit_hard.wav");
                
                await WaitUntil(timer, 400);
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 567);
                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/kick_critical_3.wav");
                await WaitUntil(timer, 600);
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 767);
                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/kick_critical_3.wav");
                await WaitUntil(timer, 800);
                await CreatureCmd.TriggerAnim(firstEnemy, "Hit", 0f);
                
                await WaitUntil(timer, 967);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_tifa/kick_hit_hard.wav");
                
                await WaitUntil(timer, 1000);
                await DamageCmd.Attack(
                        card.DynamicVars.Damage.BaseValue)
                    .FromCard(card, play)
                    .TargetingAllOpponents(card.CombatState)
                    .WithNoAttackerAnim()
                    .Execute(context);
                
                await WaitUntil(timer, 1600);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }
}