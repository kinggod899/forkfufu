/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Kinggod.Models;

namespace Kinggod.Contracts.Services;

public interface IUnifiedCheckinService
{
    Task<UnifiedCheckinResult> ExecuteAllCheckinsAsync(IProgress<string>? progress = null);
}