using BaseLib.Config;

namespace TsukiyukiMiyako.Config;

/// <summary>
/// 模组版本 —— 对应 BaseLib 配置页里的「版本设置 → 模组版本」下拉框。
/// </summary>
public enum ModEdition
{
    /// <summary>正式版：与创意工坊发布内容一致。</summary>
    Release = 0,

    /// <summary>测试版：额外开放开发中的临时内容。</summary>
    Beta = 1,
}

/// <summary>
/// 月雪宫子 mod 的 BaseLib 配置页（设置 → Mod Configuration → 月雪宫子）。
///
/// 目前只有一项「模组版本」：
///   · 正式版 = 创意工坊发布内容；
///   · 测试版 = 额外带上开发中的临时内容（遗物「术式熔断」+ 状态牌「孢子心灵青春版 / 执迷青春版」）。
///
/// 以前这些内容靠 csproj 的 <c>MIYAKO_DEV</c> 编译开关控制（工程根目录存在 MIYAKO_DEV.flag 才编进 DLL），
/// 想切版本就得删 flag、重编、再往 mods 目录拷一次；现在改成运行时开关，
/// 同一个 DLL 既能上创意工坊，也能自己开测试版玩，不必在「本地版 / 创意工坊版」之间来回换。
///
/// 判定入口统一是 <see cref="IsBeta"/>。以后再加「仅测试版」的内容，照这几处写：
///   1. 卡：构造时把 <c>autoAdd</c> 传成 <c>MiyakoModConfig.IsBeta</c> ——
///      正式版下不注册进卡池，图鉴、奖励、随机生成、控制台里都不会出现；
///      同时把 <c>Pool</c> 在正式版下回落成原版池子，老存档里残留的卡才画得出来。
///   2. 遗物：**保持注册**（不注册的话旧存档读档时 RelicModel.Pool 会抛异常），
///      改在池子的 <c>GetUnlockedRelics</c> 里滤掉获得途径，并在 <c>HideBetaRelicsPatch</c>
///      里从 ModelDb.AllRelics 摘掉展示。
///   3. 卡池：<c>IsShared</c> / <c>SeenByDefault</c> / <c>AllCards</c> 按 <see cref="IsBeta"/> 收窄。
///
/// 注意：注册只发生在启动阶段，**切换后要重启游戏**才会完全生效。
/// 切回正式版后，已经带在身上的测试版内容（旧存档 / 进行中的那局）会继续正常工作，
/// 只是不会再新出现 —— 不要让它变成一堆失效的死牌。
/// </summary>
[ConfigHoverTipsByDefault]
public sealed class MiyakoModConfig : SimpleModConfig
{
    /// <summary>
    /// 当前模组版本，默认正式版。
    /// 下拉项本地化 key：<c>TSUKIYUKIMIYAKO-EDITION.Release</c> / <c>TSUKIYUKIMIYAKO-EDITION.Beta</c>。
    /// </summary>
    [ConfigSection("VersionSettings")]
    public static ModEdition Edition { get; set; } = ModEdition.Release;

    /// <summary>是否处于测试版（开发中内容是否注册进游戏）。</summary>
    public static bool IsBeta => Edition == ModEdition.Beta;

    private static MiyakoModConfig? _instance;

    /// <summary>
    /// 配置单例（懒加载：第一次取用时才构造，BaseLib 这时会按根命名空间读取 / 创建
    /// <c>%APPDATA%\SlayTheSpire2\mod_configs\TsukiyukiMiyako.cfg</c>）。
    /// ⚠️ 必须是懒加载：如果写成字段初始化器、且声明在 <see cref="Edition"/> 之前，
    /// 构造里读进来的存档值会被后面那句 <c>Edition = Release</c> 覆盖掉。
    /// </summary>
    public static MiyakoModConfig Instance => _instance ??= new MiyakoModConfig();
}
