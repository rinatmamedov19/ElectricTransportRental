namespace ElectricTransportRental
{
    partial class RentalForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblVehicleName = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblPricePerMinute = new System.Windows.Forms.Label();
            this.btnStartRental = new System.Windows.Forms.Button();
            this.btnEndRental = new System.Windows.Forms.Button();
            this.lblRentalTime = new System.Windows.Forms.Label();
            this.lblCurrentCost = new System.Windows.Forms.Label();
            this.timerRental = new System.Windows.Forms.Timer(this.components);
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.picVehicle = new System.Windows.Forms.PictureBox();
            this.panelTimer = new System.Windows.Forms.Panel();
            this.lblTimerTitle = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.panelMap = new System.Windows.Forms.Panel();
            this.picMap = new System.Windows.Forms.PictureBox();
            this.lblMapTitle = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnTestMove = new System.Windows.Forms.Button();
            this.mapTimer = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).BeginInit();
            this.panelTimer.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.panelMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMap)).BeginInit();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblVehicleName
            // 
            this.lblVehicleName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblVehicleName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblVehicleName.Location = new System.Drawing.Point(20, 20);
            this.lblVehicleName.Name = "lblVehicleName";
            this.lblVehicleName.Size = new System.Drawing.Size(360, 35);
            this.lblVehicleName.TabIndex = 0;
            this.lblVehicleName.Text = "Электросамокат";
            this.lblVehicleName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVehicleType.ForeColor = System.Drawing.Color.Gray;
            this.lblVehicleType.Location = new System.Drawing.Point(20, 65);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(360, 25);
            this.lblVehicleType.TabIndex = 1;
            this.lblVehicleType.Text = "Тип: Электросамокат";
            this.lblVehicleType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPricePerMinute
            // 
            this.lblPricePerMinute.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPricePerMinute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblPricePerMinute.Location = new System.Drawing.Point(20, 90);
            this.lblPricePerMinute.Name = "lblPricePerMinute";
            this.lblPricePerMinute.Size = new System.Drawing.Size(360, 25);
            this.lblPricePerMinute.TabIndex = 2;
            this.lblPricePerMinute.Text = "Цена: 5.00 руб/мин";
            this.lblPricePerMinute.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStartRental
            // 
            this.btnStartRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnStartRental.FlatAppearance.BorderSize = 0;
            this.btnStartRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartRental.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnStartRental.ForeColor = System.Drawing.Color.White;
            this.btnStartRental.Location = new System.Drawing.Point(20, 20);
            this.btnStartRental.Name = "btnStartRental";
            this.btnStartRental.Size = new System.Drawing.Size(360, 50);
            this.btnStartRental.TabIndex = 3;
            this.btnStartRental.Text = "🚀 НАЧАТЬ АРЕНДУ";
            this.btnStartRental.UseVisualStyleBackColor = false;
            this.btnStartRental.Click += new System.EventHandler(this.btnStartRental_Click);
            // 
            // btnEndRental
            // 
            this.btnEndRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnEndRental.FlatAppearance.BorderSize = 0;
            this.btnEndRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEndRental.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEndRental.ForeColor = System.Drawing.Color.White;
            this.btnEndRental.Location = new System.Drawing.Point(20, 80);
            this.btnEndRental.Name = "btnEndRental";
            this.btnEndRental.Size = new System.Drawing.Size(360, 50);
            this.btnEndRental.TabIndex = 4;
            this.btnEndRental.Text = "⏹️ ЗАВЕРШИТЬ АРЕНДУ";
            this.btnEndRental.UseVisualStyleBackColor = false;
            this.btnEndRental.Click += new System.EventHandler(this.btnEndRental_Click);
            // 
            // lblRentalTime
            // 
            this.lblRentalTime.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblRentalTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblRentalTime.Location = new System.Drawing.Point(20, 50);
            this.lblRentalTime.Name = "lblRentalTime";
            this.lblRentalTime.Size = new System.Drawing.Size(360, 50);
            this.lblRentalTime.TabIndex = 5;
            this.lblRentalTime.Text = "00:00";
            this.lblRentalTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrentCost
            // 
            this.lblCurrentCost.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblCurrentCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblCurrentCost.Location = new System.Drawing.Point(20, 110);
            this.lblCurrentCost.Name = "lblCurrentCost";
            this.lblCurrentCost.Size = new System.Drawing.Size(360, 40);
            this.lblCurrentCost.TabIndex = 6;
            this.lblCurrentCost.Text = "0.00 руб";
            this.lblCurrentCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerRental
            // 
            this.timerRental.Tick += new System.EventHandler(this.timerRental_Tick);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 70);
            this.panelHeader.TabIndex = 7;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "АРЕНДА ТРАНСПОРТА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = System.Drawing.Color.White;
            this.panelInfo.Controls.Add(this.picVehicle);
            this.panelInfo.Controls.Add(this.lblVehicleName);
            this.panelInfo.Controls.Add(this.lblVehicleType);
            this.panelInfo.Controls.Add(this.lblPricePerMinute);
            this.panelInfo.Location = new System.Drawing.Point(20, 90);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(400, 200);
            this.panelInfo.TabIndex = 8;
            // 
            // picVehicle
            // 
            this.picVehicle.Location = new System.Drawing.Point(160, 130);
            this.picVehicle.Name = "picVehicle";
            this.picVehicle.Size = new System.Drawing.Size(80, 60);
            this.picVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picVehicle.TabIndex = 3;
            this.picVehicle.TabStop = false;
            // 
            // panelTimer
            // 
            this.panelTimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.panelTimer.Controls.Add(this.lblTimerTitle);
            this.panelTimer.Controls.Add(this.lblRentalTime);
            this.panelTimer.Controls.Add(this.lblCurrentCost);
            this.panelTimer.Location = new System.Drawing.Point(20, 310);
            this.panelTimer.Name = "panelTimer";
            this.panelTimer.Size = new System.Drawing.Size(400, 180);
            this.panelTimer.TabIndex = 9;
            // 
            // lblTimerTitle
            // 
            this.lblTimerTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTimerTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblTimerTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTimerTitle.Name = "lblTimerTitle";
            this.lblTimerTitle.Size = new System.Drawing.Size(360, 25);
            this.lblTimerTitle.TabIndex = 7;
            this.lblTimerTitle.Text = "ТЕКУЩАЯ АРЕНДА";
            this.lblTimerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.White;
            this.panelControls.Controls.Add(this.btnStartRental);
            this.panelControls.Controls.Add(this.btnEndRental);
            this.panelControls.Location = new System.Drawing.Point(20, 510);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(400, 150);
            this.panelControls.TabIndex = 10;
            // 
            // panelMap
            // 
            this.panelMap.BackColor = System.Drawing.Color.White;
            this.panelMap.Controls.Add(this.picMap);
            this.panelMap.Controls.Add(this.lblMapTitle);
            this.panelMap.Location = new System.Drawing.Point(440, 90);
            this.panelMap.Name = "panelMap";
            this.panelMap.Size = new System.Drawing.Size(540, 470);
            this.panelMap.TabIndex = 11;
            this.panelMap.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMap_Paint);
            // 
            // picMap
            // 
            this.picMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.picMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMap.Location = new System.Drawing.Point(70, 50);
            this.picMap.Name = "picMap";
            this.picMap.Size = new System.Drawing.Size(400, 400);
            this.picMap.TabIndex = 1;
            this.picMap.TabStop = false;
            // 
            // lblMapTitle
            // 
            this.lblMapTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMapTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblMapTitle.Location = new System.Drawing.Point(20, 10);
            this.lblMapTitle.Name = "lblMapTitle";
            this.lblMapTitle.Size = new System.Drawing.Size(500, 30);
            this.lblMapTitle.TabIndex = 0;
            this.lblMapTitle.Text = "🗺️ КАРТА АРЕНДЫ";
            this.lblMapTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.White;
            this.panelStats.Controls.Add(this.lblSpeed);
            this.panelStats.Controls.Add(this.lblDistance);
            this.panelStats.Controls.Add(this.lblStatus);
            this.panelStats.Controls.Add(this.btnTestMove);
            this.panelStats.Location = new System.Drawing.Point(440, 580);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(540, 80);
            this.panelStats.TabIndex = 12;
            // 
            // lblSpeed
            // 
            this.lblSpeed.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSpeed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblSpeed.Location = new System.Drawing.Point(20, 20);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(200, 20);
            this.lblSpeed.TabIndex = 0;
            this.lblSpeed.Text = "Скорость: 0 км/ч";
            // 
            // lblDistance
            // 
            this.lblDistance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDistance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblDistance.Location = new System.Drawing.Point(20, 45);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(200, 20);
            this.lblDistance.TabIndex = 1;
            this.lblDistance.Text = "Дистанция: 0.0 км";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Blue;
            this.lblStatus.Location = new System.Drawing.Point(240, 30);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(150, 25);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "На парковке";
            // 
            // btnTestMove
            // 
            this.btnTestMove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnTestMove.FlatAppearance.BorderSize = 0;
            this.btnTestMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestMove.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTestMove.ForeColor = System.Drawing.Color.White;
            this.btnTestMove.Location = new System.Drawing.Point(400, 20);
            this.btnTestMove.Name = "btnTestMove";
            this.btnTestMove.Size = new System.Drawing.Size(120, 40);
            this.btnTestMove.TabIndex = 3;
            this.btnTestMove.Text = "▶️ Тест движения";
            this.btnTestMove.UseVisualStyleBackColor = false;
            this.btnTestMove.Click += new System.EventHandler(this.btnTestMove_Click);
            // 
            // mapTimer
            // 
            this.mapTimer.Tick += new System.EventHandler(this.MapTimer_Tick);
            // 
            // RentalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelMap);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelTimer);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RentalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Аренда транспорта с картой - Electric Transport Rental";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RentalForm_FormClosing);
            this.Load += new System.EventHandler(this.RentalForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).EndInit();
            this.panelTimer.ResumeLayout(false);
            this.panelControls.ResumeLayout(false);
            this.panelMap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMap)).EndInit();
            this.panelStats.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblVehicleName;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.Label lblPricePerMinute;
        private System.Windows.Forms.Button btnStartRental;
        private System.Windows.Forms.Button btnEndRental;
        private System.Windows.Forms.Label lblRentalTime;
        private System.Windows.Forms.Label lblCurrentCost;
        private System.Windows.Forms.Timer timerRental;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.PictureBox picVehicle;
        private System.Windows.Forms.Panel panelTimer;
        private System.Windows.Forms.Label lblTimerTitle;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelMap;
        private System.Windows.Forms.PictureBox picMap;
        private System.Windows.Forms.Label lblMapTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnTestMove;
        private System.Windows.Forms.Timer mapTimer;
    }
}