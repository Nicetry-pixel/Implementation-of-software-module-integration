using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Electrical_Store
{
    /// <summary>
    /// Пользовательский элемент управления для отображения карточки товара с расчетом скидки.
    /// </summary>
    public partial class ProductCardControl : UserControl
    {
        public ProductCardControl(string name, string description, decimal price, int stockQuantity, byte[] imageData)
        {
            InitializeComponent();

            lblName.Text = name;
            lblDescription.Text = description;

            int discount = CalculateDiscount(stockQuantity);

            if (discount > 0)
            {
                lblDiscount.Text = $"-{discount}%";
                lblDiscount.Visible = true;

                decimal discountedPrice = price - (price * discount / 100);
                lblPrice.Text = $"{discountedPrice:C0}";
                lblPrice.ForeColor = Color.Green;
            }
            else
            {
                lblDiscount.Visible = false;
                lblPrice.Text = $"{price:C0}";
                lblPrice.ForeColor = Color.Black;
            }

            LoadProductImage(imageData);
        }

        /// <summary>
        /// Рассчитывает размер скидки в зависимости от остатка на складе.
        /// </summary>
        private int CalculateDiscount(int quantity)
        {
            if (quantity > 1000) return 20;
            if (quantity > 500) return 15;
            if (quantity > 200) return 10;
            return 0;
        }

        /// <summary>
        /// Загружает изображение из массива байт или устанавливает заглушку.
        /// </summary>
        private void LoadProductImage(byte[] imageData)
        {
            try
            {
                if (imageData != null && imageData.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox1.Image = Properties.Resources.path; 
                }
            }
            catch
            {
                pictureBox1.Image = Properties.Resources.path;
            }
        }
    }
}