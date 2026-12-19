namespace FlowBud.UserControls
{
    partial class UcManage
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
            dgvTransaksi = new DataGridView();
            btnHapus = new Button();
            btnUbah = new Button();
            btnReset = new Button();
            btnSimpan = new Button();
            cmbKategori = new ComboBox();
            numKeluar = new NumericUpDown();
            label1 = new Label();
            lblKeluar = new Label();
            lblSaldo = new Label();
            numMasuk = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKeluar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMasuk).BeginInit();
            SuspendLayout();
            // 
            // dgvTransaksi
            // 
            dgvTransaksi.AllowUserToAddRows = false;
            dgvTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransaksi.BackgroundColor = Color.FromArgb(96, 108, 56);
            dgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransaksi.GridColor = Color.FromArgb(188, 108, 37);
            dgvTransaksi.Location = new Point(15, 120);
            dgvTransaksi.MultiSelect = false;
            dgvTransaksi.Name = "dgvTransaksi";
            dgvTransaksi.ReadOnly = true;
            dgvTransaksi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransaksi.Size = new Size(570, 235);
            dgvTransaksi.TabIndex = 0;
            dgvTransaksi.CellClick += dgvTransaksi_CellClick;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(96, 108, 56);
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.ForeColor = SystemColors.ControlLightLight;
            btnHapus.Location = new Point(15, 91);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(75, 23);
            btnHapus.TabIndex = 1;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = Color.FromArgb(96, 108, 56);
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.ForeColor = SystemColors.ControlLightLight;
            btnUbah.Location = new Point(96, 91);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(75, 23);
            btnUbah.TabIndex = 2;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += btnUbah_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(96, 108, 56);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.ForeColor = SystemColors.ControlLightLight;
            btnReset.Location = new Point(510, 91);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 5;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(96, 108, 56);
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.ForeColor = SystemColors.ControlLightLight;
            btnSimpan.Location = new Point(441, 35);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 6;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.FromArgb(96, 108, 56);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.ForeColor = SystemColors.ControlLightLight;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(335, 35);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(100, 23);
            cmbKategori.TabIndex = 7;
            // 
            // numKeluar
            // 
            numKeluar.BackColor = Color.FromArgb(96, 108, 56);
            numKeluar.ForeColor = Color.White;
            numKeluar.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numKeluar.Location = new Point(209, 36);
            numKeluar.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numKeluar.Name = "numKeluar";
            numKeluar.Size = new Size(120, 23);
            numKeluar.TabIndex = 9;
            numKeluar.UpDownAlign = LeftRightAlignment.Left;
            numKeluar.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 20);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 10;
            label1.Text = "Uang masuk:";
            // 
            // lblKeluar
            // 
            lblKeluar.AutoSize = true;
            lblKeluar.Location = new Point(209, 20);
            lblKeluar.Name = "lblKeluar";
            lblKeluar.Size = new Size(74, 15);
            lblKeluar.TabIndex = 11;
            lblKeluar.Text = "Uang Keluar:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Font = new Font("Segoe UI", 10F);
            lblSaldo.Location = new Point(209, 93);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(42, 19);
            lblSaldo.TabIndex = 12;
            lblSaldo.Text = "Saldo";
            // 
            // numMasuk
            // 
            numMasuk.BackColor = Color.FromArgb(96, 108, 56);
            numMasuk.ForeColor = SystemColors.ControlLightLight;
            numMasuk.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numMasuk.Location = new Point(83, 37);
            numMasuk.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numMasuk.Name = "numMasuk";
            numMasuk.Size = new Size(120, 23);
            numMasuk.TabIndex = 13;
            numMasuk.UpDownAlign = LeftRightAlignment.Left;
            numMasuk.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // UcManage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(254, 250, 224);
            Controls.Add(numMasuk);
            Controls.Add(lblSaldo);
            Controls.Add(lblKeluar);
            Controls.Add(label1);
            Controls.Add(numKeluar);
            Controls.Add(cmbKategori);
            Controls.Add(btnSimpan);
            Controls.Add(btnReset);
            Controls.Add(btnUbah);
            Controls.Add(btnHapus);
            Controls.Add(dgvTransaksi);
            Name = "UcManage";
            Size = new Size(600, 370);
            ((System.ComponentModel.ISupportInitialize)dgvTransaksi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKeluar).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMasuk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTransaksi;
        private Button btnHapus;
        private Button btnUbah;
        private TextBox textBox1;
        private Button btnReset;
        private Button btnSimpan;
        private ComboBox cmbKategori;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numKeluar;
        private Label label1;
        private Label lblKeluar;
        private Label lblSaldo;
        private NumericUpDown numMasuk;
    }
}
