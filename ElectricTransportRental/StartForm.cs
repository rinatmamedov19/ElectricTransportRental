using System;
using System.Drawing;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            
            // Настраиваем форму для полноэкранного режима
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Устанавливаем размер экрана
            this.Size = Screen.PrimaryScreen.Bounds.Size;
            
            // Устанавливаем иконки через шрифт (эмодзи) вместо картинок
            lblClientIcon.Text = "👤";
            lblAdminIcon.Text = "👑";
            
            // Настраиваем расположение элементов для полноэкранного режима
            SetupFullscreenLayout();
        }

        private void SetupFullscreenLayout()
        {
            int screenWidth = this.ClientSize.Width;
            int screenHeight = this.ClientSize.Height;
            
            // Центрируем панели выбора
            int totalWidth = panelClient.Width + panelAdmin.Width + 100; // 100px отступ
            int startX = (screenWidth - totalWidth) / 2;
            
            panelClient.Location = new Point(startX, 150);
            panelAdmin.Location = new Point(startX + panelClient.Width + 50, 150);
            
            // Выравниваем футер
            panelFooter.Location = new Point(0, screenHeight - panelFooter.Height);
            panelFooter.Size = new Size(screenWidth, panelFooter.Height);
            
            // Выравниваем заголовок
            panelHeader.Size = new Size(screenWidth, 120);
            label1.Font = new Font("Segoe UI", 36, FontStyle.Bold);
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            // Открываем главную форму клиента в полноэкранном режиме
            var mainForm = new MainForm();
            this.Hide();
            mainForm.ShowDialog();
            this.Close();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            // Проверка пароля администратора
            using (var passwordForm = new Form())
            {
                passwordForm.Text = "Вход администратора";
                passwordForm.Size = new Size(400, 200);
                passwordForm.StartPosition = FormStartPosition.CenterScreen;
                passwordForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                passwordForm.MaximizeBox = false;
                passwordForm.MinimizeBox = false;

                var lblPassword = new Label 
                { 
                    Text = "Введите пароль администратора:", 
                    Location = new Point(30, 30),
                    Size = new Size(340, 25),
                    Font = new Font("Segoe UI", 11)
                };

                var txtPassword = new TextBox
                {
                    Location = new Point(30, 60),
                    Size = new Size(340, 30),
                    Font = new Font("Segoe UI", 11),
                    PasswordChar = '*',
                    UseSystemPasswordChar = true
                };

                var btnLogin = new Button
                {
                    Text = "Войти",
                    Location = new Point(30, 100),
                    Size = new Size(165, 40),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = Color.FromArgb(111, 66, 193),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };

                var btnCancel = new Button
                {
                    Text = "Отмена",
                    Location = new Point(205, 100),
                    Size = new Size(165, 40),
                    Font = new Font("Segoe UI", 10),
                    BackColor = Color.FromArgb(108, 117, 125),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };

                passwordForm.Controls.AddRange(new Control[] { lblPassword, txtPassword, btnLogin, btnCancel });

                if (passwordForm.ShowDialog() == DialogResult.OK)
                {
                    // Простой пароль для демо (можно изменить)
                    if (txtPassword.Text == "admin123")
                    {
                        // Создаем MainForm для передачи в AdminForm
                        var mainForm = new MainForm();
                        
                        // Открываем панель администратора в полноэкранном режиме
                        var adminForm = new AdminForm(mainForm);
                        this.Hide();
                        adminForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            // Анимация появления
            this.Opacity = 0;
            timerFadeIn.Start();
        }

        private void timerFadeIn_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
                this.Opacity += 0.05;
            else
                timerFadeIn.Stop();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Добавляем возможность закрытия по Esc
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Application.Exit();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        // Обработчик изменения размера формы
        private void StartForm_SizeChanged(object sender, EventArgs e)
        {
            SetupFullscreenLayout();
        }
    }
}