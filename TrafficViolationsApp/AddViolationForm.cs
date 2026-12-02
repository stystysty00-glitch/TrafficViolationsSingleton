using System;
using System.Windows.Forms;
using TrafficViolationsSingletonLib.Models;
using TrafficViolationsSingletonLib.Singletons;

namespace TrafficViolationsApp
{
    public partial class AddViolationForm : Form
    {
        private readonly DbManager dbManager;
        private readonly Logger logger;
        private readonly DocumentSaver documentSaver;

        public AddViolationForm()
        {
            InitializeComponent();

            // Використання тих самих єдиних екземплярів (Singleton), що і в інших формах
            dbManager = DbManager.Instance;
            logger = Logger.Instance;
            documentSaver = DocumentSaver.Instance;

            foreach (var item in ViolationCatalog.CommonViolations)
            {
                cmbViolationType.Items.Add(item.Title);
            }

            if (cmbViolationType.Items.Count > 0)
            {
                cmbViolationType.SelectedIndex = 0;
            }

            dtpViolationDate.Value = DateTime.Now;
            lblSingletonCheck.Text =
                $"Форма 2 використовує ті самі екземпляри: DbManager=#{dbManager.GetHashCode()}, " +
                $"Logger=#{logger.GetHashCode()}, DocumentSaver=#{documentSaver.GetHashCode()}";
        }

        private void cmbViolationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbViolationType.SelectedIndex;
            if (idx >= 0 && idx < ViolationCatalog.CommonViolations.Length)
            {
                numFineAmount.Value = ViolationCatalog.CommonViolations[idx].DefaultFine;
                logger.Log($"У формі AddViolationForm обрано вид порушення: \"{ViolationCatalog.CommonViolations[idx].Title}\".");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDriverName.Text) ||
                string.IsNullOrWhiteSpace(txtPlateNumber.Text) ||
                string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                logger.Log("Спроба зберегти протокол із незаповненими обов'язковими полями.");
                MessageBox.Show(
                    "Заповніть ПІБ водія, державний номер авто та місце правопорушення.",
                    "Перевірка даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var violation = new TrafficViolation
            {
                ProtocolNumber = txtProtocolNumber.Text.Trim(),
                ViolationDate = dtpViolationDate.Value,
                DriverFullName = txtDriverName.Text.Trim(),
                DriverLicense = string.IsNullOrWhiteSpace(txtDriverLicense.Text) ? "Не вказано" : txtDriverLicense.Text.Trim(),
                PlateNumber = txtPlateNumber.Text.Trim().ToUpperInvariant(),
                VehicleModel = string.IsNullOrWhiteSpace(txtVehicleModel.Text) ? "Легковий ТЗ" : txtVehicleModel.Text.Trim(),
                ViolationType = cmbViolationType.Text.Trim(),
                Location = txtLocation.Text.Trim(),
                FineAmount = numFineAmount.Value,
                IsPaid = chkIsPaid.Checked,
                InspectorName = string.IsNullOrWhiteSpace(txtInspector.Text) ? "черговий інспектор" : txtInspector.Text.Trim()
            };

            logger.Log($"Користувач натиснув «Зберегти» у формі AddViolationForm (авто {violation.PlateNumber}).");
            TrafficViolation saved = dbManager.AddViolation(violation);

            if (chkAutoSaveDocument.Checked)
            {
                string fileName = $"Постанова_{saved.ProtocolNumber.Replace(" ", "_")}.txt";
                string content = ViolationCatalog.FormatResolutionDocument(saved);
                documentSaver.SaveDocument(fileName, content);
                logger.Log($"Автоматично сформовано постанову у файл {fileName} через DocumentSaver.");
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            logger.Log("Користувач закрив форму AddViolationForm без збереження.");
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
