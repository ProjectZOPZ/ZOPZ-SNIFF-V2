# Performance Optimization Guide

This document outlines performance optimization opportunities for the ZOPZSNIFF_WPF application to improve speed and responsiveness.

## Table of Contents
1. [UI Thread Optimization](#ui-thread-optimization)
2. [Data Structure Optimizations](#data-structure-optimizations)
3. [Caching Strategies](#caching-strategies)
4. [I/O Operations](#io-operations)
5. [LINQ Query Optimization](#linq-query-optimization)
6. [Memory Management](#memory-management)
7. [Network Operations](#network-operations)

---

## UI Thread Optimization

### 1. Replace `Dispatcher.Invoke` with `Dispatcher.BeginInvoke`
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method (line ~1311)

**Current Issue:**
- `Application.Current.Dispatcher.Invoke()` blocks the UI thread synchronously
- This causes UI freezing when processing many packets

**Optimization:**
- Use `Dispatcher.BeginInvoke()` for non-critical UI updates
- Only use `Invoke()` when you need to wait for the result
- Batch multiple UI updates into a single dispatcher call

**Impact:** High - Prevents UI freezing during packet processing

---

### 2. Defer UI Updates
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method

**Current Issue:**
- Every packet triggers immediate UI updates
- Multiple `FirstOrDefault()` calls inside dispatcher block

**Optimization:**
- Collect updates in a buffer
- Update UI in batches (e.g., every 100ms or every 10 packets)
- Use `DispatcherPriority.Background` for non-critical updates

**Impact:** High - Reduces UI update overhead by 80-90%

---

## Data Structure Optimizations

### 3. Use HashSet for Contains Checks
**Location:** `MainMenuViewModel.cs` - `ProtectedISPs` list (line ~122)

**Current Issue:**
- `List<string>.Contains()` is O(n) - slow for large lists
- `ProtectedISPs.Contains()` called for every packet

**Optimization:**
```csharp
private readonly HashSet<string> _protectedISPsSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "DigitalOcean, LLC", "Telegram Messenger Network", ...
};
```

**Impact:** Medium - O(1) lookup instead of O(n)

---

### 4. Create Reverse Lookup Dictionary for Game Ports
**Location:** `MainMenuViewModel.cs` - `_gamePorts` dictionary (line ~61)

**Current Issue:**
- `_gamePorts.Values.Contains(dstPort)` is O(n)
- `_gamePorts.FirstOrDefault(kvp => kvp.Value == dstPort)` is O(n)

**Optimization:**
```csharp
// Create reverse lookup at initialization
private readonly Dictionary<ushort, string> _portToGameMap;

// In constructor:
_portToGameMap = _gamePorts.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
```

**Impact:** Medium - O(1) port-to-game lookup instead of O(n)

---

### 5. Use Dictionary for Entry Lookups
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method

**Current Issue:**
- `FirstOrDefault(x => x.IPAddress == dstIp)` is O(n) for each collection
- Called multiple times per packet

**Optimization:**
- Maintain separate dictionaries keyed by IP address:
  ```csharp
  private readonly Dictionary<string, FilteredEntryModel> _filteredEntriesByIp = new();
  private readonly Dictionary<string, UnfilteredEntryModel> _unfilteredEntriesByIp = new();
  private readonly Dictionary<string, PsnEntryModel> _psnEntriesByIp = new();
  ```
- Keep ObservableCollections for UI binding, but use dictionaries for lookups

**Impact:** High - O(1) lookups instead of O(n)

---

## Caching Strategies

### 6. Cache Image Conversions
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method (line ~1333, 1356)

**Current Issue:**
- `FileHandler.GetImage()` called repeatedly for same country codes
- `FilteredEntryModel.ConvertFromImage()` called every time

**Optimization:**
```csharp
private readonly ConcurrentDictionary<string, ImageSource> _imageCache = new();

private ImageSource GetCachedImage(string countryCode)
{
    if (string.IsNullOrEmpty(countryCode))
        return null;
    
    return _imageCache.GetOrAdd(countryCode, code => 
        FilteredEntryModel.ConvertFromImage(FileHandler.GetImage($"{code}.png"))
    );
}
```

**Impact:** Medium - Eliminates redundant file I/O and image conversions

---

### 7. Cache ISP Lowercase Strings
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method (line ~1296)

**Current Issue:**
- `(geolocation?.Isp ?? "").ToLower()` called for every packet
- String allocation on every call

**Optimization:**
- Cache lowercase ISP strings in the `IpInfo` object or a separate cache
- Pre-compute when geolocation is fetched

**Impact:** Low - Reduces string allocations

---

## I/O Operations

### 8. Batch Configuration Saves
**Location:** `MainMenuViewModel.cs` - `GetOrCacheGeolocation()` method (line ~1612)

**Current Issue:**
- `Configuration.SaveConfiguration(infoStorage)` called for every new IP
- File I/O is expensive and blocks

**Optimization:**
- Use a timer to batch saves (e.g., save every 5 seconds or every 10 new IPs)
- Use `Interlocked` to track pending saves
- Save on application shutdown

**Impact:** High - Reduces I/O operations by 90%+

**Implementation:**
```csharp
private System.Threading.Timer? _configSaveTimer;
private bool _configSavePending = false;

private void ScheduleConfigSave()
{
    if (_configSavePending) return;
    
    _configSavePending = true;
    _configSaveTimer?.Dispose();
    _configSaveTimer = new System.Threading.Timer(_ =>
    {
        Configuration.SaveConfiguration(infoStorage);
        _configSavePending = false;
    }, null, 5000, Timeout.Infinite); // Save after 5 seconds
}
```

---

### 9. Async File Operations
**Location:** `FileHandler.cs` - `GetImage()` method

**Current Issue:**
- Synchronous file reads can block threads

**Optimization:**
- Use `File.ReadAllBytesAsync()` instead of `File.ReadAllBytes()`
- Cache results in memory

**Impact:** Low - Better for high-concurrency scenarios

---

## LINQ Query Optimization

### 10. Materialize LINQ Queries Early
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method (line ~1306)

**Current Issue:**
- `enabledFilters.Any()` and `enabledFilters.FirstOrDefault()` called multiple times
- LINQ queries re-evaluated each time

**Optimization:**
```csharp
// Materialize once
var enabledFiltersList = enabledFilters.ToList();
if (!enabledFiltersList.Any()) { ... }
```

**Impact:** Medium - Prevents multiple enumerations

---

### 11. Optimize Filter Matching
**Location:** `MainMenuViewModel.cs` - `CheckPacketForFilterMatches()` method

**Current Issue:**
- Multiple LINQ operations on packet data
- String operations on every packet

**Optimization:**
- Pre-compile regex patterns if used
- Use `Span<T>` for byte array operations
- Cache filter matching results when possible

**Impact:** Medium - Faster packet processing

---

## Memory Management

### 12. Limit ObservableCollection Sizes
**Location:** `MainMenuViewModel.cs` - All ObservableCollection properties

**Current Issue:**
- Collections grow unbounded
- Large collections slow down UI rendering

**Optimization:**
- Implement max size limits (e.g., 1000 entries)
- Remove oldest entries when limit reached
- Use virtualized DataGrids if not already

**Impact:** Medium - Prevents memory bloat and UI slowdown

---

### 13. Use Object Pooling for Entry Models
**Location:** `MainMenuViewModel.cs` - Entry model creation

**Current Issue:**
- New entry models allocated for every packet
- Garbage collection pressure

**Optimization:**
- Reuse entry model objects when updating existing entries
- Pool unused models for reuse

**Impact:** Low - Reduces GC pressure

---

## Network Operations

### 14. Batch Geolocation Requests
**Location:** `MainMenuViewModel.cs` - `GetOrCacheGeolocation()` method

**Current Issue:**
- One HTTP request per IP address
- Sequential processing

**Optimization:**
- Batch multiple IP lookups into single requests if API supports it
- Use `SemaphoreSlim` to limit concurrent requests (e.g., max 5 at a time)
- Implement request queuing

**Impact:** High - Reduces network overhead and improves throughput

**Implementation:**
```csharp
private readonly SemaphoreSlim _geoRequestSemaphore = new SemaphoreSlim(5, 5);

private async Task<IpInfo?> GetOrCacheGeolocation(string dstIp)
{
    // ... cache check ...
    
    await _geoRequestSemaphore.WaitAsync();
    try
    {
        // ... fetch geolocation ...
    }
    finally
    {
        _geoRequestSemaphore.Release();
    }
}
```

---

### 15. Use HttpClient Singleton
**Location:** `XboxAPI.cs`, `Info.cs` - HTTP clients

**Current Issue:**
- New `HttpClient` instances may be created
- Socket exhaustion

**Optimization:**
- Use `IHttpClientFactory` or static `HttpClient` instances
- Reuse connections

**Impact:** Medium - Better connection pooling

---

## Additional Optimizations

### 16. Use StringComparison.Ordinal for String Operations
**Location:** Throughout codebase

**Current Issue:**
- Default string comparisons use culture-aware comparison
- Slower than ordinal comparison

**Optimization:**
- Use `StringComparison.Ordinal` or `StringComparison.OrdinalIgnoreCase` for internal comparisons
- Only use culture-aware comparison for user-facing strings

**Impact:** Low - Slight performance improvement

---

### 17. Reduce String Allocations
**Location:** `MainMenuViewModel.cs` - `ProcessPacket()` method

**Current Issue:**
- Multiple string concatenations and allocations
- `string.Join()` creates new strings

**Optimization:**
- Use `StringBuilder` for multiple concatenations
- Cache frequently used strings
- Use string interpolation efficiently

**Impact:** Low - Reduces GC pressure

---

### 18. Parallel Processing for Independent Operations
**Location:** `XboxGamertagAI()` method

**Current Issue:**
- Sequential API calls when some could be parallel

**Optimization:**
- Use `Task.WhenAll()` for independent API calls
- Process multiple game lobbies in parallel if applicable

**Impact:** Medium - Faster data fetching

---

## Priority Recommendations

### High Priority (Implement First)
1. **Batch Configuration Saves** (#8) - Biggest I/O improvement
2. **Use Dictionary for Entry Lookups** (#5) - Critical for packet processing speed
3. **Defer UI Updates** (#2) - Prevents UI freezing
4. **Batch Geolocation Requests** (#14) - Reduces network overhead

### Medium Priority
5. **Replace Dispatcher.Invoke with BeginInvoke** (#1)
6. **Use HashSet for Contains Checks** (#3)
7. **Create Reverse Lookup Dictionary** (#4)
8. **Cache Image Conversions** (#6)
9. **Materialize LINQ Queries** (#10)

### Low Priority
10. **Limit ObservableCollection Sizes** (#12)
11. **Use StringComparison.Ordinal** (#16)
12. **Reduce String Allocations** (#17)

---

## Performance Testing

After implementing optimizations, measure:
- **Packet processing throughput** (packets/second)
- **UI responsiveness** (frame rate, input lag)
- **Memory usage** (peak and steady-state)
- **CPU usage** (average and peak)
- **Network request count** (before/after batching)

Use profiling tools like:
- Visual Studio Diagnostic Tools
- PerfView
- dotMemory
- Application Insights

---

## Notes

- Some optimizations may require refactoring existing code
- Test thoroughly after each optimization
- Consider maintainability vs. performance trade-offs
- Profile before and after to measure actual impact

