# StudioCore standalone consumer verification

The shared C# runtime built as a .NET Standard 2.1 library on native Windows. A separate .NET 11 console application referenced that library and passed five runtime checks. The test used the authoritative Git snapshot `67b79a4a2fe1d62998360ea3569995b0189b3aab` and the installed Windows x64 .NET SDK `11.0.100` with runtime `11.0.0`. [StudioCore architecture](../docs/architecture/STUDIO_FRAMEWORK.md)

## Build setup

Both temporary projects used C# 9 and treated warnings as errors. The library project compiled byte-for-byte copies of `DailySchedule.cs`, `Economy.cs`, `FileProgressStore.cs`, `GameExperience.cs`, and `Services.cs` from `Assets/StudioCore/Runtime`. Every copy matched its Git blob. The console project referenced `Statue.Core.csproj` and supplied its own screen enum, localization dictionary, and `System.Text.Json` serializer for the journal. The project inputs contained only those five library sources and the console fixture.

The temporary project directories, CLI home, NuGet cache and save state were under the Windows user’s local `Temp` directory on NTFS. The restore configuration cleared package sources and both projects had zero package references. WSL launched `C:\Program Files\dotnet\dotnet.exe` with native paths. The temporary directories were cleaned up when the run exited.

## Executed commands

The paths below replace the generated temporary root with `<temp>`.

```text
dotnet.exe --version
dotnet.exe restore <temp>\Consumer\StudioCoreConsumer.csproj --configfile <temp>\NuGet.Config --disable-parallel
dotnet.exe build <temp>\StudioCore\Statue.Core.csproj -c Release --no-restore --disable-build-servers --nologo
dotnet.exe build <temp>\Consumer\StudioCoreConsumer.csproj -c Release --no-restore --disable-build-servers --nologo
dotnet.exe exec <temp>\Consumer\bin\Release\net11.0\StudioCoreConsumer.dll <temp>\run-state
```

| Command | Observed result |
|---|---|
| `--version` | Exit 0 and `11.0.100`. |
| Offline restore | Exit 0. Library and console restored in 4 ms and 8 ms. |
| Library build | Exit 0. Produced `bin\Release\netstandard2.1\Statue.Core.dll` in 2.45 s with zero warnings and errors. |
| Console build | Exit 0. Produced `bin\Release\net11.0\StudioCoreConsumer.dll` in 7.06 s with zero warnings and errors. |
| Console run | Exit 0. Five of five checks passed. The library assembly referenced only `netstandard`. |

## Runtime checks

| Check | Verified behavior |
|---|---|
| Library boundary | The console loaded the separate `Statue.Core` assembly. The library’s target framework attribute was `.NETStandard,Version=v2.1` and its only assembly reference was `netstandard`. |
| File persistence | The consumer loaded an empty journal, earned 10 virtual coins, spent 3 on a collectible, and reopened both opaque payloads and the wallet, reward and ownership records. A stale writer was refused after a newer save. After the fixture tore the newest primary header, a fresh store loaded the valid companion slot and reported recovery. |
| Navigation | The consumer’s own Home, Workshop and Collection enum exercised back navigation, repeated-open behavior and history reset. |
| Localization | The consumer used `fr-FR` to render `Solde 1,5`. Missing, blank and malformed translations used their supplied fallbacks. |
| Disabled services | Ads and purchases reported unavailable. Purchase and restore returned `Unavailable`, and restore returned zero owned SKUs. |

The run establishes reuse of the portable shared APIs by a separate consumer. A second Unity title, Unity adapters, device behavior and store entitlement integration require their own verification. [Next-game workflow](../docs/architecture/CREATE_NEXT_GAME.md)
