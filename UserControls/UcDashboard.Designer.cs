namespace FlowBud.UserControls
{
    partial class UcDashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            lblSaldo = new Label();
            lblSaldomu = new Label();
            chartTransaksi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTransaksi).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(96, 108, 56);
            panel1.Controls.Add(lblSaldo);
            panel1.Controls.Add(lblSaldomu);
            panel1.Location = new Point(60, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(475, 150);
            panel1.TabIndex = 0;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblSaldo.ForeColor = SystemColors.ControlLightLight;
            lblSaldo.Location = new Point(35, 50);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(121, 51);
            lblSaldo.TabIndex = 1;
            lblSaldo.Text = "Saldo";
            // 
            // lblSaldomu
            // 
            lblSaldomu.AutoSize = true;
            lblSaldomu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSaldomu.ForeColor = SystemColors.ControlLightLight;
            lblSaldomu.Location = new Point(10, 25);
            lblSaldomu.Name = "lblSaldomu";
            lblSaldomu.Size = new Size(58, 15);
            lblSaldomu.TabIndex = 0;
            lblSaldomu.Text = "Saldomu:";
            // 
            // chartTransaksi
            // 
            chartArea1.Name = "ChartArea1";
            chartTransaksi.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTransaksi.Legends.Add(legend1);
            chartTransaksi.Location = new Point(60, 175);
            chartTransaksi.Name = "chartTransaksi";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTransaksi.Series.Add(series1);
            chartTransaksi.Size = new Size(475, 174);
            chartTransaksi.TabIndex = 1;
            chartTransaksi.Text = "chart1";
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(254, 250, 224);
            Controls.Add(chartTransaksi);
            Controls.Add(panel1);
            Name = "UcDashboard";
            Size = new Size(600, 370);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTransaksi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTransaksi;
        private Label lblSaldomu;
        private Label lblSaldo;
    }
}
