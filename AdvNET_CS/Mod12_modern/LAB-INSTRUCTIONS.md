# Modern .NET 10 Threading Lab — CSV Shipment Audit Processor

## Overview

In this lab, you will take a working—but **slow and UI-freezing**—synchronous WinForms application and modernize it step-by-step using **.NET 10** concurrency best practices:

* **`async` / `await` + `Task.Run`** — keep the UI responsive without `Thread.Sleep` or raw `new Thread`
* **`IProgress<T>`** — safely update a `ProgressBar` and `ListBox` from background work (no `InvokeRequired`)
* **`CancellationTokenSource` / `CancellationToken`** — cleanly cancel a running batch
* **`Parallel.ForEachAsync`** — process 24 CSV files concurrently across CPU cores
* **`Interlocked` + `System.Threading.Lock` (.NET 9+/10)** — protect shared totals with zero lost updates
* **`SemaphoreSlim(1, 1)` + `WaitAsync()`** — protect async writes to a single shared summary file
* **PLINQ (`.AsParallel()`) + `FrozenDictionary<TKey, TValue>`** — turn a slow `O(N × M)` linear lookup into an instant, lock-free `O(1)` lookup

---

## What the Application Does (Real Data, Real Lag)

On first launch, `SampleDataGenerator` automatically creates real CSV files under `Data\`:

* **`Data\Reference\parts-catalog.csv`** — **50,000** catalog parts loaded into memory at startup.
* **`Data\Input\shipments-01.csv` … `shipments-24.csv`** — **24 CSV files** × 2,500 rows (**60,000** shipment rows total).
* **`Data\Output\processed-shipments-XX.csv`** — Enriched output files with catalog details, total cost, compliance flag, and a real **SHA-256** audit hash per row.
* **`Data\Output\audit-summary.csv`** — A **single shared summary file** (one line appended per completed file).
* **`Data\Output\benchmark-log.txt`** — Automatically records the `Stopwatch` time of every run so you can compare before and after.

### Your Timing Worksheet

Fill in your actual times from the **Timing Comparison Log** at the bottom of the form as you complete each step:

| Step | Change Applied | Elapsed Time | Speedup vs. Baseline | UI Responsive? |
| :--- | :--- | :--- | :--- | :--- |
| **Step 1** | Baseline Sync (`List<T>` lookup) | `______ s` | `1.0x` | No (Frozen) |
| **Step 2** | `async`/`await` + `Task.Run` + `IProgress<T>` + `Cancel` | `______ s` | `____x` | Yes |
| **Step 3** | `Parallel.ForEachAsync` + `Lock` + `Interlocked` + `SemaphoreSlim` | `______ s` | `____x` | Yes |
| **Step 4** | PLINQ + `FrozenDictionary` O(1) lookup | `______ s` | `____x` | Yes |

---

## Step 1 — Run the Synchronous Baseline (See the Problem)

**Goal:** Measure the starting speed and experience what happens when heavy work runs on the UI thread.

1. Open **`Starter\CsvAuditLab.Starter.csproj`** in Visual Studio (or run `dotnet run --project Starter\CsvAuditLab.Starter.csproj`).
2. Wait 1–2 seconds for startup to generate the CSV files and load the 50,000-part catalog.
3. Click **Run Audit**.
4. While it is running, try to:
    * Drag the window around
    * Click **Ping UI (0)**
    * Click **Cancel**
5. **Observe:** The window is completely frozen until all 24 files finish. Record your **Baseline Sync** time and total dollar value from the bottom **Timing Comparison Log** (your final optimized version must match the exact same row count and dollar total!).

---

## Step 2 — Unfreeze the UI (`async`/`await`, `Task.Run`, `IProgress<T>`, `CancellationToken`)

**Problem being solved:** `btnRunAudit_Click` runs `RunAuditSync` directly on the UI thread, freezing the window and making the **Cancel** button impossible to click.

### 2A. Update `Starter\AuditForm.cs`

1. Near the top of `AuditForm`, find `// TODO Step 2` and add the `CancellationTokenSource` field:

```csharp
private CancellationTokenSource? _cts;
```

2. Inside the `AuditForm()` constructor, right after `Load += AuditForm_Load;`, add cleanup on form close:

```csharp
FormClosing += (_, _) =>
{
    _cts?.Cancel();
    _cts?.Dispose();
};
```

3. Replace `btnRunAudit_Click` and `btnCancel_Click` with the following `async` versions:

