using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace OS
{
    public partial class ATTENDANCERECORD : Form
    {
        string connStr = "server=localhost;database=professor_db;uid=root;pwd=;";

        public ATTENDANCERECORD()
        {
            InitializeComponent();
            LoadRecords();
        }

        void LoadRecords()
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    var adapter = new MySqlDataAdapter(
                        "SELECT id, professor_name, status, recorded_at FROM attendance ORDER BY recorded_at DESC", conn);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvAttendance.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        void Record(string status)
        {
            if (string.IsNullOrWhiteSpace(txtPROFNAME.Text))
            {
                MessageBox.Show("Type the professor name first.");
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO attendance (professor_name, status) VALUES (@name, @status)", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtPROFNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadRecords();
                txtPROFNAME.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnPRESENT_Click(object sender, EventArgs e)
        {
            Record("Present");
        }

        private void btnABSENT_Click(object sender, EventArgs e)
        {
            Record("Absent");
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            var id = dgvAttendance.CurrentRow?.Cells["id"].Value;
            if (id == null)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            if (MessageBox.Show("Delete this record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM attendance WHERE id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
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