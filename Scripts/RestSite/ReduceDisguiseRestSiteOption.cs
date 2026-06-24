using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;

namespace Reze.Scripts;

// 营火选项：清空所有伪装层数
public class ReduceDisguiseRestSiteOption : RestSiteOption
{
    public override string OptionId => "REDUCE_DISGUISE";

    public ReduceDisguiseRestSiteOption(Player owner)
        : base(owner)
    {
    }

    public override Task<bool> OnSelect()
    {
        base.Owner.GetRelic<CarefulDisguise>()?.ClearDisguise();
        return Task.FromResult(result: true);
    }
}
