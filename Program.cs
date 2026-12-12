using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Electrical_Store
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            Application.Run(new LoginForm());
        }

        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ShowErrorMessage(e.Exception);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowErrorMessage(e.ExceptionObject as Exception);
        }

        static void ShowErrorMessage(Exception ex)
        {
            MessageBox.Show(
                "Произошла непредвиденная ошибка в приложении:\n\n" + ex.Message +
                "\n\nПожалуйста, сообщите об этом Администратору или разработчику. Приложение продолжит работу.",
                "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
