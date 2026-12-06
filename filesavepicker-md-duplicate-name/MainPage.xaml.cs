using Windows.Storage;
using Windows.Storage.Pickers;

namespace FlashRepro;

public sealed partial class MainPage : Page
{
    public MainPage() => InitializeComponent();

    private async void OnSave(object sender, RoutedEventArgs e)
    {
        var picker = new FileSavePicker { SuggestedFileName = "Notes" };
        picker.FileTypeChoices.Add("Markdown", [".md"]);
        var file = await picker.PickSaveFileAsync();
        if (file is null)
            return;
        await FileIO.WriteTextAsync(file, "# Notes\n");
        Result.Text = "Saved as: " + file.Name;
    }
}
