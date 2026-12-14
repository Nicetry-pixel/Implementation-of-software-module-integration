using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Electrical_Store
{
    /// <summary>
    /// Класс для отслеживания бездействия пользователя и блокировки системы.
    /// </summary>
    public static class InactivityManager
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("kernel32.dll")]
        private static extern uint GetTickCount();

        private static Timer _timer;

        /// <summary>
        /// Запускает отслеживание бездействия. Вызывать после успешного входа.
        /// </summary>
        public static void StartTracking()
        {
            StopTracking();

            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        /// <summary>
        /// Останавливает отслеживание. Вызывать при выходе из системы.
        /// </summary>
        public static void StopTracking()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            uint idleTime = GetIdleTime();
            int timeoutSeconds = Properties.Settings.Default.InactivityTimeoutSeconds;

            if (timeoutSeconds <= 0) timeoutSeconds = 30; 

            if (idleTime >= timeoutSeconds)
            {
                StopTracking();
                LockSystem();
            }
        }

        /// <summary>
        /// Возвращает время бездействия пользователя в секундах.
        /// </summary>
        private static uint GetIdleTime()
        {
            LASTINPUTINFO lastInputInfo = new LASTINPUTINFO();
            lastInputInfo.cbSize = (uint)Marshal.SizeOf(lastInputInfo);
            lastInputInfo.dwTime = 0;

            uint envTicks = GetTickCount();

            if (GetLastInputInfo(ref lastInputInfo))
            {
                uint lastInputTick = lastInputInfo.dwTime;
                return (envTicks - lastInputTick) / 1000;
            }

            return 0;
        }

        /// <summary>
        /// Блокирует систему, закрывает все формы и перенаправляет на авторизацию.
        /// </summary>
        private static void LockSystem()
        {
            Form mainForm = Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null;
            if (mainForm != null && mainForm.InvokeRequired)
            {
                mainForm.Invoke(new Action(LockSystem));
                return;
            }

            Session.CurrentUserId = 0;
            Session.CurrentUserRoleId = 0;

            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form form = Application.OpenForms[i];
                if (!(form is LoginForm))
                {
                    form.Hide();
                    form.Close();
                }
            }

            MessageBox.Show("Сеанс заблокирован из-за неактивности.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
    }
}