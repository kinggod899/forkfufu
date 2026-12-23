/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.Data.Sqlite;

namespace Kinggod.Helpers;

public static class SqlitePaths
{
    public static string BuildConnectionString(string dbPath)
    {
        return new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();
    }
}