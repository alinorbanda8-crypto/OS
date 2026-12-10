using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySqlConnector;

namespace OS
{
    public partial class SADB : Form
    {
        bool loggingOut = false;

        public SADB()
        {
            InitializeComponent();

            // Closing SADB with X ends the app, but Log Out does not
            this.FormClosed += (s, e) =>
            {
                if (!loggingOut) Application.Exit();
            };
        }

        private void SADB_Load(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button7_Click(object sender, EventArgs e)
        {
            PROFMGT prof = new PROFMGT();
            prof.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            ADMINMGT admin = new ADMINMGT();
            admin.Show();
            Hide();
        }

        private void btnATTENDANCERECORD_Click(object sender, EventArgs e)
        {
            ATTENDANCERECORD rec = new ATTENDANCERECORD();
            rec.Show();
            Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UDB udb = new UDB();
            udb.Show();
            Hide();
        }

        private void btnLOGOUT_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            LogIn.Role = "";
            Application.OpenForms["LogIn"]?.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ADB adb = new ADB();
            adb.Show();
            Hide();
        }
    }
}