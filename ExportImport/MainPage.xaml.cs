namespace ExportImport
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void ExportButton_Clicked(object sender, EventArgs e)
        {
            /*******************************
            nazwa funkcji: ExportButton_Clicked
            opis funkcji: eksportuje notatki do pliku notatki_eksport.txt
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            *******************************/

            string path = Path.Combine(FileSystem.Current.AppDataDirectory, "notatki_eksport.txt");

            DateTime date = DateTime.Now;
            string dateString = date.ToString("[dd.MM.yyyy HH:mm]");
            string text = dateString + "\n" + NotesEditor.Text;

            await File.AppendAllTextAsync(path, text);

            LastOperationLabel.Text = "Last export: " + date.ToString("dd.MM.yyyy HH:mm") + " \nEksported to: notatki_eksport.txt";
        }

        private async void ImportButton_Clicked(object sender, EventArgs e)
        {
            /*******************************
            nazwa funkcji: ImportButton_Clicked
            opis funkcji: importuje zawartość z pliku tekstowego wybranego przez użytkownika i wyświetla je w kontrolce Editor
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            *******************************/

            var fileType = new PickOptions
            {
                PickerTitle = "Wybierz plik tekstowy",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            {DevicePlatform.Android, new[] {"text/plain"} },
            {DevicePlatform.iOS, new[] {"public.plain-text"} },
            {DevicePlatform.WinUI, new[]{".txt"} },
        })
            };

            try
            {
                var result = await FilePicker.Default.PickAsync(fileType);
                if (result != null)
                {
                    string fileName = result.FileName;
                    string fullPath = result.FullPath;

                    using var stream = await result.OpenReadAsync();
                    using var reader = new StreamReader(stream);
                    string text = await reader.ReadToEndAsync();

                    NotesEditor.Text = text;

                    DateTime date = DateTime.Now;
                    LastOperationLabel.Text = "Last import: " + date.ToString("dd.MM.yyyy HH:mm") + " \nImported file: " + fileName;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", "Nie udało się wybrać pliku", "OK");
            }
        }
    }
}
