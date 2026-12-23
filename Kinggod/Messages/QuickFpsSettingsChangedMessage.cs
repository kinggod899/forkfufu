/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging.Messages;
using Kinggod.Models;

namespace Kinggod.Messages;

public class QuickFpsSettingsChangedMessage : ValueChangedMessage<QuickFpsSettings>
{
    public QuickFpsSettingsChangedMessage(QuickFpsSettings settings) : base(settings)
    {
    }
}