using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class OrderCompositionForm : Form
    {
        public List<BukketForm.CartItem> Items { get; set; } = new List<BukketForm.CartItem>();
        public decimal FinalTotal { get; private set; }
        public decimal FinalDiscount { get; private set; }

        public OrderCompositionForm(List<BukketForm.CartItem> existingItems)
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dgvItems);
            if (existingItems != null) Items = new List<BukketForm.CartItem>(existingItems);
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

        private void LoadProductsToCombo()
        {
            DataTable dt = DbHelper.ExecuteQuery("SELECT id, name, retail_price, image_path FROM products");
            cmbProducts.DataSource = dt;
            cmbProducts.DisplayMember = "name";
            cmbProducts.ValueMember = "id";
        }

        private void UpdateGrid()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = Items;

            if (dgvItems.Columns["ProductId"] != null) dgvItems.Columns["ProductId"].Visible = false;
            if (dgvItems.Columns["ProductName"] != null) dgvItems.Columns["ProductName"].HeaderText = "Наименование";
            if (dgvItems.Columns["Quantity"] != null) dgvItems.Columns["Quantity"].HeaderText = "Кол-во";
            if (dgvItems.Columns["Price"] != null) { dgvItems.Columns["Price"].HeaderText = "Цена"; dgvItems.Columns["Price"].DefaultCellStyle.Format = "F2"; }
            if (dgvItems.Columns["Total"] != null) { dgvItems.Columns["Total"].HeaderText = "Сумма"; dgvItems.Columns["Total"].DefaultCellStyle.Format = "F2"; }

            if (!dgvItems.Columns.Contains("Фото"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "Фото"; imgCol.HeaderText = "Фото";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom; imgCol.Width = 60;
                dgvItems.Columns.Add(imgCol);
            }

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                var item = (BukketForm.CartItem)row.DataBoundItem;
                if (item.ImageBytes != null && item.ImageBytes.Length > 0)
                {
                    using (var ms = new MemoryStream(item.ImageBytes))
                    {
                        row.Cells["Фото"].Value = Image.FromStream(ms);
                    }
                }
            }

            decimal total = 0;
            foreach (var item in Items) total += item.Total;

            decimal discountPercent = 0;
            if (total >= 10000) discountPercent = 20;
            else if (total >= 5000) discountPercent = 10;
            else if (total >= 2000) discountPercent = 5;

            FinalTotal = total;
            FinalDiscount = total * (discountPercent / 100);
            decimal amountToPay = FinalTotal - FinalDiscount;

            lblTotal.Text = $"Сумма: {FinalTotal:F2} | Скидка: {FinalDiscount:F2} | Итого: {amountToPay:F2}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem == null) return;
            DataRowView row = (DataRowView)cmbProducts.SelectedItem;
            int id = Convert.ToInt32(row["id"]);
            decimal price = Convert.ToDecimal(row["retail_price"]);
            int qty = (int)numQty.Value;

            var existing = Items.Find(c => c.ProductId == id);
            if (existing != null) existing.Quantity += qty;
            else Items.Add(new BukketForm.CartItem
            {
                ProductId = id,
                ProductName = row["name"].ToString(),
                Quantity = qty,
                Price = price,
                ImageBytes = row["image_path"] != DBNull.Value ? (byte[])row["image_path"] : null
            });
            UpdateGrid();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                var item = (BukketForm.CartItem)dgvItems.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Удалить {item.ProductName} из заказа?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Items.Remove(item);
                    UpdateGrid();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Items.Count == 0) { MessageBox.Show("Заказ не может быть пустым!"); return; }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}