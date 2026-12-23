/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kinggod.Models.MiHoYo.Passport;

public sealed class AigisSession
{
    [JsonPropertyName("session_id")]
    public string SessionId
    {
        get;
        set;
    } = "";

    [JsonPropertyName("mmt_type")]
    public int MmtType
    {
        get;
        set;
    }

    [JsonPropertyName("data")]
    public JsonElement Data
    {
        get;
        set;
    }
}