using FlowBud.Helpers;
using Microsoft.Data.SqlClient;

namespace FlowBud
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan Password Wajib diisi!", "Peringatan", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = @"SELECT UserId, FullName, Role FROM Users WHERE Username = @u AND Password = @p";

            var dt = Db.GetTable(
                sql,
                new SqlParameter("@u", txtUsername.Text.Trim()),
                new SqlParameter("@p", txtPassword.Text.Trim())
                );

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Username atau Password Salah!", "Gagal Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Simpan identitas user yang login ke Class Session
            Session.UserId = Convert.ToInt32(dt.Rows[0]["UserId"]);
            Session.FullName = dt.Rows[0]["FullName"].ToString()!;
            Session.Role = dt.Rows[0]["Role"].ToString()!;

            var main = new FormMain();
            main.Show();
            this.Hide();
        }
    }
}
