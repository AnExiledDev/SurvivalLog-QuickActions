Name: Quick Actions
Summary: Shows every action the game suggests in one row of chips above your action queue, instead of only three. Scroll the row sideways with the mouse wheel. Each action shows once, with the best one first. Turn on WholeHouse for suggestions from every floor of the house, or set MaxChips to limit the row. No new keys, and nothing is added to your save.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Survival Log suggests actions in a small row of chips above your action queue, but it only ever shows three of them, and only one of each kind. Quick Actions shows every suggested action, best first, in one row that scrolls sideways when it gets long. It only changes which chips show up. Clicking a chip does the same thing it always did, and nothing is added to your save.

[size=5]Main features[/size]
[list]
[*][b]Every suggestion[/b]: every action the game suggests shows up, and several of the same kind can show at once (two foods, two ways to cheer up).[/*]
[*][b]One chip per action[/b]: the same action on two objects is one chip. Two music players give one chip, and the same food in the fridge and in your bag gives one chip. The chip uses whichever object the game rates higher.[/*]
[*][b]Every floor of the house[/b]: turn on WholeHouse and suggestions come from the basement, the ground floor and upstairs. Without it, the game suggests what is on your character's floor, plus beds, plants and dishes ready to collect from the other floors. Clicking one walks your character there. Sleep still goes to the best bed in the house. WholeHouse is off when you first install the mod.[/*]
[*][b]Best first[/b]: the row keeps the game's order, with the best suggestion on the left.[/*]
[*][b]Scrolls sideways[/b]: when there are more chips than fit, move the mouse over the row and use the scroll wheel.[/*]
[*][b]Hidden chips stay hidden[/b]: a chip you just clicked, or an action already waiting in your queue, is left out like before. When you are starving or exhausted, the game still hides everything but eating and sleeping.[/*]
[*][b]Limit the number of chips[/b]: set MaxChips to show at most that many chips.[/*]
[/list]
No new keys or buttons. Quick Actions adds no data to your save and does not edit game files. You can remove it at any time.

Works in English and Chinese. On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[size=5]Known issues[/size]
[list]
[*]"The same action" means the same name and icon on the chip, so two different things that share both become one chip.[/*]
[*]A chip scrolled fully out of sight cannot be clicked until you scroll it back.[/*]
[*]The row stops growing at about a third of the screen width so it stays clear of the middle of the bottom edge.[/*]
[/list]

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24806. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url] (BepInEx 6.0.0-be.788, IL2CPP). Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.20.0 or newer. Quick Actions does not load without it. It applies settings changed on the Mod Manager's Mods screen without restarting the game.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way. Download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\QuickActions.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]QuickActions.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
To turn the mod off or limit the number of chips, edit [font=Courier New]BepInEx\config\com.dev.survivallog.quickactions.cfg[/font] while the game is closed, or do it in game on the Mod Manager's Mods screen, where changes take effect at once (see [url=https://github.com/AnExiledDev/SurvivalLog-QuickActions/blob/main/CONFIG.md]CONFIG.md[/url] for every setting).

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font] and [font=Courier New]BepInEx\quick-actions.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-QuickActions]github.com/AnExiledDev/SurvivalLog-QuickActions[/url]

[line]
[size=5]简体中文[/size]

Survival Log 会在行动队列上方用一小行推荐项提示你可以做的行为，但最多只显示三个，而且同一类只显示一个。Quick Actions 会把游戏推荐的所有行为按从好到差的顺序放在同一行里，太长时可以左右滚动。它只改变这一行显示哪些推荐项。点击推荐项的效果和原来一样，也不会往存档里添加任何内容。

[size=5]主要功能[/size]
[list]
[*][b]所有推荐[/b]：游戏推荐的行为全部显示，同一类也可以同时出现多个（两种食物、两种提升心情的方式）。[/*]
[*][b]一个行为一个推荐项[/b]：对两个物体的同一行为只算一个推荐项。两台音乐播放器只显示一个，冰箱和背包里的同一种食物也只显示一个。推荐项会用游戏评分更高的那个物体。[/*]
[*][b]整栋房子[/b]：打开 WholeHouse 后，推荐来自地下室、一楼和楼上。不打开时，游戏推荐角色所在楼层的行为，以及其他楼层的床、植物和可以取出的菜。点击后角色会走过去。睡觉仍然去房子里最好的床。刚安装时 WholeHouse 是关闭的。[/*]
[*][b]最好的在最前[/b]：保持游戏的推荐顺序，最好的推荐在最左边。[/*]
[*][b]左右滚动[/b]：推荐项放不下时，把鼠标放在这一行上用滚轮滚动。[/*]
[*][b]隐藏的照样隐藏[/b]：刚点过的推荐项，或已经在队列中等待的行为，照旧不显示。角色极度饥饿或极度疲劳时，游戏仍然只显示吃东西和睡觉。[/*]
[*][b]限制推荐项数量[/b]：设置 MaxChips 后最多只显示这么多个推荐项。[/*]
[/list]
没有新增按键或按钮。Quick Actions 不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

支持英文和中文。在 Mod Manager 的「模组」界面，设置支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[size=5]已知问题[/size]
[list]
[*]「同一行为」指推荐项上的名称和图标都相同，所以两件名称和图标都相同的不同事物会合并成一个推荐项。[/*]
[*]完全滚出视野的推荐项要滚回来才能点击。[/*]
[*]这一行最多长到大约屏幕宽度的三分之一，以免挡住屏幕底部中间的内容。[/*]
[/list]

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24806。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]（BepInEx 6.0.0-be.788，IL2CPP），请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.20.0 或更新版本。没有它本模组不会加载。它让在 Mod Manager 的「模组」界面修改的设置无需重启游戏即可生效。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit，下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\QuickActions.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]QuickActions.dll[/font]。

[size=5]配置[/size]
如需关闭模组或限制推荐项数量，可以在游戏内 Mod Manager 的「模组」界面修改（改动立即生效），也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.quickactions.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-QuickActions/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font] 和 [font=Courier New]BepInEx\quick-actions.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-QuickActions]github.com/AnExiledDev/SurvivalLog-QuickActions[/url]
