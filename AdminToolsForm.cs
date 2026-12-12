using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class AdminToolsForm : Form
    {
        public AdminToolsForm()
        {
            InitializeComponent();

            // Привязки кнопок
            //this.btnBackup.Click += new EventHandler(this.btnBackup_Click);
            //this.btnRestore.Click += new EventHandler(this.btnRestore_Click);
            //this.btnExit.Click += (s, e) => { new AdminForm().Show(); this.Close(); };
            txtHost.Text = "localhost";
            txtDbName.Text = "electrical store";
            txtUser.Text = "root";
            txtPassword.Text = "root"; 
            txtPassword.PasswordChar = '*';
        }

        /// <summary>
        /// Создает резервную копию базы данных с указанными параметрами подключения.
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
        /// Восстанавливает базу данных из выбранного SQL-файла с указанными параметрами.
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
                    StandardErrorEncoding = System.Text.Encoding.GetEncoding(866) // Для русских ошибок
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            AdminForm admin = new AdminForm();
            admin.Show();
            this.Close();
        }

        /// <summary>
        /// Сохраняет новые настройки в App.config и активирует кнопку проверки.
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

                string newConnectionString = $"server={host};user={user};database={dbName};password={password};";

                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                config.ConnectionStrings.ConnectionStrings["MyDbConnection"].ConnectionString = newConnectionString;
                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("connectionStrings");

                MessageBox.Show("Настройки успешно сохранены! Теперь можно проверить подключение.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnConDb.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении настроек:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Проверяет доступность базы данных с новыми параметрами.
        /// </summary>
        private void btnConDb_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open(); // Пытаемся открыть соединение
                    MessageBox.Show("Подключение к базе данных успешно установлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных:\n" + ex.Message, "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Универсальный поиск утилит (сначала в папке программы, потом в стандартных местах).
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