namespace Point_Of_Sale
{
    partial class AddCategory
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
            btnAddCategory = new Button();
            btnCancel = new Button();
            panel1 = new Panel();
            txtCategoryName = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 24F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(30, 28);
            label1.Name = "label1";
            label1.Size = new Size(218, 40);
            label1.TabIndex = 30;
            label1.Text = "Add Category";
            // 
            // btnAddCategory
            // 
            btnAddCategory.BackColor = SystemColors.Highlight;
            btnAddCategory.FlatAppearance.BorderColor = Color.Black;
            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Trebuchet MS", 16F);
            btnAddCategory.ForeColor = Color.Transparent;
            btnAddCategory.Location = new Point(268, 212);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(173, 35);
            btnAddCategory.TabIndex = 33;
            btnAddCategory.Text = "Add Category";
            btnAddCategory.UseVisualStyleBackColor = false;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Trebuchet MS", 16F);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(148, 212);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 35);
            btnCancel.TabIndex = 31;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtCategoryName);
            panel1.Location = new Point(41, 130);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 41);
            panel1.TabIndex = 45;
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
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(41, 103);
            label2.Name = "label2";
            label2.Size = new Size(90, 24);
            label2.TabIndex = 44;
            label2.Text = "Category";
            // 
            // AddCategory
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(465, 271);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(btnAddCategory);
            Controls.Add(btnCancel);
            Controls.Add(label1);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "AddCategory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddCategory";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnAddCategory;
        private Button btnCancel;
        private Panel panel1;
        private TextBox txtCategoryName;
        private Label label2;
    }
}