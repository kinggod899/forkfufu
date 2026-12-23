/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Services.Yae;

public sealed class YaeData
{
    public YaeData(YaeCommandKind kind, byte[] payload)
    {
        Kind = kind;
        Payload = payload;
    }


    public static YaeData SessionEnd
    {
        get;
    } = new(YaeCommandKind.SessionEnd, []);

    public YaeCommandKind Kind
    {
        get;
    }


    public byte[] Payload
    {
        get;
    }
}