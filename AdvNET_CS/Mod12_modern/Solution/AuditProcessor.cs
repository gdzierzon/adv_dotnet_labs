using System.Collections.Frozen;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CsvAuditLab;

/// <summary>
/// COMPLETED SOLUTION (.NET 10 Modern Style):
///   - FrozenDictionary&lt;string, CatalogPart&gt; for O(1), lock-free, thread-safe lookups
///   - Parallel.ForEachAsync across all 24 CSV files with CancellationToken
///   - Interlocked + System.Threading.Lock (.NET 9+/10) for shared in-memory totals
///   - SemaphoreSlim(1, 1) + WaitAsync() for async-safe writes to the shared audit-summary.csv
///   - IProgress&lt;FileProgressReport&gt; for automatic UI-thread progress updates
/// </summary>
public class AuditProcessor
{
    private FrozenDictionary<string, CatalogPart> _catalog = FrozenDictionary<string, CatalogPart>.Empty;
    private readonly Lock _totalsLock = new();
    private readonly SemaphoreSlim _summaryGate = new(initialCount: 1, maxCount: 1);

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

            // Process this file's rows on the ThreadPool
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

                // FAST O(1) LOCK-FREE LOOKUP via FrozenDictionary!
                if (!_catalog.TryGetValue(partNumber, out CatalogPart? part))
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

            // Async-safe lock around appending to the single shared audit-summary.csv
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

            // Progress<T> marshals this report back to the UI thread automatically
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
            ModeLabel: "Parallel.ForEachAsync + FrozenDict",
            FilesProcessed: completedFiles,
            TotalRows: totalRows,
            TotalFlagged: totalFlagged,
            TotalValue: totalValue,
            ElapsedMs: totalSw.ElapsedMilliseconds);
    }

    public static string ComputeAuditHash(string payload)
    {
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hashBytes)[..16];
    }
}
