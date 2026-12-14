using System;
using System.Threading;
using System.Windows.Forms;

namespace Electrical_Store
{
    /// <summary>
    /// Главный класс приложения, содержащий точку входа и глобальные обработчики ошибок.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения. Проверяет подключение к БД перед запуском.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            if (!DbHelper.TestConnection())
            {
                DialogResult result = MessageBox.Show(
                    "Не удалось подключиться к базе данных!\n\n" +
                    "Проверьте, запущен ли сервер MySQL, и правильность настроек подключения.\n" +
                    "Перейти в настройки подключения?",
                    "Ошибка подключения", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    Application.Run(new AdminToolsForm());
                }
                return;
            }

            Application.Run(new LoginForm());
        }

        /// <summary>
        /// Обрабатывает исключения, возникающие в потоках пользовательского интерфейса.
        /// </summary>
        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowErrorMessage(e.Exception);
        }

        /// <summary>
        /// Обрабатывает необработанные исключения в домене приложения.
        /// </summary>
        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowErrorMessage(e.ExceptionObject as Exception);
        }

        /// <summary>
        /// Отображает пользователю сообщение о критической ошибке.
        /// </summary>
        static void ShowErrorMessage(Exception ex)
        {
            MessageBox.Show(
                "Произошла непредвиденная ошибка в приложении:\n\n" + ex.Message +
                "\n\nПожалуйста, сообщите об этом Администратору или разработчику. Приложение продолжит работу.",
                "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}