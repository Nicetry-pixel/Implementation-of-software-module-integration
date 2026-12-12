using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class DictItemForm : Form
    {
        private string _tableName;
        private int _id;

        // Поля для всех справочников
        private TextBox txtName, txtContact, txtPhone, txtEmail, txtAddress, txtInn, txtKpp, txtPay, txtDel;
        private TextBox txtDescription; 
        private ComboBox cmbParentId;   
        private CheckBox chkActive;

        public DictItemForm(string tableName, int id = 0)
        {
            InitializeComponent();
            _tableName = tableName;
            _id = id;

            this.Text = _id == 0 ? "Добавление записи" : "Редактирование записи";
            this.Size = new Size(520, 600); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(210, 230, 250);

            BuildInterface();

            if (_id > 0) LoadData();
        }

        private void BuildInterface()
        {
            int y = 20;
            int textboxWidth = 300;
            int labelWidth = 150;

            // Вспомогательный метод для создания текстового поля
            void AddTextField(string labelText, ref TextBox textBox, int yPos)
            {
                Label lbl = new Label { Text = labelText, Location = new Point(20, yPos), Size = new Size(labelWidth, 25), Font = new Font("Verdana", 10F) };
                textBox = new TextBox { Location = new Point(180, yPos), Size = new Size(textboxWidth, 25), Font = new Font("Verdana", 10F) };
                this.Controls.Add(lbl);
                this.Controls.Add(textBox);
            }

            // Рисуем поля в зависимости от типа справочника
            if (_tableName == "suppliers")
            {
                AddTextField("Компания:", ref txtName, y); y += 40;
                AddTextField("Контактное лицо:", ref txtContact, y); y += 40;
                AddTextField("Телефон:", ref txtPhone, y); y += 40;
                AddTextField("Email:", ref txtEmail, y); y += 40;
                AddTextField("Адрес:", ref txtAddress, y); y += 40;
                AddTextField("ИНН:", ref txtInn, y); y += 40;
                AddTextField("КПП:", ref txtKpp, y); y += 40;
                AddTextField("Условия оплаты:", ref txtPay, y); y += 40;
                AddTextField("Условия доставки:", ref txtDel, y); y += 40;

                chkActive = new CheckBox { Text = "Активен", Location = new Point(180, y), Checked = true, AutoSize = true, Font = new Font("Verdana", 10F) };
                this.Controls.Add(chkActive); y += 40;
            }
            else if (_tableName == "categories")
            {
                // 1. Название
                AddTextField("Название:", ref txtName, y); y += 40;

                // 2. Родительская категория (ComboBox)
                Label lblParent = new Label { Text = "Родительская:", Location = new Point(20, y), Size = new Size(labelWidth, 25), Font = new Font("Verdana", 10F) };
                cmbParentId = new ComboBox { Location = new Point(180, y), Size = new Size(textboxWidth, 25), Font = new Font("Verdana", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

                // Загружаем список категорий для выбора
                DataTable dtCat = DbHelper.ExecuteQuery("SELECT id, name FROM categories");
                DataRow emptyRow = dtCat.NewRow();
                emptyRow["id"] = 0; emptyRow["name"] = "(Нет родителя)";
                dtCat.Rows.InsertAt(emptyRow, 0);

                cmbParentId.DataSource = dtCat;
                cmbParentId.DisplayMember = "name";
                cmbParentId.ValueMember = "id";

                this.Controls.Add(lblParent);
                this.Controls.Add(cmbParentId);
                y += 40;

                // 3. Описание (Многострочное поле)
                Label lblDesc = new Label { Text = "Описание:", Location = new Point(20, y), Size = new Size(labelWidth, 25), Font = new Font("Verdana", 10F) };
                txtDescription = new TextBox { Location = new Point(180, y), Size = new Size(textboxWidth, 80), Font = new Font("Verdana", 10F), Multiline = true, ScrollBars = ScrollBars.Vertical };
                this.Controls.Add(lblDesc);
                this.Controls.Add(txtDescription);
                y += 100;
            }
            else if (_tableName == "roles")
            {
                AddTextField("Название:", ref txtName, y); y += 40;
            }

            // Кнопки
            Button btnSave = new Button { Text = "Сохранить", Location = new Point(120, y + 20), Size = new Size(120, 40), BackColor = Color.Black, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Verdana", 10F, FontStyle.Bold) };
            btnSave.Click += (s, e) => SaveData();

            Button btnCancel = new Button { Text = "Отмена", Location = new Point(260, y + 20), Size = new Size(120, 40), BackColor = Color.Black, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Verdana", 10F, FontStyle.Bold) };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void SaveData()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName?.Text)) { MessageBox.Show("Введите название!"); return; }

                string nameClean = txtName.Text.Replace("'", "''");

                if (_tableName == "suppliers")
                {
                    string query = _id == 0
                        ? $@"INSERT INTO suppliers (company_name, contact_person, phone, email, address, inn, kpp, payment_terms, delivery_terms, is_active) 
                             VALUES ('{nameClean}', '{txtContact.Text.Replace("'", "''")}', '{txtPhone.Text}', '{txtEmail.Text}', '{txtAddress.Text.Replace("'", "''")}', '{txtInn.Text}', '{txtKpp.Text}', '{txtPay.Text}', '{txtDel.Text}', {(chkActive.Checked ? 1 : 0)})"
                        : $@"UPDATE suppliers SET company_name='{nameClean}', contact_person='{txtContact.Text}', phone='{txtPhone.Text}', email='{txtEmail.Text}', address='{txtAddress.Text}', inn='{txtInn.Text}', kpp='{txtKpp.Text}', payment_terms='{txtPay.Text}', delivery_terms='{txtDel.Text}', is_active={(chkActive.Checked ? 1 : 0)} WHERE id={_id}";
                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_tableName == "categories")
                {
                    // Получаем ID родителя (0 означает NULL)
                    int parentId = cmbParentId.SelectedValue != null ? Convert.ToInt32(cmbParentId.SelectedValue) : 0;
                    string parentStr = parentId == 0 ? "NULL" : parentId.ToString();
                    string descClean = txtDescription?.Text.Replace("'", "''") ?? "";

                    string query = _id == 0
                        ? $"INSERT INTO categories (name, parent_id, description) VALUES ('{nameClean}', {parentStr}, '{descClean}')"
                        : $"UPDATE categories SET name='{nameClean}', parent_id={parentStr}, description='{descClean}' WHERE id={_id}";
                    DbHelper.ExecuteNonQuery(query);
                }
                else if (_tableName == "roles")
                {
                    string query = _id == 0 ? $"INSERT INTO roles (name) VALUES ('{nameClean}')" : $"UPDATE roles SET name='{nameClean}' WHERE id={_id}";
                    DbHelper.ExecuteNonQuery(query);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteQuery($"SELECT * FROM {_tableName} WHERE id = {_id}");
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    if (_tableName == "suppliers")
                    {
                        txtName.Text = r["company_name"].ToString();
                        txtContact.Text = r["contact_person"].ToString();
                        txtPhone.Text = r["phone"].ToString();
                        txtEmail.Text = r["email"].ToString();
                        txtAddress.Text = r["address"].ToString();
                        txtInn.Text = r["inn"].ToString();
                        txtKpp.Text = r["kpp"].ToString();
                        txtPay.Text = r["payment_terms"].ToString();
                        txtDel.Text = r["delivery_terms"].ToString();
                        chkActive.Checked = Convert.ToInt32(r["is_active"]) == 1;
                    }
                    else if (_tableName == "categories")
                    {
                        txtName.Text = r["name"].ToString();

                        if (r["parent_id"] != DBNull.Value)
                            cmbParentId.SelectedValue = r["parent_id"];
                        else
                            cmbParentId.SelectedValue = 0;

                        txtDescription.Text = r["description"].ToString();
                    }
                    else if (_tableName == "roles")
                    {
                        txtName.Text = r["name"].ToString();
                    }
                }
            }
            catch { }
        }
    }
}