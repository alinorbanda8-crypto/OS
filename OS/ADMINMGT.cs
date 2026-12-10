using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OS
{
    public partial class ADMINMGT : Form
    {
        string connStr = "server=localhost;database=professor_db;uid=root;pwd=;";

        public ADMINMGT()
        {
            InitializeComponent();
            LoadAdmins();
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
                            var id = dataGridView1.CurrentRow?.Cells["id"].Value;
                            if (id == null) { MessageBox.Show("Select a row first."); return; }
                            cmd.Parameters.AddWithValue("@id", id);
                        }
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadAdmins();
                txtUSERNAME.Clear();
                txtPASSWORD.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void LoadAdmins()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    var adapter = new MySqlDataAdapter("SELECT id, username FROM admins", conn);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void ADMINMGT_Load(object sender, EventArgs e)
        {
        }

        private void btnBACK_Click(object sender, EventArgs e)
        {
            if (LogIn.Role == "superadmin")
                Application.OpenForms["SADB"].Show();
            else if (LogIn.Role == "admin")
                Application.OpenForms["ADB"].Show();

            this.Close();
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete this admin?", "Confirm",
       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                Run("DELETE FROM admins WHERE id = @id", true);
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            Run("INSERT INTO admins (username, password) VALUES (@user, SHA2(@pass, 256))", false);
        }

        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            Run("UPDATE admins SET username = @user, password = SHA2(@pass, 256) WHERE id = @id", true);
        }
    }
}