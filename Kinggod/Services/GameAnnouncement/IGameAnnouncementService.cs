/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Models.GameAnnouncement;

namespace Kinggod.Services.GameAnnouncement
{
    public interface IGameAnnouncementService
    {
        Task<AnnouncementWrapper?> GetAnnouncementsAsync(
            string languageCode,
            AnnouncementRegion region,
            bool forceRefresh,
            CancellationToken token = default);
    }
}