using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

[RegisterCard(typeof(RezeCardPool))]

// 注册成人物起始卡，后面是数量。不需要删除即可。
[RegisterCharacterStarterCard(typeof(Reze), 1)]
public class PullThePin : ModCardTemplate
{
    // 保留 + 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Retain,
        CardKeyword.Exhaust
    };

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Basic;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    /*
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Reze/images/cards/{GetType().Name}.png"
    );
    */

    public PullThePin() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    // 进入炸弹恶魔化
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BombDemonPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：费用变为 0
    protected override void OnUpgrade()
    {
         base.EnergyCost .UpgradeBy(-1);
    }
}
