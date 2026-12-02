using System;
using System.Windows.Forms;
using TrafficViolationsSingletonLib.Singletons;

namespace TrafficViolationsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Logger.Instance.Log("Запуск програми «Облік порушень ПДР».", "Система");
            Application.Run(new MainForm());
            Logger.Instance.Log("Завершення роботи програми.", "Система");
        }
    }
}
