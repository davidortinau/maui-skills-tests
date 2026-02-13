# SQLite Database Skill Test Report

## Test Prompt
"Add a local database to store items"

## Build Result
✅ **SUCCESS** - Build completed in 0.8s

```
Build succeeded in 0.8s
→ bin/Debug/net10.0-maccatalyst/maccatalyst-arm64/TestSqliteDatabase.dll
```

## Implementation Summary

### Files Created

| File | Purpose |
|------|---------|
| `Constants.cs` | Database path and SQLite flags configuration |
| `Models/TodoItem.cs` | Data model with SQLite ORM attributes |
| `Services/DatabaseService.cs` | Async database service with lazy initialization |
| `ViewModels/MainPageViewModel.cs` | MVVM ViewModel with CRUD commands |
| `Converters/BoolToStrikethroughConverter.cs` | UI converter for completed items |

### Files Modified

| File | Changes |
|------|---------|
| `TestSqliteDatabase.csproj` | Added sqlite-net-pcl and SQLitePCLRaw.bundle_green packages |
| `MauiProgram.cs` | Registered DatabaseService (singleton), ViewModel, and MainPage in DI |
| `MainPage.xaml` | Todo list UI with Entry, CollectionView, SwipeView delete |
| `MainPage.xaml.cs` | DI constructor injection, OnAppearing data load |
| `App.xaml` | Registered BoolToStrikethroughConverter |

## Implementation Details

### 1. NuGet Packages
```xml
<PackageReference Include="sqlite-net-pcl" Version="1.9.*" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.*" />
```

### 2. TodoItem Model
```csharp
public class TodoItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    public bool Done { get; set; }
}
```

### 3. Database Service Features
- ✅ Lazy async initialization pattern
- ✅ WAL mode enabled (`PRAGMA journal_mode=WAL`)
- ✅ Uses `FileSystem.AppDataDirectory` for cross-platform path
- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Connection close method for file management

### 4. DI Registration
```csharp
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddTransient<MainPageViewModel>();
builder.Services.AddTransient<MainPage>();
```

### 5. UI Features
- Entry field to add new items
- CollectionView displaying all items
- SwipeView with delete action
- CheckBox for marking items done
- Strikethrough text decoration for completed items
- Empty view when no items exist

## Skill Checklist Compliance

- [x] Install `sqlite-net-pcl` + `SQLitePCLRaw.bundle_green`
- [x] Create `Constants` with `DatabasePath` using `FileSystem.AppDataDirectory`
- [x] Define models with `[PrimaryKey, AutoIncrement]`
- [x] Create `DatabaseService` with lazy async init and CRUD methods
- [x] Enable WAL via `PRAGMA journal_mode=WAL`
- [x] Register `DatabaseService` as singleton in DI
- [x] Close connection method available for file management

## Notes
- Used lazy initialization pattern as specified to avoid static readonly crashes on mobile
- ViewModel uses constructor injection for DatabaseService
- MainPage loads items on appearing via OnAppearing override
