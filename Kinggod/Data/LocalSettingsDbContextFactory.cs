/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.EntityFrameworkCore.Design;

namespace Kinggod.Data;

public class LocalSettingsDbContextFactory : IDesignTimeDbContextFactory<LocalSettingsDbContext>
{
    public LocalSettingsDbContext CreateDbContext(string[] args)
    {
        var dbPath = Path.Combine(Path.GetTempPath(), "ef_design_LocalSettings.db");
        return new LocalSettingsDbContext(dbPath);
    }
}