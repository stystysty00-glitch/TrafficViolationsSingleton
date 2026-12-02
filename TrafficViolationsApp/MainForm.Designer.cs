namespace TrafficViolationsApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.ComboBox cmbPaymentFilter;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;

        private System.Windows.Forms.DataGridView dgvViolations;

        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnOpenAddForm;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSaveResolution;
        private System.Windows.Forms.Button btnOpenAuditForm;

        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblSingletonInfo;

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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.cmbPaymentFilter = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.dgvViolations = new System.Windows.Forms.DataGridView();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnOpenAddForm = new System.Windows.Forms.Button();
            this.btnMarkPaid = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSaveResolution = new System.Windows.Forms.Button();
            this.btnOpenAuditForm = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblSingletonInfo = new System.Windows.Forms.Label();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViolations)).BeginInit();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();

            // grpFilter
            this.grpFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFilter.Controls.Add(this.lblSearch);
            this.grpFilter.Controls.Add(this.txtSearch);
            this.grpFilter.Controls.Add(this.lblPaymentStatus);
            this.grpFilter.Controls.Add(this.cmbPaymentFilter);
            this.grpFilter.Controls.Add(this.btnSearch);
            this.grpFilter.Controls.Add(this.btnReset);
            this.grpFilter.Location = new System.Drawing.Point(12, 10);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(936, 58);
            this.grpFilter.TabIndex = 0;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "Пошук та фільтрація протоколів (DbManager)";

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(14, 26);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(145, 15);
            this.lblSearch.Text = " Водій / авто / протокол:";

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(165, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 23);
            this.txtSearch.TabIndex = 0;

            // lblPaymentStatus
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Location = new System.Drawing.Point(412, 26);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(87, 15);
            this.lblPaymentStatus.Text = "Статус оплати:";

            // cmbPaymentFilter
            this.cmbPaymentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentFilter.FormattingEnabled = true;
            this.cmbPaymentFilter.Location = new System.Drawing.Point(505, 23);
            this.cmbPaymentFilter.Name = "cmbPaymentFilter";
            this.cmbPaymentFilter.Size = new System.Drawing.Size(145, 23);
            this.cmbPaymentFilter.TabIndex = 1;

            // btnSearch
            this.btnSearch.Location = new System.Drawing.Point(668, 22);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 26);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Знайти";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnReset
            this.btnReset.Location = new System.Drawing.Point(796, 22);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 26);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Скинути";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // dgvViolations
            this.dgvViolations.AllowUserToAddRows = false;
            this.dgvViolations.AllowUserToDeleteRows = false;
            this.dgvViolations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvViolations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvViolations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViolations.Location = new System.Drawing.Point(12, 76);
            this.dgvViolations.MultiSelect = false;
            this.dgvViolations.Name = "dgvViolations";
            this.dgvViolations.ReadOnly = true;
            this.dgvViolations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvViolations.Size = new System.Drawing.Size(936, 330);
            this.dgvViolations.TabIndex = 1;

            // grpActions
            this.grpActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpActions.Controls.Add(this.btnOpenAddForm);
            this.grpActions.Controls.Add(this.btnMarkPaid);
            this.grpActions.Controls.Add(this.btnDelete);
            this.grpActions.Controls.Add(this.btnSaveResolution);
            this.grpActions.Controls.Add(this.btnOpenAuditForm);
            this.grpActions.Location = new System.Drawing.Point(12, 414);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(936, 64);
            this.grpActions.TabIndex = 2;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "Операції та перехід між формами";

            // btnOpenAddForm
            this.btnOpenAddForm.Location = new System.Drawing.Point(14, 24);
            this.btnOpenAddForm.Name = "btnOpenAddForm";
            this.btnOpenAddForm.Size = new System.Drawing.Size(185, 30);
            this.btnOpenAddForm.TabIndex = 0;
            this.btnOpenAddForm.Text = "Додати протокол (Форма 2)";
            this.btnOpenAddForm.UseVisualStyleBackColor = true;
            this.btnOpenAddForm.Click += new System.EventHandler(this.btnOpenAddForm_Click);

            // btnMarkPaid
            this.btnMarkPaid.Location = new System.Drawing.Point(207, 24);
            this.btnMarkPaid.Name = "btnMarkPaid";
            this.btnMarkPaid.Size = new System.Drawing.Size(165, 30);
            this.btnMarkPaid.TabIndex = 1;
            this.btnMarkPaid.Text = "Позначити сплаченим";
            this.btnMarkPaid.UseVisualStyleBackColor = true;
            this.btnMarkPaid.Click += new System.EventHandler(this.btnMarkPaid_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(380, 24);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 30);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Видалити запис";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnSaveResolution
            this.btnSaveResolution.Location = new System.Drawing.Point(528, 24);
            this.btnSaveResolution.Name = "btnSaveResolution";
            this.btnSaveResolution.Size = new System.Drawing.Size(190, 30);
            this.btnSaveResolution.TabIndex = 3;
            this.btnSaveResolution.Text = "Зберегти постанову у файл";
            this.btnSaveResolution.UseVisualStyleBackColor = true;
            this.btnSaveResolution.Click += new System.EventHandler(this.btnSaveResolution_Click);

            // btnOpenAuditForm
            this.btnOpenAuditForm.Location = new System.Drawing.Point(726, 24);
            this.btnOpenAuditForm.Name = "btnOpenAuditForm";
            this.btnOpenAuditForm.Size = new System.Drawing.Size(196, 30);
            this.btnOpenAuditForm.TabIndex = 4;
            this.btnOpenAuditForm.Text = "Логи та документи (Форма 3)";
            this.btnOpenAuditForm.UseVisualStyleBackColor = true;
            this.btnOpenAuditForm.Click += new System.EventHandler(this.btnOpenAuditForm_Click);

            // lblSummary
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(14, 486);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(150, 15);
            this.lblSummary.Text = "Показано записів: 0";

            // lblSingletonInfo
            this.lblSingletonInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSingletonInfo.AutoSize = true;
            this.lblSingletonInfo.Location = new System.Drawing.Point(14, 507);
            this.lblSingletonInfo.Name = "lblSingletonInfo";
            this.lblSingletonInfo.Size = new System.Drawing.Size(200, 15);
            this.lblSingletonInfo.Text = "Singleton HashCodes:";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 534);
            this.Controls.Add(this.lblSingletonInfo);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.dgvViolations);
            this.Controls.Add(this.grpFilter);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Облік порушень ПДР — Головна форма (Singleton)";
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViolations)).EndInit();
            this.grpActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
