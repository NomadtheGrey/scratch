# scratch — ARCHIVE, as found

**Status: archived exactly as recovered. Not converted to a modern Unity.**

## Provenance

Recovered from Adam Bailey's Box account (`Unity Projects/Scratch`) on
2026-11-26/27 and uploaded file-for-file. Every file's SHA was verified
against the downloaded copy after the push. The first commit in this repo
is the project exactly as it sat in Box; this README arrived in a later
commit and is one of only two files here that aren't original (the other
is `.gitignore`).

## Dating

Unity 4.x era, by the project's own evidence: UnityScript (`.js`) files —
discontinued in 2018 — Visual Studio 2008-format solution files, and no
`ProjectVersion.txt`, which this era of Unity didn't write.

## What it is

The prototype draft that grew into **Adventure2** — the same script family
in an earlier state:

- `PlayerInput.cs` and `PlayerMain.cs` are byte-identical to Adventure2's.
- `Inventory.cs` is here in a younger, smaller form (~1.4 KB against
  Adventure2's ~4.2 KB) — the idea before the scroll-wheel cycling grew in.
- `Item.cs` and `Flicker.cs` sit at the Assets root here; Adventure2 later
  organized its experiments into folders.
- One scene, `prototype.unity`, built around the `Simple2Rooms` set: a
  chalice, a column, and a plinth (marble and anodized-aluminum materials)
  as prefabs, plus a torchlight — a small shrine-room prototype.

230 files, ~49 MB.

## What was left behind

Regenerable bulk was not archived: `Library/`, `obj/`, and the ReSharper
cache folder. The `.csproj`, `.unityproj`, and `.sln` files ARE committed,
deliberately — they're part of the as-found state.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.
