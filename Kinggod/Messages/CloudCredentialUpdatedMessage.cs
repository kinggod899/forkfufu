/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Kinggod.Messages;

public class CloudCredentialUpdatedMessage : ValueChangedMessage<string>
{
    public CloudCredentialUpdatedMessage(string uid, bool hasCredential) : base(uid)
    {
        HasCredential = hasCredential;
    }

    public bool HasCredential
    {
        get;
    }
}