# uno-repros

Minimal reproduction apps for [Uno Platform](https://github.com/unoplatform/uno) issues. One folder per issue; each is a standalone `dotnet new unoapp` (Skia renderer, iOS + desktop heads) with only the code needed to show the problem.

| Folder | Issue |
| --- | --- |
| [commandbarflyout-toggle-alignment](commandbarflyout-toggle-alignment) | CommandBarFlyout: AppBarToggleButton icons sit higher than AppBarButton icons when primary labels are hidden |
| [contentdialog-ios-safe-area](contentdialog-ios-safe-area) | [iOS] ContentDialog smoke layer doesn't cover the safe area |
| [splash-dark-theme](splash-dark-theme) | Launch screen stays light on a dark phone (Android, iOS), see unoplatform/uno#8096 |
| [richeditbox-keyboard-reshow](richeditbox-keyboard-reshow) | [Android] RichEditBox doesn't bring the soft keyboard back on a tap once it was dismissed |
| [filesavepicker-md-duplicate-name](filesavepicker-md-duplicate-name) | [Android] FileSavePicker names a second .md file "Notes.md (1)" |
| [richeditbox-undo-keys](richeditbox-undo-keys) | RichEditBox: Undo runs after the key was handled (unoplatform/uno#27338), and Ctrl+Shift+Z undoes (unoplatform/uno#27339) |
