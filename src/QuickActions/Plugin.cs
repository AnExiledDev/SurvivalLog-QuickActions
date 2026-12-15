using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using HarmonyLib;
using QuickActions.Adapters;

namespace QuickActions;

[BepInPlugin(Guid, "Quick Actions", Version)]
[BepInDependency(ToolkitGuid, ">=0.20.0")]
public sealed class Plugin : BasePlugin
{
    private const string Guid = "com.dev.survivallog.quickactions";
    private const string Version = "0.3.7";
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const long MaxLogBytes = 1024 * 1024;

    public override void Load()
    {
        var isEnabled = Config.Bind("General", "Enabled", true, new ConfigDescription(
            "Show every action the game suggests in one row, one chip per action. Scroll the row sideways with the mouse wheel. Without the mod, the game shows at most three. Set to false to go back to the game's normal row.\n" +
            "在一行里显示游戏推荐的所有行为，每个行为一个推荐项，鼠标放在这一行上用滚轮左右滚动。不装本模组时，游戏最多只显示三个。设为 false 则恢复游戏原来的那一行。"));
        var maxChips = Config.Bind("General", "MaxChips", 0,
            new ConfigDescription("The most chips the row shows, in the game's order, best first. 0 shows them all. A number below 0 counts as 0.\n" +
            "这一行最多显示几个推荐项，按游戏的推荐顺序排列，最好的在最前。0 表示全部显示，小于 0 的数按 0 处理。", null, "ModManager.ShowWhen=Enabled"));
        var wholeHouse = Config.Bind("General", "WholeHouse", false,
            new ConfigDescription("Set to true to suggest actions from every floor of the house. Clicking one walks your character there. Sleep still goes to the best bed in the house. When it is false, the row suggests what is on your character's floor, plus beds, plants and dishes ready to collect from the other floors.\n" +
            "设为 true 则推荐房子里所有楼层的行为。点击后角色会走过去。睡觉仍然去房子里最好的床。设为 false 时推荐角色所在楼层的行为，以及其他楼层的床、植物和可以取出的菜。", null, "ModManager.ShowWhen=Enabled"));
        var log = new ModLog(Log, "quick-actions.log") { MaxFileBytes = MaxLogBytes };

        log.Write($"===== Quick Actions {Version} started");

        var hooks = new PatchKit(new Harmony(Guid), log.Write);
        var page = new WebPage(log.Write);

        // Each hook goes in the first time it is wanted and then stays in; while it is off, it returns at its first line.
        var isRowHooked = false;
        var isWholeHouseHooked = false;

        LiveSettings.Watch(isEnabled, isOn =>
        {
            if (isOn && !isRowHooked) isRowHooked = RecommendPatch.Apply(hooks);

            // Without the hook the game's row keeps its three chips, which fit without scrolling, so the page script stays out.
            var isShowing = isOn && isRowHooked;

            RecommendPatch.UseEveryAction(isShowing);
            page.IsOn = isShowing;
            log.Write(isShowing ? "on: the row shows every suggested action" : "off: the game's row of three suggestions");
        });

        LiveSettings.Watch(maxChips, max =>
        {
            RecommendPatch.UseMaxChips(max);
            log.Write($"max chips {(max > 0 ? max.ToString() : "no limit")}");
        });

        LiveSettings.Watch(() =>
        {
            var isOn = isEnabled.Value && wholeHouse.Value;

            if (isOn && !isWholeHouseHooked) isWholeHouseHooked = WholeHousePatch.Apply(hooks);

            WholeHousePatch.UseWholeHouse(isOn && isWholeHouseHooked);
            log.Write(isOn && isWholeHouseHooked ? "whole house: suggestions from every floor" : "whole house off: suggestions from the character's floor only");
        }, isEnabled, wholeHouse);

        PageTicker.Hooks = hooks;
        PageTicker.Page = page;
        AddComponent<PageTicker>();
    }
}
