using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using Windows.UI.Core;

namespace RebKeys;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();

        // An app that runs its own Undo/Redo for the editor (e.g. to group steps) handles the key on the way down.
        AddHandler(PreviewKeyDownEvent, new KeyEventHandler(OnPagePreviewKeyDown), handledEventsToo: false);
        Editor.TextChanged += (_, _) => Write($"text: \"{Text()}\"");
    }

    private void OnPagePreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key is not (VirtualKey.Z or VirtualKey.Y) || !CommandDown())
            return;

        var shift = Down(VirtualKey.Shift);
        if (HandleOnPage.IsChecked == true)
        {
            e.Handled = true;
            Write($"page handled {(shift ? "Shift+" : "")}{e.Key} (the editor should do nothing now)");
        }
        else
        {
            Write($"key {(shift ? "Shift+" : "")}{e.Key} left to the editor");
        }
    }

    private string Text()
    {
        Editor.Document.GetText(Microsoft.UI.Text.TextGetOptions.None, out var text);
        return text.TrimEnd('\r');
    }

    private void Write(string line) => Log.Text = line + "\n" + Log.Text;

    private static bool CommandDown() =>
        Down(VirtualKey.Control) || Down(VirtualKey.LeftWindows) || Down(VirtualKey.RightWindows);

    private static bool Down(VirtualKey key) =>
        InputKeyboardSource.GetKeyStateForCurrentThread(key).HasFlag(CoreVirtualKeyStates.Down);
}
