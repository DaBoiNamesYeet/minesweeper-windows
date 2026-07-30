# Minesweeper for Windows

A clean, standalone Minesweeper game for Windows. No installer, account, or additional download is required.

## Download and play

1. Open the repository's **Releases** page.
2. Download **Minesweeper.exe** from the latest release.
3. Double-click the downloaded file.

Windows may show a SmartScreen notice because this free hobby build is not digitally signed. If it does, choose **More info**, confirm that the publisher is unknown, and select **Run anyway**.

## How to play

- **Left-click** a square to reveal it.
- **Right-click** a square to place or remove a flag.
- Click an already revealed number to clear its neighbours when you have placed the matching number of flags.
- Press **N** or **F2** to start a new game.

The first click is always safe. On the standard boards, all eight squares surrounding the first click are safe too.

## Difficulty levels

| Level | Board | Mines |
|---|---:|---:|
| Beginner | 9 × 9 | 10 |
| Intermediate | 16 × 16 | 40 |
| Expert | 30 × 16 | 99 |

## Build from source

The project intentionally uses only Windows components—C# WinForms and the .NET Framework compiler already included with Windows.

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The build script runs the game-engine tests before producing `build\Minesweeper.exe`.

## Source layout

- `GameEngine.cs` — mine placement, revealing, flags, chording, win/loss logic
- `Program.cs` — Windows interface and drawing
- `EngineTests.cs` — automated game-logic checks
- `build.ps1` — repeatable Windows build

## License

MIT
