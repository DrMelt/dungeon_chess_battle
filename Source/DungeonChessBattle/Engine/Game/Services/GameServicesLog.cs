using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.Services;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GameServicesLog
{
    [LoggerMessage(EventId = 2400, Level = LogLevel.Information, Message = "展示装配完成：内容技能 {Skills}/Buff {Buffs}/单位 {Units}/副本 {Dungeons}，无展示 {Missing}")]
    internal static partial void LogDisplayCoverage_Buff(ILogger logger, int skills, int buffs, int units, int dungeons, int missing);

    [LoggerMessage(EventId = 2401, Level = LogLevel.Warning, Message = "以下条目无展示数据，按内容键降级展示：{Entries}")]
    internal static partial void LogDisplayCoverage_Entries(ILogger logger, string entries);

    [LoggerMessage(EventId = 2402, Level = LogLevel.Information, Message = "已挂载展示资源包：{Pck}")]
    internal static partial void MountAssetPacks_Pck(ILogger logger, string pck);

    [LoggerMessage(EventId = 2403, Level = LogLevel.Error, Message = "展示资源包挂载失败：{Pck}")]
    internal static partial void MountAssetPacks_Pck_Error(ILogger logger, string pck);

    [LoggerMessage(EventId = 2404, Level = LogLevel.Error, Message = "展示程序集未在进程中加载，包内脚本类不会注册：{ModId} {Dll}")]
    internal static partial void RegisterDisplayScripts_ModIdDll(ILogger logger, string modId, string dll);

    [LoggerMessage(EventId = 2405, Level = LogLevel.Error, Message = "回放列表刷新失败")]
    internal static partial void RefreshListAsync_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 2406, Level = LogLevel.Warning, Message = "本地回放副本损坏，已移除，可重新下载: {RoomId}")]
    internal static partial void TryGetPlayable_RoomId(ILogger logger, string roomId);

    [LoggerMessage(EventId = 2407, Level = LogLevel.Warning, Message = "回放获取失败: {RoomId}，{Status} {Reason}")]
    internal static partial void FetchAsync_RoomIdStatusReason(ILogger logger, string roomId, ReplayGateStatus status, string reason);

    [LoggerMessage(EventId = 2408, Level = LogLevel.Error, Message = "回放获取异常: {RoomId}")]
    internal static partial void FetchAsync_RoomId(ILogger logger, Exception? exception, string roomId);

    [LoggerMessage(EventId = 2409, Level = LogLevel.Information, Message = "本地回放副本损坏，重新下载: {RoomId}")]
    internal static partial void ResolveAsync_RoomId(ILogger logger, string roomId);

    [LoggerMessage(EventId = 2410, Level = LogLevel.Warning, Message = "回放数据解码失败: {RoomId}，{Reason}")]
    internal static partial void DecodeGate_RoomIdReason(ILogger logger, string roomId, string reason);

    [LoggerMessage(EventId = 2411, Level = LogLevel.Information, Message = "本地回放缓存超出 {Max} 场，淘汰最旧副本 {Removed} 个")]
    internal static partial void TrimCache_MaxRemoved(ILogger logger, int max, int removed);

    [LoggerMessage(EventId = 2412, Level = LogLevel.Warning, Message = "服务器已在运行中")]
    internal static partial void Start_Message(ILogger logger);

    [LoggerMessage(EventId = 2413, Level = LogLevel.Error, Message = "{Error}")]
    internal static partial void Start_Error(ILogger logger, string error);

    [LoggerMessage(EventId = 2414, Level = LogLevel.Error, Message = "{Error}")]
    internal static partial void Start_Error_Error(ILogger logger, string error);

    [LoggerMessage(EventId = 2415, Level = LogLevel.Error, Message = "服务器进程启动异常")]
    internal static partial void Start_Message_Error(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 2416, Level = LogLevel.Information, Message = "服务器进程已启动: {Exe} port={Port}")]
    internal static partial void Start_Port(ILogger logger, string exe, int port);

    [LoggerMessage(EventId = 2417, Level = LogLevel.Warning, Message = "服务器未在运行")]
    internal static partial void StopServer_Message(ILogger logger);

    [LoggerMessage(EventId = 2418, Level = LogLevel.Information, Message = "服务器已停止")]
    internal static partial void StopServer_Message_Information(ILogger logger);

    [LoggerMessage(EventId = 2419, Level = LogLevel.Warning, Message = "服务器进程意外退出，退出码 {ExitCode}")]
    internal static partial void OnProcessExited_ExitCode(ILogger logger, int exitCode);

    [LoggerMessage(EventId = 2420, Level = LogLevel.Information, Message = "服务器就绪，监听端口 {Port}")]
    internal static partial void WaitForReadyAsync_Port(ILogger logger, int port);

    [LoggerMessage(EventId = 2421, Level = LogLevel.Error, Message = "服务器就绪超时（{Timeout}s），正在终止进程")]
    internal static partial void WaitForReadyAsync_S(ILogger logger, double timeout);

    [LoggerMessage(EventId = 2422, Level = LogLevel.Error, Message = "{Line}")]
    internal static partial void ForwardLog_Line(ILogger logger, string line);

    [LoggerMessage(EventId = 2423, Level = LogLevel.Information, Message = "{Line}")]
    internal static partial void ForwardLog_Line_Information(ILogger logger, string line);

    [LoggerMessage(EventId = 2424, Level = LogLevel.Debug, Message = "终止服务器进程异常")]
    internal static partial void KillProcess_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 2425, Level = LogLevel.Information, Message = "服务器状态 {From} -> {To}")]
    internal static partial void SetStatusLocked_FromTo(ILogger logger, ServerHostStatus from, ServerHostStatus to);

}
