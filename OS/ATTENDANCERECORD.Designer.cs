using System.Drawing;
using System.Windows.Forms;

namespace OS
{
    partial class ATTENDANCERECORD
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTITLE = new Label();
            lblNAME = new Label();
            txtPROFNAME = new TextBox();
            btnPRESENT = new Button();
            btnABSENT = new Button();
            btnDELETE = new Button();
            btnBACK = new Button();
            dgvAttendance = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            SuspendLayout();
            // 
            // lblTITLE
            // 
            lblTITLE.AutoSize = true;
            lblTITLE.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold | FontStyle.Italic);
            lblTITLE.Location = new Point(12, 20);
            lblTITLE.Name = "lblTITLE";
            lblTITLE.Size = new Size(255, 24);
            lblTITLE.TabIndex = 0;
            lblTITLE.Text = "ATTENDANCE RECORD/s";
            // 
            // lblNAME
            // 
            lblNAME.AutoSize = true;
            lblNAME.Location = new Point(400, 12);
            lblNAME.Name = "lblNAME";
            lblNAME.Size = new Size(107, 15);
            lblNAME.TabIndex = 1;
            lblNAME.Text = "PROFESSOR NAME";
            // 
            // txtPROFNAME
            // 
            txtPROFNAME.Location = new Point(400, 32);
            txtPROFNAME.Name = "txtPROFNAME";
            txtPROFNAME.Size = new Size(190, 23);
            txtPROFNAME.TabIndex = 2;
            // 
            // btnPRESENT
            // 
            btnPRESENT.Location = new Point(620, 12);
            btnPRESENT.Name = "btnPRESENT";
            btnPRESENT.Size = new Size(75, 30);
            btnPRESENT.TabIndex = 3;
            btnPRESENT.Text = "PRESENT";
            btnPRESENT.UseVisualStyleBackColor = true;
            btnPRESENT.Click += btnPRESENT_Click;
            // 
            // btnABSENT
            // 
            btnABSENT.Location = new Point(620, 48);
            btnABSENT.Name = "btnABSENT";
            btnABSENT.Size = new Size(75, 30);
            btnABSENT.TabIndex = 4;
            btnABSENT.Text = "ABSENT";
            btnABSENT.UseVisualStyleBackColor = true;
            btnABSENT.Click += btnABSENT_Click;
            // 
            // btnDELETE
            // 
            btnDELETE.Location = new Point(705, 48);
            btnDELETE.Name = "btnDELETE";
            btnDELETE.Size = new Size(75, 30);
            btnDELETE.TabIndex = 5;
            btnDELETE.Text = "DELETE";
            btnDELETE.UseVisualStyleBackColor = true;
            btnDELETE.Click += btnDELETE_Click;
            // 
            // btnBACK
            // 
            btnBACK.Location = new Point(705, 14);
            btnBACK.Name = "btnBACK";
            btnBACK.Size = new Size(75, 30);
            btnBACK.TabIndex = 6;
            btnBACK.Text = "BACK";
            btnBACK.UseVisualStyleBackColor = true;
            btnBACK.Click += btnBACK_Click;
            // 
            // dgvAttendance
            // 
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttendance.Location = new Point(12, 110);
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(768, 450);
            dgvAttendance.TabIndex = 7;
            // 
            // ATTENDANCERECORD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 580);
            Controls.Add(dgvAttendance);
            Controls.Add(btnBACK);
            Controls.Add(btnDELETE);
            Controls.Add(btnABSENT);
            Controls.Add(btnPRESENT);
            Controls.Add(txtPROFNAME);
            Controls.Add(lblNAME);
            Controls.Add(lblTITLE);
            Name = "ATTENDANCERECORD";
            Text = "ATTENDANCE RECORD";
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTITLE;
        private Label lblNAME;
        private TextBox txtPROFNAME;
        private Button btnPRESENT;
        private Button btnABSENT;
        private Button btnDELETE;
        private Button btnBACK;
        private DataGridView dgvAttendance;
    }
}