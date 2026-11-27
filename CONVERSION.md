# Conversion log

Status: **not started.**

The as-found Unity 4.x project lives in `old/` (also tagged `as-found` at
the commit that holds it in its original layout). The modern transcription
will be built at this repository root: a fresh current-Unity project whose
assets and scripts are transcribed from `old/` as needed.

Rules of the transcription:

- `old/` is never edited. It is the reference, not a workspace.
- Nothing is copied blindly: each asset or script that crosses over is
  noted here, with anything that was dropped or rewritten and why.
- Done means: opens with zero console errors, the main scene plays,
  and a build runs.

- 2026-11-27 (meta heal) - Restored ORIGINAL Unity 4 GUIDs in the root copy's .meta files, recovered from the Box Library `guidmapper` (265 guidToPath pairs). Note: unlike the other archive repos, scratch's origin already carried 265 fresh-GUID .meta files (from a modern Unity import, with a Packages/ folder at root) - 265 of them got their original GUID back (importer blocks preserved, only the guid line changed); 0 metas lacked a recovered GUID. 0 orphan guidmapper entries with no asset in the archive. No .cs files touched, nothing under `old/` touched. To use: pull, delete the local `Library/` folder, reopen in Unity, and count healed vs still-Missing references.
