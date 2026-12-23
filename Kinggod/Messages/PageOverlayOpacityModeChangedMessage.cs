/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Kinggod.Messages
{
    public class PageOverlayOpacityModeChangedMessage : ValueChangedMessage<bool>
    {
        public PageOverlayOpacityModeChangedMessage(bool isSemiTransparent) : base(isSemiTransparent)
        {
        }
    }
}