using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 迷惑 - 普通技能牌
// 给予敌人2层虚弱，令其本回合失去4点力量。
[RegisterCard(typeof(RezeCardPool))]
public class Confuse : ModCardTemplate
{
    // 卡图资源
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Reze/images/cards/{GetType().Name}.png"
    );

    // 心选，消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        RezeKeywords.HeartSelect,
        CardKeyword.Exhaust
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<StrengthPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Vulnerable", 2m),
        new DynamicVar("StrengthDown", 4m)
    ];

    public Confuse() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target!;

        // 给予虚弱
        int vulnerable = (int)DynamicVars["Vulnerable"].BaseValue;
        await PowerCmd.Apply<VulnerablePower>(choiceContext, target, vulnerable, Owner.Creature, this);

        // 令其本回合失去力量（临时力量减少）
        int strengthDown = (int)DynamicVars["StrengthDown"].BaseValue;
        await PowerCmd.Apply<DarkShacklesPower>(choiceContext, target, strengthDown, Owner.Creature, this);
    }

    // 升级：虚弱+1层
    protected override void OnUpgrade()
    {
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
