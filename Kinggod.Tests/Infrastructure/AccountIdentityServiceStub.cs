using Kinggod.Models.MiHoYo.Identity;

namespace Kinggod.Services.MiHoYo;

// Tests supply PassportClient's device callback without loading Windows device services.
public sealed class AccountIdentityService
{
    internal Task<DeviceIdentity> GetDeviceAsync(CancellationToken token = default) =>
        throw new InvalidOperationException("Inject the device callback in tests.");
}
