using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class CreateForm : Form
    {
        private string _entityType;
        private byte[] _productImageBytes = null;

        private List<BukketForm.CartItem> _currentOrderItems = new List<BukketForm.CartItem>();

        public CreateForm(string entityType)
        {
            InitializeComponent();
            _entityType = entityType;

            this.txtStockLoc.TextChanged += (s, e) => {
                if (string.IsNullOrEmpty(txtStockLoc.Text)) return;
                int pos = txtStockLoc.SelectionStart;
                txtStockLoc.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtStockLoc.Text.ToLower());
                txtStockLoc.SelectionStart = pos;
            };

            this.txtUserLogin.KeyPress += (s, e) => {
                if ((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё') e.Handled = true;
            };
            this.txtUserEmail.KeyPress += (s, e) => {
                if ((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё') e.Handled = true;
            };

            mskOrderPhone.Mask = "+7 (999) 000-00-00";

            this.txtOrdCust.KeyPress += (s, e) => {
                if (char.IsControl(e.KeyChar)) return;
                if (e.KeyChar == ' ' || e.KeyChar == '-') return;
                if (!((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё')) e.Handled = true;
            };
            this.txtOrdCust.TextChanged += (s, e) => {
                if (string.IsNullOrEmpty(txtOrdCust.Text)) return;
                int pos = txtOrdCust.SelectionStart;
                txtOrdCust.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtOrdCust.Text.ToLower());
                txtOrdCust.SelectionStart = pos;
            };

            try
            {
                this.txtProdPrice.KeyPress += new KeyPressEventHandler(this.OnlyDigits);
                this.txtProdRetail.KeyPress += new KeyPressEventHandler(this.OnlyDigits);

                this.txtOrdTotal.KeyPress += new KeyPressEventHandler(this.OnlyDigits);

                this.txtStockQty.KeyPress += new KeyPressEventHandler(this.OnlyWholeNumbers);
                this.txtStockMin.KeyPress += new KeyPressEventHandler(this.OnlyWholeNumbers);
            }
            catch { /* Игнорируем, если какого-то элемента нет на форме */ }

            this.FormClosing += CreateForm_FormClosing;

            this.txtUserFIO.KeyPress += new KeyPressEventHandler(this.txtUserFIO_KeyPress);
            this.txtUserFIO.TextChanged += new EventHandler(this.txtUserFIO_TextChanged);

            try { this.btnUploadPhoto.Click += new EventHandler(this.btnUploadPhoto_Click); } catch { }

            panelUser.Visible = false;
            panelProduct.Visible = false;
            panelStock.Visible = false;
            panelOrder.Visible = false;

            if (_entityType == "User")
            {
                panelUser.Visible = true;
                this.Text = "Добавление пользователя";
                DataTable dtRoles = DbHelper.ExecuteQuery("SELECT id, name FROM roles");
                cmbUserRole.DataSource = dtRoles;
                cmbUserRole.DisplayMember = "name";
                cmbUserRole.ValueMember = "id";
            }
            else if (_entityType == "Product")
            {
                panelProduct.Visible = true;
                this.Text = "Добавление товара";
                DataTable dtCat = DbHelper.ExecuteQuery("SELECT id, name FROM categories");
                cmbProdCategory.DataSource = dtCat;
                cmbProdCategory.DisplayMember = "name";
                cmbProdCategory.ValueMember = "id";
            }
            else if (_entityType == "Stock")
            {
                panelStock.Visible = true;
                this.Text = "Добавление на склад";
                DataTable dtProd = DbHelper.ExecuteQuery("SELECT id, name FROM products");
                cmbStockProduct.DataSource = dtProd;
                cmbStockProduct.DisplayMember = "name";
                cmbStockProduct.ValueMember = "id";
            }
            else if (_entityType == "Order")
            {
                panelOrder.Visible = true;
                this.Text = "Добавление заказа";
                cmbOrdStatus.Items.Clear();
                cmbOrdStatus.Items.AddRange(new object[] { "new", "processing", "shipped", "delivered", "cancelled" });
                cmbOrdStatus.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Ограничения для полей txtProdPrice, txtProdRetail и txtOrdTotal - можно вводить числа в виде десятичных дробей (, и 2 числа после неё)
        /// </summary>
        private void OnlyDigits(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',') e.Handled = true;
        }

        /// <summary>
        /// Ограничения для полей txtStockQty и txtStockMin (можно вводить только целые числа) 
        /// </summary>
        private void OnlyWholeNumbers(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Обеспечивает корректный возврат DialogResult.Cancel при закрытии формы через крестик.
        /// </summary>
        private void CreateForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void btnEditComposition_Click(object sender, EventArgs e)
        {
            OrderCompositionForm compForm = new OrderCompositionForm(_currentOrderItems);
            if (compForm.ShowDialog() == DialogResult.OK)
            {
                _currentOrderItems = compForm.Items;
                txtOrdTotal.Text = compForm.FinalTotal.ToString("F2");
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки сохранения: проверяет данные и выполняет INSERT запрос в БД.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_entityType == "User")
                {
                    if (dateTimePicker1.Value.Date > DateTime.Now.Date)
                    {
                        MessageBox.Show("Дата приема на работу не может быть в будущем!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (string.IsNullOrWhiteSpace(txtUserFIO.Text) || string.IsNullOrWhiteSpace(txtUserLogin.Text))
                    {
                        MessageBox.Show("Поля 'ФИО' и 'Логин' обязательны!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (txtUserLogin.Text.Length < 4 || txtUserLogin.Text.Length > 32)
                    {
                        MessageBox.Show("Логин должен быть от 4 до 32 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (txtUserPass.Text.Length < 8 || txtUserPass.Text.Length > 64)
                    {
                        MessageBox.Show("Пароль должен быть от 8 до 64 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (maskedTextBox1.Text.Contains("_"))
                    {
                        MessageBox.Show("Введите номер телефона полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (cmbUserRole.SelectedValue == null)
                    {
                        MessageBox.Show("Выберите роль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }

                    int isActive = checkBox1.Checked ? 1 : 0;
                    string hireDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                    string safeFIO = txtUserFIO.Text.Replace("'", "''");
                    string hashedPassword = HashHelper.HashPassword(txtUserPass.Text);

                    string query = $@"INSERT INTO users (login, password, full_name, email, phone, role_id, hire_date, is_active) 
                    VALUES ('{txtUserLogin.Text}', '{hashedPassword}', '{safeFIO}', '{txtUserEmail.Text}', '{maskedTextBox1.Text}', {cmbUserRole.SelectedValue}, '{hireDate}', {isActive})";
                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_entityType == "Product")
                {
                    if (string.IsNullOrWhiteSpace(txtProdSKU.Text) || string.IsNullOrWhiteSpace(txtProdName.Text))
                    {
                        MessageBox.Show("Артикул и Название обязательны!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (!decimal.TryParse(txtProdPrice.Text, out decimal pPrice) || !decimal.TryParse(txtProdRetail.Text, out decimal rPrice))
                    {
                        MessageBox.Show("Введите корректные числа в цены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }

                    string safeName = txtProdName.Text.Replace("'", "''");
                    string safeBrand = txtProdBrand.Text.Replace("'", "''");

                    string query = @"INSERT INTO products (sku, name, category_id, brand, purchase_price, retail_price, image_path) 
                                     VALUES (@sku, @name, @cat, @brand, @price, @retail, @image)";

                    using (var conn = DbHelper.GetConnection())
                    {
                        conn.Open();
                        using (var cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@sku", txtProdSKU.Text);
                            cmd.Parameters.AddWithValue("@name", safeName);
                            cmd.Parameters.AddWithValue("@cat", cmbProdCategory.SelectedValue);
                            cmd.Parameters.AddWithValue("@brand", safeBrand);
                            cmd.Parameters.AddWithValue("@price", pPrice);
                            cmd.Parameters.AddWithValue("@retail", rPrice);
                            cmd.Parameters.AddWithValue("@image", _productImageBytes != null ? (object)_productImageBytes : DBNull.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else if (_entityType == "Stock")
                {
                    if (cmbStockProduct.SelectedValue == null)
                    {
                        MessageBox.Show("Выберите товар!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    if (!int.TryParse(txtStockQty.Text, out int qty) || !int.TryParse(txtStockMin.Text, out int min))
                    {
                        MessageBox.Show("Введите корректные числа для количества!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }

                    string query = $@"INSERT INTO stock (product_id, quantity, min_stock_level, location) 
                                      VALUES ({cmbStockProduct.SelectedValue}, {qty}, {min}, '{txtStockLoc.Text}')";
                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_entityType == "Order")
                {
                    if (string.IsNullOrWhiteSpace(maskedTextBox3.Text) || string.IsNullOrWhiteSpace(txtOrdCust.Text))
                    {
                        MessageBox.Show("Заполните номер заказа и ФИО клиента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (_currentOrderItems == null || _currentOrderItems.Count == 0)
                    {
                        MessageBox.Show("Добавьте хотя бы один товар в состав заказа!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    decimal totalSum = 0;
                    foreach (var item in _currentOrderItems) totalSum += item.Total;

                    decimal discountPercent = 0;
                    if (totalSum >= 10000) discountPercent = 20;
                    else if (totalSum >= 5000) discountPercent = 10;
                    else if (totalSum >= 2000) discountPercent = 5;
                    decimal discountAmount = totalSum * (discountPercent / 100);

                    string safeCust = txtOrdCust.Text.Trim().Replace("'", "''");
                    string status = cmbOrdStatus.Text;
                    string phone = mskOrderPhone.Text;
                    string orderNum = maskedTextBox3.Text.Trim();

                    int sellerId = Session.CurrentUserId;
                    if (sellerId == 0) sellerId = 1; 

                    using (var conn = DbHelper.GetConnection())
                    {
                        conn.Open();

                        // --- ШАГ А: Сохраняем сам заказ ---
                        string queryOrder = @"INSERT INTO orders (order_number, customer_name, customer_phone, seller_id, status, total_amount, discount_amount) 
                              VALUES (@num, @cust, @phone, @seller, @status, @total, @discount)";

                        using (var cmd = new MySqlCommand(queryOrder, conn))
                        {
                            cmd.Parameters.AddWithValue("@num", orderNum);
                            cmd.Parameters.AddWithValue("@cust", safeCust);
                            cmd.Parameters.AddWithValue("@phone", phone);
                            cmd.Parameters.AddWithValue("@seller", sellerId);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@total", totalSum);
                            cmd.Parameters.AddWithValue("@discount", discountAmount);
                            cmd.ExecuteNonQuery();
                        }
                        long newOrderId = 0;
                        using (var cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn))
                        {
                            newOrderId = Convert.ToInt64(cmdId.ExecuteScalar());
                        }
                        string queryItem = @"INSERT INTO order_items (order_id, product_id, quantity, unit_price, total_price) 
                             VALUES (@orderId, @productId, @qty, @price, @total)";

                        foreach (var item in _currentOrderItems)
                        {
                            using (var cmdItem = new MySqlCommand(queryItem, conn))
                            {
                                cmdItem.Parameters.AddWithValue("@orderId", newOrderId);
                                cmdItem.Parameters.AddWithValue("@productId", item.ProductId);
                                cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                                cmdItem.Parameters.AddWithValue("@price", item.Price);
                                cmdItem.Parameters.AddWithValue("@total", item.Total);
                                cmdItem.ExecuteNonQuery();
                            }
                        }
                        if (cmbOrdStatus.Text == "cancelled")
                        {
                            decimal amountToPay = totalSum - discountAmount;

                            CheakForm checkForm = new CheakForm(safeCust, orderNum, _currentOrderItems, amountToPay);
                            checkForm.ShowDialog();
                        }
                        MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicate entry"))
                {
                    MessageBox.Show("Запись с таким уникальным полем (Артикул, Логин или Номер заказа) уже существует!\nВведите другие данные.",
                                    "Ошибка дублирования", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Ошибка базы данных:\n" + ex.Message, "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Закрывает форму без сохранения данных.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Блокирует ввод цифр, символов и латиницы в поле ФИО.
        /// </summary>
        private void txtUserFIO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (e.KeyChar == ' ' || e.KeyChar == '-') return;
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё'))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Автоматически делает первую букву каждого слова в поле ФИО заглавной.
        /// </summary>
        private void txtUserFIO_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserFIO.Text)) return;
            int cursorPosition = txtUserFIO.SelectionStart;
            System.Globalization.TextInfo textInfo = new System.Globalization.CultureInfo("ru-RU", false).TextInfo;
            txtUserFIO.Text = textInfo.ToTitleCase(txtUserFIO.Text.ToLower());
            txtUserFIO.SelectionStart = cursorPosition;
        }

        /// <summary>
        /// Открывает диалоговое окно для выбора фото товара (с проверкой размера до 5 МБ) и сохраняет его в массив байтов.
        /// </summary>
        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(ofd.FileName);
                    if (fileInfo.Length > 5 * 1024 * 1024)
                    {
                        MessageBox.Show("Размер файла превышает 5 МБ! Выберите картинку меньше.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    picProductPreview.Image = Image.FromFile(ofd.FileName);
                    _productImageBytes = System.IO.File.ReadAllBytes(ofd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки фото: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void panelUser_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}