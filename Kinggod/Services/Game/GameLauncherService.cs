/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Contracts.Services;
using Kinggod.Helpers;
using Kinggod.Services.AuthTicket;
using Kinggod.Services.GameServer;
using Kinggod.ViewModels;

namespace Kinggod.Services;

public partial class GameLauncherService : IGameLauncherService
{
    private readonly ILocalSettingsService _localSettingsService;
    private readonly IGameConfigService _gameConfigService;
    private readonly ILauncherService _launcherService;
    private readonly ControlPanelViewModel _controlPanelModel;
    private readonly GameServerConfigurationService _gameServerConfigurationService;
    private readonly LightweightPluginService _lightweightPluginService;
    private readonly PluginGameVersionGuard _pluginGameVersionGuard;
    private readonly IScreenshotService _screenshotService;
    private readonly QuickFpsHotkeyService _quickFpsHotkeyService;
    private readonly IAuthTicketService _authTicketService;
    private readonly AccountManager _accountManager;
    private readonly GameRegistrySnapshot _registrySnapshot = new();

    private bool _lastUseInjection;

    public GameLauncherService(
        ILocalSettingsService localSettingsService,
        IGameConfigService gameConfigService,
        ILauncherService launcherService,
        ControlPanelViewModel controlPanelModel,
        IScreenshotService screenshotService,
        QuickFpsHotkeyService quickFpsHotkeyService,
        IAuthTicketService authTicketService,
        AccountManager accountManager,
        GameServerConfigurationService gameServerConfigurationService,
        LightweightPluginService lightweightPluginService,
        PluginGameVersionGuard pluginGameVersionGuard)
    {
        _localSettingsService = localSettingsService;
        _gameConfigService = gameConfigService;
        _launcherService = launcherService;
        _controlPanelModel = controlPanelModel;
        _screenshotService = screenshotService;
        _quickFpsHotkeyService = quickFpsHotkeyService;
        _authTicketService = authTicketService;
        _accountManager = accountManager;
        _gameServerConfigurationService = gameServerConfigurationService;
        _lightweightPluginService = lightweightPluginService;
        _pluginGameVersionGuard = pluginGameVersionGuard;
    }
}