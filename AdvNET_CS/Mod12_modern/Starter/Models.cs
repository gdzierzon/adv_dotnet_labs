namespace CsvAuditLab;

public sealed record CatalogPart(
    string PartNumber,
    string PartName,
    string Category,
    decimal UnitCost,
    bool Restricted);

public sealed record FileProgressReport(
    int CompletedFiles,
    int TotalFiles,
    string FileName,
    int RowsProcessed,
    int FlaggedRows,
    long ElapsedMs,
    int ThreadId);

public sealed record AuditRunResult(
    string ModeLabel,
    int FilesProcessed,
    int TotalRows,
    int TotalFlagged,
    decimal TotalValue,
    long ElapsedMs);
