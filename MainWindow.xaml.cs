using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace PxRemConverter;

public partial class MainWindow : Window
{
    private const double FallbackBase = 16;
    private const string Dash = "—";

    private readonly DispatcherTimer _flashTimer = new() { Interval = TimeSpan.FromMilliseconds(1100) };

    // Blokada pętli: ustawiamy tekst innego pola bez reakcji na jego zdarzenie
    private bool _syncing;

    // true, gdy zmiana oryginału pochodzi z kółka myszy (wtedy działa auto-skalowanie)
    private bool _wheelOrigSync;

    // Stosunek wysokości do szerokości oryginału (null = jeszcze nieznany)
    private double? _origRatio;

    public MainWindow()
    {
        InitializeComponent();

        _flashTimer.Tick += (_, _) =>
        {
            _flashTimer.Stop();
            ResetCopyLabels();
        };

        ThemeManager.Apply(SystemUsesDarkTheme());
        UpdateThemeIcon();
        UpdateLangButton();
        ResetCopyLabels();

        BaseBox.Text = FallbackBase.ToString(CultureInfo.InvariantCulture);
        UnitPx.IsChecked = true;    // -> Unit_Changed -> przeliczenie
        ModeUnits.IsChecked = true; // -> Mode_Changed
        LockBtn.IsChecked = false;  // proporcje domyślnie odblokowane
        AutoBtn.IsChecked = true;   // skalowanie automatyczne domyślnie włączone

        // Domyślne wartości kalkulatora procentów (jak w przykładzie)
        foreach (var box in new[] { P1A, P2A, P3A, P4A }) box.Text = "1";
        foreach (var box in new[] { P1B, P2B, P3B, P4B }) box.Text = "100";

        Loaded += (_, _) => InputBox.Focus();
    }

    // ===== Tryb jednostek =====

    private Unit CurrentUnit =>
        UnitRem.IsChecked == true ? Unit.Rem :
        UnitEm.IsChecked == true ? Unit.Em : Unit.Px;

    private void Input_Changed(object sender, TextChangedEventArgs e) => Recalculate();

    private void Unit_Changed(object sender, RoutedEventArgs e) => Recalculate();

    private void Recalculate()
    {
        double baseSize = UnitConverter.TryParse(BaseBox.Text, out var b) && b > 0 ? b : FallbackBase;

        if (!UnitConverter.TryParse(InputBox.Text, out var value))
        {
            PxText.Text = Dash;
            RemText.Text = Dash;
            EmText.Text = Dash;
            return;
        }

        var c = UnitConverter.Calculate(value, CurrentUnit, baseSize);
        PxText.Text = UnitConverter.Format(c.Px);
        RemText.Text = UnitConverter.Format(c.Rem);
        EmText.Text = UnitConverter.Format(c.Em);
    }

    private void CopyPx_Click(object sender, RoutedEventArgs e) => Copy((Button)sender, PxText, "px");
    private void CopyRem_Click(object sender, RoutedEventArgs e) => Copy((Button)sender, RemText, "rem");
    private void CopyEm_Click(object sender, RoutedEventArgs e) => Copy((Button)sender, EmText, "em");

    private void Copy(Button button, TextBlock source, string suffix)
    {
        if (source.Text == Dash) return;

        try
        {
            Clipboard.SetText(source.Text + suffix);
        }
        catch (ExternalException)
        {
            return; // schowek bywa chwilowo zajęty przez inną aplikację
        }

        ResetCopyLabels();
        button.Content = Localization.Get("s_copied");
        _flashTimer.Stop();
        _flashTimer.Start();
    }

    private void ResetCopyLabels()
    {
        string label = Localization.Get("s_copy");
        CopyPxBtn.Content = label;
        CopyRemBtn.Content = label;
        CopyEmBtn.Content = label;
    }

    // ===== Tryb proporcji =====

    private void Mode_Changed(object sender, RoutedEventArgs e)
    {
        UnitsPanel.Visibility = ModeUnits.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        AspectPanel.Visibility = ModeAspect.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        PercentPanel.Visibility = ModePercent.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
    }

    private bool LockOn => LockBtn.IsChecked == true;
    private bool AutoScale => AutoBtn.IsChecked == true;

    /// <summary>
    /// Blokada włączona: proporcja zapisana, zmiana jednego pola przelicza drugie.
    /// Wyłączona: pola są niezależne, a proporcja jest brana z ostatnio poprawnej pary.
    /// </summary>
    private void Lock_Changed(object sender, RoutedEventArgs e)
    {
        if (LockOn && TryGetOriginal(out var w, out var h))
            _origRatio = h / w;
    }

    /// <summary>Zmiana szerokości lub wysokości oryginału (wpisanie lub kółko myszy).</summary>
    private void OrigSize_Changed(object sender, TextChangedEventArgs e)
    {
        if (_syncing) return;

        bool editingW = sender == OrigW;
        var other = editingW ? OrigH : OrigW;

        if (LockOn && _origRatio is double ratio &&
            UnitConverter.TryParse(((TextBox)sender).Text, out var v))
        {
            SetSynced(other, Whole(editingW ? v * ratio : v / ratio));
        }
        else if (TryGetOriginal(out var w, out var h))
        {
            _origRatio = h / w;
        }

        // Przy kółku z auto-skalowaniem nowy rozmiar skaluje Wheel_Changed, a nie proporcja
        if (!(_wheelOrigSync && AutoScale))
            UpdateNewHeight();
    }

    private void NewW_Changed(object sender, TextChangedEventArgs e)
    {
        if (_syncing) return;
        UpdateNewHeight();
    }

    private void NewH_Changed(object sender, TextChangedEventArgs e)
    {
        if (_syncing) return;
        UpdateNewWidth();
    }

