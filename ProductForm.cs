using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Electrical_Store
{
    public partial class ProductForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private string searchTerm = "";
        private bool _canEdit;
        private int _selectedProductId = -1;
        private Panel _selectedCard = null;

        public ProductForm(bool canEdit = true)
        {
            InitializeComponent();
            _canEdit = canEdit;

            this.txtSearch.TextChanged += (s, e) => { searchTerm = txtSearch.Text.Trim(); currentPage = 1; LoadProducts(); };
            this.cmbSort.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadProducts(); };
            if (cmbCategoryFilter != null) cmbCategoryFilter.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadProducts(); };

            cmbSort.Items.Clear();
            cmbSort.Items.AddRange(new object[] { "По названию (А-Я)", "По названию (Я-А)", "Цена (по убыв.)", "Цена (по возр.)" });
            cmbSort.SelectedIndex = 0;

            try
            {
                DataTable dtCat = DbHelper.ExecuteQuery("SELECT id, name FROM categories");

                DataRow row = dtCat.NewRow();
                row["id"] = 0;
                row["name"] = "Все товары";

                dtCat.Rows.InsertAt(row, 0);

                cmbCategoryFilter.DataSource = dtCat;
                cmbCategoryFilter.DisplayMember = "name";
                cmbCategoryFilter.ValueMember = "id";
                cmbCategoryFilter.SelectedIndex = 0;

                cmbCategoryFilter.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadProducts(); };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фильтра: " + ex.Message);
            }

            this.FormClosing += ProductForm_FormClosing;

            if (!_canEdit)
            {
                if (button1 != null) button1.Visible = false; 
                if (button2 != null) button2.Visible = false; 
            }

            if (Session.CurrentUserRoleId == 1) 
            {
                if (button5 != null) button5.Visible = false;
                if (button1 != null) button1.Visible = false;
                if (button2 != null) button2.Visible = false;
            }
            else if (Session.CurrentUserRoleId == 4) 
            {
                if (btnExportCsv != null) btnExportCsv.Visible = false;
                if (btnImportCsv != null) btnImportCsv.Visible = false;
            }
            if (Session.CurrentUserRoleId == 2) 
            {
                if (btnExportCsv != null) btnExportCsv.Visible = false; 
                if (btnImportCsv != null) btnImportCsv.Visible = false;
                if (btnReportExcel != null) btnReportExcel.Visible = false;
                if (button5 != null) button5.Visible = false;
            }

            this.txtSearch.TextChanged += (s, e) => { searchTerm = txtSearch.Text.Trim(); currentPage = 1; LoadProducts(); };
            if (this.cmbSort != null) this.cmbSort.SelectedIndexChanged += (s, e) => { currentPage = 1; LoadProducts(); };

            if (buttonPrev != null) buttonPrev.Click += (s, e) => { if (currentPage < (int)Math.Ceiling((double)totalRecords / pageSize)) { currentPage++; LoadProducts(); } };
            if (buttonNext != null) buttonNext.Click += (s, e) => { if (currentPage > 1) { currentPage--; LoadProducts(); } };

            LoadProducts();
        }

        /// <summary>
        /// Обеспечивает корректный возврат в меню при закрытии формы через крестик.
        /// </summary>
        private void ProductForm_FormClosing(object sender, FormClosingEventArgs e)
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
            if (Session.CurrentUserRoleId == 1) new AdminForm().Show();
            else if (Session.CurrentUserRoleId == 2) new MechendaizerForm().Show();
            else new BuyerForm().Show();
            this.Hide();
        }

        /// <summary>
        /// Загружает данные о товарах с учетом поиска, фильтрации и пагинации, а затем отрисовывает карточки.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                string whereClause = "";

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    whereClause += $"AND (p.name LIKE '%{searchTerm}%' OR p.sku LIKE '%{searchTerm}%') ";
                }

                if (cmbCategoryFilter != null && cmbCategoryFilter.SelectedItem != null && cmbCategoryFilter.SelectedIndex > 0)
                {
                    whereClause += $"AND (p.category_id = {cmbCategoryFilter.SelectedValue}) ";
                }

                if (!string.IsNullOrEmpty(whereClause))
                {
                    whereClause = "WHERE " + whereClause.Substring(4);
                }

                string orderBy = "ORDER BY p.name ASC";
                if (cmbSort != null)
                {
                    if (cmbSort.SelectedIndex == 1) orderBy = "ORDER BY p.name DESC";
                    else if (cmbSort.SelectedIndex == 2) orderBy = "ORDER BY p.retail_price DESC";
                    else if (cmbSort.SelectedIndex == 3) orderBy = "ORDER BY p.retail_price ASC";
                }

                DataTable dtCount = DbHelper.ExecuteQuery($"SELECT COUNT(*) FROM products p {whereClause}");
                totalRecords = Convert.ToInt32(dtCount.Rows[0][0]);

                int offset = (currentPage - 1) * pageSize;
                string query = $@"SELECT p.id, p.sku, p.name, c.name as category, p.brand, p.retail_price, p.warranty_months, p.image_path 
                          FROM products p 
                          LEFT JOIN categories c ON p.category_id = c.id 
                          {whereClause} 
                          {orderBy} 
                          LIMIT {pageSize} OFFSET {offset}";

                DataTable dt = DbHelper.ExecuteQuery(query);

                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.SuspendLayout();

                foreach (DataRow row in dt.Rows)
                {
                    CreateProductCard(
                        Convert.ToInt32(row["id"]),
                        row["sku"].ToString(),
                        row["name"].ToString(),
                        row["category"]?.ToString() ?? "Без категории",
                        row["brand"]?.ToString() ?? "Без бренда",
                        Convert.ToDecimal(row["retail_price"]),
                        Convert.ToInt32(row["warranty_months"]),
                        row["image_path"] != DBNull.Value ? (byte[])row["image_path"] : null
                    );
                }

                flowLayoutPanel1.ResumeLayout();

                if (label1 != null)
                    label1.Text = $"Всего записей: {totalRecords} | Стр. {currentPage} из {Math.Max(1, (int)Math.Ceiling((double)totalRecords / pageSize))}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Создает визуальную карточку товара с картинкой, ценами и контекстным меню (ПКМ).
        /// </summary>
        private void CreateProductCard(int id, string sku, string name, string category, string brand, decimal price, int warranty, byte[] imageBytes)
        {
            // 1. Создаем саму карточку (Панель)
            Panel card = new Panel
            {
                Size = new Size(220, 350),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = id
            };

            // 2. Создаем PictureBox для фото
            PictureBox pic = new PictureBox
            {
                Size = new Size(200, 150),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            // Проверяем, есть ли байты картинки, иначе ставим заглушку
            if (imageBytes != null && imageBytes.Length > 0)
            {
                using (var ms = new MemoryStream(imageBytes))
                {
                    pic.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pic.Image = Properties.Resources.path; // Заглушка "Скоро здесь будет фото"
            }
            card.Controls.Add(pic);

            // 3. Цена (Красная, крупная)
            Label lblPrice = new Label
            {
                Text = $"{price:N0} ₽",
                Font = new Font("Verdana", 14F, FontStyle.Bold),
                ForeColor = Color.Red,
                Location = new Point(10, 170),
                AutoSize = true
            };
            card.Controls.Add(lblPrice);

            // 4. Название товара
            Label lblName = new Label
            {
                Text = name,
                Font = new Font("Verdana", 9F, FontStyle.Regular),
                Location = new Point(10, 205),
                Size = new Size(200, 40)
            };
            card.Controls.Add(lblName);

            // 5. Бренд и Гарантия
            Label lblInfo = new Label
            {
                Text = $"{brand} | Гарантия: {warranty} мес.",
                Font = new Font("Verdana", 8F),
                ForeColor = Color.Gray,
                Location = new Point(10, 250),
                AutoSize = true
            };
            card.Controls.Add(lblInfo);

            // 6. Контекстное меню (ПКМ) - ДОСТУПНО ТОЛЬКО ДЛЯ ТОВАРОВЕДА (_canEdit)
            if (_canEdit)
            {
                ContextMenuStrip menu = new ContextMenuStrip();

                // Пункт "Изменить"
                ToolStripMenuItem itemEdit = new ToolStripMenuItem("Изменить товар");
                itemEdit.Click += (s, e) => {
                    if (new InsertForm("Product", id).ShowDialog() == DialogResult.OK)
                        LoadProducts();
                };
                menu.Items.Add(itemEdit);

                // Пункт "Удалить"
                ToolStripMenuItem itemDelete = new ToolStripMenuItem("Удалить товар");
                itemDelete.Click += (s, e) => {
                    DeleteProduct(id, name);
                };
                menu.Items.Add(itemDelete);

                // Привязываем меню ко всей карточке и ее элементам
                card.ContextMenuStrip = menu;
                pic.ContextMenuStrip = menu;
                lblPrice.ContextMenuStrip = menu;
                lblName.ContextMenuStrip = menu;
                lblInfo.ContextMenuStrip = menu;
            }

            // 7. Логика выделения карточки (для работы кнопки "Изменить" на самой форме)
            EventHandler cardClick = (s, e) => {
                // Снимаем выделение со старой карточки
                if (_selectedCard != null) _selectedCard.BackColor = Color.White;

                // Подсвечиваем текущую
                _selectedCard = card;
                _selectedCard.BackColor = Color.LightBlue;

                // Сохраняем ID выбранного товара
                _selectedProductId = id;
            };

            // Привязываем событие клика ко всем элементам внутри карточки
            card.Click += cardClick;
            pic.Click += cardClick;
            lblName.Click += cardClick;
            lblPrice.Click += cardClick;
            lblInfo.Click += cardClick;

            // 8. Двойной клик для быстрого перехода в редактирование (если есть права)
            if (_canEdit)
            {
                card.DoubleClick += (s, e) => {
                    if (new InsertForm("Product", id).ShowDialog() == DialogResult.OK)
                        LoadProducts();
                };
            }

            // 9. Добавляем готовую карточку на форму
            flowLayoutPanel1.Controls.Add(card);
        }

        /// <summary>
        /// Обрабатывает удаление товара с проверкой связей в базе данных (наличие в заказах или на складе).
        /// </summary>
        private void DeleteProduct(int id, string productName)
        {
            if (MessageBox.Show($"Вы уверены, что хотите удалить товар:\n{productName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DbHelper.ExecuteNonQuery($"DELETE FROM products WHERE id = {id}");
                    MessageBox.Show("Товар успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("foreign key") || ex.Message.Contains("Cannot delete"))
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах или на складе.", "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    else
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (new CreateForm("Product").ShowDialog() == DialogResult.OK) 
            { 
              currentPage = 1; 
              LoadProducts(); 
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (_selectedProductId != -1)
            {
                if (new InsertForm("Product", _selectedProductId).ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
            else MessageBox.Show("Пожалуйста, выберите карточку товара (кликните по ней).", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            NavigateBackToMenu();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            new BukketForm().ShowDialog();
        }

        /// <summary>
        /// Экспортирует данные о товарах в файл CSV и сообщает путь к нему.
        /// </summary>
        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"Products_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string query = "SELECT sku AS 'Артикул', name AS 'Название', brand AS 'Бренд', retail_price AS 'Цена' FROM products";
                    DataTable dt = DbHelper.ExecuteQuery(query);

                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                            sw.Write(dt.Columns[i].ColumnName + (i == dt.Columns.Count - 1 ? "" : ";"));
                        sw.WriteLine();

                        foreach (DataRow row in dt.Rows)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                                sw.Write(row[i].ToString() + (i == dt.Columns.Count - 1 ? "" : ";"));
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
        /// Импортирует данные о товарах из файла CSV.
        /// </summary>
        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);
                    int success = 0;

                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] p = lines[i].Split(';');
                        if (p.Length >= 4)
                        {
                            string query = $@"INSERT IGNORE INTO products (sku, name, brand, retail_price, category_id, purchase_price) 
                                              VALUES ('{p[0]}', '{p[1]}', '{p[2]}', {p[3].Replace(',', '.')}, 1, 0)";
                            DbHelper.ExecuteNonQuery(query);
                            success++;
                        }
                    }
                    MessageBox.Show($"Успешно импортировано {success} товаров.", "Импорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка импорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Формирует отчет в Excel, сохраняет его и сообщает путь без запуска программы.
        /// </summary>
        private void btnReportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"Report_Products_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = DbHelper.ExecuteQuery("SELECT sku, name, brand, retail_price FROM products");
                if (dt.Rows.Count == 0) { MessageBox.Show("Нет данных для отчета."); return; }

                dynamic excelApp = Activator.CreateInstance(Type.GetTypeFromProgID("Excel.Application"));
                excelApp.Visible = false;
                dynamic workbook = excelApp.Workbooks.Add();
                dynamic worksheet = workbook.Sheets[1];

                for (int i = 0; i < dt.Columns.Count; i++) worksheet.Cells[1, i + 1] = dt.Columns[i].ColumnName;
                int r = 2;
                foreach (DataRow row in dt.Rows) { for (int i = 0; i < dt.Columns.Count; i++) worksheet.Cells[r, i + 1] = row[i].ToString(); r++; }

                worksheet.Columns.AutoFit();
                workbook.SaveAs(sfd.FileName);
                workbook.Close(false);
                excelApp.Quit();

                MessageBox.Show($"Отчет успешно сохранен:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчета: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        /// <summary>
        /// Блокирует ввод цифр в строку поиска.
        /// </summary>
        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}