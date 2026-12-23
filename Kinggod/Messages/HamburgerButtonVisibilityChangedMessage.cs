/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Kinggod.Messages
{
    public class HamburgerButtonVisibilityChangedMessage : ValueChangedMessage<bool>
    {
        public HamburgerButtonVisibilityChangedMessage(bool isEnabled) : base(isEnabled)
        {
        }
    }
}