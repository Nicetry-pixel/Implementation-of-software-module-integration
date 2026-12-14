using System;
using System.Data;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class CatalogForm : Form
    {
        public CatalogForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        /// <summary>
        /// Загружает товары из БД и создает для них карточки в FlowLayoutPanel.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear(); 

                string query = @"
                    SELECT 
                        p.name, 
                        p.description, 
                        p.retail_price, 
                        p.image_path, 
                        COALESCE(s.quantity, 0) AS quantity 
                    FROM products p
                    LEFT JOIN stock s ON p.id = s.product_id";

                DataTable dt = DbHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    string name = row["name"].ToString();
                    string desc = row["description"].ToString();
                    decimal price = Convert.ToDecimal(row["retail_price"]);
                    int quantity = Convert.ToInt32(row["quantity"]);

                    byte[] imgData = row["image_path"] as byte[];

                    ProductCardControl card = new ProductCardControl(name, desc, price, quantity, imgData);
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CatalogForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            MechendaizerForm men = new MechendaizerForm();

            men.Show();

            this.Hide();
        }
    }
}