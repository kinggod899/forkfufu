/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json.Serialization;

namespace Kinggod.Services.Yae;

public sealed class YaeUiafResult
{
    [JsonPropertyName("info")]
    public YaeUiafInfo Info
    {
        get;
        set;
    } = new();

    [JsonPropertyName("list")]
    public List<YaeUiafItem> List
    {
        get;
        set;
    } = [];
}