using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OS
{
    public partial class UDB : Form
    {
        bool loggingOut = false;

        public UDB()
        {
            InitializeComponent();

            // Attach click events to all room buttons
            HookRoomButtons(this);

            // Professors stay in UDB, so hide BACK for them
            if (LogIn.Role == "user")
                btnBACK2.Visible = false;

            // Closing UDB with X ends the app for professors
            this.FormClosed += (s, e) =>
            {
                if (LogIn.Role == "user" && !loggingOut)
                    Application.Exit();
            };
        }

        private void UDB_Load(object sender, EventArgs e)
        {
        }

        private void HookRoomButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Skip BACK and LOG OUT so they are not treated as rooms
                if (c.Name == "btnBACK2" || c.Name == "btnLOGOUT")
                    continue;

                if (c is Button btn && btn.Text.Trim() != "N/A")
                {
                    btn.UseVisualStyleBackColor = false;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.Green;

                    btn.Click -= RoomButton_Click;
                    btn.Click += RoomButton_Click;
                }

                if (c.HasChildren)
                {
                    HookRoomButtons(c);
                }
            }
        }

        private void RoomButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            MessageBox.Show("Room clicked: " + btn.Text);

            btn.BackColor = Color.Red;

            string roomName = btn.Text
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Trim();

            ROOMFORM rf = new ROOMFORM(roomName, btn);
            rf.Show();
        }

        private void GoBack()
        {
            if (LogIn.Role == "superadmin")
                Application.OpenForms["SADB"]?.Show();
            else if (LogIn.Role == "admin")
                Application.OpenForms["ADB"]?.Show();

            this.Close();
        }

        private void btnLOGOUT_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            LogIn.Role = "";
            Application.OpenForms["LogIn"]?.Show();
            this.Close();
        }

        private void button37_Click(object sender, EventArgs e)
        {
        }

        private void button21_Click(object sender, EventArgs e)
        {
        }

        private void btnBACK2_Click(object sender, EventArgs e)
        {
            GoBack();
        }

        private void btnBACK2_Click_1(object sender, EventArgs e)
        {
            GoBack();
        }
    }
}