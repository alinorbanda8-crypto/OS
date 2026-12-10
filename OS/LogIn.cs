using MySqlConnector;

namespace OS
{
    public partial class LogIn : Form
    {
        string connStr = "server=localhost;database=professor_db;uid=root;pwd=;";

        public static string Role = "";

        public LogIn()
        {
            InitializeComponent();
        }

        private bool CheckLogin(MySqlConnection conn, string table, string user, string pass)
        {
            string sql = "SELECT COUNT(*) FROM " + table + " WHERE username = @user AND password = SHA2(@pass, 256)";
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string user = txtUsername.Text.Trim();
                    string pass = txtPassword.Text;

                    Form? next = null;

                    if (CheckLogin(conn, "superadmins", user, pass))
                    {
                        Role = "superadmin";
                        next = new SADB();
                    }
                    else if (CheckLogin(conn, "admins", user, pass))
                    {
                        Role = "admin";
                        next = new ADB();
                    }
                    else if (CheckLogin(conn, "users", user, pass))
                    {
                        Role = "user";
                        next = new UDB();
                    }

                    if (next != null)
                    {
                        txtUsername.Clear();
                        txtPassword.Clear();
                        next.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}