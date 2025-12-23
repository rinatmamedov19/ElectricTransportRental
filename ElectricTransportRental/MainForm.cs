using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    public partial class MainForm : Form
    {
        public List<ElectricVehicle> Vehicles { get; set; }
        public List<Rental> Rentals { get; set; }
        public List<User> Users { get; set; }
        public User CurrentUser { get; set; }

        // Кнопки управления для полноэкранного режима
        private Button btnExitFullscreen;
        private Button btnBackToStart;
        private bool fullscreenControlsAdded = false;

        public MainForm()
        {
            InitializeComponent();

            // Настройка полноэкранного режима
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            Vehicles = new List<ElectricVehicle>();
            Rentals = new List<Rental>();
            Users = new List<User>();
            CurrentUser = null;

            InitializeData();
            LoadVehiclesToList();
            UpdateUserInterface();

            // Подписываемся на событие загрузки формы
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Добавляем кнопки управления после полной загрузки формы
            AddFullscreenControls();
            SetupLayout();
        }

        private void AddFullscreenControls()
        {
            if (fullscreenControlsAdded) return;

            // Кнопка выхода
            btnExitFullscreen = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(50, 50),
                FlatAppearance = { BorderSize = 0 },
                Name = "btnExitFullscreen"
            };
            btnExitFullscreen.Click += (s, e) => {
                if (MessageBox.Show("Выйти из приложения?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Exit();
                }
            };

            // Кнопка назад
            btnBackToStart = new Button
            {
                Text = "←",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(50, 50),
                FlatAppearance = { BorderSize = 0 },
                Name = "btnBackToStart"
            };
            btnBackToStart.Click += (s, e) => {
                if (MessageBox.Show("Вернуться к выбору роли?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };

            this.Controls.Add(btnExitFullscreen);
            this.Controls.Add(btnBackToStart);

            // Поднимаем кнопки над другими элементами
            btnExitFullscreen.BringToFront();
            btnBackToStart.BringToFront();

            fullscreenControlsAdded = true;
        }

        private void SetupLayout()
        {
            if (!fullscreenControlsAdded) return;

            int screenWidth = this.ClientSize.Width;
            int screenHeight = this.ClientSize.Height;

            // Кнопки управления (проверяем, что они существуют)
            if (btnExitFullscreen != null)
                btnExitFullscreen.Location = new Point(screenWidth - 60, 10);

            if (btnBackToStart != null)
                btnBackToStart.Location = new Point(screenWidth - 120, 10);

            // Header
            panelHeader.Location = new Point(0, 0);
            panelHeader.Size = new Size(screenWidth, 100);

            // Увеличиваем шрифт заголовка в зависимости от размера экрана
            if (screenWidth > 1400)
                lblTitle.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            else if (screenWidth > 1000)
                lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            else
                lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);

            // Панель транспорта
            int panelWidth = screenWidth / 2 - 60;
            int panelVehiclesHeight = screenHeight - 200;

            panelVehicles.Location = new Point(40, 120);
            panelVehicles.Size = new Size(panelWidth, panelVehiclesHeight);

            // Список транспорта
            listVehicles.Location = new Point(20, 60);
            listVehicles.Size = new Size(panelWidth - 40, panelVehiclesHeight - 80);

            // Панель пользователя
            panelUser.Location = new Point(screenWidth / 2 + 20, 120);
            panelUser.Size = new Size(panelWidth, 180);

            // Панель действий
            panelActions.Location = new Point(screenWidth / 2 + 20, 320);
            panelActions.Size = new Size(panelWidth, screenHeight - 400);

            // Расположение кнопок внутри панели действий
            int buttonWidth = panelWidth - 40;
            btnRent.Location = new Point(20, 20);
            btnRent.Size = new Size(buttonWidth, 60);

            btnRegister.Location = new Point(20, 100);
            btnRegister.Size = new Size(buttonWidth, 60);

            btnPayment.Location = new Point(20, 180);
            btnPayment.Size = new Size(buttonWidth, 60);

            // Balance label
            lblBalance.Location = new Point(40, screenHeight - 60);
            lblBalance.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        }

        private void InitializeData()
        {
            Vehicles = new List<ElectricVehicle>
            {
                new ElectricVehicle { Id = 1, Name = "Xiaomi Pro", Type = "Самокат", PricePerMinute = 5.0m, IsAvailable = true },
                new ElectricVehicle { Id = 2, Name = "Ninebot Max", Type = "Самокат", PricePerMinute = 6.0m, IsAvailable = true },
                new ElectricVehicle { Id = 3, Name = "Smart Bike", Type = "Велосипед", PricePerMinute = 8.0m, IsAvailable = true },
                new ElectricVehicle { Id = 4, Name = "Segway Ninebot", Type = "Сигвей", PricePerMinute = 10.0m, IsAvailable = true },
                new ElectricVehicle { Id = 5, Name = "Xiaomi M365", Type = "Самокат", PricePerMinute = 4.5m, IsAvailable = true },
                new ElectricVehicle { Id = 6, Name = "Smart Wheel", Type = "Моноколесо", PricePerMinute = 12.0m, IsAvailable = true }
            };

            Rentals = new List<Rental>();
            Users = new List<User>();
            CurrentUser = null;

            UpdateUserInterface();
        }

        private void LoadVehiclesToList()
        {
            listVehicles.Items.Clear();
            foreach (var vehicle in Vehicles)
            {
                string status = vehicle.IsAvailable ? "✅ Доступен" : "❌ Занят";
                listVehicles.Items.Add($"{vehicle.Name} ({vehicle.Type}) - {vehicle.PricePerMinute} руб/мин - {status}");
            }
        }

        private void UpdateUserInterface()
        {
            if (CurrentUser == null)
            {
                lblWelcome.Text = "Зарегистрируйтесь для начала аренды";
                btnRent.Enabled = false;
                btnPayment.Enabled = false;
                lblBalance.Visible = false;
            }
            else
            {
                lblWelcome.Text = $"Добро пожаловать, {CurrentUser.Username}!\nБаланс: {CurrentUser.Balance:F2} руб";
                btnRent.Enabled = true;
                btnPayment.Enabled = true;
                lblBalance.Text = $"Баланс: {CurrentUser.Balance:F2} руб";
                lblBalance.Visible = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegistrationForm(this);
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                UpdateUserInterface();
                if (CurrentUser != null)
                {
                    MessageBox.Show($"Добро пожаловать, {CurrentUser.FirstName} {CurrentUser.LastName}!",
                        "Регистрация завершена",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала зарегистрируйтесь!", "Ошибка");
                return;
            }

            var paymentForm = new PaymentForm(this);
            paymentForm.ShowDialog();
            UpdateUserInterface();
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала зарегистрируйтесь!", "Ошибка");
                return;
            }

            if (listVehicles.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите транспорт для аренды!", "Ошибка");
                return;
            }

            var selectedVehicle = Vehicles[listVehicles.SelectedIndex];

            if (!selectedVehicle.IsAvailable)
            {
                MessageBox.Show("Этот транспорт уже арендован!", "Ошибка");
                return;
            }

            if (CurrentUser.Balance < selectedVehicle.PricePerMinute * 5)
            {
                MessageBox.Show("Недостаточно средств на балансе!", "Ошибка");
                return;
            }

            var rentalForm = new RentalForm(this, selectedVehicle);
            rentalForm.ShowDialog();

            LoadVehiclesToList();
            UpdateUserInterface();
        }

        private void listVehicles_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRent.Enabled = (listVehicles.SelectedIndex != -1 && CurrentUser != null);
        }

        public void UpdateBalanceInfo()
        {
            if (CurrentUser != null)
            {
                lblBalance.Text = $"Баланс: {CurrentUser.Balance:F2} руб";
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (fullscreenControlsAdded)
            {
                SetupLayout();
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                if (btnBackToStart != null)
                    btnBackToStart.PerformClick();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Освобождаем ресурсы кнопок
            if (btnExitFullscreen != null)
            {
                btnExitFullscreen.Dispose();
            }
            if (btnBackToStart != null)
            {
                btnBackToStart.Dispose();
            }
        }
    }
}