```csharp
private async void btnRunAudit_Click(object? sender, EventArgs e)
{
    _cts?.Dispose();
    _cts = new CancellationTokenSource();

    lstFileLog.Items.Clear();
    progressBar.Maximum = SampleDataGenerator.FileCount;
    progressBar.Value = 0;
    SetRunningState(running: true);
    lblStatus.Text = "Running on a background thread (try dragging the window or clicking Ping UI / Cancel)...";

    // Progress<T> captures the UI thread here, so UpdateFileProgress always runs safely on the UI thread.
    IProgress<FileProgressReport> progress = new Progress<FileProgressReport>(UpdateFileProgress);
    CancellationToken token = _cts.Token;

    try
    {
        AuditRunResult result = await Task.Run(
            () => _processor.RunAuditSync(_inputDir, _outputDir, report => progress.Report(report), token),
            token);

        RecordBenchmark(result);
        lblStatus.Text = $"Done in {result.ElapsedMs / 1000.0:F2}s — {result.TotalRows:N0} rows, {result.TotalFlagged:N0} flagged, total {result.TotalValue:C0}.";
    }
    catch (OperationCanceledException)
    {
        lblStatus.Text = "Audit cancelled cleanly.";
    }
    finally
    {
        SetRunningState(running: false);
    }
}

private void btnCancel_Click(object? sender, EventArgs e)
{
    lblStatus.Text = "Cancelling...";
    _cts?.Cancel();
}
```

### 2B. Add `CancellationToken` support in `Starter\AuditProcessor.cs`

1. Update the signature of `RunAuditSync` to accept an optional `CancellationToken`:

```csharp
public AuditRunResult RunAuditSync(
    string inputDir,
    string outputDir,
    Action<FileProgressReport> onFileCompleted,
    CancellationToken token = default)
```

2. At the top of the `foreach (string inputFile in inputFiles)` loop (and at the top of the inner `for (int i = 1; i < lines.Length; i++)` loop), add:

```csharp
token.ThrowIfCancellationRequested();
```

3. Update the `ModeLabel` at the bottom of `RunAuditSync` to:

```csharp
ModeLabel: "Step 2: Task.Run + IProgress (List)",
```

### Run & Observe
* Press **F5** and click **Run Audit**.
* Drag the window and click **Ping UI**—it responds immediately!
* The progress bar updates smoothly after each file (no `InvokeRequired` needed).
* Click **Cancel** mid-run to confirm it stops cleanly, then run once all the way through and record your Step 2 time.
* *Notice:* The total time is still about the same—we freed the UI thread, but we are still processing 24 files **one at a time** on a single worker thread.

---

## Step 3 — Process Files in Parallel & Protect Shared State (`Parallel.ForEachAsync`, `Lock`, `Interlocked`, `SemaphoreSlim`)

**Problem being solved:**

1. Processing 24 CSV files sequentially leaves all your other CPU cores sitting idle.
2. When multiple files run concurrently, three shared things must be synchronized:
    * **`completedFiles`, `totalRows`, `totalFlagged`** → use **`Interlocked`** (atomic counters).
    * **`totalValue` (`decimal`)** → use **`System.Threading.Lock`** (.NET 9+/10).
    * **Appending to the single `audit-summary.csv` file** → you **cannot `await` inside a `lock`**, so use **`SemaphoreSlim(1, 1)` + `await WaitAsync()`**.

### 3A. Update `Starter\AuditProcessor.cs`

1. Near the top of `AuditProcessor`, find `// TODO Step 3` and add the two synchronization fields:

```csharp
private readonly Lock _totalsLock = new();
private readonly SemaphoreSlim _summaryGate = new(initialCount: 1, maxCount: 1);
```

2. Replace `RunAuditSync` with `RunAuditAsync`:

