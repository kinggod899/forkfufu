/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Messages
{
    public class GamePathChangedMessage
    {
        public string GamePath
        {
            get;
        }

        public GamePathChangedMessage(string path) => GamePath = path;
    }
}