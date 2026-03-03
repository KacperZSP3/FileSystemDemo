// ============================================================================
// LEKCJA: File system — operacje na plikach
// Plik: PlikiPage.xaml.cs — logika operacji na plikach
// ============================================================================
//
// SPIS ODNIESIEŃ DO LEKCJI:
//   - OnZapiszTekstClicked()    → Sekcja 3.2: File.WriteAllTextAsync
//   - OnOdczytajTekstClicked()  → Sekcja 3.2: File.ReadAllTextAsync
//   - OnDodajWpisClicked()      → Sekcja 3.2: File.AppendAllTextAsync
//   - OnWyczyscDziennikClicked()→ Sekcja 3.4: File.Delete
//   - OnPokazKatalogiClicked()  → Sekcja 2: Katalogi aplikacji
//   - OnWybierzPlikClicked()    → Sekcja 5: FilePicker
//
// ============================================================================
namespace FileSystemDemo
{
    public partial class MainPage : ContentPage
    {

        string sciezkaTekstu => Path.Combine(
        FileSystem.Current.AppDataDirectory, "moj_tekst.txt");

        string sciezkaDziennika => Path.Combine(
        FileSystem.Current.AppDataDirectory, "dziennik.txt");

        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Odśwież dziennik przy każdym pojawieniu się strony.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await OdswiezDziennik();
        }


        // ========================================================================
        // SEKCJA 1: ZAPIS I ODCZYT TEKSTU
        // ========================================================================

