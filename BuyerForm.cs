using System;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class BuyerForm : Form
    {
        public BuyerForm()
        {
            InitializeComponent();

            this.FormClosing += BuyerForm_FormClosing;
        }

        /// <summary>
        /// Обеспечивает корректное завершение приложения при закрытии главного меню через крестик.
        /// </summary>
        private void BuyerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                SessionManager.StopTracking();
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        /// <summary>
        /// Открывает форму просмотра заказов.
        /// </summary>
        private void button4_Click(object sender, EventArgs e)
        {
            new OrderForm().Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму просмотра товаров с ограниченными правами (без редактирования).
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            new ProductForm(false).Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму просмотра склада.
        /// </summary>
        private void button5_Click(object sender, EventArgs e)
        {
            new StockForm().Show();
            this.Close();
        }

        /// <summary>
        /// Выполняет выход из учетной записи и возвращает на форму авторизации.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            SessionManager.StopTracking();
            new LoginForm().Show();
            this.Hide();
        }

        private void BuyerForm_Load(object sender, EventArgs e)
        {

        }
    }
}