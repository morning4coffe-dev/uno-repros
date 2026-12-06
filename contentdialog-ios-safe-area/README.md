# [iOS] ContentDialog smoke layer doesn't cover the safe area

Uno.Sdk 7.1.0-dev.63 (Uno.WinUI 7.1.0-dev.701), Skia renderer, iPhone 17 Pro Max simulator, iOS 26.3.

1. Run the iOS head (`dotnet build UnoRepro/UnoRepro.csproj -f net10.0-ios -p:RuntimeIdentifier=iossimulator-arm64`).
2. Tap "Show ContentDialog".
3. The page is dimmed only inside `VisibleBounds`: the status-bar band at the top and the home-indicator band at the bottom stay undimmed (light blue).

![ContentDialog on iOS](screenshots/ios_contentdialog.png)