```csharp
public async Task<AuditRunResult> RunAuditAsync(
    string inputDir,
    string outputDir,
    IProgress<FileProgressReport> progress,
    CancellationToken token)
{
    Directory.CreateDirectory(outputDir);

    string summaryPath = Path.Combine(outputDir, "audit-summary.csv");
    await File.WriteAllTextAsync(
        summaryPath,
        "FileName,RowsProcessed,FlaggedRows,TotalValue,ElapsedMs,WorkerThreadId" + Environment.NewLine,
        token);

    string[] inputFiles = Directory.GetFiles(inputDir, "shipments-*.csv")
        .Order()
        .ToArray();

    Stopwatch totalSw = Stopwatch.StartNew();

    int completedFiles = 0;
    int totalRows = 0;
    int totalFlagged = 0;
    decimal totalValue = 0m;

    ParallelOptions options = new ParallelOptions
    {
        MaxDegreeOfParallelism = Environment.ProcessorCount,
        CancellationToken = token
    };

    await Parallel.ForEachAsync(inputFiles, options, async (inputFile, ct) =>
    {
        Stopwatch fileSw = Stopwatch.StartNew();
        string fileName = Path.GetFileName(inputFile);
        string[] lines = await File.ReadAllLinesAsync(inputFile, ct);

        List<string> outputLines = new List<string>(lines.Length)
        {
            "ShipmentId,Depot,PartNumber,PartName,Category,Quantity,UnitCost,TotalCost,RequiresReview,AuditHash"
        };

        int fileRows = 0;
        int fileFlagged = 0;
        decimal fileValue = 0m;

        for (int i = 1; i < lines.Length; i++)
        {
            ct.ThrowIfCancellationRequested();

            string[] cols = lines[i].Split(',');
            string shipmentId = cols[0];
            string depot = cols[2];
            string partNumber = cols[3];
            int quantity = int.Parse(cols[4], CultureInfo.InvariantCulture);

            CatalogPart? part = _catalog.FirstOrDefault(p => p.PartNumber == partNumber);
            if (part is null)
            {
                continue;
            }

            decimal lineTotal = quantity * part.UnitCost;
            bool requiresReview = part.Restricted || lineTotal >= 10_000m;

            string canonical = $"{shipmentId}|{depot}|{part.PartNumber}|{quantity}|{lineTotal:F2}|{requiresReview}";
            string hash = ComputeAuditHash(canonical);

            outputLines.Add(string.Create(CultureInfo.InvariantCulture,
                $"{shipmentId},{depot},{part.PartNumber},{part.PartName},{part.Category},{quantity},{part.UnitCost:F2},{lineTotal:F2},{requiresReview},{hash}"));

            fileRows++;
            if (requiresReview) fileFlagged++;
            fileValue += lineTotal;
        }

        string outputFile = Path.Combine(outputDir, $"processed-{fileName}");
        await File.WriteAllLinesAsync(outputFile, outputLines, ct);

        fileSw.Stop();
        int workerThreadId = Environment.CurrentManagedThreadId;

        // Async-safe lock around appending to the single shared audit-summary.csv file
        string summaryRow = string.Create(CultureInfo.InvariantCulture,
            $"{fileName},{fileRows},{fileFlagged},{fileValue:F2},{fileSw.ElapsedMilliseconds},{workerThreadId}{Environment.NewLine}");

        await _summaryGate.WaitAsync(ct);
        try
        {
            await File.AppendAllTextAsync(summaryPath, summaryRow, ct);
        }
        finally
        {
            _summaryGate.Release();
        }

        // Thread-safe updates to shared totals
        int doneSoFar = Interlocked.Increment(ref completedFiles);
        Interlocked.Add(ref totalRows, fileRows);
        Interlocked.Add(ref totalFlagged, fileFlagged);

        lock (_totalsLock)
        {
            totalValue += fileValue;
        }

        progress.Report(new FileProgressReport(
            doneSoFar,
            inputFiles.Length,
            fileName,
            fileRows,
            fileFlagged,
            fileSw.ElapsedMilliseconds,
            workerThreadId));
    });

    totalSw.Stop();

    return new AuditRunResult(
        ModeLabel: "Step 3: Parallel.ForEachAsync (List)",
        FilesProcessed: completedFiles,
        TotalRows: totalRows,
        TotalFlagged: totalFlagged,
        TotalValue: totalValue,
        ElapsedMs: totalSw.ElapsedMilliseconds);
}
```

### 3B. Call `RunAuditAsync` from `Starter\AuditForm.cs`

Inside `btnRunAudit_Click`, replace the `Task.Run(() => _processor.RunAuditSync(...))` call with:

```csharp
AuditRunResult result = await _processor.RunAuditAsync(_inputDir, _outputDir, progress, token);
```

### Run & Observe
* Press **F5** and click **Run Audit**.
* Watch the **Processed Files Log**: files now finish out of order on **different ThreadPool thread IDs**!
* Compare the elapsed time—you should see a **~4× to 8× speedup** purely from parallelizing across CPU cores, with the **exact same** total rows, flagged rows, and dollar value.
* Check `Data\Output\audit-summary.csv`—all 24 summary rows are intact with zero file-lock crashes thanks to `SemaphoreSlim(1, 1)`.

---

## Step 4 — Eliminate the Slow Lookup (PLINQ + `FrozenDictionary`)

