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

    private int _pingCount;
    private long? _baselineMs;

    // TODO Step 2: Add a CancellationTokenSource field here:
    //   private CancellationTokenSource? _cts;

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
    }

    private void AuditForm_Load(object? sender, EventArgs e)
    {
        lblStatus.Text = "Generating / verifying sample CSV data...";
        Refresh();

        SampleDataGenerator.EnsureDataExists(_dataRoot);
        int catalogCount = _processor.LoadCatalog(_catalogPath);

        lblStatus.Text = $"Ready — Loaded {catalogCount:N0} catalog parts and {SampleDataGenerator.FileCount} shipment CSV files.";
    }

    // TODO Step 2: Make this handler 'async void', offload with Task.Run, pass IProgress<T> and CancellationToken!
    private void btnRunAudit_Click(object? sender, EventArgs e)
    {
        lstFileLog.Items.Clear();
        progressBar.Maximum = SampleDataGenerator.FileCount;
        progressBar.Value = 0;
        SetRunningState(running: true);
        lblStatus.Text = "Running SYNCHRONOUSLY on the UI thread (try dragging the window or clicking Ping UI)...";
        Refresh();

        try
        {
            AuditRunResult result = _processor.RunAuditSync(_inputDir, _outputDir, UpdateFileProgress);
            RecordBenchmark(result);
            lblStatus.Text = $"Done in {result.ElapsedMs / 1000.0:F2}s — {result.TotalRows:N0} rows, {result.TotalFlagged:N0} flagged, total {result.TotalValue:C0}.";
        }
        finally
        {
            SetRunningState(running: false);
        }
    }

    // TODO Step 2: Cancel the CancellationTokenSource here!
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        // In the synchronous starter, the UI thread is frozen so this button cannot even be clicked!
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

    private void RecordBenchmark(AuditRunResult result)
    {
        _baselineMs ??= result.ElapsedMs;
        double speedup = result.ElapsedMs > 0 ? (double)_baselineMs.Value / result.ElapsedMs : 1.0;

        string entry = string.Create(CultureInfo.InvariantCulture,
            $"{DateTime.Now:HH:mm:ss} | {result.ModeLabel,-34} | {result.ElapsedMs / 1000.0,6:F2}s ({result.ElapsedMs,6:N0} ms) | {speedup,5:F1}x vs baseline | {result.TotalRows:N0} rows | {result.TotalValue:C0}");

        lstBenchmarks.Items.Add(entry);
        File.AppendAllText(_benchmarkLogPath, entry + Environment.NewLine);
    }

    private void SetRunningState(bool running)
    {
        btnRunAudit.Enabled = !running;
        btnCancel.Enabled = running;
    }
}
