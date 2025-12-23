using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ElectricTransportRental;

namespace ElectricTransportRental
{
    public partial class RegistrationForm : Form
    {
        private MainForm mainForm;
        public RegistrationForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Добавляем обработчики событий для навигации по Enter
            this.txtFirstName.KeyDown += TxtFirstName_KeyDown;
            this.txtLastName.KeyDown += TxtLastName_KeyDown;
            this.txtEmail.KeyDown += TxtEmail_KeyDown;
            this.txtPhone.KeyDown += TxtPhone_KeyDown;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
        string.IsNullOrWhiteSpace(txtLastName.Text) ||
        string.IsNullOrWhiteSpace(txtEmail.Text) ||
        string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка email
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверка телефона
            if (!IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Введите корректный номер телефона", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Проверяем, что список Users инициализирован
                if (mainForm.Users == null)
                {
                    mainForm.Users = new List<User>();
                }

                // Создаем нового пользователя
                User newUser = new User
                {
                    Id = mainForm.Users.Count + 1,
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = FormatPhone(txtPhone.Text.Trim()),
                    Balance = 0.0m
                };

                // Сохраняем пользователя в список главной формы
                mainForm.Users.Add(newUser);

                // Устанавливаем текущего пользователя
                mainForm.CurrentUser = newUser;

                MessageBox.Show("Регистрация успешно завершена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Устанавливаем DialogResult и закрываем форму
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            return digits.Length >= 10;
        }

        private string FormatPhone(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length == 11 && digits.StartsWith("8"))
            {
                return $"+7{digits.Substring(1)}";
            }
            return digits;
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            txtFirstName.Focus();
        }

        // Обработчики нажатия Enter
        private void TxtFirstName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtLastName.Focus();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        private void TxtLastName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtEmail.Focus();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        private void TxtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPhone.Focus();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        private void TxtPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnRegister.PerformClick();
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}