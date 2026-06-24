using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 特工本能 - 普通攻击牌
// 造成13点伤害。伪装>10：抽到后自动打出，再抽一张牌。
[RegisterCard(typeof(RezeCardPool))]
public class AgentInstinct : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];
    private const int energyCost = 2;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(13, ValueProp.Move),
        new DynamicVar("Draw", 1m)
    ];

    public AgentInstinct() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);

        // 伪装>10：再抽一张牌（仅在自动打出时触发）
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount > 10)
        {
            int drawAmount = (int)DynamicVars["Draw"].BaseValue;
            await CardPileCmd.Draw(choiceContext, drawAmount, Owner, true);
        }
    }

    // 伪装>10：抽到后自动打出
    public override async Task AfterAutoPrePlayPhaseEnteredEarly(PlayerChoiceContext choiceContext, Player player)
    {
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount > 10 && player == Owner)
        {
            // 选择随机敌人作为目标
            var combatState = Owner.Creature.CombatState;
            if (combatState == null) return;
            var aliveEnemies = combatState.Enemies.Where(e => e.IsAlive).ToList();
            if (aliveEnemies.Count > 0)
            {
                var randomTarget = aliveEnemies[Random.Shared.Next(aliveEnemies.Count)];
                await CardCmd.AutoPlay(choiceContext, this, randomTarget);
            }
        }
    }

    // 升级后：+2伤害，+1抽牌
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Draw"].UpgradeValueBy(1m);
    }
}
