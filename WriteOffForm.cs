using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Electrical_Store
{
    /// <summary>
    /// Форма для списания товаров со склада с генерацией печатного акта.
    /// </summary>
    public partial class WriteOffForm : Form
    {
        private DataTable _productsTable;
        private decimal _totalSum = 0;

        public WriteOffForm()
        {
            InitializeComponent();
            LoadProducts();
            SetupGrid();
            SetupReasons();
        }

        /// <summary>
        /// Загружает список товаров и их остатки из БД.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                string query = @"
                    SELECT p.id, p.name, p.retail_price, COALESCE(s.quantity, 0) AS stock_qty 
                    FROM products p
                    LEFT JOIN stock s ON p.id = s.product_id
                    WHERE COALESCE(s.quantity, 0) > 0";

                _productsTable = DbHelper.ExecuteQuery(query);

                cmbProducts.DataSource = _productsTable;
                cmbProducts.DisplayMember = "name";
                cmbProducts.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        /// <summary>
        /// Настраивает структуру таблицы для списка списания.
        /// </summary>
        private void SetupGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ProductId", "ID");
            dataGridView1.Columns["ProductId"].Visible = false;

            dataGridView1.Columns.Add("Name", "Наименование");
            dataGridView1.Columns.Add("Quantity", "Кол-во");
            dataGridView1.Columns.Add("Reason", "Причина");
            dataGridView1.Columns.Add("Price", "Цена");
            dataGridView1.Columns.Add("Total", "Сумма");
        }

        /// <summary>
        /// Заполняет выпадающий список причинами списания.
        /// </summary>
        private void SetupReasons()
        {
            cmbReason.Items.AddRange(new object[] {
                "Брак / Повреждение",
                "Истек срок годности",
                "Бой при транспортировке",
                "Возврат поставщику",
                "Утеря / Недостача"
            });
            cmbReason.SelectedIndex = 0;
        }

        /// <summary>
        /// Добавляет выбранный товар в таблицу акта.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null) return;

            DataRowView selectedRow = cmbProducts.SelectedItem as DataRowView;
            if (selectedRow == null) return;

            int productId = Convert.ToInt32(selectedRow["id"]);
            string name = selectedRow["name"].ToString();
            decimal price = Convert.ToDecimal(selectedRow["retail_price"]);
            int stockQty = Convert.ToInt32(selectedRow["stock_qty"]);
            int qtyToWriteOff = (int)numQuantity.Value;

            if (qtyToWriteOff > stockQty)
            {
                MessageBox.Show($"На складе недостаточно товара. Доступно: {stockQty}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (Convert.ToInt32(row.Cells["ProductId"].Value) == productId)
                {
                    MessageBox.Show("Этот товар уже добавлен в акт.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            decimal total = price * qtyToWriteOff;
            _totalSum += total;

            dataGridView1.Rows.Add(productId, name, qtyToWriteOff, cmbReason.Text, price, total);
            lblTotal.Text = $"Итого: {_totalSum:C2}";

            numQuantity.Value = 1;
        }

        /// <summary>
        /// Выполняет списание через хранимую процедуру и вызывает печать.
        /// </summary>
        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте товары для списания.", "Внимание");
                return;
            }

            try
            {
                // ИСПРАВЛЕНО: Формируем JSON вручную без System.Text.Json
                List<string> jsonItemsList = new List<string>();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productId = Convert.ToInt32(row.Cells["ProductId"].Value);
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    string reason = row.Cells["Reason"].Value.ToString().Replace("\"", "\\\"");
                    string price = Convert.ToDecimal(row.Cells["Price"].Value).ToString(System.Globalization.CultureInfo.InvariantCulture);

                    string jsonItem = $"{{\"product_id\": {productId}, \"quantity\": {quantity}, \"reason\": \"{reason}\", \"price\": {price}}}";
                    jsonItemsList.Add(jsonItem);
                }

                string jsonItems = "[" + string.Join(",", jsonItemsList) + "]";

                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("sp_CreateWriteOff", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@p_user_id", Session.CurrentUserId);
                        cmd.Parameters.AddWithValue("@p_items_json", jsonItems);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Товары успешно списаны! Акт готов к печати.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PrintAct();

                WriteOffForm write = new WriteOffForm();
                write.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при списании:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Инициирует печать документа.
        /// </summary>
        private void PrintAct()
        {
            PrintDocument pd = new PrintDocument();
            pd.DocumentName = "Акт о списании товаров";
            pd.PrintPage += new PrintPageEventHandler(PrintPageHandler);

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        /// <summary>
        /// Отрисовка документа на печатной странице.
        /// </summary>
        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitle = new Font("Arial", 16, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10);
            Font fontBold = new Font("Arial", 10, FontStyle.Bold);

            int yPos = 50;
            int leftMargin = 50;

            g.DrawString("АКТ О СПИСАНИИ ТОВАРОВ", fontTitle, Brushes.Black, leftMargin + 150, yPos);
            yPos += 40;
            g.DrawString($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}", fontNormal, Brushes.Black, leftMargin + 300, yPos);
            yPos += 20;
            g.DrawString($"Оформил (ID пользователя): {Session.CurrentUserId}", fontNormal, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            g.DrawString("Наименование", fontBold, Brushes.Black, leftMargin, yPos);
            g.DrawString("Кол-во", fontBold, Brushes.Black, leftMargin + 300, yPos);
            g.DrawString("Причина", fontBold, Brushes.Black, leftMargin + 380, yPos);
            g.DrawString("Сумма", fontBold, Brushes.Black, leftMargin + 550, yPos);
            yPos += 20;
            g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + 650, yPos);
            yPos += 10;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                g.DrawString(row.Cells["Name"].Value.ToString(), fontNormal, Brushes.Black, leftMargin, yPos);
                g.DrawString(row.Cells["Quantity"].Value.ToString(), fontNormal, Brushes.Black, leftMargin + 300, yPos);
                g.DrawString(row.Cells["Reason"].Value.ToString(), fontNormal, Brushes.Black, leftMargin + 380, yPos);
                g.DrawString(Convert.ToDecimal(row.Cells["Total"].Value).ToString("C2"), fontNormal, Brushes.Black, leftMargin + 550, yPos);
                yPos += 25;
            }

            yPos += 10;
            g.DrawLine(Pens.Black, leftMargin, yPos, leftMargin + 650, yPos);
            yPos += 20;
            g.DrawString($"ИТОГО СПИСАНО НА СУММУ: {_totalSum:C2}", fontBold, Brushes.Black, leftMargin + 350, yPos);

            yPos += 60;
            g.DrawString("Подпись ответственного лица: _______________________", fontNormal, Brushes.Black, leftMargin, yPos);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            MechendaizerForm mechendaizer = new MechendaizerForm();

            mechendaizer.Show();

            this.Close();
        }
    }
}