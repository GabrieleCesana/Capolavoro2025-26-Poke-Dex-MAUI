using Android.Graphics;
using Android.Widget;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace PokeDex.MAUI;

public static class SilhouetteHelper
{
    private static readonly float[] BlackMatrix =
    [
        0f, 0f, 0f, 0f, 0f,
        0f, 0f, 0f, 0f, 0f,
        0f, 0f, 0f, 0f, 0f,
        0f, 0f, 0f, 1f, 0f
    ];

    public static void SetSilhouette(ImageView imageView, bool enabled)
    {
        if (imageView is null) return;

        if (enabled)
        {
            var matrix = new ColorMatrix(BlackMatrix);
            imageView.SetColorFilter(new ColorMatrixColorFilter(matrix));
        }
        else
        {
            imageView.ClearColorFilter();
        }
    }

    public static void SetSilhouette(Image image, bool enabled)
    {
        if (image?.Handler?.PlatformView is ImageView imageView)
        {
            SetSilhouette(imageView, enabled);
        }
    }
}
