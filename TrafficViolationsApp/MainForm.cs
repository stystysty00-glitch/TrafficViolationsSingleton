using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TrafficViolationsSingletonLib.Models;
using TrafficViolationsSingletonLib.Singletons;

namespace TrafficViolationsApp
{
    public partial class MainForm : Form
    {
        private readonly DbManager dbManager;
        private readonly Logger logger;
        private readonly DocumentSaver documentSaver;

        private AuditAndDocsForm auditFormInstance;

        public MainForm()
        {
            InitializeComponent();

            // Отримання глобальних точок доступу до єдиних екземплярів (Singleton)
            dbManager = DbManager.Instance;
            logger = Logger.Instance;
            documentSaver = DocumentSaver.Instance;

            cmbPaymentFilter.Items.AddRange(new object[] { "Усі", "Не сплачено", "Сплачено" });
            cmbPaymentFilter.SelectedIndex = 0;

            dbManager.DataChanged += OnDatabaseChanged;

            logger.Log("Відкрито головну форму реєстру порушень ПДР (MainForm).", "Користувач");
            UpdateSingletonStatusLabel();
            RefreshGrid();
        }

        private void OnDatabaseChanged()
        {
            if (IsDisposed) return;
            RefreshGrid();
        }

        private void UpdateSingletonStatusLabel()
        {
            lblSingletonInfo.Text =
                $"Екземпляри Singleton (HashCode): DbManager=#{dbManager.GetHashCode()} | " +
                $"Logger=#{logger.GetHashCode()} | DocumentSaver=#{documentSaver.GetHashCode()}";
        }

        private void RefreshGrid()
        {
            string search = txtSearch.Text;
            string statusFilter = cmbPaymentFilter.SelectedItem?.ToString() ?? "Усі";

            List<TrafficViolation> list = dbManager.FilterViolations(search, statusFilter);

            dgvViolations.DataSource = list.Select(v => new
            {
                v.Id,
                Протокол = v.ProtocolNumber,
                Дата = v.ViolationDate.ToString("dd.MM.yyyy HH:mm"),
                Водій = v.DriverFullName,
                Посвідчення = v.DriverLicense,
                Держномер = v.PlateNumber,
                Авто = v.VehicleModel,
                Порушення = v.ViolationType,
                Штраф_грн = v.FineAmount,
                Статус = v.PaymentStatusText,
                Інспектор = v.InspectorName
            }).ToList();

            if (dgvViolations.Columns["Id"] != null)
            {
                dgvViolations.Columns["Id"].Width = 45;
            }

            decimal total = list.Sum(x => x.FineAmount);
            lblSummary.Text = $"Показано записів: {list.Count} | Сума штрафів у вибірці: {total:N2} грн";
        }

        private int? GetSelectedViolationId()
        {
            if (dgvViolations.CurrentRow == null)
                return null;

            object val = dgvViolations.CurrentRow.Cells["Id"].Value;
            return val is int id ? id : null;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            logger.Log($"Натиснуто кнопку пошуку/фільтрації у MainForm (запит: \"{txtSearch.Text}\", статус: {cmbPaymentFilter.SelectedItem}).");
            RefreshGrid();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            logger.Log("Скинуто параметри фільтрації у MainForm.");
            txtSearch.Clear();
            cmbPaymentFilter.SelectedIndex = 0;
            RefreshGrid();
        }

        private void btnOpenAddForm_Click(object sender, EventArgs e)
        {
            logger.Log("Користувач відкрив форму додавання нового порушення ПДР (AddViolationForm).");
            using (var addForm = new AddViolationForm())
            {
                addForm.ShowDialog(this);
            }
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedViolationId();
            if (id == null)
            {
                MessageBox.Show("Виберіть протокол у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            logger.Log($"Користувач ініціював позначення оплати штрафу для запису ID={id.Value}.");
            bool updated = dbManager.MarkAsPaid(id.Value);
            if (!updated)
            {
                MessageBox.Show("Цей штраф уже позначено як сплачений.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedViolationId();
            if (id == null)
            {
                MessageBox.Show("Виберіть протокол у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Видалити протокол із ID={id.Value}?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                logger.Log($"Користувач підтвердив видалення протоколу ID={id.Value}.");
                dbManager.DeleteViolation(id.Value);
            }
        }

        private void btnSaveResolution_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedViolationId();
            if (id == null)
            {
                MessageBox.Show("Виберіть протокол у таблиці для збереження постанови.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TrafficViolation violation = dbManager.GetById(id.Value);
            if (violation == null) return;

            string fileName = $"Постанова_{violation.ProtocolNumber.Replace(" ", "_")}_{DateTime.Now:HHmmss}.txt";
            string docText = ViolationCatalog.FormatResolutionDocument(violation);

            string savedPath = documentSaver.SaveDocument(fileName, docText);
            logger.Log($"Збережено постанову у репозиторій документів через DocumentSaver: {fileName}");

            MessageBox.Show(
                $"Постанову успішно збережено через DocumentSaver:\n{savedPath}",
                "Документ збережено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnOpenAuditForm_Click(object sender, EventArgs e)
        {
            logger.Log("Користувач відкрив форму журналу операцій та збережених документів (AuditAndDocsForm).");

            if (auditFormInstance == null || auditFormInstance.IsDisposed)
            {
                auditFormInstance = new AuditAndDocsForm();
                auditFormInstance.Show(this);
            }
            else
            {
                auditFormInstance.BringToFront();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dbManager.DataChanged -= OnDatabaseChanged;
            base.OnFormClosed(e);
        }
    }
}
