# Reef feedback evidence

Codex authored the procedural audio source for Project Statue on 2026-12-07 in response to the G05 request for original short selection, pour, and completion sounds. [ReefSound.cs](../Assets/Games/WaterSort/Presentation/ReefSound.cs) computes every sample from sine waves, envelopes, and seeded filtered noise. It produces 22,050 Hz mono clips of about 90, 340, and 520 ms. Its SHA-256 is `4b2baee139d386b2d4fd1bd27197e9be1d6a7fd7a4b936d77bd1b78597afcc44`. Founder listening and provenance review remain pending.

[ReefFeedback.cs](../Assets/Games/WaterSort/Presentation/ReefFeedback.cs) plays cues through one Unity `AudioSource` and releases its clips when destroyed. It uses the built-in Unity Audio module. Its SHA-256 is `714464b94bbeeb380d6bc019145152965f2b061f3b8ab21776508d0a91a34287`. Add the component to a dedicated child of the game root. Call `PlaySelection()` for a valid selection, `PlayPour()` when a committed pour starts its presentation, and `PlayCompletion()` when completion feedback is shown. `SoundEnabled` defaults on and `HapticsEnabled` defaults off. An enabled completion vibration uses a duration determined by the device OS. Check the built Android manifest for the `VIBRATE` permission Unity associates with this API. [Unity Audio module](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.modules.audio.html), [vibration API](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/handheld/vibrate), [Android permissions](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/device-features-and-permissions/permissions-in-unity)

Ran the six synthesis cases with standalone .NET NUnit. All six passed. The assertions cover cue length, finite and bounded samples, silence at clip boundaries, and deterministic regeneration. Unity playback, mix, interruption behavior, and haptics on physical devices await Unity and device QA. [Command output](reef-feedback-tests.txt)

```sh
<local-verification-root>/dotnet/dotnet test <temporary-audio-test-root>/Statue.Logic.Tests.csproj \
  --filter FullyQualifiedName~ReefSoundTests \
  --logger 'trx;LogFileName=reef-feedback.trx' --results-directory reports
```
