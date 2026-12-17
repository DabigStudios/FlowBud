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
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            btnDashboard = new Button();
            btnManage = new Button();
            lblGreetUser = new Label();
            lblInfo = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 54, 24);
            panel1.Controls.Add(lblGreetUser);
            panel1.Controls.Add(btnManage);
            panel1.Controls.Add(btnDashboard);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 450);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(188, 108, 37);
            panel2.Controls.Add(lblInfo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(200, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(600, 80);
            panel2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(200, 80);
            panel3.Name = "panel3";
            panel3.Size = new Size(600, 370);
            panel3.TabIndex = 2;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(254, 250, 224);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(64, 54, 24);
            btnDashboard.Location = new Point(40, 130);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(125, 30);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnManage
            // 
            btnManage.BackColor = Color.FromArgb(254, 250, 224);
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnManage.ForeColor = Color.FromArgb(64, 54, 24);
            btnManage.Location = new Point(40, 180);
            btnManage.Name = "btnManage";
            btnManage.Size = new Size(125, 30);
            btnManage.TabIndex = 1;
            btnManage.Text = "MANAGE";
            btnManage.TextAlign = ContentAlignment.TopCenter;
            btnManage.UseVisualStyleBackColor = false;
            // 
            // lblGreetUser
            // 
            lblGreetUser.AutoSize = true;
            lblGreetUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGreetUser.ForeColor = Color.FromArgb(254, 250, 224);
            lblGreetUser.Location = new Point(12, 80);
            lblGreetUser.Name = "lblGreetUser";
            lblGreetUser.Size = new Size(51, 21);
            lblGreetUser.TabIndex = 0;
            lblGreetUser.Text = "Greet";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInfo.ForeColor = Color.FromArgb(254, 250, 224);
            lblInfo.Location = new Point(6, 45);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(49, 25);
            lblInfo.TabIndex = 2;
            lblInfo.Text = "Info";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            Text = "FlowBud";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button btnDashboard;
        private Button btnManage;
        private Label lblGreetUser;
        private Label lblInfo;
    }
}