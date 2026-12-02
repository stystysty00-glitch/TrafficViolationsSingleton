using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TrafficViolationsSingletonLib.Models
{
    /// <summary>
    /// Довідник типових порушень ПДР (за КУпАП) та генератор текстових документів (постанов і звітів).
    /// </summary>
    public static class ViolationCatalog
    {
        public static readonly (string Title, decimal DefaultFine)[] CommonViolations =
        {
            ("Перевищення швидкості більш ніж на 20 км/год (ч.1 ст.122 КУпАП)", 340m),
            ("Перевищення швидкості більш ніж на 50 км/год (ч.4 ст.122 КУпАП)", 1700m),
            ("Проїзд на заборонний сигнал світлофора (ч.2 ст.122 КУпАП)", 510m),
            ("Порушення правил зупинки або стоянки (ч.1 ст.122 КУпАП)", 340m),
            ("Зупинка чи стоянка на місцях для осіб з інвалідністю (ч.6 ст.122 КУпАП)", 1700m),
            ("Керування ТЗ без чинного поліса ОСЦПВ (ч.1 ст.126 КУпАП)", 425m),
            ("Невиконання вимоги дорожніх знаків або розмітки (ч.1 ст.122 КУпАП)", 340m),
            ("Створення аварійної обстановки (ч.5 ст.122 КУпАП)", 1445m)
        };

        public static string FormatResolutionDocument(TrafficViolation v)
        {
            var sb = new StringBuilder();
            sb.AppendLine("================================================================");
            sb.AppendLine("      ПОСТАНОВА У СПРАВІ ПРО АДМІНІСТРАТИВНЕ ПРАВОПОРУШЕННЯ     ");
            sb.AppendLine("          У СФЕРІ ЗАБЕЗПЕЧЕННЯ БЕЗПЕКИ ДОРОЖНЬОГО РУХУ          ");
            sb.AppendLine("================================================================");
            sb.AppendLine($"Серія та номер протоколу : {v.ProtocolNumber} (ID у БД: {v.Id})");
            sb.AppendLine($"Дата та час фіксації     : {v.ViolationDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Місце правопорушення     : {v.Location}");
            sb.AppendLine("----------------------------------------------------------------");
            sb.AppendLine($"Водій (ПІБ)              : {v.DriverFullName}");
            sb.AppendLine($"Посвідчення водія        : {v.DriverLicense}");
            sb.AppendLine($"Транспортний засіб       : {v.VehicleModel}");
            sb.AppendLine($"Державний номерний знак  : {v.PlateNumber}");
            sb.AppendLine("----------------------------------------------------------------");
            sb.AppendLine($"Суть правопорушення      : {v.ViolationType}");
            sb.AppendLine($"Сума штрафу до сплати    : {v.FineAmount:N2} грн");
            sb.AppendLine($"Статус оплати            : {v.PaymentStatusText}");
            sb.AppendLine($"Інспектор патрульної пол.: {v.InspectorName}");
            sb.AppendLine("================================================================");
            return sb.ToString();
        }

        public static string FormatSummaryReport(IEnumerable<TrafficViolation> items)
        {
            var list = items.ToList();
            decimal totalFines = list.Sum(x => x.FineAmount);
            decimal paidFines = list.Where(x => x.IsPaid).Sum(x => x.FineAmount);
            decimal unpaidFines = totalFines - paidFines;

            var sb = new StringBuilder();
            sb.AppendLine("========================================================================");
            sb.AppendLine("          ЗВЕДЕНИЙ ЗВІТ ОБЛІКУ ПОРУШЕНЬ ПРАВИЛ ДОРОЖНЬОГО РУХУ          ");
            sb.AppendLine($"          Сформовано: {System.DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine("========================================================================");
            sb.AppendLine($"Усього зареєстровано протоколів : {list.Count}");
            sb.AppendLine($"Сплачено протоколів             : {list.Count(x => x.IsPaid)} (на суму {paidFines:N2} грн)");
            sb.AppendLine($"Не сплачено протоколів          : {list.Count(x => !x.IsPaid)} (борг {unpaidFines:N2} грн)");
            sb.AppendLine($"Загальна сума виписаних штрафів : {totalFines:N2} грн");
            sb.AppendLine("------------------------------------------------------------------------");

            foreach (var v in list)
            {
                sb.AppendLine(
                    $"[{v.ProtocolNumber}] {v.ViolationDate:dd.MM.yyyy} | {v.PlateNumber,-10} | " +
                    $"{v.DriverFullName,-24} | {v.FineAmount,8:N0} грн | {v.PaymentStatusText}");
            }

            sb.AppendLine("========================================================================");
            return sb.ToString();
        }
    }
}
