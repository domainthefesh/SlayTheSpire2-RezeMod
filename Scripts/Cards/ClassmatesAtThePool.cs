using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 学校，泳池，同级生 - 罕见技能牌
// 移除所有身份暴露层数。每移除1层，获得5格挡。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class ClassmatesAtThePool : ModCardTemplate
{
    public override bool GainsBlock => true;

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5m, ValueProp.Move)
    ];

    public ClassmatesAtThePool() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 移除所有身份暴露层数，每层获得格挡
        var exposed = Owner.Creature.GetPower<IdentityExposedPower>();
        if (exposed != null)
        {
            int stacks = exposed.Amount;
            int blockPerStack = (int)DynamicVars.Block.BaseValue;

            // 移除身份暴露
            await PowerCmd.Remove(exposed);

            // 每移除1层获得格挡
            if (stacks > 0)
            {
                await CreatureCmd.GainBlock(Owner.Creature, stacks * blockPerStack, ValueProp.Move, cardPlay);
            }
        }

        // 退出炸弹恶魔化
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级后：每层格挡变为7
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
    }
}
