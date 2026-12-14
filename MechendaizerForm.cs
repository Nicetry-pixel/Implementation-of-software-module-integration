using System;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class MechendaizerForm : Form
    {
        public MechendaizerForm()
        {
            InitializeComponent();

        }

        /// <summary>
        /// Обеспечивает корректное завершение приложения при закрытии главного меню через крестик.
        /// </summary>
        private void MechendaizerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                SessionManager.StopTracking();
                Application.Exit();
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
        /// Открывает форму управления товарами (с правами на добавление и редактирование).
        /// </summary>
        private void button3_Click(object sender, EventArgs e)
        {
            new ProductForm(true).Show();
            this.Hide();
        }

        /// <summary>
        /// Открывает форму учета склада.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            new StockForm().Show();
            this.Hide();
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

        private void button5_Click(object sender, EventArgs e)
        {
            SessionManager.StopTracking();
            new CatalogForm().Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            WriteOffForm write = new WriteOffForm();

            write.Show();

            this.Hide();
        }
    }
}