namespace FlowBud
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            pnlSidebar = new Panel();
            lblSelamat = new Label();
            lblGreet = new Label();
            btnLogout = new Button();
            btnManage = new Button();
            btnDashboard = new Button();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(40, 54, 24);
            pnlSidebar.Controls.Add(lblSelamat);
            pnlSidebar.Controls.Add(lblGreet);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnManage);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 450);
            pnlSidebar.TabIndex = 0;
            // 
            // lblSelamat
            // 
            lblSelamat.AutoSize = true;
            lblSelamat.Font = new Font("Segoe UI", 9F);
            lblSelamat.ForeColor = SystemColors.ControlLightLight;
            lblSelamat.Location = new Point(73, 105);
            lblSelamat.Name = "lblSelamat";
            lblSelamat.Size = new Size(58, 15);
            lblSelamat.TabIndex = 5;
            lblSelamat.Text = "GreetUser";
            lblSelamat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGreet
            // 
            lblGreet.AutoSize = true;
            lblGreet.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGreet.ForeColor = SystemColors.ControlLightLight;
            lblGreet.Location = new Point(25, 80);
            lblGreet.Name = "lblGreet";
            lblGreet.Size = new Size(152, 25);
            lblGreet.TabIndex = 4;
            lblGreet.Text = "Selamat Datang";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(193, 18, 31);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = SystemColors.ControlLightLight;
            btnLogout.Location = new Point(65, 395);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(80, 25);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "LOGOUT";
            btnLogout.TextAlign = ContentAlignment.TopCenter;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnManage
            // 
            btnManage.BackColor = Color.FromArgb(254, 250, 224);
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManage.ForeColor = SystemColors.ControlLightLight;
            btnManage.Location = new Point(40, 220);
            btnManage.Name = "btnManage";
            btnManage.Size = new Size(125, 30);
            btnManage.TabIndex = 1;
            btnManage.Text = "MANAGE";
            btnManage.TextAlign = ContentAlignment.TopCenter;
            btnManage.UseVisualStyleBackColor = false;
            btnManage.Click += btnManage_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(254, 250, 224);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDashboard.ForeColor = SystemColors.ControlLightLight;
            btnDashboard.Location = new Point(40, 170);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(125, 30);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(188, 108, 37);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(200, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 80);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(6, 29);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(50, 25);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Title";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(200, 80);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(600, 370);
            pnlContent.TabIndex = 2;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FlowBud";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnDashboard;
        private Button btnManage;
        private Label lblSelamat;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Label lblTitle;
        private Button btnLogout;
        private Label lblGreet;
    }
}