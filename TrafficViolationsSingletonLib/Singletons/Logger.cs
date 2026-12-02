using System;
using System.Collections.Generic;
using System.IO;

namespace TrafficViolationsSingletonLib.Singletons
{
    /// <summary>
    /// Завдання 3: Логування операцій у процесі роботи з програмою (патерн Singleton).
    /// Усі дії користувача та операції БД записуються у файл.
    /// Зв'язок: Logger має пряме посилання на DocumentSaver і зберігає лог за допомогою DocumentSaver.
    /// </summary>
    public sealed class Logger
    {
        private static Logger instance;
        private static readonly object syncRoot = new object();

        private readonly List<string> sessionEntries = new List<string>();

        /// <summary>
        /// Посилання на єдиний екземпляр DocumentSaver, через який здійснюється запис логів у файл.
        /// </summary>
        public DocumentSaver DocumentSaver { get; }

        public string LogFileName { get; } = "operations_log.txt";
        public Guid InstanceId { get; }

        public event Action<string> LogEntryWritten;

        private Logger()
        {
            InstanceId = Guid.NewGuid();
            // Зв'язок за умовою: Logger використовує DocumentSaver і зберігає на нього посилання
            DocumentSaver = DocumentSaver.Instance;
        }

        /// <summary>
        /// Глобальна точка доступу до єдиного екземпляра Logger.
        /// </summary>
        public static Logger Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new Logger();
                        }
                    }
                }
                return instance;
            }
        }

        public string LogFilePath => Path.Combine(DocumentSaver.RepositoryDirectory, LogFileName);

        /// <summary>
        /// Записує дію користувача або системну операцію у журнал за допомогою DocumentSaver.
        /// </summary>
        public void Log(string message, string source = "Користувач")
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{source}] {message}";

            lock (syncRoot)
            {
                sessionEntries.Add(entry);
            }

            // Збереження логу у файл через об'єкт DocumentSaver
            DocumentSaver.AppendToDocument(LogFileName, entry);

            LogEntryWritten?.Invoke(entry);
        }

        public IReadOnlyList<string> GetSessionEntries()
        {
            lock (syncRoot)
            {
                return sessionEntries.ToArray();
            }
        }

        public string ReadFullLogFromFile()
        {
            return DocumentSaver.ReadDocument(LogFileName);
        }
    }
}
