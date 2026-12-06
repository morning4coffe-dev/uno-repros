namespace UnoRepro;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    // On iOS the smoke layer does not cover the status bar / home indicator areas.
    private async void ShowDialog_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Rename project",
            Content = "The smoke layer should dim the whole window.",
            PrimaryButtonText = "OK",
            CloseButtonText = "Cancel",
        };
        await dialog.ShowAsync();
    }
}
