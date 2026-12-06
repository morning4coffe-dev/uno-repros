# Launch screen is light on a dark phone (Android, iOS)

Related: https://github.com/unoplatform/uno/issues/8096

## Repro

1. `dotnet new unoapp -n FlashRepro -platforms android --renderer skia` (unmodified template), `Uno.Sdk` 7.1.0-dev.63
   (Uno.Resizetizer 2.1.0-dev.5).
2. Android 15 (API 35) emulator, dark mode on (`adb shell cmd uimode night yes`).
3. Cold-launch the app.

The system launch screen is white for about 1.5 s, then the app appears dark (frames from `adb shell screenrecord`):

![template on a dark system](template-dark-system.png)

## Why

- `UnoSplashScreenDarkBackgroundColor` / `DarkFile` exist, but Uno.Resizetizer uses them on WebAssembly only (documented).
  On Android it writes `values/uno_colors.xml` only (no `values-night`); on iOS the generated `UnoSplash.storyboard` has a
  fixed sRGB background.
- The generated splash logo (`splash_screen_png.png` on Android, `splash_screen.png` on iOS) has `BackgroundColor` baked
  in, so even with a dark background added by hand the logo sits on a light square (iOS, and Android before 12) or a
  light disc (Android 12+).

## Workaround used in an app

- Android: `Resources/values-night/Colors.xml` overriding `uno_splash_color`; a transparent logo drawable for
  `android:windowSplashScreenAnimatedIcon` / `windowBackground`; `android:windowSplashScreenIconBackgroundColor` set to
  `@color/uno_splash_color`.
- iOS: an app `LaunchScreen.storyboard` whose background is an asset-catalog color with a dark appearance and whose logo
  is a transparent image set; Uno.Resizetizer's partial `UnoInfo.plist` removed from `PartialAppManifest` so
  `UILaunchStoryboardName` points at it.
- App with its own theme setting: on Android 12+ `UiModeManager.setApplicationNightMode` makes the system launch screen
  follow the app's theme rather than the system's.
