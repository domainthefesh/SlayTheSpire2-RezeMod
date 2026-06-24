using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 过曝 - 稀有攻击牌
// 造成22点伤害，使目标获得3层热浪。将3张随机状态牌塞入手牌。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class Overexposure : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<HeatWavePower>(), HoverTipFactory.FromPower<BombDemonPower>() ];

    private const int energyCost = 2;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(22, ValueProp.Move),
        new DynamicVar("HeatWave", 3m),
        new DynamicVar("StatusCount", 3m)
    ];

    public Overexposure() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 使目标获得热浪
        int heatWaveAmount = (int)DynamicVars["HeatWave"].BaseValue;
        await PowerCmd.Apply<HeatWavePower>(choiceContext, target, heatWaveAmount, Owner.Creature, this);

        // 将随机状态牌塞入手牌
        int statusCount = (int)DynamicVars["StatusCount"].BaseValue;
        var combatState = Owner.Creature.CombatState;
        if (combatState != null)
        {
            var statusCards = new List<CardModel>();
            for (int i = 0; i < statusCount; i++)
            {
                CardModel card = Random.Shared.Next(5) switch
                {
                    0 => combatState.CreateCard<Burn>(Owner),
                    1 => combatState.CreateCard<Dazed>(Owner),
                    2 => combatState.CreateCard<Wound>(Owner),
                    3 => combatState.CreateCard<Slimed>(Owner),
                    _ => combatState.CreateCard<MegaCrit.Sts2.Core.Models.Cards.Void>(Owner)
                };
                statusCards.Add(card);
            }
            await CardPileCmd.AddGeneratedCardsToCombat(statusCards, PileType.Hand, Owner);
        }

        // 退出炸弹恶魔化
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级后：状态牌数量-1
    protected override void OnUpgrade()
    {
        DynamicVars["StatusCount"].UpgradeValueBy(-1m);
    }
}
