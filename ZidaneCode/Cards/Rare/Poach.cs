using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Poach()
    : ZidaneCard(
        0,
        CardType.Skill,
        CardRarity.Rare,
        TargetType.AllEnemies),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(40)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        var relic = Owner?.GetRelic<ZidaneRelicBase>();

        int gilAmount = DynamicVars["Gil"].IntValue;

        var enemies = CombatState.Creatures
            .Where(c => c.Monster != null && c.IsAlive)
            .ToList();

        if (enemies.Count == 0)
            return;

        var firstEnemy = enemies.First();
        var lastEnemy = enemies.Last();

        float dashDuration =
            enemies.Count == 1 ? 0.05f : 0.1f;

        if (ownerCreature != null &&
            Owner?.Character is Character.Zidane zidane)
        {
            // FIRST DASH
            await zidane.DashTo(
                ownerCreature,
                firstEnemy,
                durationSeconds: 0.2f,
                distance: 250f);

            // STEAL VOICE
            AudioHelper.PlayRandomSteal();

            // DASH THROUGH ALL ENEMIES
            await zidane.DashTo(
                ownerCreature,
                lastEnemy,
                durationSeconds: dashDuration,
                distance: -250f,
                false,
                "steal");

            // COIN SFX
            SfxCmd.Play(PlayerCmd.goldMediumSfx);

            SfxCmd.Play(
                "res://Zidane/sfx/steal.wav",
                0.7f);

            decimal gilPerEnemy =
                relic?.GetStealAmount(
                    (int)DynamicVars["Gil"].BaseValue) ?? 0;
            
            // COIN VFX AND HIT REACTIONS
            foreach (var enemy in enemies)
            {
                VfxCmd.PlayOnCreatureCenter(
                    enemy,
                    VfxCmd.coinExplosionRegularPath);
                
                await CreatureCmd.Damage(choiceContext, enemy, gilPerEnemy/10, ValueProp.Unpowered, this, play);
            }

            // STEAL GIL
            relic?.StealGil(gilAmount*enemies.Count);

            await Task.Delay(150);

            // RETREAT
            await zidane.Retreat(
                ownerCreature,
                duration: 0.2f);

            await Task.Delay(50);
        }
        else
        {
            relic?.StealGil(gilAmount*enemies.Count);
            foreach (var enemy in enemies)
            {
                VfxCmd.PlayOnCreatureCenter(
                    enemy,
                    VfxCmd.coinExplosionRegularPath);
                
                await CreatureCmd.Damage(choiceContext, enemy, DynamicVars["Gil"].BaseValue/10, ValueProp.Unpowered, this, play);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(20);
    }
}