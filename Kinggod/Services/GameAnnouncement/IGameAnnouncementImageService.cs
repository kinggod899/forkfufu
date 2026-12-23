/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Services.GameAnnouncement
{
    public interface IGameAnnouncementImageService
    {
        Task<byte[]?> GetImageBytesAsync(string? url, CancellationToken token = default);
    }
}