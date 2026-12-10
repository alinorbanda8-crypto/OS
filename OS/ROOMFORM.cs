using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OS
{
    public partial class ROOMFORM : Form
    {
        private readonly Button _roomButton;

        public ROOMFORM(string roomName, Button roomButton)
        {
            InitializeComponent();
            _roomButton = roomButton;
            label2.Text = roomName;   // the "BLANK" label
        }

        // Kept (empty) in case ROOMFORM.Designer.cs still has: Load += this.ROOMFORM_Load;
        private void ROOMFORM_Load(object sender, EventArgs e)
        {
        }

        // TIME-OUT button (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            // Only change the color if the UDB button still exists
            if (_roomButton != null && !_roomButton.IsDisposed)
                _roomButton.BackColor = Color.Green;   // available again

            this.Close();
        }
    }
}