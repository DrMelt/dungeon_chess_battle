using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePanels;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GamePanelsLog
{
    [LoggerMessage(EventId = 2100, Level = LogLevel.Error, Message = "NavigateTo failed: target panel is not assigned.")]
    internal static partial void NavigateTo_NavigateToFailedTargetPanel(ILogger logger);

    [LoggerMessage(EventId = 2101, Level = LogLevel.Information, Message = "Navigate: {From} -> {To}")]
    internal static partial void NavigateTo_Navigate(ILogger logger, string from, string to);

    [LoggerMessage(EventId = 2102, Level = LogLevel.Error, Message = "GameLobbyInterRefs node not found.")]
    internal static partial void Ready_GameLobbyInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2103, Level = LogLevel.Error, Message = "RoomPreparation reference is not assigned. Room preparation will be unavailable.")]
    internal static partial void Ready_RoomPreparationReferenceAssignedRoom(ILogger logger);

    [LoggerMessage(EventId = 2104, Level = LogLevel.Error, Message = "ReplayPanel reference is not assigned. Replay list will be unavailable.")]
    internal static partial void Ready_ReplayPanelReferenceAssignedReplay(ILogger logger);

    [LoggerMessage(EventId = 2105, Level = LogLevel.Information, Message = "GameLobby ready")]
    internal static partial void Ready_GameLobbyReady(ILogger logger);

    [LoggerMessage(EventId = 2106, Level = LogLevel.Debug, Message = "Selected dungeon: {DungeonKey}")]
    internal static partial void OnDungeonSelected_SelectedDungeon(ILogger logger, string dungeonKey);

    [LoggerMessage(EventId = 2107, Level = LogLevel.Information, Message = "GameLobby opened, connected={IsConnected}")]
    internal static partial void OnPanelOpened_GameLobbyOpenedConnected(ILogger logger, bool isConnected);

    [LoggerMessage(EventId = 2108, Level = LogLevel.Warning, Message = "创建房间失败: 未选中有效副本 {DungeonKey}")]
    internal static partial void OnCreateRoom_DungeonKey(ILogger logger, string dungeonKey);

    [LoggerMessage(EventId = 2109, Level = LogLevel.Information, Message = "请求创建房间(网络): dungeon={DungeonKey}")]
    internal static partial void OnCreateRoom_Dungeon(ILogger logger, string dungeonKey);

    [LoggerMessage(EventId = 2110, Level = LogLevel.Warning, Message = "加入房间失败: 未选中房间")]
    internal static partial void OnJoinRoom_Message(ILogger logger);

    [LoggerMessage(EventId = 2111, Level = LogLevel.Information, Message = "请求加入房间(网络): {RoomId}")]
    internal static partial void OnJoinRoom_RoomId(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2112, Level = LogLevel.Information, Message = "房间创建成功: {RoomId}")]
    internal static partial void OnRoomCreatedHandler_RoomId(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2113, Level = LogLevel.Information, Message = "成功加入房间: {RoomId}")]
    internal static partial void OnRoomJoinedHandler_RoomId(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2114, Level = LogLevel.Information, Message = "进入房间准备: {RoomId}")]
    internal static partial void OnJoinedDeferred_RoomId(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2115, Level = LogLevel.Information, Message = "内容不一致，战斗已中止并退回大厅：{RoomId}（{Reason}）")]
    internal static partial void OnBattleContentMismatch_RoomIdReason(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 2116, Level = LogLevel.Debug, Message = "招募板列表刷新: {Count} 个房间")]
    internal static partial void OnRoomListingsReceived_Count(ILogger logger, int count);

    [LoggerMessage(EventId = 2117, Level = LogLevel.Error, Message = "DungeonSelect is not assigned!")]
    internal static partial void Ready_DungeonSelectAssigned(ILogger logger);

    [LoggerMessage(EventId = 2118, Level = LogLevel.Error, Message = "CreateButton is not assigned!")]
    internal static partial void Ready_CreateButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2119, Level = LogLevel.Error, Message = "RefreshButton is not assigned!")]
    internal static partial void Ready_RefreshButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2120, Level = LogLevel.Error, Message = "JoinButton is not assigned!")]
    internal static partial void Ready_JoinButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2121, Level = LogLevel.Error, Message = "DetailLabel is not assigned!")]
    internal static partial void Ready_DetailLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2122, Level = LogLevel.Error, Message = "RoomListContainer is not assigned!")]
    internal static partial void Ready_RoomListContainerAssigned(ILogger logger);

    [LoggerMessage(EventId = 2123, Level = LogLevel.Error, Message = "RoomInfoScene is not assigned!")]
    internal static partial void Ready_RoomInfoSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2124, Level = LogLevel.Error, Message = "BackButton is not assigned!")]
    internal static partial void Ready_BackButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2125, Level = LogLevel.Error, Message = "PlaybackListButton is not assigned!")]
    internal static partial void Ready_PlaybackListButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2126, Level = LogLevel.Error, Message = "MainMenuInterRefs node not found.")]
    internal static partial void Ready_MainMenuInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2127, Level = LogLevel.Information, Message = "MainMenu ready")]
    internal static partial void Ready_MainMenuReady(ILogger logger);

    [LoggerMessage(EventId = 2128, Level = LogLevel.Information, Message = "连接请求: {Host}:{Port}, player={PlayerName}")]
    internal static partial void OnConnectPressed_Player(ILogger logger, string host, int port, string playerName);

    [LoggerMessage(EventId = 2129, Level = LogLevel.Information, Message = "连接成功: {Host}:{Port}")]
    internal static partial void DeferredConnectionChanged_HostPort(ILogger logger, string host, int port);

    [LoggerMessage(EventId = 2130, Level = LogLevel.Warning, Message = "连接断开: {Host}:{Port}")]
    internal static partial void DeferredConnectionChanged_HostPort_Warning(ILogger logger, string host, int port);

    [LoggerMessage(EventId = 2131, Level = LogLevel.Error, Message = "_gameLobby is not assigned!")]
    internal static partial void ValidateExports_GameLobbyAssigned(ILogger logger);

    [LoggerMessage(EventId = 2132, Level = LogLevel.Error, Message = "_serverMgmtPanel is not assigned!")]
    internal static partial void ValidateExports_ServerMgmtPanelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2133, Level = LogLevel.Error, Message = "_modPanel is not assigned!")]
    internal static partial void ValidateExports_ModPanelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2134, Level = LogLevel.Error, Message = "HostInput is not assigned!")]
    internal static partial void Ready_HostInputAssigned(ILogger logger);

    [LoggerMessage(EventId = 2135, Level = LogLevel.Error, Message = "PortInput is not assigned!")]
    internal static partial void Ready_PortInputAssigned(ILogger logger);

    [LoggerMessage(EventId = 2136, Level = LogLevel.Error, Message = "ConnectButton is not assigned!")]
    internal static partial void Ready_ConnectButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2137, Level = LogLevel.Error, Message = "ServerManageButton is not assigned!")]
    internal static partial void Ready_ServerManageButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2138, Level = LogLevel.Error, Message = "ModManageButton is not assigned!")]
    internal static partial void Ready_ModManageButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2139, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2140, Level = LogLevel.Error, Message = "UserNameInput is not assigned!")]
    internal static partial void Ready_UserNameInputAssigned(ILogger logger);

    [LoggerMessage(EventId = 2141, Level = LogLevel.Error, Message = "PasswordInput is not assigned!")]
    internal static partial void Ready_PasswordInputAssigned(ILogger logger);

    [LoggerMessage(EventId = 2142, Level = LogLevel.Error, Message = "ModItemInterRefs node not found.")]
    internal static partial void Ready_ModItemInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2143, Level = LogLevel.Error, Message = "EnableToggle is not assigned!")]
    internal static partial void Ready_EnableToggleAssigned(ILogger logger);

    [LoggerMessage(EventId = 2144, Level = LogLevel.Error, Message = "RowButton is not assigned!")]
    internal static partial void Ready_RowButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2145, Level = LogLevel.Error, Message = "IdLabel is not assigned!")]
    internal static partial void Ready_IdLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2146, Level = LogLevel.Error, Message = "CompositionLabel is not assigned!")]
    internal static partial void Ready_CompositionLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2147, Level = LogLevel.Error, Message = "DependencyLabel is not assigned!")]
    internal static partial void Ready_DependencyLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2148, Level = LogLevel.Error, Message = "ErrorLabel is not assigned!")]
    internal static partial void Ready_ErrorLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2149, Level = LogLevel.Error, Message = "ModManagementPanelInterRefs node not found.")]
    internal static partial void Ready_ModManagementPanelInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2150, Level = LogLevel.Warning, Message = "ModAssets is null.")]
    internal static partial void Refresh_ModAssetsNull(ILogger logger);

    [LoggerMessage(EventId = 2151, Level = LogLevel.Warning, Message = "创建 mods 目录失败：{Path}")]
    internal static partial void OnOpenFolderPressed_Mods(ILogger logger, Exception? exception, string path);

    [LoggerMessage(EventId = 2152, Level = LogLevel.Warning, Message = "打开 mods 目录被系统拒绝")]
    internal static partial void OnOpenFolderPressed_Mods_Warning(ILogger logger);

    [LoggerMessage(EventId = 2153, Level = LogLevel.Error, Message = "ModRowList is not assigned!")]
    internal static partial void Ready_ModRowListAssigned(ILogger logger);

    [LoggerMessage(EventId = 2154, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2155, Level = LogLevel.Error, Message = "RescanButton is not assigned!")]
    internal static partial void Ready_RescanButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2156, Level = LogLevel.Error, Message = "OpenFolderButton is not assigned!")]
    internal static partial void Ready_OpenFolderButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2157, Level = LogLevel.Error, Message = "CloseButton is not assigned!")]
    internal static partial void Ready_CloseButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2158, Level = LogLevel.Error, Message = "ModRowListInterRefs node not found.")]
    internal static partial void Ready_ModRowListInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2159, Level = LogLevel.Error, Message = "ItemScene or ModRows is not ready, skip {ModId}.")]
    internal static partial void AddRow_ItemSceneModRowsReadySkip(ILogger logger, string modId);

    [LoggerMessage(EventId = 2160, Level = LogLevel.Error, Message = "ModRows is not assigned!")]
    internal static partial void Ready_ModRowsAssigned(ILogger logger);

    [LoggerMessage(EventId = 2161, Level = LogLevel.Error, Message = "EmptyHint is not assigned!")]
    internal static partial void Ready_EmptyHintAssigned(ILogger logger);

    [LoggerMessage(EventId = 2162, Level = LogLevel.Error, Message = "ItemScene is not assigned!")]
    internal static partial void Ready_ItemSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2163, Level = LogLevel.Error, Message = "RoomInfoInterRefs node not found.")]
    internal static partial void Ready_RoomInfoInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2164, Level = LogLevel.Error, Message = "DungeonLabel is not assigned!")]
    internal static partial void Ready_DungeonLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2165, Level = LogLevel.Error, Message = "PasswordLabel is not assigned!")]
    internal static partial void Ready_PasswordLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2166, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned_Error_2(ILogger logger);

    [LoggerMessage(EventId = 2167, Level = LogLevel.Error, Message = "HostLabel is not assigned!")]
    internal static partial void Ready_HostLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2168, Level = LogLevel.Error, Message = "PlayersLabel is not assigned!")]
    internal static partial void Ready_PlayersLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2169, Level = LogLevel.Error, Message = "DescriptionLabel is not assigned!")]
    internal static partial void Ready_DescriptionLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2170, Level = LogLevel.Error, Message = "BgPanel is not assigned!")]
    internal static partial void Ready_BgPanelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2171, Level = LogLevel.Error, Message = "RoomPreparationInterRefs node not found.")]
    internal static partial void Ready_RoomPreparationInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2172, Level = LogLevel.Information, Message = "RoomPreparation ready")]
    internal static partial void Ready_RoomPreparationReady(ILogger logger);

    [LoggerMessage(EventId = 2173, Level = LogLevel.Information, Message = "进入房间: {RoomId}, isHost={IsHost}")]
    internal static partial void EnterRoom_IsHost(ILogger logger, Session.Contracts.RoomId roomId, bool isHost);

    [LoggerMessage(EventId = 2174, Level = LogLevel.Error, Message = "内容不一致：房间 {RoomId} 指纹 {RoomFp}，本地 {LocalFp}。缺少 mod 或版本不符。")]
    internal static partial void EnterRoom_Mod(ILogger logger, Session.Contracts.RoomId roomId, string roomFp, string localFp);

    [LoggerMessage(EventId = 2175, Level = LogLevel.Warning, Message = "副本 {DungeonKey} 未配置玩家阵营选项，无法添加单位 {UnitKey}")]
    internal static partial void AddUnit_DungeonKeyUnitKey(ILogger logger, string? dungeonKey, string unitKey);

    [LoggerMessage(EventId = 2176, Level = LogLevel.Error, Message = "快照内容不一致：房间 {RoomId} 指纹 {RoomFp}，本地 {LocalFp}。")]
    internal static partial void OnRoomSnapshotUpdated_RoomIdRoomFpLocalFp(ILogger logger, string roomId, string roomFp, string localFp);

    [LoggerMessage(EventId = 2177, Level = LogLevel.Information, Message = "请求开始战斗: {RoomId}, units={UnitCount}")]
    internal static partial void OnStartBattleAsHost_Units(ILogger logger, Session.Contracts.RoomId roomId, int unitCount);

    [LoggerMessage(EventId = 2178, Level = LogLevel.Error, Message = "HostLabel is not assigned!")]
    internal static partial void Ready_HostLabelAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2179, Level = LogLevel.Error, Message = "DungeonNameLabel is not assigned!")]
    internal static partial void Ready_DungeonNameLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2180, Level = LogLevel.Error, Message = "PlayersLabel is not assigned!")]
    internal static partial void Ready_PlayersLabelAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2181, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned_Error_3(ILogger logger);

    [LoggerMessage(EventId = 2182, Level = LogLevel.Error, Message = "InfoLabel is not assigned!")]
    internal static partial void Ready_InfoLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2183, Level = LogLevel.Error, Message = "SelectUnitButton is not assigned!")]
    internal static partial void Ready_SelectUnitButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2184, Level = LogLevel.Error, Message = "RemoveUnitButton is not assigned!")]
    internal static partial void Ready_RemoveUnitButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2185, Level = LogLevel.Error, Message = "StartBattleButton is not assigned!")]
    internal static partial void Ready_StartBattleButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2186, Level = LogLevel.Error, Message = "BackButton is not assigned!")]
    internal static partial void Ready_BackButtonAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2187, Level = LogLevel.Error, Message = "UnitCardGrid is not assigned!")]
    internal static partial void Ready_UnitCardGridAssigned(ILogger logger);

    [LoggerMessage(EventId = 2188, Level = LogLevel.Error, Message = "UnitSelectPanel is not assigned!")]
    internal static partial void Ready_UnitSelectPanelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2189, Level = LogLevel.Error, Message = "UnitCardScene is not assigned!")]
    internal static partial void Ready_UnitCardSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2190, Level = LogLevel.Error, Message = "UnitSelectPanelInterRefs node not found.")]
    internal static partial void Ready_UnitSelectPanelInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2191, Level = LogLevel.Error, Message = "TitleLabel is not assigned!")]
    internal static partial void Ready_TitleLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2192, Level = LogLevel.Error, Message = "UnitCardGrid is not assigned!")]
    internal static partial void Ready_UnitCardGridAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2193, Level = LogLevel.Error, Message = "BackButton is not assigned!")]
    internal static partial void Ready_BackButtonAssigned_Error_2(ILogger logger);

    [LoggerMessage(EventId = 2194, Level = LogLevel.Error, Message = "UnitCardScene is not assigned!")]
    internal static partial void Ready_UnitCardSceneAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2195, Level = LogLevel.Error, Message = "ServerManagementPanelInterRefs node not found.")]
    internal static partial void Ready_ServerManagementPanelInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2196, Level = LogLevel.Information, Message = "ServerManagementPanel ready")]
    internal static partial void Ready_ServerManagementPanelReady(ILogger logger);

    [LoggerMessage(EventId = 2197, Level = LogLevel.Information, Message = "启动服务器: port={Port}")]
    internal static partial void OnStartPressed_Port(ILogger logger, int port);

    [LoggerMessage(EventId = 2198, Level = LogLevel.Information, Message = "停止服务器")]
    internal static partial void OnStopPressed_Message(ILogger logger);

    [LoggerMessage(EventId = 2199, Level = LogLevel.Error, Message = "PortInput is not assigned!")]
    internal static partial void Ready_PortInputAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2200, Level = LogLevel.Error, Message = "StartButton is not assigned!")]
    internal static partial void Ready_StartButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2201, Level = LogLevel.Error, Message = "StopButton is not assigned!")]
    internal static partial void Ready_StopButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2202, Level = LogLevel.Error, Message = "CloseButton is not assigned!")]
    internal static partial void Ready_CloseButtonAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2203, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned_Error_4(ILogger logger);

    [LoggerMessage(EventId = 2204, Level = LogLevel.Error, Message = "PasswordInput is not assigned!")]
    internal static partial void Ready_PasswordInputAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2205, Level = LogLevel.Error, Message = "UnitCardInterRefs node not found.")]
    internal static partial void Ready_UnitCardInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2206, Level = LogLevel.Error, Message = "NameLabel is not assigned!")]
    internal static partial void Ready_NameLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2207, Level = LogLevel.Error, Message = "UserNameLabel is not assigned!")]
    internal static partial void Ready_UserNameLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2208, Level = LogLevel.Error, Message = "HpLabel is not assigned!")]
    internal static partial void Ready_HpLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2209, Level = LogLevel.Error, Message = "HpValueLabel is not assigned!")]
    internal static partial void Ready_HpValueLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2210, Level = LogLevel.Error, Message = "BgPanel is not assigned!")]
    internal static partial void Ready_BgPanelAssigned_Error(ILogger logger);

}
