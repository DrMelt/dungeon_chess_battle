namespace DungeonChessBattle.Server.Host;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class ServerHostLog
{
    [LoggerMessage(EventId = 5100, Level = LogLevel.Warning, Message = "服务器已在运行中")]
    internal static partial void Start_Message(ILogger logger);

    [LoggerMessage(EventId = 5101, Level = LogLevel.Information, Message = "服务器已启动，监听端口 {Port}")]
    internal static partial void Start_Port(ILogger logger, int port);

    [LoggerMessage(EventId = 5102, Level = LogLevel.Error, Message = "服务器启动失败")]
    internal static partial void Start_Message_Error(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 5103, Level = LogLevel.Information, Message = "服务器已停止")]
    internal static partial void OnApplicationStopping_Message(ILogger logger);

    [LoggerMessage(EventId = 5104, Level = LogLevel.Error, Message = "服务器停止失败")]
    internal static partial void OnApplicationStopping_Message_Error(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 5105, Level = LogLevel.Warning, Message = "父进程 {Pid} 已不存在，服务器自动停止。")]
    internal static partial void Create_Pid(ILogger logger, int pid);

    [LoggerMessage(EventId = 5106, Level = LogLevel.Warning, Message = "父进程 {Pid} 已退出，服务器自动停止。")]
    internal static partial void WatchLoop_Pid(ILogger logger, int pid);

    [LoggerMessage(EventId = 5107, Level = LogLevel.Warning, Message = "父 PID 环境变量无效: {Value}，按独立运行模式启动。")]
    internal static partial void Host_PID(ILogger logger, string value);

    [LoggerMessage(EventId = 5108, Level = LogLevel.Warning, Message = "父进程 {Pid} 已不存在，服务器退出。")]
    internal static partial void Host_Pid(ILogger logger, int? pid);

    [LoggerMessage(EventId = 5109, Level = LogLevel.Warning, Message = "空房间清理循环未在超时内停止")]
    internal static partial void Stop_Message(ILogger logger);

    [LoggerMessage(EventId = 5110, Level = LogLevel.Error, Message = "空房间清理失败，循环继续")]
    internal static partial void LoopAsync_Message(ILogger logger, Exception? exception);

}
