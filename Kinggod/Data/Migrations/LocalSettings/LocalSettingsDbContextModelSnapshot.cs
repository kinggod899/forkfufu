/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace Kinggod.Data.Migrations.LocalSettings;

[DbContext(typeof(LocalSettingsDbContext))]
partial class LocalSettingsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.28");

        modelBuilder.Entity("Kinggod.Data.Entities.SettingEntity", b =>
        {
            b.Property<string>("Key")
                .HasColumnType("TEXT")
                .HasColumnName("Key");

            b.Property<string>("Value")
                .HasColumnType("TEXT")
                .HasColumnName("Value");

            b.HasKey("Key");

            b.ToTable("Settings");
        });
    }
}