        /// <summary>
        /// Zapisuje tekst z Entry do pliku.
        /// >>> Sekcja 3.2: File.WriteAllTextAsync
        ///
        /// WriteAllTextAsync tworzy plik jeśli nie istnieje.
        /// Jeśli plik istnieje — NADPISUJE całą zawartość.
        /// </summary>
        async void OnZapiszTekstClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ZapisEntry.Text))
            {
                await DisplayAlert("Błąd", "Wpisz tekst do zapisania.", "OK");
                return;
            }

            // >>> Sekcja 3.2 — Zapis tekstu do pliku
            await File.WriteAllTextAsync(sciezkaTekstu, ZapisEntry.Text);

            ZapisEntry.Text = "";
            await DisplayAlert("Sukces", "Tekst zapisany w pliku moj_tekst.txt", "OK");
        }


        /// <summary>
        /// Odczytuje tekst z pliku i wyświetla w Label.
        /// >>> Sekcja 3.2: File.ReadAllTextAsync
        /// >>> Sekcja 3.3: File.Exists — sprawdzanie istnienia
        ///
        /// ZAWSZE sprawdzajcie File.Exists przed odczytem!
        /// Próba odczytu nieistniejącego pliku → FileNotFoundException.
        /// </summary>
        async void OnOdczytajTekstClicked(object sender, EventArgs e)
        {
            // >>> Sekcja 3.3 — Sprawdź czy plik istnieje
            if (File.Exists(sciezkaTekstu))
            {
                // >>> Sekcja 3.2 — Odczyt tekstu z pliku
                string tresc = await File.ReadAllTextAsync(sciezkaTekstu);

                OdczytanyTekstLabel.Text = tresc;
                OdczytanyTekstLabel.TextColor = Colors.Black;
            }
            else
            {
                OdczytanyTekstLabel.Text = "(plik nie istnieje — zapisz coś najpierw)";
                OdczytanyTekstLabel.TextColor = Colors.Red;
            }
        }


        // ========================================================================
        // SEKCJA 2: DZIENNIK — APPEND
        // ========================================================================

        /// <summary>
        /// Dopisuje wpis z datą i godziną na końcu pliku dziennika.
        /// >>> Sekcja 3.2: File.AppendAllTextAsync
        ///
        /// AppendAllTextAsync DOPISUJE tekst na końcu pliku.
        /// Nie nadpisuje — w przeciwieństwie do WriteAllTextAsync.
        /// Idealny do dzienników, logów, historii.
        /// </summary>
        async void OnDodajWpisClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(WpisEditor.Text))
            {
                await DisplayAlert("Błąd", "Wpisz treść wpisu.", "OK");
                return;
            }

            // >>> Sekcja 3.2 — Format wpisu: [data godzina] Treść
            string wpis = $"[{DateTime.Now:dd.MM.yyyy HH:mm}] {WpisEditor.Text.Trim()}\n";

            // Dopisz na końcu pliku (nie nadpisuj!)
            await File.AppendAllTextAsync(sciezkaDziennika, wpis);

            WpisEditor.Text = "";
            await OdswiezDziennik();
        }


        /// <summary>
        /// Odświeża widok dziennika — odczytuje plik i wyświetla w Label.
        /// </summary>
        async Task OdswiezDziennik()
        {
            if (File.Exists(sciezkaDziennika))
            {
                string tresc = await File.ReadAllTextAsync(sciezkaDziennika);

                if (!string.IsNullOrWhiteSpace(tresc))
                {
                    DziennikLabel.Text = tresc;
                    DziennikLabel.TextColor = Colors.Black;
                    return;
                }
            }

            DziennikLabel.Text = "(brak wpisów)";
            DziennikLabel.TextColor = Colors.Gray;
        }


        /// <summary>
        /// Usuwa plik dziennika po potwierdzeniu.
        /// >>> Sekcja 3.4: File.Delete
        /// </summary>
        async void OnWyczyscDziennikClicked(object sender, EventArgs e)
        {
            if (!File.Exists(sciezkaDziennika))
            {
                await DisplayAlert("Info", "Dziennik jest już pusty.", "OK");
                return;
            }

            bool potwierdzone = await DisplayAlert(
                "Potwierdzenie",
                "Czy na pewno chcesz wyczyścić cały dziennik?",
                "Wyczyść", "Anuluj");

            if (potwierdzone)
            {
                // >>> Sekcja 3.4 — Usunięcie pliku
                File.Delete(sciezkaDziennika);
                await OdswiezDziennik();
            }
        }


        // ========================================================================
        // SEKCJA 3: INFORMACJE O KATALOGACH
        // ========================================================================

        /// <summary>
        /// Wyświetla informacje o katalogach aplikacji i listę plików.
        /// >>> Sekcja 2.1: AppDataDirectory — dane trwałe
        /// >>> Sekcja 2.2: CacheDirectory — dane tymczasowe
        /// >>> Sekcja 3.5: Directory.GetFiles — lista plików
        /// </summary>
        void OnPokazKatalogiClicked(object sender, EventArgs e)
        {
            // >>> Sekcja 2.1 — AppDataDirectory: ścieżka do danych trwałych
            string appData = FileSystem.Current.AppDataDirectory;

            // >>> Sekcja 2.2 — CacheDirectory: ścieżka do danych tymczasowych
            string cache = FileSystem.Current.CacheDirectory;

            KatalogiInfoLabel.Text =
                $"AppDataDirectory:\n{appData}\n\n" +
                $"CacheDirectory:\n{cache}";

            // >>> Sekcja 3.5 — Directory.GetFiles listuje pliki w katalogu
            string[] pliki = Directory.GetFiles(appData);

            if (pliki.Length == 0)
            {
                ListaPlkowLabel.Text = "Brak plików w AppDataDirectory";
            }
            else
            {
                var lista = new List<string>();
                long lacznyRozmiar = 0;

                foreach (string sciezka in pliki)
                {
                    // Path.GetFileName wyciąga samą nazwę pliku ze ścieżki
                    string nazwa = Path.GetFileName(sciezka);

                    // FileInfo daje szczegóły: rozmiar, data utworzenia itp.
                    long rozmiar = new FileInfo(sciezka).Length;
                    lacznyRozmiar += rozmiar;

                    string rozmiarTekst = rozmiar < 1024
                        ? $"{rozmiar} B"
                        : $"{rozmiar / 1024.0:F1} KB";

                    lista.Add($"• {nazwa} ({rozmiarTekst})");
                }

                string rozmiarLaczny = lacznyRozmiar < 1024
                    ? $"{lacznyRozmiar} B"
                    : $"{lacznyRozmiar / 1024.0:F1} KB";

                ListaPlkowLabel.Text =
                    $"Pliki ({pliki.Length}, łącznie {rozmiarLaczny}):\n" +
                    string.Join("\n", lista);
            }
        }


        // ========================================================================
        // SEKCJA 4: FILEPICKER
        // ========================================================================

        /// <summary>
        /// Otwiera systemowe okno wyboru pliku i wyświetla zawartość.
        /// >>> Sekcja 5.1: FilePicker.Default.PickAsync
        /// >>> Sekcja 5.2: PickOptions i FilePickerFileType
        /// >>> Sekcja 5.3: FileResult — FileName, OpenReadAsync
        ///
        /// PickAsync zwraca FileResult lub null (gdy użytkownik anulował).
        /// FileResult.OpenReadAsync() daje strumień do odczytu pliku.
        /// </summary>
        async void OnWybierzPlikClicked(object sender, EventArgs e)
        {
            try
            {
                // >>> Sekcja 5.2 — Konfiguracja filtrowania typów plików
                // Android: MIME type, iOS: UTType, Windows: rozszerzenie
                var opcje = new PickOptions
                {
                    PickerTitle = "Wybierz plik tekstowy",
                    FileTypes = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                        { DevicePlatform.Android, new[] { "text/plain" } },
                        { DevicePlatform.iOS, new[] { "public.plain-text" } },
                        { DevicePlatform.WinUI, new[] { ".txt" } },
                        })
                };

                // >>> Sekcja 5.1 — Otwarcie okna wyboru pliku
                var wynik = await FilePicker.Default.PickAsync(opcje);

                if (wynik == null)
                {
                    // Użytkownik anulował — wynik jest null
                    ImportStatusLabel.Text = "Import anulowany";
                    ImportStatusLabel.TextColor = Colors.Gray;
                    return;
                }

                // >>> Sekcja 5.3 — FileResult: FileName i OpenReadAsync
                ImportStatusLabel.Text = $"Wybrany plik: {wynik.FileName}";
                ImportStatusLabel.TextColor = Colors.DarkGreen;

                // Odczytaj zawartość pliku ze strumienia
                using var strumien = await wynik.OpenReadAsync();
                using var czytnik = new StreamReader(strumien);
                string tresc = await czytnik.ReadToEndAsync();

                // Ogranicz wyświetlaną treść (dla bezpieczeństwa)
                if (tresc.Length > 2000)
                    tresc = tresc.Substring(0, 2000) + "\n\n... (obcięto — plik jest za duży)";

                ImportTrescLabel.Text = tresc;
                ImportFrame.IsVisible = true;
            }
            catch (Exception ex)
            {
                // Obsługa błędów — np. brak uprawnień
                await DisplayAlert("Błąd",
                    $"Nie udało się odczytać pliku: {ex.Message}", "OK");

                ImportStatusLabel.Text = "Błąd importu";
                ImportStatusLabel.TextColor = Colors.Red;
            }
        }
    }
}