using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Electrical_Store
{
    public partial class StockForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private string searchTerm = "";

        public StockForm()
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dataGridView1);
            this.FormClosing += StockForm_FormClosing;

            cmbSort.Items.Clear();
            cmbSort.Items.AddRange(new object[] { "По названию (А-Я)", "По количеству (убыв.)", "По количеству (возр.)" });
            cmbSort.SelectedIndex = 0;
            this.cmbSort.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadStock(); };

            if (Session.CurrentUserRoleId != 2 && Session.CurrentUserRoleId != 4)
            {
                if (btnExportCsv != null) btnExportCsv.Visible = false;
                if (btnImportCsv != null) btnImportCsv.Visible = false;
            }

            if (btnImportCsv != null && Session.CurrentUserRoleId != 1)
            {
                btnImportCsv.Visible = false;
            }

            this.txtSearch.TextChanged += (s, e) =>
            {
                searchTerm = txtSearch.Text.Trim();
                currentPage = 1;
                LoadStock();
            };

            if (buttonPrev != null) buttonPrev.Click += (s, e) => { if (currentPage > 1) { currentPage--; LoadStock(); } };
            if (buttonNext != null) buttonNext.Click += (s, e) => { if (currentPage < (int)Math.Ceiling((double)totalRecords / pageSize)) { currentPage++; LoadStock(); } };

            //try { this.btnExportCsv.Click += new EventHandler(this.btnExportCsv_Click); } catch { }
            //try { this.btnImportCsv.Click += new EventHandler(this.btnImportCsv_Click); } catch { }
            //try { this.btnReportExcel.Click += new EventHandler(this.btnReportExcel_Click); } catch { }

            LoadStock();
        }
        /// <summary>
        /// Блокирует ввод цифр в строку поиска.
        /// </summary>
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if ((e.KeyChar >= 'a' && e.KeyChar <= 'z') ||
                (e.KeyChar >= 'A' && e.KeyChar <= 'Z'))
            {
                e.Handled = true;
                return;
            }

            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё' || e.KeyChar == ' ' || e.KeyChar == '-'))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Полностью блокирует прямое взаимодействие пользователя с таблицей.
        /// </summary>
        private void ConfigureDataGridViewSecurity(DataGridView dgv)
        {
            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;

            dgv.AllowUserToDeleteRows = false;

            dgv.AllowUserToOrderColumns = false;

            dgv.AllowUserToResizeColumns = false;

            dgv.AllowUserToResizeRows = false;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            dgv.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Delete)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
        }

        /// <summary>
        /// Обеспечивает корректный возврат в меню при закрытии формы через крестик.
        /// </summary>
        private void StockForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                NavigateBackToMenu();
            }
        }

        /// <summary>
        /// Выполняет навигацию назад в главное меню в зависимости от роли пользователя.
        /// </summary>
        private void NavigateBackToMenu()
        {
            if (Session.CurrentUserRoleId == 1 || Session.CurrentUserRoleId == 5) new AdminForm().Show();
            else if (Session.CurrentUserRoleId == 2) new MechendaizerForm().Show();
            else new BuyerForm().Show();
            this.Hide();
        }

        /// <summary>
        /// Загружает данные об остатках на складе с учетом поиска и пагинации.
        /// </summary>
        private void LoadStock()
        {
            try
            {
                string whereClause = string.IsNullOrEmpty(searchTerm) ? "" : $"WHERE p.name LIKE '%{searchTerm}%' OR s.location LIKE '%{searchTerm}%'";

                string orderBy = "ORDER BY p.name ASC"; 
                try
                {
                    if(cmbSort.SelectedIndex == 1) orderBy = "ORDER BY s.quantity DESC";
                    else if (cmbSort.SelectedIndex == 2) orderBy = "ORDER BY s.quantity ASC";
                }
                catch { }

                DataTable dtCount = DbHelper.ExecuteQuery($"SELECT COUNT(*) FROM stock s JOIN products p ON s.product_id = p.id {whereClause}");
                totalRecords = Convert.ToInt32(dtCount.Rows[0][0]);

                int offset = (currentPage - 1) * pageSize;
                string query = $@"SELECT s.id, p.name as product_name, s.quantity, 
                         s.reserved_quantity, s.min_stock_level, s.location 
                  FROM stock s 
                  JOIN products p ON s.product_id = p.id 
                  {whereClause}
                  {orderBy} 
                  LIMIT {pageSize} OFFSET {offset}";

                dataGridView1.DataSource = DbHelper.ExecuteQuery(query);

                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["product_name"] != null) dataGridView1.Columns["product_name"].HeaderText = "Товар";
                if (dataGridView1.Columns["quantity"] != null) dataGridView1.Columns["quantity"].HeaderText = "Количество";
                if (dataGridView1.Columns["reserved_quantity"] != null) dataGridView1.Columns["reserved_quantity"].HeaderText = "В резерве";
                if (dataGridView1.Columns["min_stock_level"] != null) dataGridView1.Columns["min_stock_level"].HeaderText = "Мин. остаток";
                if (dataGridView1.Columns["location"] != null) dataGridView1.Columns["location"].HeaderText = "Место (ячейка)";

                if (label1 != null) label1.Text = $"Общее количество записей: {totalRecords}";
                if (label2 != null) label2.Text = $"{currentPage} / {Math.Max(1, (int)Math.Ceiling((double)totalRecords / pageSize))}";
                if (cmbSort != null)
                {
                    if (cmbSort.SelectedIndex == 1) orderBy = "ORDER BY p.name DESC";
                    if (cmbSort.SelectedIndex == 2) orderBy = "ORDER BY s.quantity DESC";
                    if (cmbSort.SelectedIndex == 3) orderBy = "ORDER BY s.quantity ASC";
                }
                //string query = $@"SELECT ... {whereClause} {orderBy} LIMIT {pageSize} OFFSET {offset}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных склада: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Возвращает пользователя в меню при нажатии кнопки "Выход".
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            NavigateBackToMenu();
        }

        /// <summary>
        /// Экспортирует текущий список склада в CSV-файл и сообщает путь сохранения.
        /// </summary>
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"Stock_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            sw.Write(dataGridView1.Columns[i].HeaderText + (i == dataGridView1.Columns.Count - 1 ? "" : ";"));
                        sw.WriteLine();

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                                sw.Write((row.Cells[i].Value?.ToString() ?? "") + (i == dataGridView1.Columns.Count - 1 ? "" : ";"));
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show($"Файл успешно сохранен:\n{sfd.FileName}", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Импортирует данные на склад из CSV-файла (доступно только Администратору).
        /// </summary>
        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, System.Text.Encoding.UTF8);
                    int successCount = 0;
                    int errorCount = 0;

                    // Пропускаем первую строку (заголовки)
                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;

                        string[] parts = lines[i].Split(';');

                        // В вашем файле 6 колонок
                        if (parts.Length >= 6)
                        {
                            // Пытаемся считать числа. 
                            // parts[0] - ID товара (6, 4, 2)
                            // parts[2] - Количество
                            // parts[3] - В резерве
                            // parts[4] - Мин. остаток
                            if (int.TryParse(parts[0].Trim(), out int productId) &&
                                int.TryParse(parts[2].Trim(), out int qty) &&
                                int.TryParse(parts[3].Trim(), out int reserved) &&
                                int.TryParse(parts[4].Trim(), out int minStock))
                            {
                                // parts[5] - Место (строка). Очищаем от кавычек.
                                string location = parts[5].Trim().Replace("'", "''");

                                try
                                {
                                    // Проверяем, существует ли вообще такой товар в БД (защита от ошибки Foreign Key)
                                    DataTable checkProd = DbHelper.ExecuteQuery($"SELECT id FROM products WHERE id = {productId}");

                                    if (checkProd.Rows.Count > 0)
                                    {
                                        string query = $@"INSERT INTO stock (product_id, quantity, reserved_quantity, min_stock_level, location) 
                                                  VALUES ({productId}, {qty}, {reserved}, {minStock}, '{location}')";

                                        DbHelper.ExecuteNonQuery(query);
                                        successCount++;
                                    }
                                    else
                                    {
                                        errorCount++; // Товара с таким ID нет в базе
                                    }
                                }
                                catch
                                {
                                    errorCount++; // Ошибка SQL (например, дубликат)
                                }
                            }
                            else
                            {
                                errorCount++; // Не удалось распознать числа
                            }
                        }
                        else
                        {
                            errorCount++; // Строка короче 6 колонок
                        }
                    }

                    MessageBox.Show($"Импорт завершен!\nУспешно добавлено: {successCount}\nПропущено (ошибки формата): {errorCount}",
                                    "Результат импорта", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadStock(); // Обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Критическая ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Формирует отчет в Excel, сохраняет его и сообщает путь без автоматического открытия программы.
        /// </summary>
        private void btnReportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Отчет_Склад_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string whereClause = string.IsNullOrEmpty(searchTerm)
                    ? " "
                    : $"WHERE p.name LIKE '%{searchTerm}%' OR s.location LIKE '%{searchTerm}%'";

                string query = $@"SELECT p.name AS 'Товар', 
                                 p.sku AS 'Артикул', 
                                 s.quantity AS 'Количество', 
                                 s.reserved_quantity AS 'В резерве', 
                                 s.min_stock_level AS 'Мин. остаток', 
                                 s.location AS 'Место (ячейка)'
                          FROM stock s 
                          JOIN products p ON s.product_id = p.id 
                          {whereClause}
                          ORDER BY p.name ASC";

                DataTable dt = DbHelper.ExecuteQuery(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для отчета.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Склад");

                    for (int i = 0; i < dt.Columns.Count; i++)
                        worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;

                    for (int r = 0; r < dt.Rows.Count; r++)
                        for (int c = 0; c < dt.Columns.Count; c++)
                            worksheet.Cell(r + 2, c + 1).Value = dt.Rows[r][c].ToString();

                    worksheet.Columns().AdjustToContents();

                    workbook.SaveAs(sfd.FileName);
                }

                MessageBox.Show($"Отчет успешно сохранен по пути:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчета Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["id"].Value != null)
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                if (MessageBox.Show("Удалить запись со склада?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try { DbHelper.ExecuteNonQuery($"DELETE FROM stock WHERE id = {id}"); LoadStock(); }
                    catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
                }
            }
        }
    }
}