using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Electrical_Store
{
    public partial class OrderForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private string searchTerm = "";

        public OrderForm()
        {
            InitializeComponent();

            // 1. Настройка безопасности таблицы
            ConfigureDataGridViewSecurity(dataGridView1);
            this.dataGridView1.CellFormatting += new DataGridViewCellFormattingEventHandler(this.DataGridView1_CellFormatting);
            this.dataGridView1.DataBindingComplete += (s, e) => { ApplyRowColors(); };
            this.FormClosing += OrderForm_FormClosing;

            // Выделение строки при клике ПКМ
            this.dataGridView1.CellMouseDown += (s, e) => {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[e.RowIndex].Selected = true;
                }
            };

            // 2. Настройка ComboBox Количество записей
            if (cmbPageSize != null)
            {
                cmbPageSize.Items.Clear();
                cmbPageSize.Items.AddRange(new object[] { "10", "20", "50", "100" });
                cmbPageSize.SelectedIndex = 0;
                cmbPageSize.SelectedIndexChanged += (s, e) =>
                {
                    if (int.TryParse(cmbPageSize.Text, out int newSize))
                    {
                        pageSize = newSize;
                        currentPage = 1;
                        LoadOrders();
                    }
                };
            }

            // 3. Настройка ComboBox Фильтр (Русские значения)
            if (cmbFilter != null)
            {
                cmbFilter.Items.Clear();
                cmbFilter.Items.AddRange(new object[] { "Все заказы", "Новый", "В обработке", "Отправлен", "Доставлен", "Отменен" });
                cmbFilter.SelectedIndex = 0;
                cmbFilter.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadOrders(); };
            }

            // 4. Настройка ComboBox Сортировка
            if (cmbSort != null)
            {
                cmbSort.Items.Clear();
                cmbSort.Items.AddRange(new object[] { "Сначала новые", "Сначала старые", "Сумма (по убыв.)", "Сумма (по возр.)" });
                cmbSort.SelectedIndex = 0;
                cmbSort.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadOrders(); };
            }

            // 5. Разграничение прав доступа
            if (Session.CurrentUserRoleId == 4) // Продавец
            {
                if (btnExportCsv != null) btnExportCsv.Visible = false;
                if (btnImportCsv != null) btnImportCsv.Visible = false;
                
            }
            if (Session.CurrentUserRoleId == 2) // Товаровед
            {
                if (btnExportCsv != null) btnExportCsv.Visible = false;
                if (btnImportCsv != null) btnImportCsv.Visible = false;
                if (btnReportExcel != null) btnReportExcel.Visible = false;
                if (btnAdd != null) btnAdd.Visible = false;
                if (btnEdit != null) btnEdit.Visible = false;
                if (удалитьЗаказToolStripMenuItem != null) удалитьЗаказToolStripMenuItem.Visible = false;
            }
            if (Session.CurrentUserRoleId == 1) // Администратор
            {
                if (btnAdd != null) btnAdd.Visible = false;
                if (btnEdit != null) btnEdit.Visible = false;
                if (удалитьЗаказToolStripMenuItem != null) удалитьЗаказToolStripMenuItem.Visible = false;
            }

            // 6. Поиск и пагинация
            this.txtSearch.TextChanged += (s, e) => { searchTerm = txtSearch.Text.Trim(); currentPage = 1; LoadOrders(); };
            if (btnPrev != null) btnPrev.Click += (s, e) => { if (currentPage > 1) { currentPage--; LoadOrders(); } };
            if (btnNext != null) btnNext.Click += (s, e) => { if (currentPage < (int)Math.Ceiling((double)totalRecords / pageSize)) { currentPage++; LoadOrders(); } };

            // 7. Загрузка данных
            LoadOrders();
        }

        /// <summary>
        /// Блокирует редактирование и удаление строк в таблице.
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
                if (e.KeyCode == Keys.Delete) { e.Handled = true; e.SuppressKeyPress = true; }
            };
        }

        /// <summary>
        /// Загружает список заказов с учетом поиска, фильтра, сортировки и пагинации.
        /// </summary>
        private void LoadOrders()
        {
            try
            {
                string whereClause = "";

                // 1. Поиск
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    whereClause += $"AND (o.order_number LIKE '%{searchTerm}%' OR o.customer_name LIKE '%{searchTerm}%') ";
                }

                // 2. Фильтр по статусу (Перевод с русского на английский)
                if (cmbFilter != null && cmbFilter.SelectedIndex > 0)
                {
                    string engStatus = "";
                    switch (cmbFilter.Text)
                    {
                        case "Новый": engStatus = "new"; break;
                        case "В обработке": engStatus = "processing"; break;
                        case "Отправлен": engStatus = "shipped"; break;
                        case "Доставлен": engStatus = "delivered"; break;
                        case "Отменен": engStatus = "cancelled"; break;
                    }
                    if (!string.IsNullOrEmpty(engStatus))
                        whereClause += $"AND (o.status = '{engStatus}') ";
                }

                if (!string.IsNullOrEmpty(whereClause))
                    whereClause = "WHERE " + whereClause.Substring(4);

                // 3. Сортировка
                string orderBy = "ORDER BY o.created_at DESC"; // 0 - Сначала новые
                if (cmbSort != null)
                {
                    if (cmbSort.SelectedIndex == 1) orderBy = "ORDER BY o.created_at ASC";      // Сначала старые
                    if (cmbSort.SelectedIndex == 2) orderBy = "ORDER BY o.total_amount DESC";  // Сумма (убыв)
                    if (cmbSort.SelectedIndex == 3) orderBy = "ORDER BY o.total_amount ASC";   // Сумма (возр)
                }

                // 4. Подсчет записей
                string countQuery = $"SELECT COUNT(*) FROM orders o {whereClause}";
                DataTable dtCount = DbHelper.ExecuteQuery(countQuery);
                totalRecords = (dtCount != null && dtCount.Rows.Count > 0) ? Convert.ToInt32(dtCount.Rows[0][0]) : 0;

                // 5. Загрузка данных
                int offset = (currentPage - 1) * pageSize;
                string query = $@"SELECT o.id, o.order_number, o.customer_name, o.customer_phone, 
                                         o.status, o.total_amount, u.full_name as seller_name 
                                  FROM orders o 
                                  LEFT JOIN users u ON o.seller_id = u.id 
                                  {whereClause}
                                  {orderBy}
                                  LIMIT {pageSize} OFFSET {offset}";

                dataGridView1.DataSource = DbHelper.ExecuteQuery(query);

                // 6. Русские заголовки
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["order_number"] != null) dataGridView1.Columns["order_number"].HeaderText = "Номер заказа";
                if (dataGridView1.Columns["customer_name"] != null) dataGridView1.Columns["customer_name"].HeaderText = "Клиент";
                if (dataGridView1.Columns["customer_phone"] != null) dataGridView1.Columns["customer_phone"].HeaderText = "Телефон";
                if (dataGridView1.Columns["status"] != null) dataGridView1.Columns["status"].HeaderText = "Статус";
                if (dataGridView1.Columns["total_amount"] != null) dataGridView1.Columns["total_amount"].HeaderText = "Сумма";
                if (dataGridView1.Columns["seller_name"] != null) dataGridView1.Columns["seller_name"].HeaderText = "Продавец";

                // 7. Пагинация
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages == 0) totalPages = 1;

                if (label1 != null) label1.Text = $"Всего записей: {totalRecords} | Стр. {currentPage} из {totalPages}";
                if (btnPrev != null) btnPrev.Enabled = currentPage > 1;
                if (btnNext != null) btnNext.Enabled = currentPage < totalPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Применяет цветовое выделение строк в зависимости от статуса заказа.
        /// </summary>
        private void ApplyRowColors()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["status"].Value == null) continue;
                string status = row.Cells["status"].Value.ToString(); // Читаем английский оригинал

                if (status == "new" || status == "processing") row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "shipped") row.DefaultCellStyle.BackColor = Color.Khaki;
                else if (status == "cancelled") row.DefaultCellStyle.BackColor = Color.LightCoral;
                else row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Маскирует персональные данные и переводит статусы на русский для отображения.
        /// </summary>
        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.Value == null || dataGridView1.Columns.Count == 0) return;

            // Маскировка
            if (dataGridView1.Columns["customer_name"] != null && e.ColumnIndex == dataGridView1.Columns["customer_name"].Index)
                e.Value = Utils.MaskName(e.Value.ToString());
            if (dataGridView1.Columns["customer_phone"] != null && e.ColumnIndex == dataGridView1.Columns["customer_phone"].Index)
                e.Value = Utils.MaskPhone(e.Value.ToString());

            // Перевод статусов для отображения
            if (dataGridView1.Columns["status"] != null && e.ColumnIndex == dataGridView1.Columns["status"].Index)
            {
                string engStatus = e.Value.ToString();
                switch (engStatus)
                {
                    case "new": e.Value = "Новый"; break;
                    case "processing": e.Value = "В обработке"; break;
                    case "shipped": e.Value = "Отправлен"; break;
                    case "delivered": e.Value = "Доставлен"; break;
                    case "cancelled": e.Value = "Отменен"; break;
                }
            }
        }

        /// <summary>
        /// Корректный возврат в меню при закрытии.
        /// </summary>
        private void OrderForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) NavigateBackToMenu();
        }

        private void NavigateBackToMenu()
        {
            if (Session.CurrentUserRoleId == 1 || Session.CurrentUserRoleId == 5) new AdminForm().Show();
            else if (Session.CurrentUserRoleId == 2) new MechendaizerForm().Show();
            else new BuyerForm().Show();
            this.Hide();
        }

        // --- КНОПКИ ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (new CreateForm("Order").ShowDialog() == DialogResult.OK) { currentPage = 1; LoadOrders(); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string status = dataGridView1.SelectedRows[0].Cells["status"].Value.ToString();
                if (status == "delivered" || status == "cancelled")
                {
                    MessageBox.Show("Завершенный или отмененный заказ нельзя редактировать!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                if (new InsertForm("Order", id).ShowDialog() == DialogResult.OK) LoadOrders();
            }
        }

        private void btnExit_Click(object sender, EventArgs e) { NavigateBackToMenu(); }

        private void cmDeleteOrder_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUserRoleId != 1) return; // Только Админ

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                string orderNum = dataGridView1.SelectedRows[0].Cells["order_number"].Value.ToString();
                string status = dataGridView1.SelectedRows[0].Cells["status"].Value.ToString();

                if (status == "delivered" || status == "cancelled")
                {
                    MessageBox.Show("Завершенный или отмененный заказ нельзя удалить!", "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Вы точно хотите удалить заказ №{orderNum}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try { DbHelper.ExecuteNonQuery($"DELETE FROM orders WHERE id = {id}"); LoadOrders(); }
                    catch (Exception ex) { MessageBox.Show("Ошибка при удалении: " + ex.Message); }
                }
            }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Session.CurrentUserRoleId != 1) return; // Только Админ
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["id"].Value != null)
            {
                int orderId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                new OrderDetailsForm(orderId).ShowDialog();
            }
        }

        // --- ОТЧЕТЫ И ЭКСПОРТ ---

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"Orders_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        for (int i = 0; i < dataGridView1.Columns.Count; i++) sw.Write(dataGridView1.Columns[i].HeaderText + (i == dataGridView1.Columns.Count - 1 ? "" : ";"));
                        sw.WriteLine();
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            for (int i = 0; i < dataGridView1.Columns.Count; i++) sw.Write((row.Cells[i].Value?.ToString() ?? "") + (i == dataGridView1.Columns.Count - 1 ? "" : ";"));
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show($"Файл успешно сохранен:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Ошибка экспорта: " + ex.Message); }
            }
        }

        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, System.Text.Encoding.UTF8);
                    int successCount = 0; int errorCount = 0;

                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;
                        string[] parts = lines[i].Split(';');
                        if (parts.Length >= 6)
                        {
                            try
                            {
                                string orderNum = parts[1].Trim().Replace("'", "''");
                                string client = parts[2].Trim().Replace("'", "''");
                                string phone = parts[3].Trim().Replace("'", "''");
                                string status = parts[4].Trim().Replace("'", "''");
                                string totalStr = parts[5].Trim().Replace(',', '.');
                                decimal.TryParse(totalStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal total);

                                string[] validStatuses = { "new", "processing", "shipped", "delivered", "cancelled" };
                                if (Array.IndexOf(validStatuses, status) == -1) status = "new";

                                string query = $@"INSERT IGNORE INTO orders (order_number, customer_name, customer_phone, status, total_amount, seller_id) 
                                                  VALUES ('{orderNum}', '{client}', '{phone}', '{status}', {total.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 1)";
                                int rowsAffected = DbHelper.ExecuteNonQuery(query);
                                if (rowsAffected > 0) successCount++; else errorCount++;
                            }
                            catch { errorCount++; }
                        }
                        else errorCount++;
                    }
                    MessageBox.Show($"Импорт завершен!\nДобавлено: {successCount}\nПропущено: {errorCount}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void btnReportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"Report_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                DataTable dt = DbHelper.ExecuteQuery("SELECT order_number, customer_name, status, total_amount FROM orders");
                if (dt.Rows.Count == 0) return;
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Отчет");
                    for (int i = 0; i < dt.Columns.Count; i++) worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                    for (int r = 0; r < dt.Rows.Count; r++)
                        for (int c = 0; c < dt.Columns.Count; c++)
                            worksheet.Cell(r + 2, c + 1).Value = dt.Rows[r][c].ToString();
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(sfd.FileName);
                }
                MessageBox.Show($"Отчет сохранен:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}