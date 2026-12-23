/*
Copyright (c) Kinggod Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace Kinggod.Helpers;

public static class EndpointImage
{
    public static ImageSource Create(string url) => new BitmapImage(new Uri(url));
}