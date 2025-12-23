using System;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    public partial class PaymentForm : Form
    {
        private MainForm mainForm;

        public PaymentForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            UpdateBalanceInfo();
            this.txtAmount.Focus();
        }

        private void UpdateBalanceInfo()
        {
            if (mainForm.CurrentUser != null)
            {
                lblCurrentBalance.Text = $"Текущий баланс: {mainForm.CurrentUser.Balance:F2} руб";
            }
        }

        private void btnAddBalance_Click(object sender, EventArgs e)
        {
            ProcessPayment();
        }

        private void ProcessPayment()
        {
            if (mainForm.CurrentUser == null)
            {
                MessageBox.Show("Сначала зарегистрируйтесь!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Введите сумму для пополнения!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAmount.Focus();
                return;
            }

            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                if (amount <= 0)
                {
                    MessageBox.Show("Сумма должна быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmount.Focus();
                    return;
                }

                if (amount > 100000)
                {
                    MessageBox.Show("Сумма не может превышать 100 000 руб!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmount.Focus();
                    return;
                }

                // Пополняем баланс
                mainForm.CurrentUser.Balance += amount;
                UpdateBalanceInfo();

                MessageBox.Show($"Баланс успешно пополнен на {amount:F2} руб!\nНовый баланс: {mainForm.CurrentUser.Balance:F2} руб",
                    "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmount.Focus();
            }
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, запятую, точку и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Заменяем точку на запятую
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Проверяем, что запятая только одна
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }

            // Обработка Enter
            if (e.KeyChar == (char)Keys.Enter)
            {
                ProcessPayment();
                e.Handled = true;
            }
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            // Фокусируемся на поле ввода суммы
            txtAmount.Focus();
        }
    }
}