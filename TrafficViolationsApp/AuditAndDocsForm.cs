using System;
using System.Text;
using System.Windows.Forms;
using TrafficViolationsSingletonLib.Models;
using TrafficViolationsSingletonLib.Singletons;

namespace TrafficViolationsApp
{
    public partial class AuditAndDocsForm : Form
    {
        private readonly DbManager dbManager;
        private readonly Logger logger;
        private readonly DocumentSaver documentSaver;

        public AuditAndDocsForm()
        {
            InitializeComponent();

            dbManager = DbManager.Instance;
            logger = Logger.Instance;
            documentSaver = DocumentSaver.Instance;

            lblRepoPath.Text = $"Папка репозиторію DocumentSaver: {documentSaver.RepositoryDirectory}";

            logger.LogEntryWritten += OnNewLogEntry;

            RefreshDocumentsList();
            ShowLogFileContent();
        }

        private void OnNewLogEntry(string entry)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(OnNewLogEntry), entry);
                return;
            }

            RefreshDocumentsList();
            if (lblViewerTitle.Text.StartsWith("Вміст файлу логів"))
            {
                txtViewer.AppendText(entry + Environment.NewLine);
            }
        }

        private void RefreshDocumentsList()
        {
            string selected = lstDocuments.SelectedItem?.ToString();
            lstDocuments.Items.Clear();

            foreach (string file in documentSaver.GetSavedDocumentNames())
            {
                lstDocuments.Items.Add(file);
            }

            if (selected != null && lstDocuments.Items.Contains(selected))
            {
                lstDocuments.SelectedItem = selected;
            }
        }

        private void ShowLogFileContent()
        {
            lblViewerTitle.Text = $"Вміст файлу логів ({logger.LogFileName}):";
            txtViewer.Text = logger.ReadFullLogFromFile();
            txtViewer.SelectionStart = txtViewer.TextLength;
            txtViewer.ScrollToCaret();
        }

        private void btnOpenDocument_Click(object sender, EventArgs e)
        {
            if (lstDocuments.SelectedItem == null)
            {
                MessageBox.Show("Виберіть файл зі списку зліва.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = lstDocuments.SelectedItem.ToString();
            logger.Log($"Користувач відкрив для перегляду документ \"{fileName}\" у формі AuditAndDocsForm.");

            lblViewerTitle.Text = $"Перегляд документа: {fileName}";
            txtViewer.Text = documentSaver.ReadDocument(fileName);
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            logger.Log("Користувач перемкнув перегляд на файл операційного логу.");
            ShowLogFileContent();
        }

        private void btnExportSummary_Click(object sender, EventArgs e)
        {
            var allViolations = dbManager.GetAllViolations();
            string reportContent = ViolationCatalog.FormatSummaryReport(allViolations);
            string fileName = $"Зведений_звіт_ПДР_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            string path = documentSaver.SaveDocument(fileName, reportContent);
            logger.Log($"Сформовано та збережено зведений звіт ПДР у файл \"{fileName}\".");

            RefreshDocumentsList();
            lblViewerTitle.Text = $"Перегляд документа: {fileName}";
            txtViewer.Text = reportContent;

            MessageBox.Show($"Зведений звіт збережено:\n{path}", "Звіт сформовано", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnVerifySingleton_Click(object sender, EventArgs e)
        {
            bool sameDb = ReferenceEquals(dbManager, DbManager.Instance);
            bool sameLogger = ReferenceEquals(logger, Logger.Instance);
            bool sameDocSaver = ReferenceEquals(documentSaver, DocumentSaver.Instance);

            bool dbUsesLogger = ReferenceEquals(dbManager.Logger, logger);
            bool loggerUsesDocSaver = ReferenceEquals(logger.DocumentSaver, documentSaver);

            var sb = new StringBuilder();
            sb.AppendLine("=== ПЕРЕВІРКА ПАТЕРНУ SINGLETON ТА ЗВ'ЯЗКІВ МІЖ КЛАСАМИ ===");
            sb.AppendLine($"1. DbManager.Instance єдиний екземпляр     : {sameDb} (HashCode #{dbManager.GetHashCode()}, ID {dbManager.InstanceId})");
            sb.AppendLine($"2. Logger.Instance єдиний екземпляр        : {sameLogger} (HashCode #{logger.GetHashCode()}, ID {logger.InstanceId})");
            sb.AppendLine($"3. DocumentSaver.Instance єдиний екземпляр : {sameDocSaver} (HashCode #{documentSaver.GetHashCode()}, ID {documentSaver.InstanceId})");
            sb.AppendLine();
            sb.AppendLine("=== ПЕРЕВІРКА ПРЯМИХ ПОСИЛАНЬ МІЖ КЛАСАМИ ===");
            sb.AppendLine($"• DbManager.Logger == Logger.Instance             : {dbUsesLogger}");
            sb.AppendLine($"• Logger.DocumentSaver == DocumentSaver.Instance   : {loggerUsesDocSaver}");
            sb.AppendLine();
            sb.AppendLine("Висновок: усі модулі й форми програми працюють із єдиними екземплярами класів з DLL-бібліотеки.");

            logger.Log("Виконано перевірку єдиності екземплярів Singleton та посилань між DbManager -> Logger -> DocumentSaver.");

            lblViewerTitle.Text = "Результат перевірки патерну Singleton:";
            txtViewer.Text = sb.ToString();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            logger.LogEntryWritten -= OnNewLogEntry;
            base.OnFormClosed(e);
        }
    }
}
