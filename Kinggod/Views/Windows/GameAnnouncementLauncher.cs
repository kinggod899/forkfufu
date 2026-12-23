/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Contracts.Services;
using Kinggod.Models.GameAnnouncement;
using Kinggod.Services;

namespace Kinggod.Views;

public static class GameAnnouncementLauncher
{
    public static async Task OpenAsync()
    {
        AnnouncementViewMode mode = AnnouncementViewMode.New;

        try
        {
            var saved = await App.GetService<ILocalSettingsService>()
                .ReadSettingAsync(LocalSettingsService.AnnouncementViewModeKey);

            if (saved is string modeStr && Enum.TryParse(modeStr, out AnnouncementViewMode parsed))
            {
                mode = parsed;
            }
        }
        catch
        {
        }

        if (mode == AnnouncementViewMode.Classic)
        {
            new AnnouncementWindow().Activate();
        }
        else
        {
            new GameAnnouncementWindow().Activate();
        }
    }
}