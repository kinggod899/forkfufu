/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging;
using Kinggod.Messages;
using Kinggod.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace Kinggod.Views;

public sealed partial class PluginPage : Page
{
    public PluginViewModel ViewModel
    {
        get;
    }

    public MainViewModel MainViewModel
    {
        get;
    }

    public ControlPanelViewModel ControlPanelViewModel
    {
        get;
    }

    public PluginPage()
    {
        ViewModel = App.GetService<PluginViewModel>();
        MainViewModel = App.GetService<MainViewModel>();
        ControlPanelViewModel = App.GetService<ControlPanelViewModel>();

        InitializeComponent();

        ViewModel.DuplicateDetected += ViewModel_DuplicateDetected;

    }
}