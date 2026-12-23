/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Contracts.Services
{
    public interface ILocalSettingsService
    {
        void StartBackgroundLoad();

        Task<object?> ReadSettingAsync(string key);
        Task SaveSettingAsync<T>(string key, T value);

        Task<bool> TrySaveSettingAsync<T>(string key, T value);

        Task RemoveSettingAsync(string key);

        Task<bool> InvalidateAndReloadAsync();
    }
}