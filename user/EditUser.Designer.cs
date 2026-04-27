namespace Point_Of_Sale
{
    partial class EditUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditUser));
            label5 = new Label();
            panel4 = new Panel();
            cmbStatus = new ComboBox();
            panel3 = new Panel();
            cmbRole = new ComboBox();
            label4 = new Label();
            panel2 = new Panel();
            txtPassword = new TextBox();
            label3 = new Label();
            panel1 = new Panel();
            txtUsername = new TextBox();
            label2 = new Label();
            btnSaveUser = new Button();
            btnCancel = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtID = new TextBox();
            label6 = new Label();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label5.Location = new Point(42, 331);
            label5.Name = "label5";
            label5.Size = new Size(65, 24);
            label5.TabIndex = 34;
            label5.Text = "Status";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(cmbStatus);
            panel4.Location = new Point(42, 358);
            panel4.Name = "panel4";
            panel4.Size = new Size(361, 41);
            panel4.TabIndex = 33;
            // 
            // cmbStatus
            // 
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Trebuchet MS", 12F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.Location = new Point(12, 6);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(339, 30);
            cmbStatus.TabIndex = 20;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(cmbRole);
            panel3.Location = new Point(42, 274);
            panel3.Name = "panel3";
            panel3.Size = new Size(361, 41);
            panel3.TabIndex = 32;
            // 
            // cmbRole
            // 
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 12F);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Cashier", "Admin" });
            cmbRole.Location = new Point(12, 6);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(339, 29);
            cmbRole.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label4.Location = new Point(42, 247);
            label4.Name = "label4";
            label4.Size = new Size(50, 24);
            label4.TabIndex = 31;
            label4.Text = "Role";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(txtPassword);
            panel2.Location = new Point(42, 194);
            panel2.Name = "panel2";
            panel2.Size = new Size(361, 41);
            panel2.TabIndex = 30;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(12, 9);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.Size = new Size(339, 22);
            txtPassword.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label3.Location = new Point(42, 167);
            label3.Name = "label3";
            label3.Size = new Size(92, 24);
            label3.TabIndex = 29;
            label3.Text = "Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtUsername);
            panel1.Location = new Point(42, 116);
            panel1.Name = "panel1";
            panel1.Size = new Size(361, 41);
            panel1.TabIndex = 28;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(12, 9);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter username";
            txtUsername.Size = new Size(339, 22);
            txtUsername.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label2.Location = new Point(42, 89);
            label2.Name = "label2";
            label2.Size = new Size(98, 24);
            label2.TabIndex = 24;
            label2.Text = "Username";
            // 
            // btnSaveUser
            // 
            btnSaveUser.BackColor = SystemColors.Highlight;
            btnSaveUser.FlatAppearance.BorderColor = Color.Black;
            btnSaveUser.FlatAppearance.BorderSize = 0;
            btnSaveUser.FlatStyle = FlatStyle.Flat;
            btnSaveUser.Font = new Font("Trebuchet MS", 16F);
            btnSaveUser.ForeColor = Color.Transparent;
            btnSaveUser.Location = new Point(571, 421);
            btnSaveUser.Name = "btnSaveUser";
            btnSaveUser.Size = new Size(150, 38);
            btnSaveUser.TabIndex = 27;
            btnSaveUser.Text = "Save";
            btnSaveUser.UseVisualStyleBackColor = false;
            btnSaveUser.Click += btnSaveUser_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Trebuchet MS", 16F);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(415, 421);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 38);
            btnCancel.TabIndex = 26;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(438, 116);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(260, 260);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 24F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(42, 36);
            label1.Name = "label1";
            label1.Size = new Size(155, 40);
            label1.TabIndex = 23;
            label1.Text = "Edit User";
            // 
            // txtID
            // 
            txtID.BorderStyle = BorderStyle.None;
            txtID.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtID.Location = new Point(472, 67);
            txtID.Name = "txtID";
            txtID.PlaceholderText = "ID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(191, 26);
            txtID.TabIndex = 3;
            txtID.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label6.Location = new Point(438, 69);
            label6.Name = "label6";
            label6.Size = new Size(34, 24);
            label6.TabIndex = 35;
            label6.Text = "ID:";
            // 
            // EditUser
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 494);
            Controls.Add(txtID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(btnSaveUser);
            Controls.Add(btnCancel);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "EditUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditUser";
            Load += EditUser_Load;
            panel4.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Panel panel4;
        private ComboBox cmbStatus;
        private Panel panel3;
        private ComboBox cmbRole;
        private Label label4;
        private Panel panel2;
        private TextBox txtPassword;
        private Label label3;
        private Panel panel1;
        private TextBox txtUsername;
        private Label label2;
        private Button btnSaveUser;
        private Button btnCancel;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel5;
        private TextBox txtID;
        private Label label6;
    }
}