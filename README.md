# Squirrel Kombat for Windows

[Download SquirrelKombat.exe](https://github.com/DocN/SquirrelKombat/releases/latest/download/SquirrelKombat.exe) and run it. The single file includes the artwork and all 23 audio tracks at 10% amplitude. This Windows build uses .NET Framework 4.x and the Windows multimedia services. No Mac installation, ROM or emulator is used.

Click Play at the lower left. Pick the number of players and mode. Use the walk keys to change characters. Click the lower-right confirmation button. When a scene preview appears, click the picture to start. Practice includes the original tutorial. The original special-move list is in Special Moves.txt. The shipped game logic and its existing content restrictions are preserved.

| Action | Player one | Player two (number pad) | Steam Input gamepad |
| --- | --- | --- | --- |
| Left and right | A and D | 4 and 6 | Stick or D-pad |
| Jump | W | 8 | Up |
| Punch | S | 5 | X |
| Kick | E | 9 | A |
| Uppercut | Space | 0 | B |
| Spin kick | Q | 7 | Y |

P pauses. Escape backs out. F11 toggles fullscreen. Use Num Lock for the second keyboard player. Settings and scores are stored in Preferences.bin under %LOCALAPPDATA%\SquirrelKombat\1.0.0.

## Steam Controller

Add SquirrelKombat.exe as a non-Steam game. Enable Steam Input for the shortcut, select a Gamepad layout, and launch from Steam. Both player slots accept XInput. For controller one, map the right trackpad to right joystick for cursor movement or to mouse, and right trigger to right trigger or left mouse click. Start sends Enter, Back sends Escape and left bumper sends P. Some Windows dialogs may need a keyboard or mouse. Controller buttons follow the in-game key settings.

## Fidelity and tests

This is a static translation of the supplied PowerPC application into Windows C# with Windows implementations of Mac services. The game runs its translated control flow, combat, menus and AI. Windows text, QuickDraw effects, color handling, fades, sound playback, timing, key events and dialogs may differ. Some obsolete Mac services are ignored. Exact parity across all situations has not been established. Hardware Steam Controller play and audible sound output have not been verified.

The Windows test ran through startup, character selection and combat. Six mode and player-count tests exercised practice, one-on-one with one or two players, tournament with one or two players and two-on-two. The original PowerPC and Windows move routines agreed on 1,860 pattern results and 186 global-state comparisons under controlled initial conditions with external services stubbed. This does not verify complete matches against the Mac version.

## Build and test

Run `./build.ps1` in PowerShell on Windows with the .NET Framework 4.x compiler. The script builds the standalone EXE and runs the matcher, state comparison and mode tests. Run `SquirrelKombat.exe --check` for a silent 600-frame test. It writes a screenshot to CheckData beside the executable.

Game.cs contains the static translation of 541 named routines. Memory.cs preserves big-endian data access. Host.cs, Dialogs.cs, Audio.cs and Window.cs implement Windows services. Bundle.cs extracts the embedded resources on first launch. The original game and its artwork and sounds are credited to Monkey Farm.
