# MicroWin Mixology Bar

A tiny cross-platform wellness bar built with the Uno Platform (WebAssembly demo).

## Concept

MicroWin Mixology serves "micro-ritual drinks" for quick focus, calm, and social energy. Each drink pairs a short ritual (3–7 minutes) with a tiny task.

## Tech

- Uno Platform (WebAssembly)
- XAML + C# (WinUI style)

## How to run

```bash
# from the repo root
cd MicroWinMixology.App

# build the WASM target
dotnet build MicroWinMixology.App/MicroWinMixology.App.csproj -f net10.0-browserwasm

# run the project (will serve a local dev server)
dotnet run -f net10.0-browserwasm --project MicroWinMixology.App/MicroWinMixology.App.csproj

# open http://localhost:5000 in your browser
```

## Notes

- The homepage contains static sample cards under "Featured micro rituals" and "Today’s micro tasks".
- The Focus/Calm/Social buttons have a simple visual selection state (no filtering logic yet).

If you'd like, I can wire the cards/buttons to a small in-memory view model next.
# Getting Started

Welcome to the Uno Platform!

To discover how to get started with your new app: https://aka.platform.uno/get-started

For more information on how to use the Uno.Sdk or upgrade Uno Platform packages in your solution: https://aka.platform.uno/using-uno-sdk
