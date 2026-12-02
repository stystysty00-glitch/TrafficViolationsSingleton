using System;

namespace TrafficViolationsSingletonLib.Models
{
    /// <summary>
    /// Модель запису про порушення правил дорожнього руху (протокол).
    /// </summary>
    public class TrafficViolation
    {
        public int Id { get; set; }
        public string ProtocolNumber { get; set; }
        public DateTime ViolationDate { get; set; }
        public string DriverFullName { get; set; }
        public string DriverLicense { get; set; }
        public string PlateNumber { get; set; }
        public string VehicleModel { get; set; }
        public string ViolationType { get; set; }
        public string Location { get; set; }
        public decimal FineAmount { get; set; }
        public bool IsPaid { get; set; }
        public string InspectorName { get; set; }

        public string PaymentStatusText => IsPaid ? "Сплачено" : "Не сплачено";
    }
}
