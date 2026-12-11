using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CsvAuditLab;

/// <summary>
/// STARTER VERSION: Synchronous, single-threaded, linear List lookup.
/// Follow LAB-INSTRUCTIONS.md to modernize this class step by step:
///   - Step 2: Run off the UI thread with async/await, Task.Run, IProgress&lt;T&gt;, and CancellationToken
///   - Step 3: Parallelize across files with Parallel.ForEachAsync + Lock / Interlocked / SemaphoreSlim
///   - Step 4: Replace the slow linear List lookup with FrozenDictionary&lt;string, CatalogPart&gt;
/// </summary>
public class AuditProcessor
{
    private List<CatalogPart> _catalog = [];

    // TODO Step 3: Add synchronization primitives here:
    //   - private readonly Lock _totalsLock = new();
    //   - private readonly SemaphoreSlim _summaryGate = new(1, 1);

    // TODO Step 4: Replace List<CatalogPart> with FrozenDictionary<string, CatalogPart> for O(1) lookups!

    public int LoadCatalog(string catalogPath)
    {
        string[] lines = File.ReadAllLines(catalogPath);
        List<CatalogPart> parts = new List<CatalogPart>(lines.Length);

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            string[] cols = lines[i].Split(',');
            parts.Add(new CatalogPart(
                PartNumber: cols[0],
                PartName: cols[1],
                Category: cols[2],
                UnitCost: decimal.Parse(cols[3], CultureInfo.InvariantCulture),
                Restricted: bool.Parse(cols[4])));
        }

        _catalog = parts;
        return _catalog.Count;
    }

    /// <summary>
    /// Processes all shipment CSV files SYNCHRONOUSLY on the calling thread.
    /// Called from a WinForms button click, this freezes the UI until every file finishes.
    /// </summary>
    public AuditRunResult RunAuditSync(
        string inputDir,
        string outputDir,
        Action<FileProgressReport> onFileCompleted)
    {
        Directory.CreateDirectory(outputDir);

        string summaryPath = Path.Combine(outputDir, "audit-summary.csv");
        File.WriteAllText(summaryPath, "FileName,RowsProcessed,FlaggedRows,TotalValue,ElapsedMs,WorkerThreadId" + Environment.NewLine);

        string[] inputFiles = Directory.GetFiles(inputDir, "shipments-*.csv")
            .Order()
            .ToArray();

        Stopwatch totalSw = Stopwatch.StartNew();

        int completedFiles = 0;
        int totalRows = 0;
        int totalFlagged = 0;
        decimal totalValue = 0m;

        // TODO Step 3: Replace this sequential foreach with Parallel.ForEachAsync(...)
        foreach (string inputFile in inputFiles)
        {
            Stopwatch fileSw = Stopwatch.StartNew();
            string fileName = Path.GetFileName(inputFile);
            string[] lines = File.ReadAllLines(inputFile);

            List<string> outputLines = new List<string>(lines.Length)
            {
                "ShipmentId,Depot,PartNumber,PartName,Category,Quantity,UnitCost,TotalCost,RequiresReview,AuditHash"
            };

            int fileRows = 0;
            int fileFlagged = 0;
            decimal fileValue = 0m;

            for (int i = 1; i < lines.Length; i++) // skip header
            {
                string[] cols = lines[i].Split(',');
                string shipmentId = cols[0];
                string depot = cols[2];
                string partNumber = cols[3];
                int quantity = int.Parse(cols[4], CultureInfo.InvariantCulture);

                // SLOW LOOKUP: Linear scan of 50,000 items for EVERY shipment row!
                CatalogPart? part = _catalog.FirstOrDefault(p => p.PartNumber == partNumber);
                if (part is null)
                {
                    continue;
                }

                decimal lineTotal = quantity * part.UnitCost;
                bool requiresReview = part.Restricted || lineTotal >= 10_000m;

                // Real per-row CPU work: SHA-256 integrity hash for audit verification
                string canonical = $"{shipmentId}|{depot}|{part.PartNumber}|{quantity}|{lineTotal:F2}|{requiresReview}";
                string hash = ComputeAuditHash(canonical);

                outputLines.Add(string.Create(CultureInfo.InvariantCulture,
                    $"{shipmentId},{depot},{part.PartNumber},{part.PartName},{part.Category},{quantity},{part.UnitCost:F2},{lineTotal:F2},{requiresReview},{hash}"));

                fileRows++;
                if (requiresReview) fileFlagged++;
                fileValue += lineTotal;
            }

            string outputFile = Path.Combine(outputDir, $"processed-{fileName}");
            File.WriteAllLines(outputFile, outputLines);

            fileSw.Stop();

            // Append one summary row to the single shared audit-summary.csv file
            string summaryRow = string.Create(CultureInfo.InvariantCulture,
                $"{fileName},{fileRows},{fileFlagged},{fileValue:F2},{fileSw.ElapsedMilliseconds},{Environment.CurrentManagedThreadId}{Environment.NewLine}");
            File.AppendAllText(summaryPath, summaryRow);

            completedFiles++;
            totalRows += fileRows;
            totalFlagged += fileFlagged;
            totalValue += fileValue;

            onFileCompleted(new FileProgressReport(
                completedFiles,
                inputFiles.Length,
                fileName,
                fileRows,
                fileFlagged,
                fileSw.ElapsedMilliseconds,
                Environment.CurrentManagedThreadId));
        }

        totalSw.Stop();

        return new AuditRunResult(
            ModeLabel: "Baseline Sync (List lookup)",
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
