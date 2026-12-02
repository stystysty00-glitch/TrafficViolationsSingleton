namespace TrafficViolationsApp
{
    partial class AddViolationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblProtocol;
        private System.Windows.Forms.TextBox txtProtocolNumber;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpViolationDate;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.TextBox txtDriverLicense;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.TextBox txtVehicleModel;
        private System.Windows.Forms.Label lblViolation;
        private System.Windows.Forms.ComboBox cmbViolationType;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblFine;
        private System.Windows.Forms.NumericUpDown numFineAmount;
        private System.Windows.Forms.Label lblInspector;
        private System.Windows.Forms.TextBox txtInspector;
        private System.Windows.Forms.CheckBox chkIsPaid;
        private System.Windows.Forms.CheckBox chkAutoSaveDocument;
        private System.Windows.Forms.Label lblSingletonCheck;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            this.lblProtocol = new System.Windows.Forms.Label();
            this.txtProtocolNumber = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpViolationDate = new System.Windows.Forms.DateTimePicker();
            this.lblDriver = new System.Windows.Forms.Label();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.lblLicense = new System.Windows.Forms.Label();
            this.txtDriverLicense = new System.Windows.Forms.TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.txtVehicleModel = new System.Windows.Forms.TextBox();
            this.lblViolation = new System.Windows.Forms.Label();
            this.cmbViolationType = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblFine = new System.Windows.Forms.Label();
            this.numFineAmount = new System.Windows.Forms.NumericUpDown();
            this.lblInspector = new System.Windows.Forms.Label();
            this.txtInspector = new System.Windows.Forms.TextBox();
            this.chkIsPaid = new System.Windows.Forms.CheckBox();
            this.chkAutoSaveDocument = new System.Windows.Forms.CheckBox();
            this.lblSingletonCheck = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numFineAmount)).BeginInit();
            this.SuspendLayout();

            // lblProtocol
            this.lblProtocol.AutoSize = true;
            this.lblProtocol.Location = new System.Drawing.Point(16, 18);
            this.lblProtocol.Size = new System.Drawing.Size(175, 15);
            this.lblProtocol.Text = "Серія та № протоколу (авто):";

            // txtProtocolNumber
            this.txtProtocolNumber.Location = new System.Drawing.Point(205, 15);
            this.txtProtocolNumber.PlaceholderText = "Залиште порожнім для автономера";
            this.txtProtocolNumber.Size = new System.Drawing.Size(345, 23);
            this.txtProtocolNumber.TabIndex = 0;

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(16, 52);
            this.lblDate.Size = new System.Drawing.Size(136, 15);
            this.lblDate.Text = "Дата та час порушення:";

            // dtpViolationDate
            this.dtpViolationDate.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpViolationDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpViolationDate.Location = new System.Drawing.Point(205, 49);
            this.dtpViolationDate.Size = new System.Drawing.Size(200, 23);
            this.dtpViolationDate.TabIndex = 1;

            // lblDriver
            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new System.Drawing.Point(16, 86);
            this.lblDriver.Size = new System.Drawing.Size(75, 15);
            this.lblDriver.Text = "ПІБ водія *:";

            // txtDriverName
            this.txtDriverName.Location = new System.Drawing.Point(205, 83);
            this.txtDriverName.Size = new System.Drawing.Size(345, 23);
            this.txtDriverName.TabIndex = 2;

            // lblLicense
            this.lblLicense.AutoSize = true;
            this.lblLicense.Location = new System.Drawing.Point(16, 120);
            this.lblLicense.Size = new System.Drawing.Size(113, 15);
            this.lblLicense.Text = "Посвідчення водія:";

            // txtDriverLicense
            this.txtDriverLicense.Location = new System.Drawing.Point(205, 117);
            this.txtDriverLicense.PlaceholderText = "Напр. ВХІ 512034";
            this.txtDriverLicense.Size = new System.Drawing.Size(200, 23);
            this.txtDriverLicense.TabIndex = 3;

            // lblPlate
            this.lblPlate.AutoSize = true;
            this.lblPlate.Location = new System.Drawing.Point(16, 154);
            this.lblPlate.Size = new System.Drawing.Size(107, 15);
            this.lblPlate.Text = "Держномер авто *:";

            // txtPlateNumber
            this.txtPlateNumber.Location = new System.Drawing.Point(205, 151);
            this.txtPlateNumber.PlaceholderText = "Напр. AA 1234 BB";
            this.txtPlateNumber.Size = new System.Drawing.Size(200, 23);
            this.txtPlateNumber.TabIndex = 4;

            // lblVehicle
            this.lblVehicle.AutoSize = true;
            this.lblVehicle.Location = new System.Drawing.Point(16, 188);
            this.lblVehicle.Size = new System.Drawing.Size(115, 15);
            this.lblVehicle.Text = "Марка і модель ТЗ:";

            // txtVehicleModel
            this.txtVehicleModel.Location = new System.Drawing.Point(205, 185);
            this.txtVehicleModel.PlaceholderText = "Напр. Skoda Octavia";
            this.txtVehicleModel.Size = new System.Drawing.Size(345, 23);
            this.txtVehicleModel.TabIndex = 5;

            // lblViolation
            this.lblViolation.AutoSize = true;
            this.lblViolation.Location = new System.Drawing.Point(16, 222);
            this.lblViolation.Size = new System.Drawing.Size(119, 15);
            this.lblViolation.Text = "Вид порушення ПДР:";

            // cmbViolationType
            this.cmbViolationType.FormattingEnabled = true;
            this.cmbViolationType.Location = new System.Drawing.Point(205, 219);
            this.cmbViolationType.Size = new System.Drawing.Size(345, 23);
            this.cmbViolationType.TabIndex = 6;
            this.cmbViolationType.SelectedIndexChanged += new System.EventHandler(this.cmbViolationType_SelectedIndexChanged);

            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(16, 256);
            this.lblLocation.Size = new System.Drawing.Size(118, 15);
            this.lblLocation.Text = "Місце порушення *:";

            // txtLocation
            this.txtLocation.Location = new System.Drawing.Point(205, 253);
            this.txtLocation.PlaceholderText = "Напр. м. Київ, просп. Науки, 15";
            this.txtLocation.Size = new System.Drawing.Size(345, 23);
            this.txtLocation.TabIndex = 7;

            // lblFine
            this.lblFine.AutoSize = true;
            this.lblFine.Location = new System.Drawing.Point(16, 290);
            this.lblFine.Size = new System.Drawing.Size(112, 15);
            this.lblFine.Text = "Сума штрафу (грн):";

            // numFineAmount
            this.numFineAmount.DecimalPlaces = 2;
            this.numFineAmount.Increment = new decimal(new int[] { 85, 0, 0, 0 });
            this.numFineAmount.Location = new System.Drawing.Point(205, 287);
            this.numFineAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numFineAmount.Minimum = new decimal(new int[] { 51, 0, 0, 0 });
            this.numFineAmount.Size = new System.Drawing.Size(140, 23);
            this.numFineAmount.TabIndex = 8;
            this.numFineAmount.Value = new decimal(new int[] { 340, 0, 0, 0 });

            // lblInspector
            this.lblInspector.AutoSize = true;
            this.lblInspector.Location = new System.Drawing.Point(16, 324);
            this.lblInspector.Size = new System.Drawing.Size(102, 15);
            this.lblInspector.Text = "Інспектор поліції:";

            // txtInspector
            this.txtInspector.Location = new System.Drawing.Point(205, 321);
            this.txtInspector.Text = "лейтенант Ковальчук І.П.";
            this.txtInspector.Size = new System.Drawing.Size(345, 23);
            this.txtInspector.TabIndex = 9;

            // chkIsPaid
            this.chkIsPaid.AutoSize = true;
            this.chkIsPaid.Location = new System.Drawing.Point(205, 356);
            this.chkIsPaid.Size = new System.Drawing.Size(186, 19);
            this.chkIsPaid.TabIndex = 10;
            this.chkIsPaid.Text = "Штраф сплачено на місці";
            this.chkIsPaid.UseVisualStyleBackColor = true;

            // chkAutoSaveDocument
            this.chkAutoSaveDocument.AutoSize = true;
            this.chkAutoSaveDocument.Checked = true;
            this.chkAutoSaveDocument.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoSaveDocument.Location = new System.Drawing.Point(205, 381);
            this.chkAutoSaveDocument.Size = new System.Drawing.Size(320, 19);
            this.chkAutoSaveDocument.TabIndex = 11;
            this.chkAutoSaveDocument.Text = "Одразу зберегти постанову у файл (DocumentSaver)";
            this.chkAutoSaveDocument.UseVisualStyleBackColor = true;

            // lblSingletonCheck
            this.lblSingletonCheck.Location = new System.Drawing.Point(16, 412);
            this.lblSingletonCheck.Size = new System.Drawing.Size(534, 34);
            this.lblSingletonCheck.Text = "Singleton info";

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(314, 456);
            this.btnSave.Size = new System.Drawing.Size(115, 30);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Зберегти";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(435, 456);
            this.btnCancel.Size = new System.Drawing.Size(115, 30);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Скасувати";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // AddViolationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 502);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblSingletonCheck);
            this.Controls.Add(this.chkAutoSaveDocument);
            this.Controls.Add(this.chkIsPaid);
            this.Controls.Add(this.txtInspector);
            this.Controls.Add(this.lblInspector);
            this.Controls.Add(this.numFineAmount);
            this.Controls.Add(this.lblFine);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.cmbViolationType);
            this.Controls.Add(this.lblViolation);
            this.Controls.Add(this.txtVehicleModel);
            this.Controls.Add(this.lblVehicle);
            this.Controls.Add(this.txtPlateNumber);
            this.Controls.Add(this.lblPlate);
            this.Controls.Add(this.txtDriverLicense);
            this.Controls.Add(this.lblLicense);
            this.Controls.Add(this.txtDriverName);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.dtpViolationDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtProtocolNumber);
            this.Controls.Add(this.lblProtocol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddViolationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Форма 2 — Реєстрація порушення ПДР";
            ((System.ComponentModel.ISupportInitialize)(this.numFineAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
