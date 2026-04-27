namespace Point_Of_Sale.cashier
{
    partial class POSForm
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
            flowLayoutPanelProducts = new FlowLayoutPanel();
            dataGridViewCart = new DataGridView();
            productName = new DataGridViewTextBoxColumn();
            quantity = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            total = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCart).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanelProducts
            // 
            flowLayoutPanelProducts.AutoScroll = true;
            flowLayoutPanelProducts.Dock = DockStyle.Left;
            flowLayoutPanelProducts.Location = new Point(0, 0);
            flowLayoutPanelProducts.Name = "flowLayoutPanelProducts";
            flowLayoutPanelProducts.Size = new Size(781, 628);
            flowLayoutPanelProducts.TabIndex = 0;
            // 
            // dataGridViewCart
            // 
            dataGridViewCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCart.Columns.AddRange(new DataGridViewColumn[] { productName, quantity, price, total });
            dataGridViewCart.Dock = DockStyle.Fill;
            dataGridViewCart.Location = new Point(781, 0);
            dataGridViewCart.Name = "dataGridViewCart";
            dataGridViewCart.Size = new Size(713, 628);
            dataGridViewCart.TabIndex = 1;
            // 
            // productName
            // 
            productName.HeaderText = "Product Name";
            productName.Name = "productName";
            // 
            // quantity
            // 
            quantity.HeaderText = "Quantity";
            quantity.Name = "quantity";
            // 
            // price
            // 
            price.HeaderText = "Price";
            price.Name = "price";
            // 
            // total
            // 
            total.HeaderText = "Total";
            total.Name = "total";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(818, 580);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(38, 18);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "total:";
            // 
            // POSForm
            // 
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1494, 628);
            Controls.Add(lblTotal);
            Controls.Add(dataGridViewCart);
            Controls.Add(flowLayoutPanelProducts);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "POSForm";
            Text = "POSForm";
            Load += POSForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelProducts;
        private DataGridView dataGridViewCart;
        private DataGridViewTextBoxColumn productName;
        private DataGridViewTextBoxColumn quantity;
        private DataGridViewTextBoxColumn price;
        private DataGridViewTextBoxColumn total;
        private Label lblTotal;
    }
}