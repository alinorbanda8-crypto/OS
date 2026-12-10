namespace OS
{
    partial class PROFMGT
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
            lblPROFESSOR = new Label();
            btnADD = new Button();
            btnUPDATE = new Button();
            btnDELETE = new Button();
            dgvProfessors = new DataGridView();
            btnBACK = new Button();
            txtUSERNAME = new TextBox();
            txtPASSWORD = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProfessors).BeginInit();
            SuspendLayout();
            // 
            // lblPROFESSOR
            // 
            lblPROFESSOR.AutoSize = true;
            lblPROFESSOR.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPROFESSOR.Location = new Point(11, 23);
            lblPROFESSOR.Name = "lblPROFESSOR";
            lblPROFESSOR.Size = new Size(127, 22);
            lblPROFESSOR.TabIndex = 0;
            lblPROFESSOR.Text = "PROFESSOR";
            // 
            // btnADD
            // 
            btnADD.BackColor = Color.Cyan;
            btnADD.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnADD.Location = new Point(160, 23);
            btnADD.Name = "btnADD";
            btnADD.Size = new Size(90, 38);
            btnADD.TabIndex = 1;
            btnADD.Text = "ADD";
            btnADD.UseVisualStyleBackColor = false;
            btnADD.Click += btnADD_Click;
            // 
            // btnUPDATE
            // 
            btnUPDATE.BackColor = Color.Lime;
            btnUPDATE.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnUPDATE.Location = new Point(256, 23);
            btnUPDATE.Name = "btnUPDATE";
            btnUPDATE.Size = new Size(85, 38);
            btnUPDATE.TabIndex = 2;
            btnUPDATE.Text = "UPDATE";
            btnUPDATE.UseVisualStyleBackColor = false;
            btnUPDATE.Click += btnUPDATE_Click;
            // 
            // btnDELETE
            // 
            btnDELETE.BackColor = Color.Red;
            btnDELETE.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnDELETE.Location = new Point(347, 23);
            btnDELETE.Name = "btnDELETE";
            btnDELETE.Size = new Size(88, 38);
            btnDELETE.TabIndex = 3;
            btnDELETE.Text = "DELETE";
            btnDELETE.UseVisualStyleBackColor = false;
            btnDELETE.Click += btnDELETE_Click;
            // 
            // dgvProfessors
            // 
            dgvProfessors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProfessors.Location = new Point(12, 83);
            dgvProfessors.Name = "dgvProfessors";
            dgvProfessors.Size = new Size(1090, 566);
            dgvProfessors.TabIndex = 7;
            dgvProfessors.CellClick += dgvProfessors_CellClick;
            // 
            // btnBACK
            // 
            btnBACK.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBACK.Location = new Point(967, 26);
            btnBACK.Name = "btnBACK";
            btnBACK.Size = new Size(135, 23);
            btnBACK.TabIndex = 6;
            btnBACK.Text = "BACK";
            btnBACK.UseVisualStyleBackColor = true;
            btnBACK.Click += btnBACK_Click;
            // 
            // txtUSERNAME
            // 
            txtUSERNAME.Location = new Point(470, 29);
            txtUSERNAME.Name = "txtUSERNAME";
            txtUSERNAME.PlaceholderText = "Username";
            txtUSERNAME.Size = new Size(200, 23);
            txtUSERNAME.TabIndex = 4;
            // 
            // txtPASSWORD
            // 
            txtPASSWORD.Location = new Point(690, 29);
            txtPASSWORD.Name = "txtPASSWORD";
            txtPASSWORD.PlaceholderText = "Password";
            txtPASSWORD.Size = new Size(200, 23);
            txtPASSWORD.TabIndex = 5;
            txtPASSWORD.UseSystemPasswordChar = true;
            // 
            // PROFMGT
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 661);
            Controls.Add(txtPASSWORD);
            Controls.Add(txtUSERNAME);
            Controls.Add(dgvProfessors);
            Controls.Add(btnBACK);
            Controls.Add(btnDELETE);
            Controls.Add(btnUPDATE);
            Controls.Add(btnADD);
            Controls.Add(lblPROFESSOR);
            Name = "PROFMGT";
            Text = "PROFESSOR MANAGEMENT";
            ((System.ComponentModel.ISupportInitialize)dgvProfessors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPROFESSOR;
        private Button btnADD;
        private Button btnUPDATE;
        private Button btnDELETE;
        private DataGridView dgvProfessors;
        private Button btnBACK;
        private TextBox txtUSERNAME;
        private TextBox txtPASSWORD;
    }
}