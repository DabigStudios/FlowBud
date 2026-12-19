using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FlowBud.Helpers;
using System.Windows.Forms.DataVisualization.Charting;

namespace FlowBud.UserControls
{
    public partial class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            InitializeComponent();
            sqlSaldo();
            LoadGrafik();
        }

        private void sqlSaldo()
        {
            string sqlSaldo = "SELECT IsiSaldo FROM Saldo";
            object? rev = Db.GetScalar(sqlSaldo);
            lblSaldo.Text = $"Rp{Convert.ToDecimal(rev):N0}";
        }

        private void LoadGrafik()
        {
            DataTable dt = Db.GetTable(@"SELECT SUM(Fee) AS Pengeluaran, SUM(Omzet) AS Pemasukan
                                        FROM Transactions");

            //Bersihkan seri dan judul lama sebelum ngisi data baru
            chartTransaksi.Series.Clear();
            chartTransaksi.Titles.Clear();
            chartTransaksi.Titles.Add("Grafik Transaksi");

            //buat seri grafik batang (column)
            Series seri = new Series("Transaksi");
            seri.ChartType = SeriesChartType.Pie;

            seri.Points.AddXY("pemasukan", dt.Rows[0]["Pemasukan"]);
            seri.Points.AddXY("pengeluaran", dt.Rows[0]["Pengeluaran"]);

            chartTransaksi.Series.Add(seri);
        }
    }
}
