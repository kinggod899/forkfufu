/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Kinggod.Messages
{
    public class PageOverlayTargetOpacityChangedMessage : ValueChangedMessage<double>
    {
        public PageOverlayTargetOpacityChangedMessage(double opacity) : base(opacity)
        {
        }
    }
}