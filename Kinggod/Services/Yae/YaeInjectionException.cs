/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Services.Yae;

internal sealed class YaeInjectionException : Exception
{
    public YaeInjectionException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}