**Problem being solved:** Parallelism made the app much faster, but every thread is still linearly scanning 50,000 items in `List<CatalogPart>` for every single shipment row! Combining **PLINQ** (to parse and build the index in parallel) with **`.NET 8–10` `FrozenDictionary<string, CatalogPart>`** (an immutable, lock-free, `O(1)` lookup table) gives us the final massive leap.

### 4A. Update `Starter\AuditProcessor.cs`

1. Add this `using` at the very top of `AuditProcessor.cs`:

```csharp
using System.Collections.Frozen;
```

2. Replace `private List<CatalogPart> _catalog = [];` with:

```csharp
private FrozenDictionary<string, CatalogPart> _catalog = FrozenDictionary<string, CatalogPart>.Empty;
```

3. Replace `LoadCatalog` with `LoadCatalogAsync` (uses **PLINQ `.AsParallel()`** offloaded via `Task.Run` to parse all 50,000 lines in parallel and build the `FrozenDictionary`):

```csharp
public async Task<int> LoadCatalogAsync(string catalogPath, CancellationToken token = default)
{
    string[] lines = await File.ReadAllLinesAsync(catalogPath, token);

    _catalog = await Task.Run(() =>
        lines.Skip(1)
             .AsParallel()
             .WithCancellation(token)
             .Select(line =>
             {
                 string[] cols = line.Split(',');
                 return new CatalogPart(
                     PartNumber: cols[0],
                     PartName: cols[1],
                     Category: cols[2],
                     UnitCost: decimal.Parse(cols[3], CultureInfo.InvariantCulture),
                     Restricted: bool.Parse(cols[4]));
             })
             .ToFrozenDictionary(p => p.PartNumber, StringComparer.Ordinal),
        token);

    return _catalog.Count;
}
```

4. Inside `RunAuditAsync`, replace the slow `FirstOrDefault` lookup:

```csharp
// BEFORE:
CatalogPart? part = _catalog.FirstOrDefault(p => p.PartNumber == partNumber);
if (part is null)
{
    continue;
}

// AFTER:
if (!_catalog.TryGetValue(partNumber, out CatalogPart? part))
{
    continue;
}
```

5. Update the `ModeLabel` at the bottom of `RunAuditAsync` to:

```csharp
ModeLabel: "Step 4: Parallel + FrozenDictionary",
```

### 4B. Update `AuditForm_Load` in `Starter\AuditForm.cs`

Replace `AuditForm_Load` so even app startup is non-blocking:

```csharp
private async void AuditForm_Load(object? sender, EventArgs e)
{
    SetRunningState(running: true);
    btnCancel.Enabled = false;
    lblStatus.Text = "Loading 50,000-part catalog into FrozenDictionary...";

    await Task.Run(() => SampleDataGenerator.EnsureDataExists(_dataRoot));
    int catalogCount = await _processor.LoadCatalogAsync(_catalogPath);

    lblStatus.Text = $"Ready — Loaded {catalogCount:N0} catalog parts (FrozenDictionary) and {SampleDataGenerator.FileCount} shipment CSV files.";
    SetRunningState(running: false);
}
```

### Run & Observe
* Press **F5** and click **Run Audit**.
* Compare your final time against your Step 1 baseline in `Data\Output\benchmark-log.txt`!
* You should see the exact same **60,000 rows** and **exact same total dollar value**, now finishing in **under 1 second**—a **20× to 50× speedup** with a completely responsive UI!

---

## Key Takeaways

1. **Responsiveness ≠ Speed:** Step 2 (`async`/`await` + `Task.Run` + `IProgress<T>`) made the UI responsive and cancellable without changing the total runtime.
2. **Parallelism scales across cores:** Step 3 (`Parallel.ForEachAsync`) cut the runtime dramatically by running all 24 files concurrently on the ThreadPool.
3. **Protect every shared resource:**
    * Single counters → **`Interlocked`**
    * Shared in-memory state (`decimal`) → **`System.Threading.Lock`** (.NET 9+/10)
    * Shared async I/O (`audit-summary.csv`) → **`SemaphoreSlim(1, 1)` + `await WaitAsync()`**
4. **Right data structure + parallelism wins:** Switching from a linear `List<T>` scan to an immutable, lock-free **`FrozenDictionary<TKey, TValue>`** built with **PLINQ** turned seconds into milliseconds.
5. **Reference Solution:** A completed version is available in `Solution\CsvAuditLab.Solution.csproj` to compare against your code.
