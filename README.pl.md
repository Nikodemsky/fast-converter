# Fast Converter

Minimalistyczny konwerter px / rem / em, proporcje obrazu i kalkulator procentów. Windows, WPF, .NET Framework 4.8.

## Wymagania
- Visual Studio 2022 z workloadem **.NET desktop development**
- Na komputerze docelowym nic nie trzeba instalować: .NET Framework 4.8 jest wbudowany w Windows 10 i 11.

## Budowanie
1. Otwórz `PxRemConverter.csproj` w Visual Studio.
2. Wybierz konfigurację **Release** i naciśnij **Build → Build Solution** (Ctrl+Shift+B).
3. Gotowy plik: `bin\Release\FastConverter.exe`.

## Język i motyw
- Język wybiera się automatycznie wg ustawień systemu (polski lub angielski). Przycisk **PL / EN** w nagłówku zmienia go ręcznie.
- Żarówka w nagłówku przełącza motyw: włączona = jasny, wyłączona = ciemny. Domyślnie motyw jest zgodny z ustawieniami Windows.

## Użycie
**Jednostki** - wpisz wartość, wybierz px / rem / em, ustaw bazowy rozmiar (domyślnie 16 px), kliknij **Kopiuj**.

**Proporcje** - wpisz rozmiar oryginału i nowy wymiar. Drugi wymiar przelicza się według proporcji. Kółko myszy nad polem skaluje nowy rozmiar, jeśli włączone jest **skaluj automatycznie**.

**Procenty** - cztery kalkulatory: procent z liczby, jakim procentem jednej liczby jest druga, dodawanie i odejmowanie procentu.

**Kółko myszy** nad dowolnym polem zmienia jego wartość: krok 1, z Shift 0,1, z Ctrl 10.
