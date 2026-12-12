using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Electrical_Store
{
    public partial class CheakForm : Form
    {
        private string _clientName;
        private string _checkNumber;
        private List<BukketForm.CartItem> _items;
        private decimal _total;

        public CheakForm(string clientName, string checkNumber, List<BukketForm.CartItem> items, decimal total)
        {
            InitializeComponent();
            ConfigureDataGridViewSecurity(dataGridView1);

            try
            {
                DbHelper.ExecuteNonQuery($"UPDATE orders SET status = 'delivered' WHERE order_number = '{_checkNumber}'");
            }
            catch { }

            _clientName = clientName;
            _checkNumber = checkNumber;
            _items = items;
            _total = total;

            this.FormClosing += CheakForm_FormClosing;

            label1.Text = $"ФИО Клиента: {_clientName}";
            label3.Text = $"Номер чека: {_checkNumber}";
            label8.Text = $"Общая сумма: {_total:F2} рублей";

            dataGridView1.DataSource = items;
            FormatGrid();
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

        /// <summary>
        /// Обеспечивает корректное закрытие формы по крестику.
        /// </summary>
        private void CheakForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        /// <summary>
        /// Настраивает внешний вид таблицы с составом заказа.
        /// </summary>
        private void FormatGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DefaultCellStyle.Font = new Font("Verdana", 10F, FontStyle.Regular);
            dataGridView1.RowTemplate.Height = 30;

            if (dataGridView1.Columns["ProductId"] != null) dataGridView1.Columns["ProductId"].Visible = false;
            if (dataGridView1.Columns["ProductName"] != null)
            {
                dataGridView1.Columns["ProductName"].HeaderText = "Наименование";
                dataGridView1.Columns["ProductName"].FillWeight = 50;
            }
            if (dataGridView1.Columns["Quantity"] != null)
            {
                dataGridView1.Columns["Quantity"].HeaderText = "Кол-во";
                dataGridView1.Columns["Quantity"].FillWeight = 15;
            }
            if (dataGridView1.Columns["Price"] != null)
            {
                dataGridView1.Columns["Price"].HeaderText = "Цена";
                dataGridView1.Columns["Price"].DefaultCellStyle.Format = "F2";
                dataGridView1.Columns["Price"].FillWeight = 15;
            }
            if (dataGridView1.Columns["Total"] != null)
            {
                dataGridView1.Columns["Total"].HeaderText = "Сумма";
                dataGridView1.Columns["Total"].DefaultCellStyle.Format = "F2";
                dataGridView1.Columns["Total"].FillWeight = 20;
            }
        }

        /// <summary>
        /// Формирует документ Word с чеком, сохраняет его и выводит путь к файлу без автоматического открытия Word.
        /// </summary>
        private void buttonPrint_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Word файлы (*.docx)|*.docx",
                FileName = $"Чек_{_checkNumber}.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            dynamic wordApp = null;
            dynamic doc = null;

            try
            {
                Type wordType = Type.GetTypeFromProgID("Word.Application");
                wordApp = Activator.CreateInstance(wordType);
                wordApp.Visible = false; // Скрываем Word

                doc = wordApp.Documents.Add();

                doc.Content.Text = $"ТОВАРНЫЙ ЧЕК № {_checkNumber}\n";
                doc.Content.Font.Size = 16;
                doc.Content.Font.Bold = 1;
                doc.Content.ParagraphFormat.Alignment = 1;

                doc.Content.InsertAfter($"\nКлиент: {_clientName}\nДата: {DateTime.Now:dd.MM.yyyy HH:mm}\n\n");

                dynamic table = doc.Tables.Add(doc.Range(), _items.Count + 1, 4);
                table.Borders.Enable = 1;

                table.Cell(1, 1).Range.Text = "Товар";
                table.Cell(1, 2).Range.Text = "Кол-во";
                table.Cell(1, 3).Range.Text = "Цена";
                table.Cell(1, 4).Range.Text = "Сумма";
                table.Rows[1].Range.Font.Bold = 1;

                int rowIndex = 2;
                foreach (var item in _items)
                {
                    table.Cell(rowIndex, 1).Range.Text = item.ProductName;
                    table.Cell(rowIndex, 2).Range.Text = item.Quantity.ToString();
                    table.Cell(rowIndex, 3).Range.Text = $"{item.Price:F2} руб.";
                    table.Cell(rowIndex, 4).Range.Text = $"{item.Total:F2} руб.";
                    rowIndex++;
                }

                doc.Content.InsertAfter($"\nИТОГО К ОПЛАТЕ: {_total:F2} руб.\n\nСпасибо за покупку!");

                doc.SaveAs(sfd.FileName);

                MessageBox.Show($"Чек успешно сохранен по пути:\n{sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании документа Word: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                try { if (doc != null) doc.Close(false); } catch { }
                try { if (wordApp != null) wordApp.Quit(); } catch { }
                try { if (doc != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(doc); } catch { }
                try { if (wordApp != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp); } catch { }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        /// <summary>
        /// Закрывает форму чека.
        /// </summary>
        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}