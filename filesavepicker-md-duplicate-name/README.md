# FileSavePicker names a second `.md` file `Notes.md (1)` (Android)

`dotnet new unoapp -platforms android --renderer skia`, `Uno.Sdk` 7.1.0-dev.63, with only
[`MainPage.xaml`](MainPage.xaml) and [`MainPage.xaml.cs`](MainPage.xaml.cs) replaced (one button that saves `Notes`
with the file type `.md`). Android 15 (API 35) emulator.

1. Tap **Save Notes.md**, keep the suggested name, tap Save: `Notes.md` is created.
2. Do it again: the file is created as `Notes.md (1)`, which no longer has the `.md` extension.

Expected `Notes (1).md`, which is what the system file picker produces for a type it knows (`.txt`, `.docx`).

![result](result.png)

`adb shell ls /sdcard/Download` afterwards:

```
Notes.md
Notes.md (1)
```

Cause: `MimeTypeService.GetFromExtension(".md")` has no entry and falls back to `application/octet-stream`, which is
the type `ACTION_CREATE_DOCUMENT` is started with. The document provider can't tell the extension from the name for that
type, so it appends ` (1)` to the whole name.

Workaround: `Uno.WinRTFeatureConfiguration.FileTypes.FileTypeToMimeMapping[".md"] = "text/markdown";` at startup.
With it the second file is `Notes (1).md`.
