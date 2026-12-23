/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kinggod.Helpers;
using Kinggod.Models;
using Kinggod.Services;

namespace Kinggod.ViewModels;

public partial class DiagnosticsViewModel : ObservableObject
{
    [ObservableProperty] private SystemDiagnosticsInfo _info = new();

    [ObservableProperty] private bool _isLoading = true;

    public async void InitializeAsync()
    {
        IsLoading = true;
        try
        {
            var service = new SystemDiagnosticsService();
            Info = await service.GetSystemInfoAsync();
        }
        catch
        {
            Info.Suggestion = "Diagnostics_InitServiceFailed".GetLocalized();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void CloseWindow(object window)
    {
        (window as Microsoft.UI.Xaml.Window)?.Close();
    }
}