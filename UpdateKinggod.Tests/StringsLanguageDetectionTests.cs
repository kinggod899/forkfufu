using Updater;
using Xunit;

namespace UpdateKinggod.Tests;

public sealed class StringsLanguageDetectionTests
{
    [Theory]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=vi-VN" }, "en", "vi-VN")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang", "vi-VN" }, "zh", "vi-VN")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=zh-CN" }, "zh", "zh-CN")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=zh-CN" }, "en", "en-US")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=en-US" }, "zh", "zh-CN")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=fr-FR" }, "zh", "zh-CN")]
    [InlineData(new[] { "UpdateKinggod.exe", "--lang=fr-FR" }, "de", "en-US")]
    [InlineData(new[] { "UpdateKinggod.exe" }, "vi", "vi-VN")]
    [InlineData(new[] { "UpdateKinggod.exe" }, "zh", "zh-CN")]
    [InlineData(new[] { "UpdateKinggod.exe" }, "de", "en-US")]
    public void DetectLanguagePreservesNonVietnameseBehavior(string[] args, string systemIso, string expected)
    {
        Assert.Equal(expected, Strings.DetectLanguage(args, systemIso));
    }
}
