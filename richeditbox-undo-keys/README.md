# RichEditBox: Undo still runs after the key was handled, and Ctrl+Shift+Z undoes (WebAssembly)

`dotnet new unoapp -platforms wasm -platforms desktop --renderer skia`, `Uno.Sdk` 7.1.0-dev.63, with only
[`MainPage.xaml`](MainPage.xaml) and [`MainPage.xaml.cs`](MainPage.xaml.cs) replaced: a `RichEditBox`, a page-level
`PreviewKeyDown` handler that handles Ctrl+Z / Ctrl+Y (Cmd on a Mac) while the check box is on, and a log of the text
after every change. Run in WebKit (Safari engine) on macOS, and with `navigator.platform` set to `Win32` for Ctrl.

Steps: type `one`, press Left then Right (to end the undo step), type ` two`, press Ctrl+Z, then Ctrl+Shift+Z.

## 1. The editor still undoes after the page handled the key

Check box on. The page sets `e.Handled = true` for both keys, yet the editor still undoes on each one:
`one two` → `one` → ``.

![handled](handled.png)

Expected: the text doesn't change, as on WinUI, where a key handled on the way down never reaches the control. An app that runs its own Undo (to group steps, or to undo across documents) gets two
undos per key press.

`RichEditBox` runs its text commands from `OnPostKeyDown`, and `UIElement` raises `PostKeyDown` for every `KeyDown`
whether it was handled or not (`UIElement.RoutedEvents.cs`). `OnPostKeyDownSkia` never looks at `args.Handled`.

## 2. Ctrl+Shift+Z (Cmd+Shift+Z) undoes instead of redoing

Check box off. Ctrl+Z gives `one` (right), then Ctrl+Shift+Z gives `` (another undo) instead of `one two`.

![unhandled](unhandled.png)

Expected: Ctrl+Shift+Z / Cmd+Shift+Z redoes, like Ctrl+Y (Cmd+Shift+Z is the standard Redo on a Mac), or at least
does nothing. In `RichEditBox.editing.cs`, `case VirtualKey.Z when ctrl:` doesn't check Shift.
