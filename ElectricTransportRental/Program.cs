using System;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Получаем размеры экрана
            var screen = Screen.PrimaryScreen;
            int screenWidth = screen.Bounds.Width;
            int screenHeight = screen.Bounds.Height;

            // Настройка начальной формы для полноэкранного режима
            var startForm = new StartForm();
            startForm.WindowState = FormWindowState.Maximized;

            Application.Run(startForm);
        }
    }
}