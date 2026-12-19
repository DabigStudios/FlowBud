using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlowBud.Helpers;
using FlowBud.UserControls;

namespace FlowBud;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        lblSelamat.Text = $"{Session.FullName} ({Session.Role})";

        // Halaman pertama yang dibuka oleh user
        LoadPage(new UcDashboard(), "Dashboard dan Grafik Riwayat", btnDashboard);
    }

    private void LoadPage(
        UserControl page, string title, Button activeBtn)
    {
        lblTitle.Text = title;

        //Kembalikan warna semua tombol sidebar ke warna dasar
        foreach (Control c in pnlSidebar.Controls)
        {
            if (c is Button btn)
            {
                btn.BackColor = Color.FromArgb(40, 54, 24);
                btnLogout.BackColor = Color.FromArgb(193, 18, 31);
            }
        }
        //Beri Warna lebih terang pada tombol menu yang sedang aktif
        activeBtn.BackColor = Color.FromArgb(109, 143, 61);

        pnlContent.Controls.Clear();
        page.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(page);

    }

    private void btnManage_Click(object sender, EventArgs e)
    {
        LoadPage(new UcManage(), "Manajemen Keuangan", btnManage);
    }

    private void btnDashboard_Click(object sender, EventArgs e)
    {
        LoadPage(new UcDashboard(), "Dashboard dan Grafik Riwayat", btnDashboard);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        new FormLogin().Show();
        this.Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (Application.OpenForms.Count == 0)
        {
            Application.Exit();
        }
    }

}

