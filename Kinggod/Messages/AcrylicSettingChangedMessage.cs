/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Messages
{
    public class AcrylicSettingChangedMessage
    {
        public bool IsEnabled
        {
            get;
        }

        public AcrylicSettingChangedMessage(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }
    }
}