using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class InsertForm : Form
    {
        private string _entityType;
        private byte[] _productImageBytes = null;
        private int _id;

        public InsertForm(string entityType, int id)
        {
            InitializeComponent();
            _entityType = entityType;
            _id = id;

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

            maskedTextBox2.Mask = "+7 (999) 000-00-00";

            try
            {
                this.txtProdPrice.KeyPress += new KeyPressEventHandler(this.OnlyDigits);
                this.txtProdRetail.KeyPress += new KeyPressEventHandler(this.OnlyDigits);
                this.txtOrdTotal.KeyPress += new KeyPressEventHandler(this.OnlyDigits);
                this.txtStockQty.KeyPress += new KeyPressEventHandler(this.OnlyWholeNumbers);
                this.txtStockMin.KeyPress += new KeyPressEventHandler(this.OnlyWholeNumbers);
            }
            catch { }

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

            this.FormClosing += InsertForm_FormClosing;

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
                this.Text = "Редактирование пользователя";
                DataTable dtRoles = DbHelper.ExecuteQuery("SELECT id, name FROM roles");
                cmbUserRole.DataSource = dtRoles;
                cmbUserRole.DisplayMember = "name";
                cmbUserRole.ValueMember = "id";
                LoadUserData();
            }
            else if (_entityType == "Product")
            {
                panelProduct.Visible = true;
                this.Text = "Редактирование товара";
                DataTable dtCat = DbHelper.ExecuteQuery("SELECT id, name FROM categories");
                cmbProdCategory.DataSource = dtCat;
                cmbProdCategory.DisplayMember = "name";
                cmbProdCategory.ValueMember = "id";
                LoadProductData();
            }
            else if (_entityType == "Stock")
            {
                panelStock.Visible = true;
                this.Text = "Редактирование склада";
                DataTable dtProd = DbHelper.ExecuteQuery("SELECT id, name FROM products");
                cmbStockProduct.DataSource = dtProd;
                cmbStockProduct.DisplayMember = "name";
                cmbStockProduct.ValueMember = "id";
                LoadStockData();
            }
            else if (_entityType == "Order")
            {
                panelOrder.Visible = true;
                this.Text = "Редактирование заказа";
                cmbOrdStatus.Items.Clear();
                cmbOrdStatus.Items.AddRange(new object[] { "new", "processing", "shipped", "delivered", "cancelled" });
                if (cmbOrdStatus.Text == "delivered" || cmbOrdStatus.Text == "cancelled")
                {
                    btnEditComposition.Enabled = false;
                }
                LoadOrderData();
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
        private void InsertForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        /// <summary>
        /// Загружает данные выбранного пользователя в поля формы.
        /// </summary>
        private void LoadUserData()
        {
            DataTable dt = DbHelper.ExecuteQuery($"SELECT * FROM users WHERE id = {_id}");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtUserFIO.Text = r["full_name"].ToString();
                txtUserLogin.Text = r["login"].ToString();
                txtUserPass.Text = r["password"].ToString();
                txtUserEmail.Text = r["email"].ToString();
                maskedTextBox1.Text = r["phone"].ToString();
                cmbUserRole.SelectedValue = r["role_id"];

                if (r["hire_date"] != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(r["hire_date"]);

                checkBox1.Checked = Convert.ToInt32(r["is_active"]) == 1;
            }
        }

        /// <summary>
        /// Загружает данные выбранного товара и его фото в поля формы.
        /// </summary>
        private void LoadProductData()
        {
            DataTable dt = DbHelper.ExecuteQuery($"SELECT * FROM products WHERE id = {_id}");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtProdSKU.Text = r["sku"].ToString();
                txtProdName.Text = r["name"].ToString();
                cmbProdCategory.SelectedValue = r["category_id"];
                txtProdBrand.Text = r["brand"].ToString();
                txtProdPrice.Text = r["purchase_price"].ToString();
                txtProdRetail.Text = r["retail_price"].ToString();

                if (r["image_path"] != DBNull.Value)
                {
                    _productImageBytes = (byte[])r["image_path"];
                    try
                    {
                        using (var ms = new System.IO.MemoryStream(_productImageBytes))
                        {
                            picProductPreview.Image = Image.FromStream(ms);
                        }
                    }
                    catch
                    {
                        picProductPreview.Image = null; // Если картинка битая, просто не показываем её
                    }
                }
            }
        }

        /// <summary>
        /// Загружает данные выбранной записи склада.
        /// </summary>
        private void LoadStockData()
        {
            DataTable dt = DbHelper.ExecuteQuery($"SELECT * FROM stock WHERE id = {_id}");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                cmbStockProduct.SelectedValue = r["product_id"];
                txtStockQty.Text = r["quantity"].ToString();
                txtStockMin.Text = r["min_stock_level"].ToString();
                txtStockLoc.Text = r["location"].ToString();
            }
        }

        /// <summary>
        /// Загружает данные выбранного заказа и блокирует редактирование, если он завершен.
        /// </summary>
        private void LoadOrderData()
        {
            DataTable dt = DbHelper.ExecuteQuery($"SELECT * FROM orders WHERE id = {_id}");
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];

                if (r["status"].ToString() == "delivered" || r["status"].ToString() == "cancelled")
                {
                    MessageBox.Show("Этот заказ завершен или отменен. Редактирование заблокировано.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnSave.Enabled = false;
                    foreach (Control c in panelOrder.Controls) c.Enabled = false;
                }

                maskedTextBox3.Text = r["order_number"].ToString();
                txtOrdCust.Text = r["customer_name"].ToString();
                maskedTextBox2.Text = r["customer_phone"].ToString();
                cmbOrdStatus.Text = r["status"].ToString();
                txtOrdTotal.Text = r["total_amount"].ToString();
            }
        }

        private void btnEditComposition_Click(object sender, EventArgs e)
        {
            DataTable dtItems = DbHelper.ExecuteQuery($"SELECT oi.product_id, p.name, oi.quantity, oi.unit_price, p.image_path FROM order_items oi JOIN products p ON oi.product_id = p.id WHERE oi.order_id = {_id}");
            List<BukketForm.CartItem> currentItems = new List<BukketForm.CartItem>();

            foreach (DataRow r in dtItems.Rows)
            {
                currentItems.Add(new BukketForm.CartItem
                {
                    ProductId = Convert.ToInt32(r["product_id"]),
                    ProductName = r["name"].ToString(),
                    Quantity = Convert.ToInt32(r["quantity"]),
                    Price = Convert.ToDecimal(r["unit_price"]),
                    ImageBytes = r["image_path"] != DBNull.Value ? (byte[])r["image_path"] : null
                });
            }

            OrderCompositionForm compForm = new OrderCompositionForm(currentItems);
            if (compForm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DbHelper.ExecuteNonQuery($"DELETE FROM order_items WHERE order_id = {_id}");
                    foreach (var item in compForm.Items)
                    {
                        DbHelper.ExecuteNonQuery($@"INSERT INTO order_items (order_id, product_id, quantity, unit_price, total_price) 
                                          VALUES ({_id}, {item.ProductId}, {item.Quantity}, {item.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {item.Total.ToString(System.Globalization.CultureInfo.InvariantCulture)})");
                    }
                    DbHelper.ExecuteNonQuery($"UPDATE orders SET total_amount = {compForm.FinalTotal.ToString(System.Globalization.CultureInfo.InvariantCulture)}, discount_amount = {compForm.FinalDiscount.ToString(System.Globalization.CultureInfo.InvariantCulture)} WHERE id = {_id}");

                    txtOrdTotal.Text = compForm.FinalTotal.ToString("F2");
                    MessageBox.Show("Состав заказа обновлен!");
                }
                catch (Exception ex) { MessageBox.Show("Ошибка обновления: " + ex.Message); }
            }
        }

        /// <summary>
        /// Обрабатывает сохранение изменений (UPDATE) в зависимости от типа сущности.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_entityType == "Order" && (cmbOrdStatus.Text == "delivered" || cmbOrdStatus.Text == "cancelled"))
            {
                MessageBox.Show("Завершенный заказ нельзя редактировать!", "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Точно ли вы хотите изменить запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (_entityType == "User")
                {
                    if (dateTimePicker1.Value.Date > DateTime.Now.Date)
                    {
                        MessageBox.Show("Дата приема на работу не может быть в будущем!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int isActive = checkBox1.Checked ? 1 : 0;
                    string hireDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                    string phone = maskedTextBox1.Text;
                    string safeFIO = txtUserFIO.Text.Replace("'", "''");
                    string hashedPassword = HashHelper.HashPassword(txtUserPass.Text);

                    string query = $@"UPDATE users SET 
                        login='{txtUserLogin.Text}', 
                        password='{hashedPassword}', 
                        full_name='{safeFIO}', 
                        email='{txtUserEmail.Text}', 
                        phone='{phone}', 
                        role_id={cmbUserRole.SelectedValue},
                        hire_date='{hireDate}',
                        is_active={isActive}
                        WHERE id={_id}";

                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_entityType == "Product")
                {
                    decimal.TryParse(txtProdPrice.Text, out decimal pPrice);
                    decimal.TryParse(txtProdRetail.Text, out decimal rPrice);

                    string safeName = txtProdName.Text.Replace("'", "''");
                    string safeBrand = txtProdBrand.Text.Replace("'", "''");

                    string query = @"UPDATE products SET 
                                        sku=@sku, 
                                        name=@name, 
                                        category_id=@cat, 
                                        brand=@brand, 
                                        purchase_price=@price, 
                                        retail_price=@retail,
                                        image_path=@image
                                     WHERE id=@id";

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
                            cmd.Parameters.AddWithValue("@id", _id);
                            cmd.Parameters.AddWithValue("@image", _productImageBytes != null ? (object)_productImageBytes : DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else if (_entityType == "Stock")
                {
                    int.TryParse(txtStockQty.Text, out int qty);
                    int.TryParse(txtStockMin.Text, out int min);
                    string query = $@"UPDATE stock SET 
                                        product_id={cmbStockProduct.SelectedValue}, 
                                        quantity={qty}, 
                                        min_stock_level={min}, 
                                        location='{txtStockLoc.Text}' 
                                      WHERE id={_id}";
                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_entityType == "Order")
                {
                    decimal.TryParse(txtOrdTotal.Text, out decimal total);
                    string safeCust = txtOrdCust.Text.Replace("'", "''");

                    string query = $@"UPDATE orders SET 
                                        order_number='{maskedTextBox3.Text}', 
                                        customer_name='{safeCust}', 
                                        customer_phone='{maskedTextBox2.Text}', 
                                        status='{cmbOrdStatus.Text}', 
                                        total_amount={total.ToString(System.Globalization.CultureInfo.InvariantCulture)} 
                                      WHERE id={_id}";
                    DbHelper.ExecuteNonQuery(query);
                }

                MessageBox.Show("Запись успешно обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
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
        /// Закрывает форму без сохранения изменений.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Блокирует ввод цифр и латиницы в поле ФИО.
        /// </summary>
        private void txtUserFIO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (e.KeyChar == ' ' || e.KeyChar == '-') return;
            if (!((e.KeyChar >= 'А' && e.KeyChar <= 'я') || e.KeyChar == 'Ё' || e.KeyChar == 'ё'))
                e.Handled = true;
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
        /// Открывает диалоговое окно для выбора нового фото товара (до 5 МБ).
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
    }
}