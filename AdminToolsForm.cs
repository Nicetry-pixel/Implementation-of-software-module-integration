using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Electrical_Store
{
    /// <summary>
    /// Форма системных утилит для настройки подключения к БД, создания резервных копий и восстановления.
    /// </summary>
    public partial class AdminToolsForm : Form
    {
        /// <summary>
        /// Инициализирует компоненты формы и загружает текущие настройки подключения.
        /// </summary>
        public AdminToolsForm()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        /// <summary>
        /// Считывает строку подключения из App.config и распределяет её значения по текстовым полям формы.
        /// </summary>
        private void LoadCurrentSettings()
        {
            try
            {
                string connStr = Properties.Settings.Default.MyDbConnectionString;
                if (string.IsNullOrEmpty(connStr))
                    connStr = "server=localhost;user=root;database=electrical store;password=root;";

                MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder(connStr);

                txtHost.Text = builder.Server;
                txtDbName.Text = builder.Database;
                txtUser.Text = builder.UserID;
                txtPassword.Text = builder.Password;
                txtPassword.PasswordChar = '*';
            }
            catch
            {
                txtHost.Text = "localhost";
                txtDbName.Text = "electrical store";
                txtUser.Text = "root";
                txtPassword.Text = "root";
                txtPassword.PasswordChar = '*';
            }
        }

        /// <summary>
        /// Создает резервную копию базы данных с использованием текущих параметров из текстовых полей.
        /// </summary>
        private void btnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "SQL дамп (*.sql)|*.sql",
                FileName = "backup_" + txtDbName.Text + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string mysqldumpPath = FindMySqlExecutable("mysqldump.exe");
                    if (mysqldumpPath == null) { MessageBox.Show("Не найден mysqldump.exe"); return; }

                    string arguments = $"--host={txtHost.Text} --user={txtUser.Text} --password=\"{txtPassword.Text}\" --databases \"{txtDbName.Text}\" --default-character-set=utf8mb4 --result-file=\"{sfd.FileName}\"";

                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = mysqldumpPath,
                        Arguments = arguments,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        CreateNoWindow = true
                    };

                    using (Process process = Process.Start(psi))
                    {
                        process.WaitForExit();
                        if (process.ExitCode == 0)
                            MessageBox.Show($"Бэкап успешно создан:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("Ошибка при создании дампа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        /// <summary>
        /// Восстанавливает базу данных из выбранного SQL-файла.
        /// </summary>
        private void btnRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "SQL дамп (*.sql)|*.sql" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            if (MessageBox.Show("Восстановление перезапишет данные. Продолжить?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string mysqlPath = FindMySqlExecutable("mysql.exe");
                if (mysqlPath == null) { MessageBox.Show("Не найден mysql.exe"); return; }

                string arguments = $"--host={txtHost.Text} --user={txtUser.Text} --password=\"{txtPassword.Text}\" --default-character-set=utf8mb4 --binary-mode";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mysqlPath,
                    Arguments = arguments,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    StandardErrorEncoding = System.Text.Encoding.GetEncoding(866)
                };

                using (Process process = Process.Start(psi))
                {
                    string errorOutput = "";
                    process.ErrorDataReceived += (s, ev) => { if (ev.Data != null) errorOutput += ev.Data + "\n"; };
                    process.BeginErrorReadLine();

                    try
                    {
                        using (FileStream fileStream = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                        using (Stream stdin = process.StandardInput.BaseStream)
                        {
                            byte[] buffer = new byte[8192];
                            int bytesRead;
                            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                stdin.Write(buffer, 0, bytesRead);
                                stdin.Flush();
                            }
                            stdin.Close();
                        }
                    }
                    catch (IOException)
                    {
                        throw new Exception("Соединение с MySQL было прервано. Проверьте правильность введенного пароля или наличие базы.");
                    }

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        MessageBox.Show("База данных успешно восстановлена!\nЕсли программа не видит данные, перезапустите её.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        if (errorOutput.Contains("Using a password on the command line interface can be insecure"))
                            errorOutput = errorOutput.Replace("mysql: [Warning] Using a password on the command line interface can be insecure.", "").Trim();

                        MessageBox.Show($"Ошибка восстановления:\n{errorOutput}", "Ошибка MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось восстановить БД:\n" + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Закрывает форму и возвращает пользователя на форму авторизации.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
            //this.Close();
        }

        /// <summary>
        /// Сохраняет новые настройки подключения в файл конфигурации App.config.
        /// </summary>
        private void btnSaveDb_Click(object sender, EventArgs e)
        {
            try
            {
                string host = txtHost.Text.Trim();
                string dbName = txtDbName.Text.Trim();
                string user = txtUser.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(dbName))
                {
                    MessageBox.Show("Заполните хост и название базы данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder
                {
                    Server = host,
                    Database = dbName,
                    UserID = user,
                    Password = password
                };

                Properties.Settings.Default.MyDbConnectionString = builder.ConnectionString;
                Properties.Settings.Default.Save();

                MessageBox.Show("Настройки успешно сохранены! Теперь можно проверить подключение.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnConDb.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении настроек:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Проверяет доступность базы данных с текущими настройками.
        /// </summary>
        private void btnConDb_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Подключение к базе данных успешно установлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных:\n" + ex.Message, "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ищет исполняемый файл утилит MySQL в папке приложения или стандартных путях установки.
        /// </summary>
        private string FindMySqlExecutable(string exeName)
        {
            string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, exeName);
            if (File.Exists(localPath)) return localPath;

            string[] possiblePaths = {
                $@"C:\Program Files\MySQL\MySQL Server 8.0\bin\{exeName}",
                $@"C:\Program Files\MySQL\MySQL Server 8.4\bin\{exeName}",
                $@"C:\xampp\mysql\bin\{exeName}"
            };

            foreach (string path in possiblePaths)
                if (File.Exists(path)) return path;

            return exeName;
        }
    }
}