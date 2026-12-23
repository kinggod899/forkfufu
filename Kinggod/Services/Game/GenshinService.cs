/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Models.Genshin;

namespace Kinggod.Services;

public interface IGenshinService
{
    Task<TravelersDiarySummary> GetTravelersDiarySummaryAsync(string uid, string cookie, string region, int month = 0,
        CancellationToken cancellationToken = default);
}

public class GenshinService : IGenshinService
{
    private readonly GenshinApiClient _client;

    public GenshinService()
    {
        _client = new GenshinApiClient();
    }

    public async Task<TravelersDiarySummary> GetTravelersDiarySummaryAsync(string uid, string cookie, string region,
        int month = 0, CancellationToken cancellationToken = default)
    {
        return await _client.GetTravelersDiarySummaryAsync(uid, cookie, region, month, cancellationToken);
    }
}