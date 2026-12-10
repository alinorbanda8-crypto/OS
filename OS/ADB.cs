using System;
using System.Windows.Forms;

namespace OS
{
    public partial class ADB : Form
    {
        bool loggingOut = false;

        public ADB()
        {
            InitializeComponent();
            this.FormClosed += (s, e) =>
            {
                if (!loggingOut) Application.Exit();
            };
        }

        private void btnUDB_Click(object sender, EventArgs e)
        {
            UDB udb = new UDB();
            udb.Show();
            Hide();
        }

        private void btnPMGT_Click(object sender, EventArgs e)
        {
            PROFMGT prof = new PROFMGT();
            prof.Show();
            Hide();
        }

        private void btnAR_Click(object sender, EventArgs e)
        {
            ATTENDANCERECORD rec = new ATTENDANCERECORD();
            rec.Show();
            Hide();
        }

        private void btnLOGOUT_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            Application.OpenForms["LogIn"].Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

    }
}