using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Electrical_Store
{
    public static class SessionManager
    {
        private static Timer _timer;
        private static int _idleSeconds = 0;

        // Сколько секунд бездействия допускается до выхода (например, 5 минут = 300 секунд)
        private static readonly int MaxIdleSeconds = 300;

        public static void StartTracking()
        {
            _idleSeconds = 0;
            _timer = new Timer();
            _timer.Interval = 1000; // Проверяем каждую секунду
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // Подписываемся на глобальные события приложения (мышь и клавиатура)
            Application.AddMessageFilter(new ActivityMessageFilter());
        }

        public static void StopTracking()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
        }

        // Этот метод вызывается фильтром при любом действии пользователя
        public static void ResetTimer()
        {
            _idleSeconds = 0;
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            _idleSeconds++;

            if (_idleSeconds >= MaxIdleSeconds)
            {
                _timer.Stop();
                Application.RemoveMessageFilter(new ActivityMessageFilter());

                // Останавливаем работу и перекидываем на форму логина
                MessageBox.Show("Сеанс завершен из-за длительного бездействия. Пожалуйста, авторизуйтесь снова.",
                                "Автоматический выход", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                Session.CurrentUserRoleId = 0; // Сбрасываем сессию
                Application.Restart(); // Самый надежный способ сбросить всё и вернуться на LoginForm
            }
        }
    }

    // Вспомогательный фильтр, который ловит клики мыши и нажатия клавиш во ВСЕХ окнах программы
    public class ActivityMessageFilter : IMessageFilter
    {
        public bool PreFilterMessage(ref Message m)
        {
            // m.Msg 512 - движение мыши, 513 - клик мыши, 256 - нажатие клавиши
            if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0100)
            {
                SessionManager.ResetTimer();
            }
            return false; // Пропускаем сообщение дальше, ничего не блокируем
        }
    }
}
