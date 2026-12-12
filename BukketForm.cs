using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace Electrical_Store
{
    public partial class BukketForm : Form
    {
        public class CartItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal Total => Quantity * Price;
            public byte[] ImageBytes { get; set; }
        }

        private List<CartItem> cart = new List<CartItem>();

        public BukketForm()
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dgvCart);
            this.FormClosing += BukketForm_FormClosing;

            this.txtClientName.TextChanged += (s, e) => {
                if (string.IsNullOrEmpty(txtClientName.Text)) return;
                int pos = txtClientName.SelectionStart;
                txtClientName.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtClientName.Text.ToLower());
                txtClientName.SelectionStart = pos;
            };

            LoadProductsToCombo();
            UpdateGrid();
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
        /// Обеспечивает корректный возврат DialogResult.Cancel при закрытии формы через крестик.
        /// </summary>
        private void BukketForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        /// <summary>
        /// Загружает список доступных товаров из базы данных в выпадающий список.
        /// </summary>
        private void LoadProductsToCombo()
        {
            try
            {
                string query = "SELECT id, name, retail_price, image_path FROM products";
                DataTable dt = DbHelper.ExecuteQuery(query);
                cmbProducts.DataSource = dt;
                cmbProducts.DisplayMember = "name";
                cmbProducts.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Добавляет выбранный товар и его количество в корзину.
        /// </summary>
        private void buttonAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null) return;

            DataRowView row = (DataRowView)cmbProducts.SelectedItem;
            int id = Convert.ToInt32(row["id"]);
            string name = row["name"].ToString();
            decimal price = Convert.ToDecimal(row["retail_price"]);
            int qty = (int)numQuantity.Value;
            byte[] imgBytes = row["image_path"] != DBNull.Value ? (byte[])row["image_path"] : null;
            cart.Add(new CartItem { ProductId = id, ProductName = name, Quantity = qty, Price = price, ImageBytes = imgBytes });

            var existing = cart.Find(c => c.ProductId == id);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                cart.Add(new CartItem { ProductId = id, ProductName = name, Quantity = qty, Price = price });
            }

            UpdateGrid();
        }

        /// <summary>
        /// Обновляет визуальное отображение корзины и пересчитывает итоговую сумму.
        /// </summary>
        private void UpdateGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart;

            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"].Visible = false;
            if (dgvCart.Columns["ImageBytes"] != null) dgvCart.Columns["ImageBytes"].Visible = false; 

            if (dgvCart.Columns["ProductName"] != null) dgvCart.Columns["ProductName"].HeaderText = "Товар";
            if (dgvCart.Columns["Quantity"] != null) dgvCart.Columns["Quantity"].HeaderText = "Кол-во";
            if (dgvCart.Columns["Price"] != null) { dgvCart.Columns["Price"].HeaderText = "Цена"; dgvCart.Columns["Price"].DefaultCellStyle.Format = "F2"; }
            if (dgvCart.Columns["Total"] != null) { dgvCart.Columns["Total"].HeaderText = "Сумма"; dgvCart.Columns["Total"].DefaultCellStyle.Format = "F2"; }

            if (!dgvCart.Columns.Contains("Фото"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "Фото";
                imgCol.HeaderText = "Фото";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 80;
                dgvCart.Columns.Add(imgCol);
            }

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                var item = (BukketForm.CartItem)row.DataBoundItem;
                if (item.ImageBytes != null && item.ImageBytes.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(item.ImageBytes))
                    {
                        row.Cells["Фото"].Value = Image.FromStream(ms);
                    }
                }
            }

            decimal total = 0;
            foreach (var item in cart) total += item.Total;
            label1.Text = $"Итого: {total:F2} руб.";
        }

        /// <summary>
        /// Удаляет выбранную позицию из корзины.
        /// </summary>
        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count > 0)
            {
                CartItem item = (CartItem)dgvCart.SelectedRows[0].DataBoundItem;
                cart.Remove(item);
                UpdateGrid();
            }
        }

        /// <summary>
        /// Оформляет заказ: рассчитывает скидку, сохраняет заказ и его позиции в БД, формирует чек.
        /// </summary>
        private void buttonCheckout_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text) || txtPhone.Text.Contains("_"))
            {
                MessageBox.Show("Введите ФИО и полный номер телефона клиента!"); return;
            }
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО клиента!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Оформить заказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                string orderNumber = "ORD-2026-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                decimal total = 0;
                foreach (var item in cart) total += item.Total;

                int sellerId = Session.CurrentUserId;

                if (sellerId == 0)
                {
                    DataTable dtUser = DbHelper.ExecuteQuery("SELECT id FROM users LIMIT 1");
                    if (dtUser.Rows.Count > 0) sellerId = Convert.ToInt32(dtUser.Rows[0]["id"]);
                }

                decimal discountPercent = 0;
                if (total >= 10000) discountPercent = 20;
                else if (total >= 5000) discountPercent = 10;
                else if (total >= 2000) discountPercent = 5;

                decimal discountAmount = total * (discountPercent / 100);
                string clientName = txtClientName.Text.Trim().Replace("'", "''");

                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    string queryOrder = @"INSERT INTO orders (order_number, customer_name, customer_phone, seller_id, status, total_amount, discount_amount) 
                      VALUES (@num, @client, @phone, @seller, 'new', @total, @discount)";
                    using (var cmd = new MySqlCommand(queryOrder, conn))
                    {
                        cmd.Parameters.AddWithValue("@num", orderNumber);
                        cmd.Parameters.AddWithValue("@client", clientName);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@seller", sellerId);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@discount", discountAmount);
                        cmd.ExecuteNonQuery();
                    }

                    long newOrderId = 0;
                    using (var cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn))
                    {
                        newOrderId = Convert.ToInt64(cmdId.ExecuteScalar());
                    }

                    string queryItem = @"INSERT INTO order_items (order_id, product_id, quantity, unit_price, total_price) 
                                         VALUES (@order, @prod, @qty, @price, @total)";
                    foreach (var item in cart)
                    {
                        using (var cmdItem = new MySqlCommand(queryItem, conn))
                        {
                            cmdItem.Parameters.AddWithValue("@order", newOrderId);
                            cmdItem.Parameters.AddWithValue("@prod", item.ProductId);
                            cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                            cmdItem.Parameters.AddWithValue("@price", item.Price);
                            cmdItem.Parameters.AddWithValue("@total", item.Total);
                            cmdItem.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show($"Заказ №{orderNumber} успешно оформлен!\nСкидка составила: {discountPercent}%", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CheakForm check = new CheakForm(clientName, orderNumber, cart, total - discountAmount);
                check.ShowDialog();

                txtClientName.Clear();
                this.DialogResult = DialogResult.OK;
                cart.Clear();
                UpdateGrid();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Возвращает пользователя на предыдущую форму (Товары или Меню) и закрывает корзину.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}