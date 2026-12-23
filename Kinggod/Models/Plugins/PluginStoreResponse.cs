/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Models;

public class PluginStoreResponse<T>
{
    public int Retcode
    {
        get;
        set;
    }

    public string Message
    {
        get;
        set;
    } = string.Empty;

    public T? Data
    {
        get;
        set;
    }
}