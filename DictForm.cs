using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class DictForm : Form
    {
        private string currentTable = "categories";

        public DictForm()
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dataGridView1);
            this.FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing) new AdminForm().Show();
            };

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DefaultCellStyle.Font = new Font("Verdana", 10F);

            dataGridView1.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                    if (new DictItemForm(currentTable, id).ShowDialog() == DialogResult.OK) LoadDictionary();
                }
            };

            LoadDictionary();
        }

        private void TranslateColumns()
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (currentTable == "categories")
            {
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["name"] != null) dataGridView1.Columns["name"].HeaderText = "Название";
                if (dataGridView1.Columns["parent_id"] != null) dataGridView1.Columns["parent_id"].HeaderText = "Родительская категория";
                if (dataGridView1.Columns["description"] != null) dataGridView1.Columns["description"].HeaderText = "Описание";
                if (dataGridView1.Columns["created_at"] != null) dataGridView1.Columns["created_at"].HeaderText = "Дата создания";
            }
            else if (currentTable == "roles")
            {
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["name"] != null) dataGridView1.Columns["name"].HeaderText = "Название роли";
            }
            else if (currentTable == "suppliers")
            {
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["company_name"] != null) dataGridView1.Columns["company_name"].HeaderText = "Компания";
                if (dataGridView1.Columns["contact_person"] != null) dataGridView1.Columns["contact_person"].HeaderText = "Контактное лицо";
                if (dataGridView1.Columns["phone"] != null) dataGridView1.Columns["phone"].HeaderText = "Телефон";
                if (dataGridView1.Columns["email"] != null) dataGridView1.Columns["email"].HeaderText = "Email";
                if (dataGridView1.Columns["address"] != null) dataGridView1.Columns["address"].HeaderText = "Адрес";
                if (dataGridView1.Columns["inn"] != null) dataGridView1.Columns["inn"].HeaderText = "ИНН";
                if (dataGridView1.Columns["kpp"] != null) dataGridView1.Columns["kpp"].HeaderText = "КПП";
                if (dataGridView1.Columns["payment_terms"] != null) dataGridView1.Columns["payment_terms"].HeaderText = "Условия оплаты";
                if (dataGridView1.Columns["delivery_terms"] != null) dataGridView1.Columns["delivery_terms"].HeaderText = "Условия доставки";
                if (dataGridView1.Columns["is_active"] != null) dataGridView1.Columns["is_active"].HeaderText = "Активен";
                if (dataGridView1.Columns["created_at"] != null) dataGridView1.Columns["created_at"].HeaderText = "Дата создания";
                if (dataGridView1.Columns["updated_at"] != null) dataGridView1.Columns["updated_at"].HeaderText = "Дата обновления";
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

        private void LoadDictionary()
        {
            try
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dataGridView1.SuspendLayout();

                dataGridView1.DataSource = DbHelper.ExecuteQuery($"SELECT * FROM {currentTable}");

                TranslateColumns();

                dataGridView1.ResumeLayout();
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void категорииToolStripMenuItem_Click(object sender, EventArgs e) { currentTable = "categories"; LoadDictionary(); }
        private void поставщикиToolStripMenuItem_Click(object sender, EventArgs e) { currentTable = "suppliers"; LoadDictionary(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (new DictItemForm(currentTable).ShowDialog() == DialogResult.OK) LoadDictionary();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                if (MessageBox.Show("Удалить запись?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try { DbHelper.ExecuteNonQuery($"DELETE FROM {currentTable} WHERE id = {id}"); LoadDictionary(); }
                    catch (Exception ex) { MessageBox.Show("Невозможно удалить. Запись используется в других таблицах.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Stop); }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            new AdminForm().Show();
            this.Close();
        }
    }
}