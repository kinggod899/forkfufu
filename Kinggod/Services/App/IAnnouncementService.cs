/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Contracts.Services;

public interface IAnnouncementService
{
    Task<string?> CheckForNewAnnouncementAsync();

    Task<string> GetCurrentAnnouncementUrlAsync();
}