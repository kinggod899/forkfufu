/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Runtime.InteropServices;

namespace Kinggod.Services.Yae;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct YaePropertyTypeValue
{
    public readonly int Type;
    public readonly double Value;
}