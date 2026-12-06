using System.Windows;
using System.Windows.Media;

namespace PxRemConverter;

public static class ThemeManager
{
    public static bool IsDark { get; private set; } = true;

    private static readonly Dictionary<string, string> DarkPalette = new()
    {
        ["BgBrush"] = "#111111",
        ["SurfaceBrush"] = "#1B1B1B",
        ["LineBrush"] = "#2E2E2E",
        ["HoverBrush"] = "#262626",
        ["TextBrush"] = "#F2F2F2",
        ["MutedBrush"] = "#8A8A8A",
        ["AccentBrush"] = "#F2F2F2",
        ["SelectionBrush"] = "#444444",
    };

    private static readonly Dictionary<string, string> LightPalette = new()
    {
        ["BgBrush"] = "#FAFAFA",
        ["SurfaceBrush"] = "#FFFFFF",
        ["LineBrush"] = "#E4E4E4",
        ["HoverBrush"] = "#EFEFEF",
        ["TextBrush"] = "#141414",
        ["MutedBrush"] = "#8C8C8C",
        ["AccentBrush"] = "#141414",
        ["SelectionBrush"] = "#CFCFCF",
    };

    /// <summary>Podmienia pędzle w zasobach aplikacji; kontrolki z DynamicResource przerysują się same.</summary>
    public static void Apply(bool dark)
    {
        IsDark = dark;
        foreach (KeyValuePair<string, string> entry in dark ? DarkPalette : LightPalette)
        {
            var color = (Color)ColorConverter.ConvertFromString(entry.Value);
            Application.Current.Resources[entry.Key] = new SolidColorBrush(color);
        }
    }
}
