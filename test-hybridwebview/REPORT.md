# HybridWebView Test Report

## Test Prompt
"Embed a web page and call JavaScript from C#"

## Implementation Summary

Successfully implemented bidirectional JavaScript ↔ C# communication using HybridWebView in a .NET MAUI app.

## Files Created/Modified

| File | Description |
|------|-------------|
| `MainPage.xaml` | Added HybridWebView control with UI for testing interop |
| `MainPage.xaml.cs` | Implemented C# → JS calls using InvokeJavaScriptAsync |
| `Resources/Raw/wwwroot/index.html` | Web content with JS → C# interop buttons |
| `Resources/Raw/wwwroot/scripts/app.js` | JavaScript functions callable from C# |
| `JsBridge.cs` | C# methods exposed to JavaScript via SetInvokeJavaScriptTarget |
| `Models.cs` | Person model + JsonSerializerContext for serialization |

## Features Demonstrated

### 1. C# → JavaScript (InvokeJavaScriptAsync)
- `addNumbers(a, b)` - Primitive types, returns sum
- `greetPerson(name)` - String parameter and return
- `getPerson(id)` - Complex object (Person) return type

### 2. JavaScript → C# (InvokeDotNet)
- `Greet(name)` - String parameter and return
- `GetPerson(id)` - Returns complex Person object

### 3. Raw Messages
- C# → JS: `SendRawMessage()` with `HybridWebViewMessageReceived` event listener
- JS → C#: `SendRawMessage()` with `RawMessageReceived` event handler

### 4. JSON Serialization
Source-generated `JsonSerializerContext` with:
- `[JsonSerializable(typeof(int))]`
- `[JsonSerializable(typeof(string))]`
- `[JsonSerializable(typeof(bool))]`
- `[JsonSerializable(typeof(Person))]`

## Key Implementation Details

```csharp
// Set invoke target for JS → C# calls
hybridWebView.SetInvokeJavaScriptTarget(new JsBridge(LogResult));

// C# → JS with typed result
var result = await hybridWebView.InvokeJavaScriptAsync<int>(
    "addNumbers",
    HybridJsonContext.Default.Int32,
    [5, 7],
    [HybridJsonContext.Default.Int32, HybridJsonContext.Default.Int32]);
```

```javascript
// JS → C# call
const result = await window.HybridWebView.InvokeDotNet('Greet', ['World']);
```

## Build Status

```
✅ Build succeeded (net10.0-maccatalyst)
```

## Critical Requirements Met

1. ✅ Web content under `Resources/Raw/wwwroot`
2. ✅ `index.html` includes `<script src="_hwv/HybridWebView.js"></script>`
3. ✅ `DefaultFile` set to `index.html`
4. ✅ All interop types have `[JsonSerializable]` entries
5. ✅ `SetInvokeJavaScriptTarget` called before JS invokes C# methods
6. ✅ `InvokeJavaScriptAsync` wrapped in try/catch for error handling
