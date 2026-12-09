# Pre-release checklist

| Gate | Current evidence | Remaining requirement |
|---|---|---|
| Source and engine | One WSL-owned local Git history, synchronized native checkout, Unity 6000.3.30f1 and recorded metadata/package lock. | Reproduce on each target host against the intended release commit. |
| Gameplay and content | Original catalog of 100 accepted levels, independently replayed. Offline story, Daily, earned reef placement and shop implemented. | Founder review and moderated concept/onboarding/difficulty testing. |
| Save and controls | Portable durability, corruption and migration checks plus integrated Unity resume, hint, undo and reward tests. | Background, process kill, upgrade, disk-full and OS backup/deletion checks on representative devices. |
| Accessibility and localization | Safe-area geometry, English fallback, liquid numerals, larger text and reduced motion. | Visual/audio QA across device sizes, accessibility review, reviewed translations before adding locales. |
| Windows build safety | Non-development x64 guard, launch and artifact inventory passed. | Repeat release guard, generated permission/entitlement inspection and test/mock exclusion for each mobile build. |
| Android | Refreshed ARM64 development APK passed live API 36 emulator QA. The unsigned non-development QA AAB passed bundle inspection. | Device QA, permanent approved identity and founder-controlled signing before an approved track. |
| iOS | Windows exported and verified the private unsigned Xcode project. The cloud handoff passed archive and restore verification. | Compile on macOS/Xcode and complete device QA, signing, provisioning and approved TestFlight track. |
| Performance | Bounded solver, cached art and test-covered puzzle widget reuse. | Record actual startup, frame time, memory, thermal and package measurements using the device matrix. |
| Privacy and attribution | Local data map, no live ad/payment or remote analytics integration, recorded procedural provenance and package notices. | Release-specific platform disclosure, permission, backup, consent and license review. |
| Brand and logistics | Internal Project Statue name, private working title, local QA application ID. | Founder/legal IP review, approved public name, app ID and icon, support contact, policies, account ownership, signing and screenshots from actual target devices. |
| Distribution | Founder gates and cohort plan documented. | Approved internal/closed testing, issue triage, current store requirements, staged release, monitoring and incident response. |
| Measurement | Bounded local diagnostics and a post-development measurement plan. | Separate remote telemetry approval, consent and privacy review before external cohort measurement. |

Check off each platform gate only against evidence for the exact build. Keep credentials outside Git. Distribution, live ads, payments and remote analytics require separate founder authorization. [Status](../../STATUS.md) · [Device test matrix](DEVICE_TEST_MATRIX.md) · [Business plan](../business/POST_LAUNCH_PLAN.md)
