/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.RegularExpressions;

namespace Kinggod.Services.GameAnnouncement
{
    public static class GameAnnouncementRegex
    {
        public static readonly Regex XmlTimeTagRegex = new(
            "&lt;t class=\"t_(?:gl|lc)\".*?&gt;(?:<span .*?>)?(.*?)(?:</span>)?&lt;/t&gt;",
            RegexOptions.Multiline);
    }
}