/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Messages;

public sealed record GameRoleChangedMessage(string AccountId, string Uid, string Region);

public sealed record GameRolesUpdatedMessage(string AccountId);

public sealed record FeatureGameRoleChangedMessage(Kinggod.Services.GameRoleScope Scope);