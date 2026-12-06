using System.Windows;

namespace PxRemConverter;

/// <summary>Teksty interfejsu w dwóch językach. Podmiana słownika odświeża wszystkie DynamicResource.</summary>
public static class Localization
{
    public static bool IsPolish { get; private set; }

    private static readonly Dictionary<string, string> Pl = new()
    {
        ["s_switch_theme"] = "Przełącz motyw",
        ["s_switch_lang"] = "Zmień język",
        ["s_mode_units"] = "Jednostki",
        ["s_mode_aspect"] = "Proporcje",
        ["s_mode_percent"] = "Procenty",
        ["s_value"] = "WARTOŚĆ",
        ["s_base_size"] = "BAZOWY ROZMIAR (PX)",
        ["s_result"] = "WYNIK",
        ["s_copy"] = "Kopiuj",
        ["s_copied"] = "Skopiowano",
        ["s_units_footer"] = "Wpisz wartość z przecinkiem lub kropką. em zakłada, że element dziedziczy bazowy rozmiar czcionki. Kółko myszy nad polem zmienia wartość: krok 1, Shift 0,1, Ctrl 10.",
        ["s_original"] = "ORYGINAŁ (PX)",
        ["s_new"] = "NOWY (PX)",
        ["s_lock"] = "zablokuj proporcje",
        ["s_auto"] = "skaluj automatycznie",
        ["s_clear"] = "wyczyść",
        ["s_width"] = "szer.",
        ["s_height"] = "wys.",
        ["s_aspect_footer"] = "Zmiana jednego wymiaru przelicza drugi według proporcji oryginału. Kółko myszy nad polem: krok 1, Shift 0,1, Ctrl 10.",
        ["s_pct_of"] = "% z",
        ["s_pct_for"] = "dla",
        ["s_eq"] = "=",
        ["s_pct_eq"] = "% =",
        ["s_t1"] = "Procent z liczby",
        ["s_t2"] = "Jakim procentem jednej liczby jest druga",
        ["s_t3"] = "Dodaj procent do liczby",
        ["s_t4"] = "Odejmij procent od liczby",
        ["s_pct_footer"] = "Wyniki są tylko do odczytu, można je zaznaczyć i skopiować. Kółko myszy działa na każdym polu.",
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["s_switch_theme"] = "Switch theme",
        ["s_switch_lang"] = "Change language",
        ["s_mode_units"] = "Units",
        ["s_mode_aspect"] = "Proportions",
        ["s_mode_percent"] = "Percent",
        ["s_value"] = "VALUE",
        ["s_base_size"] = "BASE SIZE (PX)",
        ["s_result"] = "RESULT",
        ["s_copy"] = "Copy",
        ["s_copied"] = "Copied",
        ["s_units_footer"] = "Enter a value with a comma or a dot. em assumes the element inherits the base font size. Mouse wheel over a field changes its value: step 1, Shift 0.1, Ctrl 10.",
        ["s_original"] = "ORIGINAL (PX)",
        ["s_new"] = "NEW (PX)",
        ["s_lock"] = "lock proportions",
        ["s_auto"] = "scale automatically",
        ["s_clear"] = "clear",
        ["s_width"] = "width",
        ["s_height"] = "height",
        ["s_aspect_footer"] = "Changing one dimension recalculates the other using the original's proportions. Mouse wheel over a field: step 1, Shift 0.1, Ctrl 10.",
        ["s_pct_of"] = "% of",
        ["s_pct_for"] = "out of",
        ["s_eq"] = "=",
        ["s_pct_eq"] = "% =",
        ["s_t1"] = "Percentage of a number",
        ["s_t2"] = "What percent is one number of the other",
        ["s_t3"] = "Add a percentage to a number",
        ["s_t4"] = "Subtract a percentage from a number",
        ["s_pct_footer"] = "Results are read-only; you can select and copy them. Mouse wheel works on every field.",
    };

    public static void Apply(bool polish)
    {
        IsPolish = polish;
        var dict = new ResourceDictionary();
        foreach (KeyValuePair<string, string> entry in polish ? Pl : En)
            dict[entry.Key] = entry.Value;

        var merged = Application.Current.Resources.MergedDictionaries;
        merged.Clear();
        merged.Add(dict);
    }

    /// <summary>Tekst dla kodu (np. etykiety przycisków ustawiane w kodzie).</summary>
    public static string Get(string key) =>
        Application.Current.TryFindResource(key) as string ?? key;
}
