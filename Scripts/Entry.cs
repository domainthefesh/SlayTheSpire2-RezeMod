using System.Reflection;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Reze.Scripts.Cards;
using STS2RitsuLib;
using STS2RitsuLib.Combat.CardTargeting;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Scaffolding.Cards.HandOutline;

namespace Reze.Scripts;

[ModInitializer(nameof(Init))]
public class Entry
{
    // 你的modid
    public const string ModId = "Reze";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

    public static void Init()
    {
        // harmony可用，但是最好用ritsu的封装patch（TODO）
        // var harmony = new Harmony("com.example.testmod");
        // harmony.PatchAll();
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        // 自动注册内容
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        // 古老牙齿：将初始小炸弹升级为先古牌"此生再无悲喜"
        RitsuLibFramework.RegisterArchaicToothTranscendenceMapping<SmallBomb, NoMoreSorrow>();

        // 先古遗物：将起始遗物炸弹启动器升级为先古遗物"爆亡吾身"
        RitsuLibFramework.RegisterTouchOfOrobasRefinementMapping<BombStarter, ExplosiveBody>();

        // 二番战：非恶魔化时泛紫光
        ModCardHandOutlineRegistry.Register<Rematch>(ModCardHandOutlineRules.Fixed(
            card => card.Owner.Creature.GetPower<BombDemonPower>() == null,
            new Godot.Color(0.6f, 0.2f, 0.8f) // 紫色
        ));
    }
}