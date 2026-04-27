namespace Point_Of_Sale
{
    partial class EditCategory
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
            btnSaveCategory = new Button();
            btnCancel = new Button();
            panel1 = new Panel();
            txtCategoryName = new TextBox();
            label2 = new Label();
            txtID = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 24F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(30, 29);
            label1.Name = "label1";
            label1.Size = new Size(220, 40);
            label1.TabIndex = 24;
            label1.Text = "Edit Category";
            // 
            // btnSaveCategory
            // 
            btnSaveCategory.BackColor = SystemColors.Highlight;
            btnSaveCategory.FlatAppearance.BorderColor = Color.Black;
            btnSaveCategory.FlatAppearance.BorderSize = 0;
            btnSaveCategory.FlatStyle = FlatStyle.Flat;
            btnSaveCategory.Font = new Font("Trebuchet MS", 16F);
            btnSaveCategory.ForeColor = Color.Transparent;
            btnSaveCategory.Location = new Point(291, 239);
            btnSaveCategory.Name = "btnSaveCategory";
            btnSaveCategory.Size = new Size(114, 35);
            btnSaveCategory.TabIndex = 35;
            btnSaveCategory.Text = "Save";
            btnSaveCategory.UseVisualStyleBackColor = false;
            btnSaveCategory.Click += btnSaveCategory_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Trebuchet MS", 16F);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(171, 239);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 35);
            btnCancel.TabIndex = 34;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtCategoryName);
            panel1.Location = new Point(30, 171);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 41);
            panel1.TabIndex = 43;
            // 
            // txtCategoryName
            // 
            txtCategoryName.BorderStyle = BorderStyle.None;
            txtCategoryName.Font = new Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCategoryName.Location = new Point(12, 9);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.PlaceholderText = "Enter category";
            txtCategoryName.Size = new Size(339, 19);
            txtCategoryName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label2.Location = new Point(30, 144);
            label2.Name = "label2";
            label2.Size = new Size(90, 24);
            label2.TabIndex = 42;
            label2.Text = "Category";
            // 
            // txtID
            // 
            txtID.BorderStyle = BorderStyle.None;
            txtID.Font = new Font("Trebuchet MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtID.Location = new Point(62, 100);
            txtID.Name = "txtID";
            txtID.PlaceholderText = "ID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(77, 23);
            txtID.TabIndex = 3;
            txtID.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 14F, FontStyle.Bold);
            label3.Location = new Point(30, 101);
            label3.Name = "label3";
            label3.Size = new Size(34, 24);
            label3.TabIndex = 44;
            label3.Text = "ID:";
            // 
            // EditCategory
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 297);
            Controls.Add(txtID);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(btnSaveCategory);
            Controls.Add(btnCancel);
            Controls.Add(label1);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "EditCategory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditCategory";
            Load += EditCategory_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnSaveCategory;
        private Button btnCancel;
        private Panel panel1;
        private TextBox txtCategoryName;
        private Label label2;
        private Panel panel2;
        private TextBox txtID;
        private Label label3;
    }
}