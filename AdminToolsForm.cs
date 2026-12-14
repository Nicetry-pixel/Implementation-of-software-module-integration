using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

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
            string currentDbName = txtDbName.Text.Trim();
            string newDbName = Interaction.InputBox(
                "Введите имя базы данных, под которым нужно СОХРАНИТЬ дамп.\n(Если хотите оставить текущее имя, нажмите ОК)",
                "Создание дампа",
                currentDbName);

            if (string.IsNullOrWhiteSpace(newDbName)) return;

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "SQL дамп (*.sql)|*.sql",
                FileName = "backup_" + newDbName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string mysqldumpPath = FindMySqlExecutable("mysqldump.exe");
                if (mysqldumpPath == null) { MessageBox.Show("Не найден mysqldump.exe"); return; }

                string host = txtHost.Text.Trim();
                string user = txtUser.Text.Trim();
                string password = txtPassword.Text.Trim();

                string arguments = $"--host={host} --user={user} --password=\"{password}\" --databases \"{currentDbName}\" " +
                    $"--add-drop-database --single-transaction --skip-lock-tables --routines --triggers --default-character-set=utf8mb4 " +
                    $"--result-file=\"{sfd.FileName}\"";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mysqldumpPath,
                    Arguments = arguments,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    UseShellExecute = false
                };

                using (Process process = Process.Start(psi))
                {
                    string errorOutput = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        if (errorOutput.Contains("Using a password on the command line interface can be insecure"))
                            errorOutput = errorOutput.Replace("mysqldump: [Warning] Using a password on the command line interface can be insecure.", "").Trim();

                        MessageBox.Show($"Ошибка при создании дампа:\n{errorOutput}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (currentDbName != newDbName)
                {
                    string sqlContent = File.ReadAllText(sfd.FileName, Encoding.UTF8);

                    sqlContent = Regex.Replace(sqlContent, $@"`{currentDbName}`", $"`{newDbName}`");

                    sqlContent = Regex.Replace(sqlContent, $@"\b{currentDbName}\b", newDbName);

                    File.WriteAllText(sfd.FileName, sqlContent, Encoding.UTF8);
                }

                MessageBox.Show($"Резервная копия успешно создана под именем '{newDbName}':\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Восстанавливает базу данных из выбранного SQL-файла.
        /// </summary>
        private void btnRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "SQL дамп (*.sql)|*.sql", Title = "Выберите файл дампа" };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            // 1. Запрашиваем имя новой базы данных (ДОБАВЛЕНО)
            string currentDbName = txtDbName.Text.Trim();
            string newDbName = Interaction.InputBox(
                "Введите имя базы данных, в которую нужно восстановить данные.\n(Если хотите оставить текущее, нажмите ОК)",
                "Восстановление базы",
                currentDbName);

            if (string.IsNullOrWhiteSpace(newDbName)) return;

            if (MessageBox.Show($"База данных '{newDbName}' будет перезаписана. Продолжить?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                string mysqlPath = FindMySqlExecutable("mysql.exe");
                if (string.IsNullOrEmpty(mysqlPath)) return;

                string host = txtHost.Text.Trim();
                string user = txtUser.Text.Trim();
                string password = txtPassword.Text.Trim();

                string sqlContent = File.ReadAllText(ofd.FileName, Encoding.UTF8);

                string originalDbName = currentDbName; 
                Match match = Regex.Match(sqlContent, @"CREATE DATABASE\s+IF NOT EXISTS\s+`?(\w+)`?");
                if (match.Success)
                {
                    originalDbName = match.Groups[1].Value;
                }

                sqlContent = Regex.Replace(sqlContent, $@"`{originalDbName}`", $"`{newDbName}`");
                sqlContent = Regex.Replace(sqlContent, $@"\b{originalDbName}\b", newDbName);

                string tempFile = Path.GetTempFileName();
                File.WriteAllText(tempFile, sqlContent, Encoding.UTF8);

                string arguments = $"--host={host} --user={user} --password=\"{password}\" --default-character-set=utf8mb4 --binary-mode";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = mysqlPath,
                    Arguments = arguments,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    StandardErrorEncoding = Encoding.GetEncoding(866)
                };

                using (Process process = Process.Start(psi))
                {
                    using (FileStream fileStream = new FileStream(tempFile, FileMode.Open, FileAccess.Read))
                    using (Stream stdin = process.StandardInput.BaseStream)
                    {
                        byte[] buffer = new byte[8192];
                        int bytesRead;
                        while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            stdin.Write(buffer, 0, bytesRead);
                        }
                        stdin.Close();
                    }

                    string errorOutput = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        MessageBox.Show($"База данных '{newDbName}' успешно восстановлена!\nНе забудьте сохранить настройки подключения на новую базу.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        if (errorOutput.Contains("Using a password on the command line interface can be insecure"))
                            errorOutput = errorOutput.Replace("mysql: [Warning] Using a password on the command line interface can be insecure.", "").Trim();

                        MessageBox.Show($"Ошибка восстановления:\n{errorOutput}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                File.Delete(tempFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка восстановления: " + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Закрывает форму и возвращает пользователя на форму авторизации.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUserRoleId == 0)
            {
                new LoginForm().Show();
            }
            else
            {
                new AdminForm().Show();
            }
            this.Close();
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