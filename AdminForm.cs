using System;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            this.FormClosing += AdminForm_FormClosing;

            AutoBackupDatabase();
        }

        /// <summary>
        /// Обеспечивает корректное завершение приложения при закрытии главного меню через крестик.
        /// </summary>
        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                SessionManager.StopTracking();
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        /// <summary>
        /// Выполняет автоматическое резервное копирование базы данных при входе администратора (раз в сутки).
        /// </summary>
        private void AutoBackupDatabase()
        {
            try
            {
                string backupFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                if (!System.IO.Directory.Exists(backupFolder))
                    System.IO.Directory.CreateDirectory(backupFolder);

                string dateStr = DateTime.Now.ToString("yyyy-MM-dd");
                string backupFile = System.IO.Path.Combine(backupFolder, $"backup_{dateStr}.sql");

                if (System.IO.File.Exists(backupFile)) return;

                string mysqldumpPath = @"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe";
                string arguments = $"--host=localhost --user=root --password=root --databases \"electrical store\" --result-file=\"{backupFile}\"";

                System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo();
                psi.FileName = mysqldumpPath;
                psi.Arguments = arguments;
                psi.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;

                using (System.Diagnostics.Process process = System.Diagnostics.Process.Start(psi))
                {
                    process.WaitForExit();
                }
            }
            catch
            {
                // Ошибки авто-бэкапа игнорируются, чтобы не блокировать вход администратора
            }
        }

        /// <summary>
        /// Открывает форму управления пользователями.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            UserForm user = new UserForm();
            user.Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму просмотра и удаления товаров (без прав на создание и изменение).
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            ProductForm product = new ProductForm(false);
            product.Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму просмотра заказов.
        /// </summary>
        private void button4_Click(object sender, EventArgs e)
        {
            OrderForm order = new OrderForm();
            order.Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму учета склада.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            StockForm stock = new StockForm();
            stock.Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму системных утилит (резервное копирование и восстановление БД).
        /// </summary>
        private void btnTools_Click(object sender, EventArgs e)
        {
            AdminToolsForm user = new AdminToolsForm();
            user.Show();
            this.Hide();
        }

        /// <summary>
        /// Выполняет выход из учетной записи и возвращает на форму авторизации.
        /// </summary>
        private void button5_Click(object sender, EventArgs e)
        {
            SessionManager.StopTracking();
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            new DictForm().Show();
            this.Hide();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }
    }
}