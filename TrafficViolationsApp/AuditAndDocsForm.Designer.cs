namespace TrafficViolationsApp
{
    partial class AuditAndDocsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDocs;
        private System.Windows.Forms.ListBox lstDocuments;
        private System.Windows.Forms.Button btnOpenDocument;
        private System.Windows.Forms.Button btnShowLog;
        private System.Windows.Forms.Button btnExportSummary;
        private System.Windows.Forms.Button btnVerifySingleton;

        private System.Windows.Forms.Label lblViewerTitle;
        private System.Windows.Forms.TextBox txtViewer;
        private System.Windows.Forms.Label lblRepoPath;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpDocs = new System.Windows.Forms.GroupBox();
            this.lstDocuments = new System.Windows.Forms.ListBox();
            this.btnOpenDocument = new System.Windows.Forms.Button();
            this.btnShowLog = new System.Windows.Forms.Button();
            this.btnExportSummary = new System.Windows.Forms.Button();
            this.btnVerifySingleton = new System.Windows.Forms.Button();
            this.lblViewerTitle = new System.Windows.Forms.Label();
            this.txtViewer = new System.Windows.Forms.TextBox();
            this.lblRepoPath = new System.Windows.Forms.Label();
            this.grpDocs.SuspendLayout();
            this.SuspendLayout();

            // grpDocs
            this.grpDocs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.grpDocs.Controls.Add(this.btnVerifySingleton);
            this.grpDocs.Controls.Add(this.btnExportSummary);
            this.grpDocs.Controls.Add(this.btnShowLog);
            this.grpDocs.Controls.Add(this.btnOpenDocument);
            this.grpDocs.Controls.Add(this.lstDocuments);
            this.grpDocs.Location = new System.Drawing.Point(12, 12);
            this.grpDocs.Name = "grpDocs";
            this.grpDocs.Size = new System.Drawing.Size(270, 445);
            this.grpDocs.TabIndex = 0;
            this.grpDocs.TabStop = false;
            this.grpDocs.Text = "Файли у репозиторії (DocumentSaver)";

            // lstDocuments
            this.lstDocuments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.lstDocuments.FormattingEnabled = true;
            this.lstDocuments.ItemHeight = 15;
            this.lstDocuments.Location = new System.Drawing.Point(12, 24);
            this.lstDocuments.Name = "lstDocuments";
            this.lstDocuments.Size = new System.Drawing.Size(246, 259);
            this.lstDocuments.TabIndex = 0;

            // btnOpenDocument
            this.btnOpenDocument.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenDocument.Location = new System.Drawing.Point(12, 296);
            this.btnOpenDocument.Name = "btnOpenDocument";
            this.btnOpenDocument.Size = new System.Drawing.Size(246, 30);
            this.btnOpenDocument.TabIndex = 1;
            this.btnOpenDocument.Text = "Відкрити вибраний документ";
            this.btnOpenDocument.UseVisualStyleBackColor = true;
            this.btnOpenDocument.Click += new System.EventHandler(this.btnOpenDocument_Click);

            // btnShowLog
            this.btnShowLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnShowLog.Location = new System.Drawing.Point(12, 332);
            this.btnShowLog.Name = "btnShowLog";
            this.btnShowLog.Size = new System.Drawing.Size(246, 30);
            this.btnShowLog.TabIndex = 2;
            this.btnShowLog.Text = "Показати файл логів (Logger)";
            this.btnShowLog.UseVisualStyleBackColor = true;
            this.btnShowLog.Click += new System.EventHandler(this.btnShowLog_Click);

            // btnExportSummary
            this.btnExportSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExportSummary.Location = new System.Drawing.Point(12, 368);
            this.btnExportSummary.Name = "btnExportSummary";
            this.btnExportSummary.Size = new System.Drawing.Size(246, 30);
            this.btnExportSummary.TabIndex = 3;
            this.btnExportSummary.Text = "Сформувати зведений звіт ПДР";
            this.btnExportSummary.UseVisualStyleBackColor = true;
            this.btnExportSummary.Click += new System.EventHandler(this.btnExportSummary_Click);

            // btnVerifySingleton
            this.btnVerifySingleton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnVerifySingleton.Location = new System.Drawing.Point(12, 404);
            this.btnVerifySingleton.Name = "btnVerifySingleton";
            this.btnVerifySingleton.Size = new System.Drawing.Size(246, 30);
            this.btnVerifySingleton.TabIndex = 4;
            this.btnVerifySingleton.Text = "Перевірити єдиність Singleton";
            this.btnVerifySingleton.UseVisualStyleBackColor = true;
            this.btnVerifySingleton.Click += new System.EventHandler(this.btnVerifySingleton_Click);

            // lblViewerTitle
            this.lblViewerTitle.AutoSize = true;
            this.lblViewerTitle.Location = new System.Drawing.Point(294, 15);
            this.lblViewerTitle.Name = "lblViewerTitle";
            this.lblViewerTitle.Size = new System.Drawing.Size(120, 15);
            this.lblViewerTitle.Text = "Вміст файлу логів:";

            // txtViewer
            this.txtViewer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtViewer.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtViewer.Location = new System.Drawing.Point(294, 36);
            this.txtViewer.Multiline = true;
            this.txtViewer.Name = "txtViewer";
            this.txtViewer.ReadOnly = true;
            this.txtViewer.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtViewer.Size = new System.Drawing.Size(594, 421);
            this.txtViewer.TabIndex = 1;
            this.txtViewer.WordWrap = false;

            // lblRepoPath
            this.lblRepoPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRepoPath.AutoSize = true;
            this.lblRepoPath.Location = new System.Drawing.Point(12, 466);
            this.lblRepoPath.Name = "lblRepoPath";
            this.lblRepoPath.Size = new System.Drawing.Size(200, 15);
            this.lblRepoPath.Text = "Папка репозиторію:";

            // AuditAndDocsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 492);
            this.Controls.Add(this.lblRepoPath);
            this.Controls.Add(this.txtViewer);
            this.Controls.Add(this.lblViewerTitle);
            this.Controls.Add(this.grpDocs);
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.Name = "AuditAndDocsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Форма 3 — Журнал операцій (Logger) та репозиторій документів (DocumentSaver)";
            this.grpDocs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
