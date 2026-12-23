/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kinggod.Data.Entities;

[Table("Settings")]
public class SettingEntity
{
    [Key]
    [Column("Key")]
    public string Key
    {
        get;
        set;
    } = string.Empty;

    [Column("Value")]
    public string? Value
    {
        get;
        set;
    }
}