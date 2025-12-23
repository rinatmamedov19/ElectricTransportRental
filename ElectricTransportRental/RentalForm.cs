using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ElectricTransportRental
{
    public partial class RentalForm : Form
    {
        private MainForm mainForm;
        private ElectricVehicle vehicle;
        private DateTime startTime;
        private TimeSpan rentalDuration;
        private decimal totalCost;

        // Для карты
     
        private Point vehiclePosition;
        private Random random = new Random();
        private Bitmap mapBackground;
        private Point[] parkingSpots;
        private Point[] movementPath;
        private int currentPathIndex = 0;
        private bool isMoving = false;
        private float vehicleAngle = 0f;

        // Статистика
        private float distanceTraveled = 0f;
        private int speed = 0;

        public RentalForm(MainForm mainForm, ElectricVehicle vehicle)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            this.vehicle = vehicle;
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Основная информация о транспорте
            lblVehicleName.Text = vehicle.Name;
            lblVehicleType.Text = $"Тип: {vehicle.Type}";
            lblPricePerMinute.Text = $"Цена: {vehicle.PricePerMinute:F2} руб/мин";

            // Иконка транспорта
            SetVehicleIcon();

            // Настройка кнопок
            btnEndRental.Enabled = false;

            // Инициализация карты
            InitializeMap();

            // Обновление информации
            UpdateRentalInfo();

            // Настройка статистики
            lblStatus.Text = "На парковке";
            lblStatus.ForeColor = Color.Blue;
            lblSpeed.Text = "Скорость: 0 км/ч";
            lblDistance.Text = "Дистанция: 0.0 км";
        }

        private void SetVehicleIcon()
        {
            try
            {
                // Создаем красивую иконку транспорта
                Bitmap icon = new Bitmap(80, 80);
                using (Graphics g = Graphics.FromImage(icon))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Градиентный фон
                    Rectangle rect = new Rectangle(0, 0, 80, 80);
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        rect,
                        Color.FromArgb(0, 123, 255),
                        Color.FromArgb(0, 86, 214),
                        45f))
                    {
                        g.FillEllipse(brush, rect);
                    }

                    // Обводка
                    g.DrawEllipse(new Pen(Color.White, 3), rect);

                    // Иконка транспорта
                    string vehicleIcon = GetVehicleEmoji();
                    using (Font iconFont = new Font("Segoe UI", 28))
                    using (Brush textBrush = new SolidBrush(Color.White))
                    {
                        SizeF textSize = g.MeasureString(vehicleIcon, iconFont);
                        g.DrawString(vehicleIcon, iconFont, textBrush,
                            40 - textSize.Width / 2,
                            40 - textSize.Height / 2);
                    }
                }

                picVehicle.Image = icon;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка создания иконки: {ex.Message}");
                // Простая иконка на случай ошибки
                picVehicle.BackColor = Color.Blue;
            }
        }

        private string GetVehicleEmoji()
        {
            string type = vehicle.Type.ToLower();
            switch (type)
            {
                case "самокат":
                    return "🛴";
                case "велосипед":
                    return "🚲";
                case "сигвей":
                    return "🛹";
                case "моноколесо":
                    return "🌀";
                case "электромотоцикл":
                    return "🏍️";
                default:
                    return "🚗";
            }
        }

        private void InitializeMap()
        {
            try
            {
                // Размер карты
                int mapSize = 400;

                // Создаем парковочные места
                parkingSpots = new Point[]
                {
                    new Point(50, 50),
                    new Point(mapSize - 50, 50),
                    new Point(50, mapSize - 50),
                    new Point(mapSize - 50, mapSize - 50),
                    new Point(mapSize / 2, mapSize / 2)
                };

                // Создаем путь движения
                movementPath = CreateCircularPath(mapSize / 2, mapSize / 2, 120, 20);

                // Начальная позиция - случайная парковка
                vehiclePosition = parkingSpots[random.Next(parkingSpots.Length)];

                // Создаем фон карты
                CreateMapBackground(mapSize);

                // Настройка PictureBox для карты
                picMap.Size = new Size(mapSize, mapSize);
                picMap.BackColor = Color.FromArgb(245, 245, 245);

                // Начальная отрисовка карты
                DrawMap();

                // Настройка таймера карты
                mapTimer = new Timer();
                mapTimer.Interval = 100; // 100ms для плавной анимации
                mapTimer.Tick += MapTimer_Tick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации карты: {ex.Message}", "Ошибка");
            }
        }

        private Point[] CreateCircularPath(int centerX, int centerY, int radius, int points)
        {
            Point[] path = new Point[points];
            for (int i = 0; i < points; i++)
            {
                double angle = 2 * Math.PI * i / points;
                int x = centerX + (int)(radius * Math.Cos(angle));
                int y = centerY + (int)(radius * Math.Sin(angle));

                // Добавляем небольшую случайность
                x += random.Next(-20, 20);
                y += random.Next(-20, 20);

                path[i] = new Point(x, y);
            }
            return path;
        }

        private void CreateMapBackground(int size)
        {
            try
            {
                mapBackground = new Bitmap(size, size);
                using (Graphics g = Graphics.FromImage(mapBackground))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Фон карты
                    g.Clear(Color.FromArgb(230, 240, 255));

                    // Рисуем дороги
                    DrawRoads(g, size);

                    // Рисуем парковки
                    DrawParkings(g);

                    // Рисуем здания
                    DrawBuildings(g, size);

                    // Сетка
                    using (Pen gridPen = new Pen(Color.FromArgb(200, 230, 255), 1))
                    {
                        for (int i = 0; i <= size; i += 50)
                        {
                            g.DrawLine(gridPen, i, 0, i, size);
                            g.DrawLine(gridPen, 0, i, size, i);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания фона карты: {ex.Message}", "Ошибка");
            }
        }

        private void DrawRoads(Graphics g, int size)
        {
            using (Pen roadPen = new Pen(Color.FromArgb(80, 80, 80), 8))
            {
                // Круговая дорога
                g.DrawEllipse(roadPen, 40, 40, size - 80, size - 80);

                // Диагональные дороги
                g.DrawLine(roadPen, 0, 0, size, size);
                g.DrawLine(roadPen, size, 0, 0, size);

                // Вертикальная и горизонтальная
                g.DrawLine(roadPen, size / 2, 0, size / 2, size);
                g.DrawLine(roadPen, 0, size / 2, size, size / 2);
            }
        }

        private void DrawParkings(Graphics g)
        {
            foreach (var spot in parkingSpots)
            {
                // Фон парковки
                g.FillRectangle(Brushes.LightGray, spot.X - 15, spot.Y - 15, 30, 30);
                g.DrawRectangle(Pens.DarkGray, spot.X - 15, spot.Y - 15, 30, 30);

                // Буква P
                using (Font pFont = new Font("Arial", 12, FontStyle.Bold))
                {
                    g.DrawString("P", pFont, Brushes.Blue, spot.X - 6, spot.Y - 12);
                }

                // Количество мест
                using (Font spotsFont = new Font("Arial", 7))
                {
                    g.DrawString("5 мест", spotsFont, Brushes.DarkGreen, spot.X - 12, spot.Y + 5);
                }
            }
        }

        private void DrawBuildings(Graphics g, int size)
        {
            // Здание 1 (слева вверху)
            g.FillRectangle(new SolidBrush(Color.SaddleBrown), 80 - 25, 80 - 25, 50, 50);
            g.DrawRectangle(Pens.Black, 80 - 25, 80 - 25, 50, 50);

            // Окна
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(Brushes.Yellow, 80 - 20 + i * 10, 80 - 20 + j * 10, 6, 6);
                }
            }

            // Здание 2 (справа вверху)
            g.FillRectangle(new SolidBrush(Color.DarkSlateGray), (size - 80) - 25, 80 - 25, 50, 50);
            g.DrawRectangle(Pens.Black, (size - 80) - 25, 80 - 25, 50, 50);

            // Окна
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    g.FillRectangle(Brushes.Yellow, (size - 80) - 20 + i * 10, 80 - 20 + j * 10, 6, 6);
                }
            }
        }

        private void DrawMap()
        {
            if (picMap == null || mapBackground == null) return;

            try
            {
                Bitmap currentMap = new Bitmap(mapBackground);
                using (Graphics g = Graphics.FromImage(currentMap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    // Рисуем след движения
                    if (isMoving && currentPathIndex > 0)
                    {
                        DrawMovementTrail(g);
                    }

                    // Рисуем транспорт
                    DrawVehicleOnMap(g);
                }

                picMap.Image = currentMap;
                picMap.Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отрисовки карты: {ex.Message}");
            }
        }

        private void DrawMovementTrail(Graphics g)
        {
            using (Pen trailPen = new Pen(Color.FromArgb(100, 255, 200, 100), 3))
            {
                for (int i = 1; i <= Math.Min(currentPathIndex, movementPath.Length - 1); i++)
                {
                    Point prev = movementPath[i - 1];
                    Point curr = movementPath[i];
                    g.DrawLine(trailPen, prev, curr);
                }
            }
        }

        private void DrawVehicleOnMap(Graphics g)
        {
            // Корпус транспорта
            g.FillEllipse(new SolidBrush(Color.Red),
                vehiclePosition.X - 15, vehiclePosition.Y - 15, 30, 30);

            // Обводка
            g.DrawEllipse(new Pen(Color.White, 2),
                vehiclePosition.X - 15, vehiclePosition.Y - 15, 30, 30);

            // Иконка транспорта
            string vehicleIcon = GetVehicleEmoji();
            using (Font iconFont = new Font("Segoe UI", 14))
            {
                SizeF textSize = g.MeasureString(vehicleIcon, iconFont);
                g.DrawString(vehicleIcon, iconFont, Brushes.White,
                    vehiclePosition.X - textSize.Width / 2,
                    vehiclePosition.Y - textSize.Height / 2);
            }

            // Номер транспорта
            using (Font numberFont = new Font("Arial", 8, FontStyle.Bold))
            {
                g.DrawString($"#{vehicle.Id}", numberFont, Brushes.White,
                    vehiclePosition.X - 10, vehiclePosition.Y + 10);
            }
        }

        private void MapTimer_Tick(object sender, EventArgs e)
        {
            if (!isMoving) return;

            // Обновляем статистику
            UpdateStatistics();

            // Движемся по пути
            if (currentPathIndex < movementPath.Length - 1)
            {
                Point target = movementPath[currentPathIndex + 1];

                // Рассчитываем направление
                float dx = target.X - vehiclePosition.X;
                float dy = target.Y - vehiclePosition.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                // Обновляем угол поворота
                if (distance > 0)
                {
                    vehicleAngle = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
                }

                // Скорость движения
                float vehicleSpeed = GetVehicleSpeed();
                float moveDistance = vehicleSpeed * 0.5f;

                if (distance < moveDistance)
                {
                    vehiclePosition = target;
                    currentPathIndex++;
                }
                else
                {
                    float ratio = moveDistance / distance;
                    vehiclePosition.X += (int)(dx * ratio);
                    vehiclePosition.Y += (int)(dy * ratio);
                }

                // Обновляем пройденное расстояние
                distanceTraveled += moveDistance / 10f;
            }
            else
            {
                // Достигли конца пути - начинаем сначала
                currentPathIndex = 0;
                vehiclePosition = movementPath[0];
            }

            // Обновляем карту
            DrawMap();
        }

        private float GetVehicleSpeed()
        {
            string type = vehicle.Type.ToLower();
            switch (type)
            {
                case "самокат":
                    return 3.0f;
                case "велосипед":
                    return 4.0f;
                case "сигвей":
                    return 3.5f;
                case "моноколесо":
                    return 3.0f;
                case "электромотоцикл":
                    return 6.0f;
                default:
                    return 2.0f;
            }
        }

        private void UpdateStatistics()
        {
            // Случайная скорость
            speed = random.Next(15, 40);

            // Обновляем статистику на форме
            lblSpeed.Text = $"Скорость: {speed} км/ч";
            lblDistance.Text = $"Дистанция: {distanceTraveled:F1} км";
        }

        private void StartRental()
        {
            if (mainForm.CurrentUser == null)
            {
                MessageBox.Show("Сначала зарегистрируйтесь!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal minBalance = vehicle.PricePerMinute * 5;
            if (mainForm.CurrentUser.Balance < minBalance)
            {
                MessageBox.Show($"Недостаточно средств на балансе!\nМинимальный запас: {minBalance:F2} руб",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!vehicle.IsAvailable)
            {
                MessageBox.Show("Этот транспорт уже арендован!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Начало аренды
            startTime = DateTime.Now;
            timerRental.Start();
            mapTimer.Start();

            btnStartRental.Enabled = false;
            btnEndRental.Enabled = true;

            isMoving = true;
            vehicle.IsAvailable = false;

            // Визуальные изменения
            panelHeader.BackColor = Color.FromArgb(40, 167, 69);
            lblTitle.Text = "АРЕНДА АКТИВНА 🚀";
            lblStatus.Text = "В движении";
            lblStatus.ForeColor = Color.Green;

            // Сброс статистики
            distanceTraveled = 0;
            speed = 0;

            // Сообщение
            MessageBox.Show($"Аренда начата!\n\nТранспорт: {vehicle.Name}",
                "Старт аренды", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EndRental()
        {
            timerRental.Stop();
            if (mapTimer != null) mapTimer.Stop();
            isMoving = false;

            rentalDuration = DateTime.Now - startTime;
            totalCost = (decimal)rentalDuration.TotalMinutes * vehicle.PricePerMinute;

            // Минимальная оплата - 1 минута
            if (rentalDuration.TotalSeconds < 60)
            {
                totalCost = vehicle.PricePerMinute;
            }

            if (mainForm.CurrentUser.Balance < totalCost)
            {
                MessageBox.Show("Недостаточно средств!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Списание средств
            mainForm.CurrentUser.Balance -= totalCost;

            // Создание записи об аренде
            var rental = new Rental
            {
                User = mainForm.CurrentUser,
                Vehicle = vehicle,
                StartTime = startTime,
                EndTime = DateTime.Now,
                TotalCost = totalCost,
                Duration = rentalDuration
            };

            mainForm.Rentals.Add(rental);
            vehicle.IsAvailable = true;

            // Возвращаем транспорт на случайную парковку
            vehiclePosition = parkingSpots[random.Next(parkingSpots.Length)];
            currentPathIndex = 0;

            // Обновляем интерфейс
            DrawMap();
            lblStatus.Text = "На парковке";
            lblStatus.ForeColor = Color.Blue;

            // Показываем итоговую информацию
            MessageBox.Show(
                $"✅ Аренда завершена!\n\n" +
                $"Транспорт: {vehicle.Name}\n" +
                $"Время аренды: {rentalDuration:mm\\:ss}\n" +
                $"Дистанция: {distanceTraveled:F1} км\n" +
                $"Стоимость: {totalCost:F2} руб\n" +
                $"Новый баланс: {mainForm.CurrentUser.Balance:F2} руб",
                "Аренда завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private void UpdateRentalInfo()
        {
            lblRentalTime.Text = "00:00";
            lblCurrentCost.Text = "0.00 руб";
        }

        private void timerRental_Tick(object sender, EventArgs e)
        {
            rentalDuration = DateTime.Now - startTime;
            lblRentalTime.Text = $"{rentalDuration:mm\\:ss}";

            totalCost = (decimal)rentalDuration.TotalMinutes * vehicle.PricePerMinute;
            if (rentalDuration.TotalSeconds < 60) totalCost = vehicle.PricePerMinute;

            lblCurrentCost.Text = $"{totalCost:F2} руб";
        }

        private void btnStartRental_Click(object sender, EventArgs e)
        {
            StartRental();
        }

        private void btnEndRental_Click(object sender, EventArgs e)
        {
            EndRental();
        }

        private void RentalForm_Load(object sender, EventArgs e)
        {
            btnStartRental.Focus();
        }

        private void RentalForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (mapTimer != null)
            {
                mapTimer.Stop();
                mapTimer.Dispose();
            }

            timerRental.Stop();
        }

        private void btnTestMove_Click(object sender, EventArgs e)
        {
            if (!isMoving)
            {
                isMoving = true;
                if (mapTimer != null) mapTimer.Start();
                btnTestMove.Text = "⏹️ Остановить";
                btnTestMove.BackColor = Color.FromArgb(220, 53, 69);
                lblStatus.Text = "Тест движения";
                lblStatus.ForeColor = Color.Orange;
            }
            else
            {
                isMoving = false;
                if (mapTimer != null) mapTimer.Stop();
                btnTestMove.Text = "▶️ Тест движения";
                btnTestMove.BackColor = Color.FromArgb(40, 167, 69);
                lblStatus.Text = "На парковке";
                lblStatus.ForeColor = Color.Blue;
            }
        }

        private void panelMap_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}