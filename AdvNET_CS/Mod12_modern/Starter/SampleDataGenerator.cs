using System.Globalization;
using System.Text;

namespace CsvAuditLab;

/// <summary>
/// Deterministically generates real CSV test data (50,000-part reference catalog +
/// 24 shipment CSV files x 2,500 rows = 60,000 shipment rows) on first launch.
/// Uses a fixed seed so every student gets identical, reproducible data.
/// </summary>
public static class SampleDataGenerator
{
    public const int CatalogCount = 50_000;
    public const int FileCount = 24;
    public const int RowsPerFile = 2_500;

    private static readonly string[] Categories = ["Propulsion", "Avionics", "Hull", "Navigation", "Comms", "Power"];
    private static readonly string[] Adjectives = ["Titanium", "Optical", "Thermal", "Hydraulic", "Sealed", "Shielded", "Reinforced", "Precision"];
    private static readonly string[] Nouns = ["Valve", "Relay", "Sensor", "Gasket", "Actuator", "Conduit", "Module", "Controller"];
    private static readonly string[] Depots = ["Norfolk", "SanDiego", "Bremerton", "PearlHarbor", "Mayport", "Yokosuka"];

    public static string ResolveDataRoot()
    {
        // Walk up from bin/Debug/net10.0-windows to the Mod12_modern folder so Starter and Solution share Data\.
        DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.Name.Equals("Starter", StringComparison.OrdinalIgnoreCase) ||
                dir.Name.Equals("Solution", StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine(dir.Parent!.FullName, "Data");
            }
            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "Data");
    }

    public static void EnsureDataExists(string dataRoot, bool forceRegenerate = false)
    {
        string refDir = Path.Combine(dataRoot, "Reference");
        string inputDir = Path.Combine(dataRoot, "Input");
        string outputDir = Path.Combine(dataRoot, "Output");

        Directory.CreateDirectory(refDir);
        Directory.CreateDirectory(inputDir);
        Directory.CreateDirectory(outputDir);

        string catalogPath = Path.Combine(refDir, "parts-catalog.csv");
        bool hasAllInputs = Directory.GetFiles(inputDir, "shipments-*.csv").Length == FileCount;

        if (!forceRegenerate && File.Exists(catalogPath) && hasAllInputs)
        {
            return;
        }

        // Fixed seed so every student gets the exact same dataset and totals.
        Random rng = new Random(20261211);

        // 1. Write 50,000-row reference catalog
        using (StreamWriter writer = new StreamWriter(catalogPath, append: false, Encoding.UTF8))
        {
            writer.WriteLine("PartNumber,PartName,Category,UnitCost,Restricted");
            for (int i = 1; i <= CatalogCount; i++)
            {
                string partNum = $"PRT-{i:D6}";
                string name = $"{Adjectives[rng.Next(Adjectives.Length)]} {Nouns[rng.Next(Nouns.Length)]} {i % 100:D2}";
                string category = Categories[rng.Next(Categories.Length)];
                decimal unitCost = Math.Round((decimal)(5.0 + rng.NextDouble() * 995.0), 2);
                bool restricted = rng.Next(100) < 12; // ~12% restricted parts

                writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{partNum},{name},{category},{unitCost:F2},{restricted}"));
            }
        }

        // 2. Write 24 shipment CSV files (2,500 rows each)
        DateTime baseTime = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        for (int fileIdx = 1; fileIdx <= FileCount; fileIdx++)
        {
            string filePath = Path.Combine(inputDir, $"shipments-{fileIdx:D2}.csv");
            using StreamWriter writer = new StreamWriter(filePath, append: false, Encoding.UTF8);
            writer.WriteLine("ShipmentId,Timestamp,Depot,PartNumber,Quantity");

            for (int row = 1; row <= RowsPerFile; row++)
            {
                string shipmentId = $"SHP-{fileIdx:D2}-{row:D4}";
                DateTime ts = baseTime.AddMinutes(fileIdx * 60 + row);
                string depot = Depots[rng.Next(Depots.Length)];
                // Pick parts across the catalog (slightly skewed toward the back half for realistic scan work)
                int partIndex = rng.Next(CatalogCount / 4, CatalogCount + 1);
                string partNum = $"PRT-{partIndex:D6}";
                int qty = rng.Next(1, 25);

                writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{shipmentId},{ts:O},{depot},{partNum},{qty}"));
            }
        }
    }
}
