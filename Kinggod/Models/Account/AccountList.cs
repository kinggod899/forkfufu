/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Kinggod.Models;

public class AccountList
{
    public int Version
    {
        get;
        set;
    } = 1;

    public List<AccountEntry> Accounts
    {
        get;
        set;
    } = new();
}