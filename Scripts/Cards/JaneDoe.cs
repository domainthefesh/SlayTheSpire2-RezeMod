using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 无名氏 - 稀有能力牌
// 获得5点能量，抽五张牌。
// 打出前伪装层数小于12层时，获得3层伪装；否则获得3层天使锁定，将四张快跑洗入抽牌堆。
[RegisterCard(typeof(RezeCardPool))]
public class JaneDoe : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<AngelLockPower>(), HoverTipFactory.FromCard<Run>() ];
    private const int energyCost = 0;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(5),
        new DynamicVar("Draw", 5m),
        new DynamicVar("DisguiseGain", 3m),
        new DynamicVar("AngelLockStacks", 3m),
        new DynamicVar("RunCount", 4m)
    ];

    public JaneDoe() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature.Player;
        if (player == null) return;

        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        // 获得能量
        int energyAmount = (int)DynamicVars.Energy.BaseValue;
        await PlayerCmd.GainEnergy(energyAmount, player);

        // 抽牌
        int drawAmount = (int)DynamicVars["Draw"].BaseValue;
        await CardPileCmd.Draw(choiceContext, drawAmount, player, true);

        // 检查伪装层数
        var disguise = player.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;

        if (disguiseCount < 12)
        {
            // 伪装<12：获得3层伪装
            if (disguise != null)
            {
                int disguiseGain = (int)DynamicVars["DisguiseGain"].BaseValue;
                disguise.DisguiseCount += disguiseGain;
            }
        }
        else
        {
            // 伪装>=12：获得3层天使锁定，将4张快跑洗入抽牌堆
            int angelLockStacks = (int)DynamicVars["AngelLockStacks"].BaseValue;
            await PowerCmd.Apply<AngelLockPower>(choiceContext, Owner.Creature, angelLockStacks, Owner.Creature, this);

            int runCount = (int)DynamicVars["RunCount"].BaseValue;
            List<Run> runCards = new List<Run>();
            for (int i = 0; i < runCount; i++)
            {
                runCards.Add(combatState.CreateCard<Run>(Owner));
            }
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(runCards, PileType.Draw, Owner, CardPilePosition.Random));
        }
    }

    // 升级后：无变化（保留原设计灵活性，可后续调整）
    protected override void OnUpgrade()
    {
    }
}
