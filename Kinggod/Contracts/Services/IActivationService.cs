/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Contracts.Services;

public interface IActivationService
{
    Task ActivateAsync(object activationArgs);
}