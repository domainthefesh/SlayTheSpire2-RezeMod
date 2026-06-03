using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 定时炸弹 - 普通技能牌
// 给予目标20层炸弹。保留。
[RegisterCard(typeof(RezeCardPool))]
public class TimeBomb : ModCardTemplate
{
    // 保留
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Retain
    };

    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 20m)
    ];

    public TimeBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给予炸弹（含轰炸能力加成）
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }
        await PowerCmd.Apply<BombPower>(choiceContext, cardPlay.Target!, bombAmount, Owner.Creature, this);
    }

    // 升级后：炸弹+8
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(8m);
    }
}
