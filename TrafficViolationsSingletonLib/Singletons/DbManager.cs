using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using TrafficViolationsSingletonLib.Models;

namespace TrafficViolationsSingletonLib.Singletons
{
    /// <summary>
    /// Завдання 1: Глобальна точка доступу до бази даних обліку порушень ПДР (патерн Singleton).
    /// Зв'язок: DbManager має пряме посилання на Logger і логує всі операції з базою даних за його допомогою.
    /// </summary>
    public sealed class DbManager
    {
        private static DbManager instance;
        private static readonly object syncRoot = new object();

        private readonly List<TrafficViolation> violations = new List<TrafficViolation>();
        private readonly JsonSerializerOptions jsonOptions;

        /// <summary>
        /// Посилання на єдиний екземпляр Logger, через який DbManager логує усі звернення до БД.
        /// </summary>
        public Logger Logger { get; }

        public string DatabaseFilePath { get; }
        public Guid InstanceId { get; }

        public event Action DataChanged;

        private DbManager()
        {
            InstanceId = Guid.NewGuid();
            // Зв'язок за умовою: DbManager має посилання на Logger, який він використовує
            Logger = Logger.Instance;

            string dbFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
            Directory.CreateDirectory(dbFolder);
            DatabaseFilePath = Path.Combine(dbFolder, "traffic_violations_db.json");

            jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
            };

            LoadOrSeedDatabase();
        }

