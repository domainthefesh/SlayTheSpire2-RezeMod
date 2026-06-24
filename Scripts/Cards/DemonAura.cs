using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 恶魔之气 - 稀有能力牌
// 回合开始时额外获得1点能量，抽一张牌。伪装<10：打出时伪装+2。
[RegisterCard(typeof(RezeCardPool))]
public class DemonAura : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<DemonAuraPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("DisguiseGain", 2m)
    ];

    // 伪装<10时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount < 10;
        }
    }

    public DemonAura() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加恶魔之气能力
        await PowerCmd.Apply<DemonAuraPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        // 伪装<10：打出时伪装+2
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount < 10 && disguise != null)
        {
            int disguiseGain = (int)DynamicVars["DisguiseGain"].BaseValue;
            disguise.DisguiseCount += disguiseGain;
        }
    }

    // 升级后：费用变为0
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
