using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class OrderDetailsForm : Form
    {
        public OrderDetailsForm(int orderId)
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dgvDetails);
            string query = $@"SELECT p.sku, p.name, c.name AS category, p.brand, p.retail_price, p.image_path
                              FROM order_items oi 
                              JOIN products p ON oi.product_id = p.id 
                              LEFT JOIN categories c ON p.category_id = c.id 
                              WHERE oi.order_id = {orderId}";

            DataTable dt = DbHelper.ExecuteQuery(query);
            dgvDetails.DataSource = dt;

            dgvDetails.Columns["sku"].HeaderText = "Артикул";
            dgvDetails.Columns["name"].HeaderText = "Наименование";
            dgvDetails.Columns["category"].HeaderText = "Категория";
            dgvDetails.Columns["brand"].HeaderText = "Бренд";
            dgvDetails.Columns["retail_price"].HeaderText = "Цена";
            dgvDetails.Columns["image_path"].Visible = false;

            DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
            imgCol.Name = "ImageCol"; imgCol.HeaderText = "Фото";
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom; imgCol.Width = 100;
            dgvDetails.Columns.Add(imgCol);

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells["image_path"].Value != DBNull.Value)
                {
                    byte[] bytes = (byte[])row.Cells["image_path"].Value;
                    using (var ms = new MemoryStream(bytes))
                    {
                        row.Cells["ImageCol"].Value = Image.FromStream(ms);
                    }
                }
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

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}