        /// <summary>
        /// Глобальна точка доступу до єдиного екземпляра бази даних DbManager.
        /// </summary>
        public static DbManager Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new DbManager();
                        }
                    }
                }
                return instance;
            }
        }

        private void LoadOrSeedDatabase()
        {
            if (File.Exists(DatabaseFilePath))
            {
                string json = File.ReadAllText(DatabaseFilePath);
                var loaded = JsonSerializer.Deserialize<List<TrafficViolation>>(json, jsonOptions);
                if (loaded != null && loaded.Count > 0)
                {
                    violations.AddRange(loaded);
                    Logger.Log($"Підключено локальну БД порушень ПДР ({violations.Count} записів).", "DbManager");
                    return;
                }
            }

            // Початкове наповнення бази даних демонстраційними протоколами ПДР
            violations.AddRange(new[]
            {
                new TrafficViolation
                {
                    Id = 1,
                    ProtocolNumber = "АБ №104521",
                    ViolationDate = DateTime.Now.AddDays(-6).Date.AddHours(9).AddMinutes(15),
                    DriverFullName = "Коваленко Олександр Ігорович",
                    DriverLicense = "ВХІ 482910",
                    PlateNumber = "AA 7421 KT",
                    VehicleModel = "Toyota Camry",
                    ViolationType = "Перевищення швидкості більш ніж на 20 км/год (ч.1 ст.122 КУпАП)",
                    Location = "м. Київ, просп. Берестейський, 42",
                    FineAmount = 340m,
                    IsPaid = true,
                    InspectorName = "лейтенант Мельник С.В."
                },
                new TrafficViolation
                {
                    Id = 2,
                    ProtocolNumber = "АБ №104589",
                    ViolationDate = DateTime.Now.AddDays(-4).Date.AddHours(14).AddMinutes(40),
                    DriverFullName = "Шевчук Марина Василівна",
                    DriverLicense = "КВТ 319044",
                    PlateNumber = "BC 5510 HP",
                    VehicleModel = "Volkswagen Golf",
                    ViolationType = "Проїзд на заборонний сигнал світлофора (ч.2 ст.122 КУпАП)",
                    Location = "м. Львів, вул. Городоцька, 85",
                    FineAmount = 510m,
                    IsPaid = false,
                    InspectorName = "капітан Бондар О.М."
                },
                new TrafficViolation
                {
                    Id = 3,
                    ProtocolNumber = "АБ №104612",
                    ViolationDate = DateTime.Now.AddDays(-2).Date.AddHours(18).AddMinutes(5),
                    DriverFullName = "Ткаченко Дмитро Петрович",
                    DriverLicense = "АЕО 774123",
                    PlateNumber = "AE 9023 CM",
                    VehicleModel = "BMW X5",
                    ViolationType = "Перевищення швидкості більш ніж на 50 км/год (ч.4 ст.122 КУпАП)",
                    Location = "Траса М-06 Київ — Чоп, 34 км",
                    FineAmount = 1700m,
                    IsPaid = false,
                    InspectorName = "ст. лейтенант Савченко В.І."
                },
                new TrafficViolation
                {
                    Id = 4,
                    ProtocolNumber = "АБ №104647",
                    ViolationDate = DateTime.Now.AddDays(-1).Date.AddHours(11).AddMinutes(30),
                    DriverFullName = "Лисенко Андрій Миколайович",
                    DriverLicense = "ВІА 605318",
                    PlateNumber = "KA 3188 OO",
                    VehicleModel = "Renault Megane",
                    ViolationType = "Порушення правил зупинки або стоянки (ч.1 ст.122 КУпАП)",
                    Location = "м. Київ, вул. Хрещатик, 22",
                    FineAmount = 340m,
                    IsPaid = false,
                    InspectorName = "лейтенант Мельник С.В."
                }
            });

            PersistChanges();
            Logger.Log($"Ініціалізовано нову БД порушень ПДР (створено {violations.Count} початкових протоколів).", "DbManager");
        }

        private void PersistChanges()
        {
            string json = JsonSerializer.Serialize(violations, jsonOptions);
            File.WriteAllText(DatabaseFilePath, json);
        }

        public List<TrafficViolation> GetAllViolations()
        {
            lock (syncRoot)
            {
                Logger.Log($"Вибірка усіх записів із БД (знайдено: {violations.Count}).", "DbManager");
                return violations.OrderByDescending(v => v.ViolationDate).ToList();
            }
        }

        public List<TrafficViolation> FilterViolations(string searchQuery, string paymentFilter)
        {
            lock (syncRoot)
            {
                IEnumerable<TrafficViolation> query = violations;

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    string q = searchQuery.Trim().ToLowerInvariant();
                    query = query.Where(v =>
                        (v.PlateNumber?.ToLowerInvariant().Contains(q) ?? false) ||
                        (v.DriverFullName?.ToLowerInvariant().Contains(q) ?? false) ||
                        (v.ProtocolNumber?.ToLowerInvariant().Contains(q) ?? false) ||
                        (v.ViolationType?.ToLowerInvariant().Contains(q) ?? false));
                }

                if (paymentFilter == "Сплачено")
                    query = query.Where(v => v.IsPaid);
                else if (paymentFilter == "Не сплачено")
                    query = query.Where(v => !v.IsPaid);

                var result = query.OrderByDescending(v => v.ViolationDate).ToList();
                Logger.Log(
                    $"Фільтрація БД (пошук: \"{searchQuery ?? ""}\", статус: {paymentFilter ?? "Усі"}) -> знайдено {result.Count} зап.",
                    "DbManager");
                return result;
            }
        }

        public TrafficViolation GetById(int id)
        {
            lock (syncRoot)
            {
                return violations.FirstOrDefault(v => v.Id == id);
            }
        }

        public TrafficViolation AddViolation(TrafficViolation newViolation)
        {
            ArgumentNullException.ThrowIfNull(newViolation);

            lock (syncRoot)
            {
                int nextId = violations.Count == 0 ? 1 : violations.Max(v => v.Id) + 1;
                newViolation.Id = nextId;

                if (string.IsNullOrWhiteSpace(newViolation.ProtocolNumber))
                {
                    newViolation.ProtocolNumber = $"АБ №{104650 + nextId}";
                }

                violations.Add(newViolation);
                PersistChanges();

                Logger.Log(
                    $"Додано протокол {newViolation.ProtocolNumber}: авто {newViolation.PlateNumber}, водій {newViolation.DriverFullName}, штраф {newViolation.FineAmount:N0} грн.",
                    "DbManager");
            }

            DataChanged?.Invoke();
            return newViolation;
        }

        public bool MarkAsPaid(int violationId)
        {
            TrafficViolation target;
            lock (syncRoot)
            {
                target = violations.FirstOrDefault(v => v.Id == violationId);
                if (target == null || target.IsPaid)
                    return false;

                target.IsPaid = true;
                PersistChanges();

                Logger.Log(
                    $"Оновлено статус оплати у БД: протокол {target.ProtocolNumber} ({target.PlateNumber}) позначено як СПЛАЧЕНИЙ.",
                    "DbManager");
            }

            DataChanged?.Invoke();
            return true;
        }

        public bool DeleteViolation(int violationId)
        {
            TrafficViolation target;
            lock (syncRoot)
            {
                target = violations.FirstOrDefault(v => v.Id == violationId);
                if (target == null)
                    return false;

                violations.Remove(target);
                PersistChanges();

                Logger.Log(
                    $"Видалено із БД протокол {target.ProtocolNumber} (водій: {target.DriverFullName}, авто: {target.PlateNumber}).",
                    "DbManager");
            }

            DataChanged?.Invoke();
            return true;
        }
    }
}
