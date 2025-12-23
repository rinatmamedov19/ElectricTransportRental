using System;
using System.Linq;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    public partial class AdminForm : Form
    {
        private MainForm mainForm;

        public AdminForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            LoadAdminData();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoadAdminData()
        {
            // Загружаем данные о транспорте
            LoadVehiclesData();

            // Загружаем данные о пользователях
            LoadUsersData();

            // Загружаем историю аренд
            LoadRentalsData();

            // Обновляем статистику
            UpdateStatistics();
        }

        private void LoadVehiclesData()
        {
            dataGridViewVehicles.Rows.Clear();

            // Если колонок нет - создаем их
            if (dataGridViewVehicles.Columns.Count == 0)
            {
                dataGridViewVehicles.Columns.Add("Id", "ID");
                dataGridViewVehicles.Columns.Add("Name", "Название");
                dataGridViewVehicles.Columns.Add("Type", "Тип");
                dataGridViewVehicles.Columns.Add("Price", "Цена (руб/мин)");
                dataGridViewVehicles.Columns.Add("Available", "Доступен");
            }

            // Заполняем данными
            foreach (var vehicle in mainForm.Vehicles)
            {
                dataGridViewVehicles.Rows.Add(
                    vehicle.Id,
                    vehicle.Name,
                    vehicle.Type,
                    vehicle.PricePerMinute.ToString("F2"),
                    vehicle.IsAvailable ? "Да" : "Нет"
                        );
            }
        }

        private void LoadUsersData()
        {
            dataGridViewUsers.Rows.Clear();

            if (dataGridViewUsers.Columns.Count == 0)
            {
                dataGridViewUsers.Columns.Add("Id", "ID");
                dataGridViewUsers.Columns.Add("Name", "Имя");
                dataGridViewUsers.Columns.Add("Email", "Email");
                dataGridViewUsers.Columns.Add("Phone", "Телефон");
                dataGridViewUsers.Columns.Add("Balance", "Баланс");
            }

            foreach (var user in mainForm.Users)
            {
                dataGridViewUsers.Rows.Add(
                    user.Id,
                    $"{user.FirstName} {user.LastName}",
                    user.Email,
                    user.Phone,
                    user.Balance.ToString("F2")
                        );
            }
        }

        private void LoadRentalsData()
        {
            dataGridViewRentals.Rows.Clear();

            // Если колонок нет - добавляем их
            if (dataGridViewRentals.Columns.Count == 0)
            {
                dataGridViewRentals.Columns.Add("Id", "ID");
                dataGridViewRentals.Columns.Add("User", "Пользователь");
                dataGridViewRentals.Columns.Add("Vehicle", "Транспорт");
                dataGridViewRentals.Columns.Add("Start", "Начало");
                dataGridViewRentals.Columns.Add("End", "Конец");
                dataGridViewRentals.Columns.Add("Duration", "Длительность");
                dataGridViewRentals.Columns.Add("Cost", "Стоимость");
            }

            // Теперь заполняем данные
            foreach (var rental in mainForm.Rentals)
            {
                string userName = "Неизвестно";
                if (rental.User != null)
                {
                    // Исправьте опечатку: firstName → FirstName
                    userName = $"{rental.User.FirstName} {rental.User.LastName}";
                }

                string vehicleName = rental.Vehicle != null ? rental.Vehicle.Name : "Неизвестно";

                dataGridViewRentals.Rows.Add(
                    rental.Id,
                    userName,
                    vehicleName,
                    rental.StartTime.ToString("dd.MM.yyyy HH:mm"),
                    rental.EndTime.ToString("dd.MM.yyyy HH:mm"),
                    rental.Duration.ToString(@"hh\:mm\:ss"),
                    rental.TotalCost.ToString("F2")
                        );
            }
        }

        private void UpdateStatistics()
        {
            lblTotalUsers.Text = $"Всего пользователей: {mainForm.Users.Count}";
            lblTotalVehicles.Text = $"Всего транспорта: {mainForm.Vehicles.Count}";

            int activeRentals = mainForm.Vehicles.Count(v => !v.IsAvailable);
            lblActiveRentals.Text = $"Активных аренд: {activeRentals}";

            decimal totalRevenue = mainForm.Rentals.Sum(r => r.TotalCost);
            lblTotalRevenue.Text = $"Общая выручка: {totalRevenue:F2} руб";
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            // Простое добавление транспорта без отдельной формы
            using (var inputForm = new Form())
            {
                inputForm.Text = "Добавить транспорт";
                inputForm.Size = new System.Drawing.Size(350, 250);
                inputForm.StartPosition = FormStartPosition.CenterScreen;

                var lblName = new Label { Text = "Название:", Location = new System.Drawing.Point(20, 20) };
                var txtName = new TextBox { Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(290, 25) };
                txtName.Text = "Новый транспорт";

                var lblType = new Label { Text = "Тип:", Location = new System.Drawing.Point(20, 80) };
                var cmbType = new ComboBox { Location = new System.Drawing.Point(20, 105), Size = new System.Drawing.Size(290, 25) };
                cmbType.Items.AddRange(new string[] { "Самокат", "Велосипед", "Сигвей", "Моноколесо" });
                cmbType.SelectedIndex = 0;

                var lblPrice = new Label { Text = "Цена за минуту (руб):", Location = new System.Drawing.Point(20, 140) };
                var txtPrice = new TextBox { Location = new System.Drawing.Point(20, 165), Size = new System.Drawing.Size(290, 25) };
                txtPrice.Text = "5.0";

                var btnOK = new Button
                {
                    Text = "Добавить",
                    Location = new System.Drawing.Point(20, 200),
                    Size = new System.Drawing.Size(140, 30),
                    DialogResult = DialogResult.OK
                };

                var btnCancel = new Button
                {
                    Text = "Отмена",
                    Location = new System.Drawing.Point(170, 200),
                    Size = new System.Drawing.Size(140, 30),
                    DialogResult = DialogResult.Cancel
                };

                inputForm.Controls.AddRange(new Control[] {
                    lblName, txtName, lblType, cmbType, lblPrice, txtPrice, btnOK, btnCancel
                });

                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    if (decimal.TryParse(txtPrice.Text, out decimal price))
                    {
                        var newVehicle = new ElectricVehicle
                        {
                            Id = mainForm.Vehicles.Count + 1,
                            Name = txtName.Text,
                            Type = cmbType.Text,
                            PricePerMinute = price,
                            IsAvailable = true
                        };

                        mainForm.Vehicles.Add(newVehicle);
                        LoadVehiclesData();
                        UpdateStatistics();

                        MessageBox.Show($"Транспорт '{newVehicle.Name}' добавлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnEditVehicle_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите транспорт для редактирования!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = dataGridViewVehicles.SelectedRows[0].Index;
            if (selectedIndex < 0 || selectedIndex >= mainForm.Vehicles.Count)
                return;

            var vehicle = mainForm.Vehicles[selectedIndex];

            // Простое редактирование без отдельной формы
            using (var inputForm = new Form())
            {
                inputForm.Text = "Редактировать транспорт";
                inputForm.Size = new System.Drawing.Size(350, 250);
                inputForm.StartPosition = FormStartPosition.CenterScreen;

                var lblName = new Label { Text = "Название:", Location = new System.Drawing.Point(20, 20) };
                var txtName = new TextBox { Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(290, 25) };
                txtName.Text = vehicle.Name;

                var lblType = new Label { Text = "Тип:", Location = new System.Drawing.Point(20, 80) };
                var cmbType = new ComboBox { Location = new System.Drawing.Point(20, 105), Size = new System.Drawing.Size(290, 25) };
                cmbType.Items.AddRange(new string[] { "Самокат", "Велосипед", "Сигвей", "Моноколесо" });
                cmbType.Text = vehicle.Type;

                var lblPrice = new Label { Text = "Цена за минуту (руб):", Location = new System.Drawing.Point(20, 140) };
                var txtPrice = new TextBox { Location = new System.Drawing.Point(20, 165), Size = new System.Drawing.Size(290, 25) };
                txtPrice.Text = vehicle.PricePerMinute.ToString("F2");

                var btnSave = new Button
                {
                    Text = "Сохранить",
                    Location = new System.Drawing.Point(20, 200),
                    Size = new System.Drawing.Size(140, 30),
                    DialogResult = DialogResult.OK
                };

                var btnCancel = new Button
                {
                    Text = "Отмена",
                    Location = new System.Drawing.Point(170, 200),
                    Size = new System.Drawing.Size(140, 30),
                    DialogResult = DialogResult.Cancel
                };

                inputForm.Controls.AddRange(new Control[] {
                    lblName, txtName, lblType, cmbType, lblPrice, txtPrice, btnSave, btnCancel
                });

                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    if (decimal.TryParse(txtPrice.Text, out decimal price))
                    {
                        vehicle.Name = txtName.Text;
                        vehicle.Type = cmbType.Text;
                        vehicle.PricePerMinute = price;

                        LoadVehiclesData();

                        MessageBox.Show("Данные обновлены!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnDeleteVehicle_Click(object sender, EventArgs e)
        {
            if (dataGridViewVehicles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите транспорт для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedIndex = dataGridViewVehicles.SelectedRows[0].Index;
            if (selectedIndex < 0 || selectedIndex >= mainForm.Vehicles.Count)
                return;

            var vehicle = mainForm.Vehicles[selectedIndex];

            var result = MessageBox.Show($"Вы уверены, что хотите удалить '{vehicle.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                mainForm.Vehicles.RemoveAt(selectedIndex);
                LoadVehiclesData();
                UpdateStatistics();
                MessageBox.Show("Транспорт успешно удален!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAdminData();
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FilterIndex = 1,
                RestoreDirectory = true,
                FileName = $"Отчет_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var writer = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("=== ОТЧЕТ СИСТЕМЫ АРЕНДЫ ЭЛЕКТРОТРАНСПОРТА ===");
                        writer.WriteLine($"Дата генерации: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                        writer.WriteLine();
                        writer.WriteLine("СТАТИСТИКА:");
                        writer.WriteLine($"Всего пользователей: {mainForm.Users.Count}");
                        writer.WriteLine($"Всего транспорта: {mainForm.Vehicles.Count}");
                        writer.WriteLine($"Активных аренд: {mainForm.Vehicles.Count(v => !v.IsAvailable)}");
                        writer.WriteLine($"Общая выручка: {mainForm.Rentals.Sum(r => r.TotalCost):F2} руб");
                        writer.WriteLine();
                        writer.WriteLine("ИСТОРИЯ АРЕНД:");
                        writer.WriteLine("------------------------------------------------");

                        foreach (var rental in mainForm.Rentals)
                        {
                            writer.WriteLine($"ID: {rental.Id}");
                            writer.WriteLine($"Пользователь: {rental.User?.FirstName} {rental.User?.LastName}");
                            writer.WriteLine($"Транспорт: {rental.Vehicle?.Name}");
                            writer.WriteLine($"Начало: {rental.StartTime:dd.MM.yyyy HH:mm}");
                            writer.WriteLine($"Конец: {rental.EndTime:dd.MM.yyyy HH:mm}");
                            writer.WriteLine($"Длительность: {rental.Duration:hh\\:mm\\:ss}");
                            writer.WriteLine($"Стоимость: {rental.TotalCost:F2} руб");
                            writer.WriteLine("------------------------------------------------");
                        }
                    }

                    MessageBox.Show("Отчет успешно экспортирован!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Настройка DataGridView
            dataGridViewVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}