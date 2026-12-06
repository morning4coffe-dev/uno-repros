# RichEditBox doesn't bring the soft keyboard back on a tap (Android)

`dotnet new unoapp -platforms android --renderer skia`, `Uno.Sdk` 7.1.0-dev.63, with only `MainPage.xaml` replaced by
[`MainPage.xaml`](MainPage.xaml) (a `TextBox` and a `RichEditBox`). Android 15 (API 35) emulator.

1. Tap the RichEditBox: the keyboard opens.
2. Hide the keyboard (Back, or leave the app and come back). The RichEditBox keeps focus.
3. Tap the RichEditBox again: the caret moves, the keyboard does not open. There is no way to type until focus moves
   elsewhere and back.

The same steps on the TextBox re-open the keyboard.

![steps](steps.png)

`adb shell dumpsys input_method` `mInputShown` after each step:

| Step | TextBox | RichEditBox |
| --- | --- | --- |
| Tap | true | true |
| Back | false | false |
| Tap again | true | **false** |
| Home, return, tap | true | **false** |
