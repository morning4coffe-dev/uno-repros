using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace UnoRepro;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    private void Editor_Loaded(object sender, RoutedEventArgs e)
    {
        Editor.Document.SetText(TextSetOptions.None, "The lamp had not been lit in eleven years.");

        // Hide the labels of the selection flyout's primary commands (icon-only bar, e.g. for narrow windows).
        Editor.SelectionFlyout.Opening += (s, _) =>
        {
            foreach (var command in ((CommandBarFlyout)s!).PrimaryCommands)
            {
                switch (command)
                {
                    case AppBarButton b: b.LabelPosition = CommandBarLabelPosition.Collapsed; break;
                    case AppBarToggleButton t: t.LabelPosition = CommandBarLabelPosition.Collapsed; break;
                }
            }
        };
    }

    private void ShowFlyout_Click(object sender, RoutedEventArgs e)
        => FlyoutBase.ShowAttachedFlyout(FlyoutHost);
}
