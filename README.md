# MAUI Skills Tests

Validation test suite for [davidortinau/maui-skills](https://github.com/davidortinau/maui-skills) - a collection of AI skills for .NET MAUI development with GitHub Copilot CLI and Claude Code.

## Purpose

Each folder contains a standalone .NET MAUI project that validates a specific skill by:
1. Implementing the skill's guidance
2. Building successfully for Mac Catalyst
3. Providing manual runtime verification steps

## Test Results Summary

| Skill | Build | Report |
|-------|-------|--------|
| [maui-accessibility](test-accessibility/) | ✅ | [REPORT.md](test-accessibility/REPORT.md) |
| [maui-animations](test-animations/) | ✅ | [REPORT.md](test-animations/REPORT.md) |
| [maui-app-icons-splash](test-app-icons-splash/) | ✅ | [REPORT.md](test-app-icons-splash/REPORT.md) |
| [maui-app-lifecycle](test-app-lifecycle/) | ✅ | [REPORT.md](test-app-lifecycle/REPORT.md) |
| [maui-aspire](test-aspire/) | ✅ | [REPORT.md](test-aspire/REPORT.md) |
| [maui-authentication](test-authentication/) | ✅ | [REPORT.md](test-authentication/REPORT.md) |
| [maui-collectionview](test-collectionview/) | ✅ | [REPORT.md](test-collectionview/REPORT.md) |
| [maui-custom-handlers](test-custom-handlers/) | ✅ | [REPORT.md](test-custom-handlers/REPORT.md) |
| [maui-data-binding](test-data-binding/) | ✅ | [REPORT.md](test-data-binding/REPORT.md) |
| [maui-deep-linking](test-deep-linking/) | ✅ | [REPORT.md](test-deep-linking/REPORT.md) |
| [maui-dependency-injection](test-dependency-injection/) | ✅ | [REPORT.md](test-dependency-injection/REPORT.md) |
| [maui-file-handling](test-file-handling/) | ✅ | [REPORT.md](test-file-handling/REPORT.md) |
| [maui-geolocation](test-geolocation/) | ✅ | [REPORT.md](test-geolocation/REPORT.md) |
| [maui-gestures](test-gestures/) | ✅ | [REPORT.md](test-gestures/REPORT.md) |
| [maui-graphics-drawing](test-graphics-drawing/) | ✅ | [REPORT.md](test-graphics-drawing/REPORT.md) |
| [maui-hot-reload-diagnostics](test-hot-reload/) | ✅ | [REPORT.md](test-hot-reload/REPORT.md) |
| [maui-hybridwebview](test-hybridwebview/) | ✅ | [REPORT.md](test-hybridwebview/REPORT.md) |
| [maui-local-notifications](test-local-notifications/) | ✅ | [REPORT.md](test-local-notifications/REPORT.md) |
| [maui-localization](test-localization/) | ✅ | [REPORT.md](test-localization/REPORT.md) |
| [maui-maps](test-maps/) | ✅ | [REPORT.md](test-maps/REPORT.md) |
| [maui-media-picker](test-media-picker/) | ✅ | [REPORT.md](test-media-picker/REPORT.md) |
| [maui-performance](test-performance/) | ✅ | [REPORT.md](test-performance/REPORT.md) |
| [maui-permissions](test-permissions/) | ✅ | [REPORT.md](test-permissions/REPORT.md) |
| [maui-platform-invoke](test-platform-invoke/) | ✅ | [REPORT.md](test-platform-invoke/REPORT.md) |
| [maui-push-notifications](test-push-notifications/) | ✅ | [REPORT.md](test-push-notifications/REPORT.md) |
| [maui-rest-api](test-rest-api/) | ✅ | [REPORT.md](test-rest-api/REPORT.md) |
| [maui-safe-area](test-safe-area/) | ✅ | [REPORT.md](test-safe-area/REPORT.md) |
| [maui-secure-storage](test-secure-storage/) | ✅ | [REPORT.md](test-secure-storage/REPORT.md) |
| [maui-shell-navigation](test-shell-navigation/) | ✅ | [REPORT.md](test-shell-navigation/REPORT.md) |
| [maui-speech-to-text](test-speech-to-text/) | ✅ | [REPORT.md](test-speech-to-text/REPORT.md) |
| [maui-sqlite-database](test-sqlite-database/) | ✅ | [REPORT.md](test-sqlite-database/REPORT.md) |
| [maui-theming](test-theming/) | ✅ | [REPORT.md](test-theming/REPORT.md) |
| [maui-unit-testing](test-unit-testing/) | ✅ | [REPORT.md](test-unit-testing/REPORT.md) |

## Running Tests

### Build a specific test
```bash
cd test-data-binding
dotnet build -f net10.0-maccatalyst
```

### Run on Mac Catalyst
```bash
dotnet build -f net10.0-maccatalyst -t:Run
```

### Run unit tests (test-unit-testing only)
```bash
cd test-unit-testing-tests
dotnet test
```

## Skills Requiring External Services

These skills require additional cloud setup for full runtime validation:

| Skill | Requirements |
|-------|--------------|
| maui-authentication | Microsoft Entra ID tenant, app registration |
| maui-aspire | Running .NET Aspire AppHost with API service |
| maui-maps | Google Maps API key (Android) |
| maui-push-notifications | Firebase project (Android), Apple Developer account (iOS) |

## Contributing

Found an issue with a test? Please report it at [maui-skills issues](https://github.com/davidortinau/maui-skills/issues).

## License

MIT
