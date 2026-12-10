namespace OS
{
    partial class ADMINMGT
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnDELETE = new Button();
            btnUPDATE = new Button();
            btnADD = new Button();
            btnBACK2 = new Button();
            dataGridView1 = new DataGridView();
            txtUSERNAME = new TextBox();
            txtPASSWORD = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(76, 22);
            label1.TabIndex = 0;
            label1.Text = "ADMIN";
            // 
            // btnDELETE
            // 
            btnDELETE.BackColor = Color.Red;
            btnDELETE.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnDELETE.Location = new Point(347, 23);
            btnDELETE.Name = "btnDELETE";
            btnDELETE.Size = new Size(88, 38);
            btnDELETE.TabIndex = 6;
            btnDELETE.Text = "DELETE";
            btnDELETE.UseVisualStyleBackColor = false;
            btnDELETE.Click += btnDELETE_Click;
            // 
            // btnUPDATE
            // 
            btnUPDATE.BackColor = Color.Lime;
            btnUPDATE.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnUPDATE.Location = new Point(256, 23);
            btnUPDATE.Name = "btnUPDATE";
            btnUPDATE.Size = new Size(85, 38);
            btnUPDATE.TabIndex = 5;
            btnUPDATE.Text = "UPDATE";
            btnUPDATE.UseVisualStyleBackColor = false;
            btnUPDATE.Click += btnUPDATE_Click;
            // 
            // btnADD
            // 
            btnADD.BackColor = Color.Cyan;
            btnADD.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic);
            btnADD.Location = new Point(160, 23);
            btnADD.Name = "btnADD";
            btnADD.Size = new Size(90, 38);
            btnADD.TabIndex = 4;
            btnADD.Text = "ADD";
            btnADD.UseVisualStyleBackColor = false;
            btnADD.Click += btnADD_Click;
            // 
            // btnBACK2
            // 
            btnBACK2.Font = new Font("Times New Roman", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBACK2.Location = new Point(967, 26);
            btnBACK2.Name = "btnBACK2";
            btnBACK2.Size = new Size(135, 23);
            btnBACK2.TabIndex = 7;
            btnBACK2.Text = "BACK";
            btnBACK2.UseVisualStyleBackColor = true;
            btnBACK2.Click += btnBACK_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1090, 566);
            dataGridView1.TabIndex = 8;
            // 
            // txtUSERNAME
            // 
            txtUSERNAME.Location = new Point(488, 32);
            txtUSERNAME.Name = "txtUSERNAME";
            txtUSERNAME.Size = new Size(204, 23);
            txtUSERNAME.TabIndex = 9;
            // 
            // txtPASSWORD
            // 
            txtPASSWORD.Location = new Point(709, 32);
            txtPASSWORD.Name = "txtPASSWORD";
            txtPASSWORD.Size = new Size(204, 23);
            txtPASSWORD.TabIndex = 10;
            // 
            // ADMINMGT
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 661);
            Controls.Add(txtPASSWORD);
            Controls.Add(txtUSERNAME);
            Controls.Add(dataGridView1);
            Controls.Add(btnBACK2);
            Controls.Add(btnDELETE);
            Controls.Add(btnUPDATE);
            Controls.Add(btnADD);
            Controls.Add(label1);
            Name = "ADMINMGT";
            Text = "ADMIN MANAGEMENT";
            Load += ADMINMGT_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnDELETE;
        private Button btnUPDATE;
        private Button btnADD;
        private Button btnBACK2;
        private DataGridView dataGridView1;
        private TextBox txtUSERNAME;
        private TextBox txtPASSWORD;
    }
}