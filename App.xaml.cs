using System.Globalization;
using System.Windows;

namespace PxRemConverter;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Język z ustawień systemu (polski = pl, w innym wypadku angielski); zmienisz ręcznie przyciskiem w oknie.
        // Musi być przed base.OnStartup, bo tam tworzy się okno.
        Localization.Apply(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pl");
        base.OnStartup(e);
    }
}
