# Attribute Length Fix 1.0.0

Direct download: https://github.com/ProsperCraft/AttributeLengthFix/releases/download/v1.0.0/attributelengthfix_1.0.0.zip

Public builds omit debug symbols and local build paths. No account data, game logs,
settings, saves, crash dumps, or referenced game assemblies are distributed.

Client-only fix for Vintage Story 1.22.7. The game's ByteArrayAttribute writer uses an unsigned 16-bit length, but its reader interprets the length as signed. Values from 32768 through 65535 therefore become negative and crash inventory/player-data loading. The reported -20480 corresponds to 45056 bytes.

This mod patches only ByteArrayAttribute.FromBytes to read the unsigned length and preserve every payload byte. Truncated input still fails explicitly. It does not change the wire format, item contents, or the writer. Arrays larger than 65535 bytes and otherwise malformed data are not repaired by this fix. The offending item/mod in the reported crashes has not been identified.

Install the ZIP in client Mods and restart. Activation is logged as `[Attribute Length Fix] 1.0.0 active`. No server installation is required for this client reader correction. Live multiplayer validation remains necessary.

Build with .NET 10 and VINTAGE_STORY pointing to the installed game. Run `dotnet run --project tests/Tests.csproj -c Release`. Tests reproduce the original exception, exercise real Harmony interception, native writer/reader round trips, nested trees, following-field alignment, truncated data, and patch removal.

**For the Vintage Story developers** — Anego Studios and the original game authors may [reuse any of our own code in the game](UPSTREAM-PERMISSION.md), including in commercial releases.
