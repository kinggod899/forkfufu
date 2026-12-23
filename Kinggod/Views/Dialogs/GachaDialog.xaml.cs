/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Kinggod.Views;

public sealed partial class GachaDialog : ContentDialog
{
    public GachaViewModel ViewModel
    {
        get;
    }

    public GachaDialog()
    {
        ViewModel = App.GetService<GachaViewModel>();
        this.InitializeComponent();
    }

    private async void GachaDialog_Loaded(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
        {
            await ViewModel.OnViewLoadedAsync();
        }
    }
}