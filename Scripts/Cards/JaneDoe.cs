using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 无名氏 - 稀有能力牌
// 获得5点能量，抽五张牌，将两张"快跑！"塞入抽牌堆。给予自身三层天使锁定。
[RegisterCard(typeof(RezeCardPool))]
public class JaneDoe : ModCardTemplate
{
    private const int energyCost = 0;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(5),
        new DynamicVar("Draw", 5m),
        new DynamicVar("StatusCount", 2m)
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

        // 将"快跑！"洗入抽牌堆
        int statusCount = (int)DynamicVars["StatusCount"].BaseValue;
        List<Run> runCards = new List<Run>();
        for (int i = 0; i < statusCount; i++)
        {
            runCards.Add(combatState.CreateCard<Run>(Owner));
        }
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(runCards, PileType.Draw, Owner, CardPilePosition.Random));

        // 给予自身天使锁定
        await PowerCmd.Apply<AngelLockPower>(choiceContext, Owner.Creature, statusCount, Owner.Creature, this);
    }

    // 升级后：天使锁定变为4层
    protected override void OnUpgrade()
    {
        DynamicVars["StatusCount"].UpgradeValueBy(1m);
    }
}
