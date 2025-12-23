namespace ElectricTransportRental
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelVehicles = new System.Windows.Forms.Panel();
            this.listVehicles = new System.Windows.Forms.ListBox();
            this.lblVehiclesTitle = new System.Windows.Forms.Label();
            this.panelUser = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblUserTitle = new System.Windows.Forms.Label();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnPayment = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnRent = new System.Windows.Forms.Button();
            this.lblBalance = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelVehicles.SuspendLayout();
            this.panelUser.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 100);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 100);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏍️ Аренда электротранспорта";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelVehicles
            // 
            this.panelVehicles.BackColor = System.Drawing.Color.White;
            this.panelVehicles.Controls.Add(this.listVehicles);
            this.panelVehicles.Controls.Add(this.lblVehiclesTitle);
            this.panelVehicles.Location = new System.Drawing.Point(40, 120);
            this.panelVehicles.Name = "panelVehicles";
            this.panelVehicles.Size = new System.Drawing.Size(560, 600);
            this.panelVehicles.TabIndex = 1;
            // 
            // listVehicles
            // 
            this.listVehicles.BackColor = System.Drawing.Color.White;
            this.listVehicles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listVehicles.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.listVehicles.FormattingEnabled = true;
            this.listVehicles.ItemHeight = 25;
            this.listVehicles.Location = new System.Drawing.Point(20, 60);
            this.listVehicles.Name = "listVehicles";
            this.listVehicles.Size = new System.Drawing.Size(520, 525);
            this.listVehicles.TabIndex = 1;
            this.listVehicles.SelectedIndexChanged += new System.EventHandler(this.listVehicles_SelectedIndexChanged);
            // 
            // lblVehiclesTitle
            // 
            this.lblVehiclesTitle.AutoSize = true;
            this.lblVehiclesTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblVehiclesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblVehiclesTitle.Location = new System.Drawing.Point(20, 15);
            this.lblVehiclesTitle.Name = "lblVehiclesTitle";
            this.lblVehiclesTitle.Size = new System.Drawing.Size(306, 37);
            this.lblVehiclesTitle.TabIndex = 0;
            this.lblVehiclesTitle.Text = "🚗 Доступный транспорт";
            // 
            // panelUser
            // 
            this.panelUser.BackColor = System.Drawing.Color.White;
            this.panelUser.Controls.Add(this.lblWelcome);
            this.panelUser.Controls.Add(this.lblUserTitle);
            this.panelUser.Location = new System.Drawing.Point(620, 120);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(540, 180);
            this.panelUser.TabIndex = 2;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.lblWelcome.Location = new System.Drawing.Point(20, 70);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(500, 90);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Зарегистрируйтесь для начала аренды";
            // 
            // lblUserTitle
            // 
            this.lblUserTitle.AutoSize = true;
            this.lblUserTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblUserTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblUserTitle.Location = new System.Drawing.Point(20, 15);
            this.lblUserTitle.Name = "lblUserTitle";
            this.lblUserTitle.Size = new System.Drawing.Size(205, 37);
            this.lblUserTitle.TabIndex = 0;
            this.lblUserTitle.Text = "👤 Мой профиль";
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.White;
            this.panelActions.Controls.Add(this.btnPayment);
            this.panelActions.Controls.Add(this.btnRegister);
            this.panelActions.Controls.Add(this.btnRent);
            this.panelActions.Location = new System.Drawing.Point(620, 320);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(540, 400);
            this.panelActions.TabIndex = 3;
            // 
            // btnPayment
            // 
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnPayment.ForeColor = System.Drawing.Color.White;
            this.btnPayment.Location = new System.Drawing.Point(20, 260);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Size = new System.Drawing.Size(500, 60);
            this.btnPayment.TabIndex = 2;
            this.btnPayment.Text = "💳 Пополнить баланс";
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(20, 140);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(500, 60);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "📝 Регистрация";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnRent
            // 
            this.btnRent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnRent.FlatAppearance.BorderSize = 0;
            this.btnRent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRent.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnRent.ForeColor = System.Drawing.Color.White;
            this.btnRent.Location = new System.Drawing.Point(20, 20);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(500, 60);
            this.btnRent.TabIndex = 0;
            this.btnRent.Text = "🚀 Арендовать";
            this.btnRent.UseVisualStyleBackColor = false;
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblBalance.Location = new System.Drawing.Point(40, 740);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(188, 25);
            this.lblBalance.TabIndex = 4;
            this.lblBalance.Text = "Баланс: 0.00 руб";
            this.lblBalance.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.panelVehicles);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Аренда электротранспорта";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.panelHeader.ResumeLayout(false);
            this.panelVehicles.ResumeLayout(false);
            this.panelVehicles.PerformLayout();
            this.panelUser.ResumeLayout(false);
            this.panelUser.PerformLayout();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelVehicles;
        private System.Windows.Forms.ListBox listVehicles;
        private System.Windows.Forms.Label lblVehiclesTitle;
        private System.Windows.Forms.Panel panelUser;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUserTitle;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.Label lblBalance;
    }
}