    private void UpdateNewHeight()
    {
        if (_origRatio is double r && UnitConverter.TryParse(NewW.Text, out var w))
            SetSynced(NewH, Whole(w * r));
    }

    private void UpdateNewWidth()
    {
        if (_origRatio is double r && UnitConverter.TryParse(NewH.Text, out var h))
            SetSynced(NewW, Whole(h / r));
    }

    /// <summary>Skaluje oba wymiary nowego rozmiaru o ten sam współczynnik.</summary>
    private void ScaleNew(double factor)
    {
        if (UnitConverter.TryParse(NewW.Text, out var w))
            SetSynced(NewW, Whole(w * factor));

        if (UnitConverter.TryParse(NewH.Text, out var h))
            SetSynced(NewH, Whole(h * factor));
    }

    /// <summary>Czyści oba pola nowego rozmiaru.</summary>
    private void ClearNew_Click(object sender, RoutedEventArgs e)
    {
        SetSynced(NewW, string.Empty);
        SetSynced(NewH, string.Empty);
    }

    private bool TryGetOriginal(out double w, out double h)
    {
        bool okW = UnitConverter.TryParse(OrigW.Text, out w);
        bool okH = UnitConverter.TryParse(OrigH.Text, out h);
        return okW && okH && w > 0 && h > 0;
    }

    private void SetSynced(TextBox box, string text)
    {
        _syncing = true;
        try
        {
            box.Text = text;
        }
        finally
        {
            _syncing = false;
        }
    }

    /// <summary>Piksele zaokrąglamy do pełnych wartości, tak jak edytor obrazów.</summary>
    private static string Whole(double value) =>
        Math.Round(value, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);

    // ===== Kalkulator procentów =====

    private void Percent_Changed(object sender, TextChangedEventArgs e) => RecalculatePercent();

    private void RecalculatePercent()
    {
        // X% z Y
        P1R.Text = TryPair(P1A, P1B, out var x1, out var y1) ? UnitConverter.Format(x1 / 100 * y1) : Dash;

        // X dla Y = ? %
        P2R.Text = TryPair(P2A, P2B, out var x2, out var y2) && y2 != 0 ? UnitConverter.Format(x2 / y2 * 100) : Dash;

        // X + Y% = ?
        P3R.Text = TryPair(P3A, P3B, out var x3, out var y3) ? UnitConverter.Format(x3 * (1 + y3 / 100)) : Dash;

        // X - Y% = ?
        P4R.Text = TryPair(P4A, P4B, out var x4, out var y4) ? UnitConverter.Format(x4 * (1 - y4 / 100)) : Dash;
    }

    private static bool TryPair(TextBox a, TextBox b, out double x, out double y)
    {
        bool okA = UnitConverter.TryParse(a.Text, out x);
        bool okB = UnitConverter.TryParse(b.Text, out y);
        return okA && okB;
    }

    // ===== Kółko myszy: zmiana wartości w polu =====

    private void Wheel_Changed(object sender, MouseWheelEventArgs e)
    {
        if (sender is not TextBox box || e.Delta == 0) return;

        var mods = Keyboard.Modifiers;
        double step = mods.HasFlag(ModifierKeys.Shift) ? 0.1
                    : mods.HasFlag(ModifierKeys.Control) ? 10
                    : 1;

        if (!UnitConverter.TryParse(box.Text, out var oldValue)) oldValue = 0;

        double next = Math.Max(0, Math.Round(oldValue + Math.Sign(e.Delta) * step, 4));

        bool isOrig = box == OrigW || box == OrigH;

        // Zwykła zmiana tekstu: TextChanged przelicza pozostałe pola pary
        _wheelOrigSync = isOrig;
        try
        {
            box.Text = UnitConverter.Format(next);
        }
        finally
        {
            _wheelOrigSync = false;
        }
        box.CaretIndex = box.Text.Length;

        // Kółko na oryginale skaluje nowy rozmiar o ten sam procent
        if (isOrig && AutoScale && oldValue > 0 && next > 0)
            ScaleNew(next / oldValue);

        e.Handled = true;
    }

    // ===== Motyw: żarówka włączona = jasny motyw, wyłączona = ciemny =====

    private void ThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        ThemeManager.Apply(!ThemeManager.IsDark);
        UpdateThemeIcon();
        ApplyTitleBarTheme();
    }

    private void UpdateThemeIcon()
    {
        BulbFill.Visibility = ThemeManager.IsDark ? Visibility.Collapsed : Visibility.Visible;
        BulbOutline.SetResourceReference(Shape.StrokeProperty,
            ThemeManager.IsDark ? "MutedBrush" : "TextBrush");
    }

    /// <summary>Domyślny motyw wg ustawień Windows (Ustawienia > Kolory > Tryb aplikacji).</summary>
    private static bool SystemUsesDarkTheme()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            var value = key?.GetValue("AppsUseLightTheme");
            return value is not int light || light == 0;
        }
        catch
        {
            return true;
        }
    }

    // ===== Język =====

    private void LangToggle_Click(object sender, RoutedEventArgs e)
    {
        Localization.Apply(!Localization.IsPolish);
        UpdateLangButton();
        ResetCopyLabels();
    }

    private void UpdateLangButton() => LangBtn.Content = Localization.IsPolish ? "PL" : "EN";

    // ===== Ciemny pasek tytułu okna (Windows 10 20H1+ / 11) =====

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        ApplyTitleBarTheme();
    }

    private void ApplyTitleBarTheme()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero) return;

        int useDark = ThemeManager.IsDark ? 1 : 0;
        _ = DwmSetWindowAttribute(hwnd, 20, ref useDark, sizeof(int));
    }
}
