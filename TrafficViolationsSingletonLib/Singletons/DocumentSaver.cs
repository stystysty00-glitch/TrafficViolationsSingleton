using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TrafficViolationsSingletonLib.Singletons
{
    /// <summary>
    /// Завдання 2: Глобальна точка доступу до репозиторію для збереження документів (патерн Singleton).
    /// Використовується як напряму для збереження постанов/звітів ПДР, так і класом Logger для запису лог-файлу.
    /// </summary>
    public sealed class DocumentSaver
    {
        private static DocumentSaver instance;
        private static readonly object syncRoot = new object();
        private readonly object fileSync = new object();

        public string RepositoryDirectory { get; }
        public Guid InstanceId { get; }

        // Приватний конструктор унеможливлює створення об'єкта через new ззовні
        private DocumentSaver()
        {
            InstanceId = Guid.NewGuid();
            RepositoryDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DocumentsRepository");
            Directory.CreateDirectory(RepositoryDirectory);
        }

        /// <summary>
        /// Глобальна точка доступу до єдиного екземпляра DocumentSaver.
        /// </summary>
        public static DocumentSaver Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new DocumentSaver();
                        }
                    }
                }
                return instance;
            }
        }

        /// <summary>
        /// Зберігає документ (постанову, звіт тощо) у репозиторій документів і повертає повний шлях до файлу.
        /// </summary>
        public string SaveDocument(string fileName, string content)
        {
            string safeName = SanitizeFileName(fileName);
            string fullPath = Path.Combine(RepositoryDirectory, safeName);

            lock (fileSync)
            {
                Directory.CreateDirectory(RepositoryDirectory);
                File.WriteAllText(fullPath, content, Encoding.UTF8);
            }

            return fullPath;
        }

        /// <summary>
        /// Дописує рядок у вказаний файл репозиторію (використовується класом Logger для збереження логів).
        /// </summary>
        public string AppendToDocument(string fileName, string line)
        {
            string safeName = SanitizeFileName(fileName);
            string fullPath = Path.Combine(RepositoryDirectory, safeName);

            lock (fileSync)
            {
                Directory.CreateDirectory(RepositoryDirectory);
                File.AppendAllText(fullPath, line + Environment.NewLine, Encoding.UTF8);
            }

            return fullPath;
        }

        /// <summary>
        /// Читає текстовий вміст документа з репозиторію.
        /// </summary>
        public string ReadDocument(string fileName)
        {
            string safeName = SanitizeFileName(fileName);
            string fullPath = Path.Combine(RepositoryDirectory, safeName);

            lock (fileSync)
            {
                if (!File.Exists(fullPath))
                    return string.Empty;

                return File.ReadAllText(fullPath, Encoding.UTF8);
            }
        }

        /// <summary>
        /// Повертає список імен усіх файлів, збережених у репозиторії документів.
        /// </summary>
        public List<string> GetSavedDocumentNames()
        {
            lock (fileSync)
            {
                if (!Directory.Exists(RepositoryDirectory))
                    return new List<string>();

                return Directory.GetFiles(RepositoryDirectory)
                    .Select(Path.GetFileName)
                    .OrderByDescending(name => name)
                    .ToList();
            }
        }

        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return $"document_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(invalid, '_');
            }
            return fileName;
        }
    }
}
