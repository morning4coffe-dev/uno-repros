# uno-repros

Minimal reproduction apps for [Uno Platform](https://github.com/unoplatform/uno) issues. One folder per issue; each is a standalone `dotnet new unoapp` (Skia renderer, iOS + desktop heads) with only the code needed to show the problem.

| Folder | Issue |
| --- | --- |
| [commandbarflyout-toggle-alignment](commandbarflyout-toggle-alignment) | CommandBarFlyout: AppBarToggleButton icons sit higher than AppBarButton icons when primary labels are hidden |
| [contentdialog-ios-safe-area](contentdialog-ios-safe-area) | [iOS] ContentDialog smoke layer doesn't cover the safe area |
- [`splash-dark-theme/`](splash-dark-theme/): launch screen stays light on a dark phone (Android, iOS), related to unoplatform/uno#8096.
