#nullable enable
namespace CsvAuditLab
{
    partial class AuditForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblPaths = null!;
        private Label lblStatus = null!;
        private ProgressBar progressBar = null!;
        private Button btnRunAudit = null!;
        private Button btnCancel = null!;
        private Button btnPingUi = null!;
        private Label lblLogHeader = null!;
        private ListBox lstFileLog = null!;
        private Label lblBenchmarkHeader = null!;
        private ListBox lstBenchmarks = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPaths = new Label();
            lblStatus = new Label();
            progressBar = new ProgressBar();
            btnRunAudit = new Button();
            btnCancel = new Button();
            btnPingUi = new Button();
            lblLogHeader = new Label();
            lstFileLog = new ListBox();
            lblBenchmarkHeader = new Label();
            lstBenchmarks = new ListBox();
            SuspendLayout();

            // lblPaths
            lblPaths.AutoSize = true;
            lblPaths.ForeColor = Color.DimGray;
            lblPaths.Location = new Point(16, 12);
            lblPaths.Name = "lblPaths";
            lblPaths.Text = "Paths...";

            // btnRunAudit
            btnRunAudit.Location = new Point(16, 38);
            btnRunAudit.Name = "btnRunAudit";
            btnRunAudit.Size = new Size(150, 36);
            btnRunAudit.Text = "Run Audit";
            btnRunAudit.UseVisualStyleBackColor = true;
            btnRunAudit.Click += btnRunAudit_Click;

            // btnCancel
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(176, 38);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 36);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            // btnPingUi
            btnPingUi.Location = new Point(296, 38);
            btnPingUi.Name = "btnPingUi";
            btnPingUi.Size = new Size(140, 36);
            btnPingUi.Text = "Ping UI (0)";
            btnPingUi.UseVisualStyleBackColor = true;
            btnPingUi.Click += btnPingUi_Click;

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.Location = new Point(16, 86);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Initializing...";

            // progressBar
            progressBar.Location = new Point(16, 110);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(808, 26);

            // lblLogHeader
            lblLogHeader.AutoSize = true;
            lblLogHeader.Location = new Point(16, 146);
            lblLogHeader.Name = "lblLogHeader";
            lblLogHeader.Text = "Processed Files Log:";

            // lstFileLog
            lstFileLog.Font = new Font("Consolas", 9F);
            lstFileLog.HorizontalScrollbar = true;
            lstFileLog.Location = new Point(16, 166);
            lstFileLog.Name = "lstFileLog";
            lstFileLog.Size = new Size(808, 220);

            // lblBenchmarkHeader
            lblBenchmarkHeader.AutoSize = true;
            lblBenchmarkHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBenchmarkHeader.Location = new Point(16, 398);
            lblBenchmarkHeader.Name = "lblBenchmarkHeader";
            lblBenchmarkHeader.Text = "Timing Comparison Log (saved to Data\\Output\\benchmark-log.txt):";

            // lstBenchmarks
            lstBenchmarks.Font = new Font("Consolas", 9F);
            lstBenchmarks.HorizontalScrollbar = true;
            lstBenchmarks.Location = new Point(16, 418);
            lstBenchmarks.Name = "lstBenchmarks";
            lstBenchmarks.Size = new Size(808, 120);

            // AuditForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 554);
            Controls.Add(lblPaths);
            Controls.Add(btnRunAudit);
            Controls.Add(btnCancel);
            Controls.Add(btnPingUi);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(lblLogHeader);
            Controls.Add(lstFileLog);
            Controls.Add(lblBenchmarkHeader);
            Controls.Add(lstBenchmarks);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "AuditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modern .NET 10 Threading Lab — CSV Shipment Audit (Solution)";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
