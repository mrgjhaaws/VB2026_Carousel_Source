# VB 2010 to 2026: source code

## Run it
1. Windows with Visual Studio 2026 Community and the **.NET desktop development** workload.
2. Unzip, then open `VbCarousel/VbCarousel.vbproj`.
3. Press F5. NuGet restores `Microsoft.Data.Sqlite` (needs internet the first time).
4. Click a button to open that slide's program.

## Files
- `SlideNN.vb`: the code printed on slide NN
- `SlideNN.Designer.vb`: controls and layout, built in code (not editable in the visual designer)
- `MainForm.vb`, `Program.vb`: menu and startup

Slides 1, 2 and 20 have no program.

## Not yet verified
This has not been built against the real Windows Forms or SQLite libraries, or run.
It was type-checked with hand-written stand-ins. Build it and try each slide before publishing.
