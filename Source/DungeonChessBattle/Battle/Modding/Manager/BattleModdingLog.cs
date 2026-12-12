using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Battle.Modding.Manager;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class BattleModdingLog
{
    [LoggerMessage(EventId = 1200, Level = LogLevel.Information, Message = "内容装配开始：启用 {Count} 个 mod，指纹 {Fingerprint}")]
    internal static partial void Load_Mod(ILogger logger, int count, string fingerprint);

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information, Message = "内容装配完成：技能 {Skills}/Buff {Buffs}/单位 {Units}/可选单位 {Selectable}/副本 {Dungeons}")]
    internal static partial void Load_Buff(ILogger logger, int skills, int buffs, int units, int selectable, int dungeons);

    [LoggerMessage(EventId = 1202, Level = LogLevel.Error, Message = "内容装配失败：{ModId}：{Reason}")]
    internal static partial void LogBootFailed_ModIdReason(ILogger logger, string modId, string reason);

    [LoggerMessage(EventId = 1203, Level = LogLevel.Error, Message = "程序集类型加载失败：{Reason}")]
    internal static partial void LoadEntry_Reason(ILogger logger, Exception? exception, string reason);

    [LoggerMessage(EventId = 1204, Level = LogLevel.Debug, Message = "程序集 {Assembly} 由进程内已加载副本解析")]
    internal static partial void ResolveFallback_Assembly(ILogger logger, string? assembly);

    [LoggerMessage(EventId = 1205, Level = LogLevel.Debug, Message = "程序集 {Assembly} 由 mod 目录解析：{Path}")]
    internal static partial void ResolveFromDirectory_Mod(ILogger logger, string? assembly, string path);

    [LoggerMessage(EventId = 1206, Level = LogLevel.Debug, Message = "无启用集文件，全部 mod 启用：{Path}")]
    internal static partial void Load_Mod_Debug(ILogger logger, string path);

    [LoggerMessage(EventId = 1207, Level = LogLevel.Debug, Message = "读取启用集：{Path}，停用 {Count} 个")]
    internal static partial void Load_PathCount(ILogger logger, string path, int count);

    [LoggerMessage(EventId = 1208, Level = LogLevel.Debug, Message = "写入启用集：{Path}，停用 {Count} 个")]
    internal static partial void Save_PathCount(ILogger logger, string path, int count);

    [LoggerMessage(EventId = 1209, Level = LogLevel.Debug, Message = "执行入口 {Dll}：mod {ModId}")]
    internal static partial void Initialize_Mod(ILogger logger, string dll, string modId);

    [LoggerMessage(EventId = 1210, Level = LogLevel.Error, Message = "入口执行失败：{Reason}")]
    internal static partial void Initialize_Reason(ILogger logger, Exception? exception, string reason);

    [LoggerMessage(EventId = 1211, Level = LogLevel.Debug, Message = "装载入口程序集 {Dll}：mod {ModId}，ALC {AlcName}")]
    internal static partial void LogEntryLoading_ModALC(ILogger logger, string dll, string modId, string alcName);

    [LoggerMessage(EventId = 1212, Level = LogLevel.Error, Message = "入口装载失败：{Reason}")]
    internal static partial void LogEntryLoadFailed_Reason(ILogger logger, Exception? exception, string reason);

    [LoggerMessage(EventId = 1213, Level = LogLevel.Warning, Message = "未提供 mod 目录，本次不装载任何 mod")]
    internal static partial void LoadDirectory_Mod(ILogger logger);

    [LoggerMessage(EventId = 1214, Level = LogLevel.Warning, Message = "mods 目录不存在，本次不装载任何 mod：{Root}")]
    internal static partial void LoadDirectory_ModsMod(ILogger logger, string root);

    [LoggerMessage(EventId = 1215, Level = LogLevel.Information, Message = "扫描 mod 目录：{Root}")]
    internal static partial void LoadDirectory_Mod_Information(ILogger logger, string root);

    [LoggerMessage(EventId = 1216, Level = LogLevel.Warning, Message = "mods 目录枚举失败，本次不装载任何 mod：{Root}")]
    internal static partial void LoadDirectory_ModsMod_Warning(ILogger logger, Exception? exception, string root);

    [LoggerMessage(EventId = 1217, Level = LogLevel.Error, Message = "启用集不可读，本次不装载任何 mod：{Reason}")]
    internal static partial void LoadDirectory_Mod_Error(ILogger logger, string reason);

    [LoggerMessage(EventId = 1218, Level = LogLevel.Debug, Message = "跳过已停用的 mod {ModId}")]
    internal static partial void LoadDirectory_Mod_Debug(ILogger logger, string modId);

    [LoggerMessage(EventId = 1219, Level = LogLevel.Information, Message = "mod 扫描完成：启用 {Enabled} 个，停用 {Disabled} 个，拒载 {Rejected} 个")]
    internal static partial void LoadDirectory_Mod_Information_2(ILogger logger, int enabled, int disabled, int rejected);

    [LoggerMessage(EventId = 1220, Level = LogLevel.Warning, Message = "mod 未装载：{ModId}：{Reason}")]
    internal static partial void OrderByDependency_Mod(ILogger logger, string modId, string reason);

    [LoggerMessage(EventId = 1221, Level = LogLevel.Debug, Message = "解析 mod {ModId} v{Version} rev{Revision} 依赖 [{Dependencies}] 数据入口 {CodeCount} 个 codeHash {CodeHash}")]
    internal static partial void LogLoaded_ModVRevCodeHash(ILogger logger, string modId, string version, string revision, string dependencies, int codeCount, string codeHash);

    [LoggerMessage(EventId = 1222, Level = LogLevel.Error, Message = "mod 装载失败：{ModId}：{Reason}")]
    internal static partial void LogLoadFailed_Mod(ILogger logger, string modId, string reason);

}
