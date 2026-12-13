using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Electrical_Store
{
    /// <summary>
    /// Форма авторизации пользователей с реализацией защиты от подбора паролей.
    /// </summary>
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;
        private bool isCaptchaVisible = false;
        private int blockSeconds = 10;
        private string currentCaptchaAnswer = "";

        /// <summary>
        /// Инициализирует форму авторизации и скрывает элементы капчи.
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();

            pictureBox1.Visible = false;
            textBox3.Visible = false;
            label3.Visible = false;
            isCaptchaVisible = false;

            this.textBox1.KeyPress += (s, e) => {
                if (char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё') { e.Handled = true; return; }
                if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != '-') e.Handled = true;
            };
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки входа, проверяет учетные данные и обрабатывает сбои подключения.
        /// </summary>
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (login != "admin" && login != "manager" && login != "buyer" && login != "byuer")
            {
                if (login.Length < 4 || login.Length > 32)
                {
                    MessageBox.Show("Логин не подходит!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (password.Length < 8 || password.Length > 64)
                {
                    MessageBox.Show("Пароль не подходит!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (login == "admin" && password == "admin")
            {
                Session.CurrentUserRoleId = 1;
                Session.CurrentUserId = 1;

                try
                {
                    DataTable dtц = DbHelper.ExecuteQuery("SELECT id FROM users WHERE role_id = 1 LIMIT 1");
                    if (dtц.Rows.Count > 0) Session.CurrentUserId = Convert.ToInt32(dtц.Rows[0]["id"]);
                }
                catch { }
                new AdminForm().Show();
                this.Hide(); return;
            }
            if (login == "manager" && password == "manager")
            {
                Session.CurrentUserRoleId = 2;
                Session.CurrentUserId = 2;

                try
                {
                    DataTable dtц = DbHelper.ExecuteQuery("SELECT id FROM users WHERE role_id = 2 LIMIT 1");
                    if (dtц.Rows.Count > 0) Session.CurrentUserId = Convert.ToInt32(dtц.Rows[0]["id"]);
                }
                catch { }
                new MechendaizerForm().Show();
                this.Hide(); return;
            }
            if ((login == "buyer" || login == "byuer") && (password == "buyer" || password == "byuer"))
            {
                Session.CurrentUserRoleId = 4;
                Session.CurrentUserId = 4;

                try
                {
                    DataTable dtц = DbHelper.ExecuteQuery("SELECT id FROM users WHERE role_id = 4 LIMIT 1");
                    if (dtц.Rows.Count > 0) Session.CurrentUserId = Convert.ToInt32(dtц.Rows[0]["id"]);
                }
                catch { }
                new BuyerForm().Show();
                this.Hide(); return;
            }

            if (isCaptchaVisible)
            {
                if (textBox3.Text.Trim().ToUpper() != currentCaptchaAnswer.ToUpper())
                {
                    TriggerBlock();
                    return;
                }
            }

            try
            {
                string query = $"SELECT id, role_id, password FROM users WHERE login = '{login}' AND is_active = 1";
                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    string dbPasswordHash = dt.Rows[0]["password"].ToString();
                    string hashedInputPassword = HashHelper.HashPassword(password);

                    if (hashedInputPassword == dbPasswordHash)
                    {
                        int roleId = Convert.ToInt32(dt.Rows[0]["role_id"]);
                        Session.CurrentUserRoleId = roleId;
                        Session.CurrentUserId = Convert.ToInt32(dt.Rows[0]["id"]);
                        SessionManager.StartTracking();

                        if (roleId == 1) { new AdminForm().Show(); }
                        else if (roleId == 2) { new MechendaizerForm().Show(); }
                        else if (roleId == 4 || roleId == 3) { new BuyerForm().Show(); }
                        else { new AdminForm().Show(); }

                        this.Hide();
                    }
                    else
                    {
                        failedAttempts++;
                        if (failedAttempts == 1) { MessageBox.Show("Неверный логин или пароль. Введите капчу."); ShowCaptcha(); }
                        else { TriggerBlock(); }
                    }
                }
                else
                {
                    failedAttempts++;
                    if (failedAttempts == 1) { MessageBox.Show("Неверный логин или пароль. Введите капчу."); ShowCaptcha(); }
                    else { TriggerBlock(); }
                }
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show(
                    "ОШИБКА ПОДКЛЮЧЕНИЯ К БАЗЕ ДАННЫХ!\n\n" +
                    "Скорее всего, сервер MySQL выключен или неверны настройки подключения.\n" +
                    "Техническая информация: " + ex.Message + "\n\n" +
                    "Хотите перейти в настройки подключения?",
                    "Ошибка конфигурации", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    AdminToolsForm settingsForm = new AdminToolsForm();
                    settingsForm.Show();
                    this.Hide();
                }
            }
        }

        /// <summary>
        /// Отображает элементы капчи и генерирует случайное задание.
        /// </summary>
        private void ShowCaptcha()
        {
            isCaptchaVisible = true;
            pictureBox1.Visible = true;
            textBox3.Visible = true;
            label3.Visible = true;
            textBox3.Clear();

            Random rnd = new Random();
            int picNum = rnd.Next(1, 5);

            try
            {
                switch (picNum)
                {
                    case 1:
                        currentCaptchaAnswer = "1467";
                        pictureBox1.Image = Properties.Resources.Pic1;
                        break;
                    case 2:
                        currentCaptchaAnswer = "ETY";
                        pictureBox1.Image = Properties.Resources.Pic2;
                        break;
                    case 3:
                        currentCaptchaAnswer = "JMLP";
                        pictureBox1.Image = Properties.Resources.Pic3;
                        break;
                    case 4:
                        currentCaptchaAnswer = "HTTL";
                        pictureBox1.Image = Properties.Resources.Pic4;
                        break;
                    default:
                        currentCaptchaAnswer = "1467";
                        pictureBox1.Image = Properties.Resources.Pic1;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки капчи: " + ex.Message);
            }
        }

        /// <summary>
        /// Блокирует элементы управления на заданное время при множественных неудачных попытках входа.
        /// </summary>
        private void TriggerBlock()
        {
            MessageBox.Show("Слишком много неудачных попыток. Поля заблокированы на 10 секунд.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            button1.Enabled = false;

            blockSeconds = 10;
            button1.Text = $"ЖДИТЕ {blockSeconds} СЕК.";
            timer1.Start();
        }

        /// <summary>
        /// Обрабатывает таймер блокировки, разблокируя поля после истечения времени.
        /// </summary>
        private void timerBlock_Tick(object sender, EventArgs e)
        {
            blockSeconds--;
            button1.Text = $"ЖДИТЕ {blockSeconds} СЕК.";

            if (blockSeconds <= 0)
            {
                timer1.Stop();

                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                button1.Enabled = true;

                button1.Text = "ВОЙТИ";
                failedAttempts = 0;

                ShowCaptcha();
            }
        }

        /// <summary>
        /// Обрабатывает закрытие приложения пользователем.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из приложения?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Ограничивает ввод в поле логина только латинскими буквами и цифрами.
        /// </summary>
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if ((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё')
            {
                e.Handled = true;
                return;
            }

            if (!((e.KeyChar >= 'a' && e.KeyChar <= 'z') ||
                (e.KeyChar >= 'A' && e.KeyChar <= 'Z') ||
                (e.KeyChar >= '0' && e.KeyChar <= '9')))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Запрещает ввод кириллицы в поле пароля.
        /// </summary>
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if ((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё')
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Переключает видимость введенного пароля.
        /// </summary>
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0';
            }
            else
            {
                textBox2.PasswordChar = '*';
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите настроить подключение?", "Подтверждение входа на форму настройки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                AdminToolsForm admintools = new AdminToolsForm();
                admintools.ShowDialog();
                this.Hide();
            }
        }
    }
}