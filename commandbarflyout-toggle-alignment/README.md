# CommandBarFlyout: AppBarToggleButton icons not vertically centered without labels

Uno.Sdk 7.1.0-dev.63 (Uno.WinUI 7.1.0-dev.701), Skia renderer, iOS 26.3 simulator.

1. Run the app (`dotnet build UnoRepro/UnoRepro.csproj -f net10.0-ios` or `dotnet run -f net10.0-desktop`).
2. Double-tap the word "lamp": the RichEditBox selection flyout (TextCommandBarFlyout) opens; the app hides the primary command labels in `Opening`. Bold / Italic / Underline (AppBarToggleButton) render higher than Cut / Copy (AppBarButton).
3. Tap "Show CommandBarFlyout": a plain CommandBarFlyout with icon-only AppBarButtons and AppBarToggleButtons shows the same offset.

![selection flyout](screenshots/ios_selection_flyout_crop.png)
![CommandBarFlyout](screenshots/ios_commandbarflyout_crop.png)
