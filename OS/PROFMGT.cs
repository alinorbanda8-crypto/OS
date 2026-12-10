using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace OS
{
    public partial class PROFMGT : Form
    {
        string connStr = "server=localhost;database=professor_db;uid=root;pwd=;";

        public PROFMGT()
        {
            InitializeComponent();
            LoadProfessors();
        }

        void LoadProfessors()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    var adapter = new MySqlDataAdapter("SELECT id, username FROM users", conn);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvProfessors.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        void Run(string sql, bool needId)
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", txtUSERNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPASSWORD.Text);

                        if (needId)
                        {
                            var id = dgvProfessors.CurrentRow?.Cells["id"].Value;
                            if (id == null)
                            {
                                MessageBox.Show("Select a row first.");
                                return;
                            }
                            cmd.Parameters.AddWithValue("@id", id);
                        }

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadProfessors();
                txtUSERNAME.Clear();
                txtPASSWORD.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUSERNAME.Text) || string.IsNullOrEmpty(txtPASSWORD.Text))
            {
                MessageBox.Show("Type a username and password first.");
                return;
            }
            Run("INSERT INTO users (username, password) VALUES (@user, SHA2(@pass, 256))", false);
        }

        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUSERNAME.Text) || string.IsNullOrEmpty(txtPASSWORD.Text))
            {
                MessageBox.Show("Type the new username and password first.");
                return;
            }
            Run("UPDATE users SET username = @user, password = SHA2(@pass, 256) WHERE id = @id", true);
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete this professor?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Run("DELETE FROM users WHERE id = @id", true);
            }
        }

        private void dgvProfessors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                txtUSERNAME.Text = dgvProfessors.Rows[e.RowIndex].Cells["username"].Value?.ToString();
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            if (LogIn.Role == "superadmin")
                Application.OpenForms["SADB"].Show();
            else if (LogIn.Role == "admin")
                Application.OpenForms["ADB"].Show();

            this.Close();
        }
    }
}