using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FlowBud.Helpers;


namespace FlowBud.UserControls;

public partial class UcManage : UserControl
{
    private int _selectedId = 0;
    private int _saldoId = 0;
    private decimal _currentSaldo = 0;

    public UcManage()
    {
        InitializeComponent();
        LoadKategori();
        LoadData();
        LoadSaldo();
    }

    private void LoadSaldo()
    {
        string sqlSaldo = "SELECT SaldoId, IsiSaldo FROM Saldo";
        DataTable rev = Db.GetTable(sqlSaldo);
        lblSaldo.Text = $"Saldo: Rp{Convert.ToDecimal(rev.Rows[0]["IsiSaldo"]):N0}";
        _saldoId = Convert.ToInt32(rev.Rows[0]["SaldoId"]);
        _currentSaldo = Convert.ToDecimal(rev.Rows[0]["IsiSaldo"]);
    }

    private void LoadKategori()
    {
        string sql = "SELECT CategoryId, CategoryName FROM Categories";
        cmbKategori.DataSource = Db.GetTable(sql);
        cmbKategori.DisplayMember = "CategoryName";
        cmbKategori.ValueMember = "CategoryId";
    }

    private void LoadData(string keyword = "")
    {
        string sql = @"SELECT 
                        p.TransactionId,
                        c.CategoryName AS [Kategori],
                        p.CategoryId,
                        p.Omzet AS [Omzet],
                        p.Fee AS [Fee]
                       FROM Transactions p JOIN Categories c ON p.CategoryId = c.CategoryId
                       ORDER BY p.TransactionId DESC";

        dgvTransaksi.DataSource = Db.GetTable(sql);
        //Sembunyikan Kolom ID agar tampilan tabel lebih rapih
       
        if (dgvTransaksi.Columns["TransactionId"] != null)
            dgvTransaksi.Columns["TransactionId"].Visible = false;
        if (dgvTransaksi.Columns["CategoryId"] != null)
            dgvTransaksi.Columns["CategoryId"].Visible = false;
    }

    private void ClearForm()
    {
        _selectedId = 0;
        numMasuk.Value = 500;
        numKeluar.Value = 500;
        if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
    }

    private bool IsValid()
    {
        if (cmbKategori.SelectedIndex == 0)
        {
            MessageBox.Show("Kategori Wajib Dipilih!", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning
                            );
            return false;
        }
        return true;
    }
    private void btnUbah_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Klik salah satu baris transaksi di tabel terlebih dahulu!");
            return;
        }
        if (!IsValid()) return;
        string sql = @"UPDATE Transactions SET CategoryId = @kat, Fee = @fee, Omzet = @omz
                       WHERE TransactionId = @id";
        Db.Execute(
            sql,
            new SqlParameter("@kat", cmbKategori.SelectedValue),
            new SqlParameter("@omz", numMasuk.Value),
            new SqlParameter("@fee", numKeluar.Value),
            new SqlParameter("@id", _selectedId)
            );
        LoadData();
        ClearForm();
        MessageBox.Show("Data Produk berhasil Diubah", "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnHapus_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Klik salah satu baris produk di tabel terlebih dahulu!");
            return;
        }
        var confirm = MessageBox.Show("Yakin ingin menghapus transaksi ini?", "Konfirmasi",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
        {
            try
            {
                Db.Execute("DELETE FROM Transactions WHERE TransactionId = @id",
                            new SqlParameter("@id", _selectedId));

                decimal totalSaldo = _currentSaldo - numMasuk.Value + numKeluar.Value;

                string sqlSaldo = @"UPDATE Saldo SET IsiSaldo = @isi WHERE SaldoId = @id";
                Db.Execute(
                    sqlSaldo,
                    new SqlParameter("@isi", totalSaldo),
                    new SqlParameter("@id", _saldoId)
                    );
                LoadSaldo();
                LoadData();
                ClearForm();
            }
            catch (SqlException)
            {
                MessageBox.Show("Transaksi tidak bisa dihapus!","Gagal Hapus", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void btnSimpan_Click(object sender, EventArgs e)
    {
        if (!IsValid()) return;

        try
        {
            string sql = @"INSERT INTO Transactions 
                            (CategoryId, UserId, SaldoId, Fee, Omzet)
                            VALUES (@kat, @uid, @sid, @fee, @omz)";
            Db.Execute(
                sql,
                new SqlParameter("@kat", cmbKategori.SelectedValue),
                new SqlParameter("@uid", Session.UserId),
                new SqlParameter("@sid", _saldoId),
                new SqlParameter("@omz", numMasuk.Value),
                new SqlParameter("@fee", numKeluar.Value)
            );

            decimal totalSaldo = _currentSaldo + numMasuk.Value - numKeluar.Value;

            string sqlSaldo = @"UPDATE Saldo SET IsiSaldo = @isi WHERE SaldoId = @id";
            Db.Execute(
                sqlSaldo,
                new SqlParameter("@isi", totalSaldo),
                new SqlParameter("@id", _saldoId)
                );

            LoadData();
            LoadSaldo();
            ClearForm();
            MessageBox.Show(
                "Produk Berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information
                );
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627)
            {
                MessageBox.Show("Kode Produk Sudah Terdaftar, Gunakan kode yang lain!",
                                "Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Gagal menyimpan data:" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgvTransaksi.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["TransactionId"].Value);
        cmbKategori.SelectedValue = row.Cells["CategoryId"].Value;
        numMasuk.Value = Convert.ToDecimal(row.Cells["Omzet"].Value);
        numKeluar.Value = Convert.ToDecimal(row.Cells["Fee"].Value);
    }
}
