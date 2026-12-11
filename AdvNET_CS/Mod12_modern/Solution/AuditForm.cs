using System.Globalization;

namespace CsvAuditLab;

public partial class AuditForm : Form
{
    private readonly string _dataRoot;
    private readonly string _catalogPath;
    private readonly string _inputDir;
    private readonly string _outputDir;
    private readonly string _benchmarkLogPath;
    private readonly AuditProcessor _processor = new();

    private CancellationTokenSource? _cts;
    private int _pingCount;
    private long? _baselineMs;

    public AuditForm()
    {
        InitializeComponent();

        _dataRoot = SampleDataGenerator.ResolveDataRoot();
        _catalogPath = Path.Combine(_dataRoot, "Reference", "parts-catalog.csv");
        _inputDir = Path.Combine(_dataRoot, "Input");
        _outputDir = Path.Combine(_dataRoot, "Output");
        _benchmarkLogPath = Path.Combine(_outputDir, "benchmark-log.txt");

        lblPaths.Text = $"Input: {_inputDir}   |   Output: {_outputDir}";
        Load += AuditForm_Load;
        FormClosing += (_, _) =>
        {
            _cts?.Cancel();
            _cts?.Dispose();
        };
    }

    private async void AuditForm_Load(object? sender, EventArgs e)
    {
        SetRunningState(running: true);
        btnCancel.Enabled = false;
        lblStatus.Text = "Generating / loading 50,000-part catalog into FrozenDictionary...";

        await Task.Run(() => SampleDataGenerator.EnsureDataExists(_dataRoot));
        int catalogCount = await _processor.LoadCatalogAsync(_catalogPath);

        lblStatus.Text = $"Ready — Loaded {catalogCount:N0} catalog parts (FrozenDictionary) and {SampleDataGenerator.FileCount} shipment CSV files.";
        SetRunningState(running: false);
    }

    private async void btnRunAudit_Click(object? sender, EventArgs e)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        lstFileLog.Items.Clear();
        progressBar.Maximum = SampleDataGenerator.FileCount;
        progressBar.Value = 0;
        SetRunningState(running: true);
        lblStatus.Text = "Running asynchronously in parallel (try dragging the window or clicking Ping UI / Cancel)...";

        // Progress<T> captures the UI thread here, so UpdateFileProgress always runs safely on the UI thread.
        IProgress<FileProgressReport> progress = new Progress<FileProgressReport>(UpdateFileProgress);

        try
        {
            AuditRunResult result = await _processor.RunAuditAsync(_inputDir, _outputDir, progress, _cts.Token);
            await RecordBenchmarkAsync(result);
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

    private void btnPingUi_Click(object? sender, EventArgs e)
    {
        _pingCount++;
        btnPingUi.Text = $"Ping UI ({_pingCount})";
    }

    private void UpdateFileProgress(FileProgressReport report)
    {
        progressBar.Value = Math.Min(report.CompletedFiles, progressBar.Maximum);
        lblStatus.Text = $"Processed {report.CompletedFiles}/{report.TotalFiles}: {report.FileName}...";
        lstFileLog.Items.Add(
            $"[{report.CompletedFiles,2}/{report.TotalFiles}] {report.FileName,-18} | {report.RowsProcessed:N0} rows | {report.FlaggedRows,3} flagged | {report.ElapsedMs,4} ms | Thread #{report.ThreadId}");
        lstFileLog.TopIndex = lstFileLog.Items.Count - 1;
    }

    private async Task RecordBenchmarkAsync(AuditRunResult result)
    {
        _baselineMs ??= result.ElapsedMs;
        double speedup = result.ElapsedMs > 0 ? (double)_baselineMs.Value / result.ElapsedMs : 1.0;

        string entry = string.Create(CultureInfo.InvariantCulture,
            $"{DateTime.Now:HH:mm:ss} | {result.ModeLabel,-34} | {result.ElapsedMs / 1000.0,6:F2}s ({result.ElapsedMs,6:N0} ms) | {speedup,5:F1}x vs baseline | {result.TotalRows:N0} rows | {result.TotalValue:C0}");

        lstBenchmarks.Items.Add(entry);
        await File.AppendAllTextAsync(_benchmarkLogPath, entry + Environment.NewLine);
    }

    private void SetRunningState(bool running)
    {
        btnRunAudit.Enabled = !running;
        btnCancel.Enabled = running;
    }
}
