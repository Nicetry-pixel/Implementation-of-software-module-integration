using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;
        private bool isCaptchaVisible = false;
        private int blockSeconds = 10;
        private string currentCaptchaAnswer = "";

        public LoginForm()
        {
            InitializeComponent();

            InactivityManager.StopTracking();

            pictureBox1.Visible = false;
            textBox3.Visible = false;
            label3.Visible = false;
            isCaptchaVisible = false;

            LoadUsersToCombo();
        }

        /// <summary>
        /// Загружает ФИО пользователей из БД в выпадающий список.
        /// </summary>
        private void LoadUsersToCombo()
        {
            try
            {
                string query = "SELECT login, full_name FROM users WHERE is_active = 1 ORDER BY full_name";
                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    cmbUsers.DataSource = dt;
                    cmbUsers.DisplayMember = "full_name"; 
                    cmbUsers.ValueMember = "login";       
                    cmbUsers.SelectedIndex = -1;          
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список пользователей. Проверьте подключение к БД.\n" + ex.Message,
                                "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = cmbUsers.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Выберите пользователя и введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (login != "admin" && login != "manager" && login != "buyer" && login != "byuer")
            {
                if (login.Length < 4 || login.Length > 32)
                {
                    MessageBox.Show("Логин должен быть от 4 до 32 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (password.Length < 8 || password.Length > 64)
                {
                    MessageBox.Show("Пароль должен быть от 8 до 64 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (login == "admin" && password == "admin")
            {
                Session.CurrentUserRoleId = 1; 
                Session.CurrentUserId = 1;

                InactivityManager.StartTracking();

                try
                {
                    DataTable dtц = DbHelper.ExecuteQuery("SELECT id FROM users WHERE role_id = 1 LIMIT 1");
                    if (dtц.Rows.Count > 0) Session.CurrentUserId = Convert.ToInt32(dtц.Rows[0]["id"]);
                }
                catch { /* Игнорируем ошибку, если БД нет */ }
                new AdminForm().Show();
                this.Hide();
                return;
            }

            if (login == "manager" && password == "manager")
            {
                Session.CurrentUserRoleId = 2;
                Session.CurrentUserId = 2;
                SessionManager.StartTracking();
                InactivityManager.StartTracking();
                new MechendaizerForm().Show();
                this.Hide();
                return;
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

                        InactivityManager.StartTracking();

                        if (roleId == 1) { new AdminForm().Show(); }
                        else if (roleId == 2) { new MechendaizerForm().Show(); }
                        else if (roleId == 4 || roleId == 3) { new BuyerForm().Show(); }
                        else { new AdminForm().Show(); }

                        this.Hide();
                    }
                    else
                    {
                        HandleFailedAttempt();
                    }
                }
                else
                {
                    HandleFailedAttempt();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обрабатывает неудачную попытку входа (вывод сообщения, капча, блокировка).
        /// </summary>
        private void HandleFailedAttempt()
        {
            failedAttempts++;

            string errorMsg = "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные.";

            if (failedAttempts == 1)
            {
                MessageBox.Show(errorMsg, "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ShowCaptcha();
            }
            else
            {
                MessageBox.Show(errorMsg, "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TriggerBlock();
            }
        }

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
                    case 1: currentCaptchaAnswer = "1Y3OJ"; 
                        pictureBox1.Image = Properties.Resources.Pic1TRY; break;
                    case 2: currentCaptchaAnswer = "LSOIK"; 
                        pictureBox1.Image = Properties.Resources.Pic2TRY; break;
                    case 3: currentCaptchaAnswer = "PAHNC"; 
                        pictureBox1.Image = Properties.Resources.Pic3TRY; break;
                    case 4: currentCaptchaAnswer = "80JI9"; 
                        pictureBox1.Image = Properties.Resources.Pic4TRY; break;
                    case 5:
                        currentCaptchaAnswer = "G5N8M";
                        pictureBox1.Image = Properties.Resources.Pic5TRY; break;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки изображения Captcha.", "Ошибка");
            }
        }

        private void TriggerBlock()
        {
            MessageBox.Show("Слишком много неудачных попыток. Поля заблокированы на 10 секунд.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            cmbUsers.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            button1.Enabled = false;

            blockSeconds = 10;
            button1.Text = $"ЖДИТЕ {blockSeconds} СЕК.";
            timer1.Start();
        }

        private void timerBlock_Tick(object sender, EventArgs e)
        {
            blockSeconds--;
            button1.Text = $"ЖДИТЕ {blockSeconds} СЕК.";

            if (blockSeconds <= 0)
            {
                timer1.Stop();
                cmbUsers.Enabled = true;
                textBox2.Enabled = true;
                textBox3.Enabled = true;
                button1.Enabled = true;
                button1.Text = "ВОЙТИ";
                failedAttempts = 0;
                ShowCaptcha();
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                 "Вы действительно хотите выйти из приложения?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AdminToolsForm tools = new AdminToolsForm();
            tools.ShowDialog();
            this.Hide();
        }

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
    }
}