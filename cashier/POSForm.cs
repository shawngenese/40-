using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Point_Of_Sale.cashier
{
    public partial class POSForm : Form
    {
        public POSForm()
        {
            InitializeComponent();
        }
        List<CartItem> cart = new List<CartItem>();
        private void POSForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
        public class CartItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
        private void Product_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            int productId = Convert.ToInt32(btn.Tag);
            string productName = btn.Parent.Controls.OfType<Label>().First().Text;
            decimal price = Convert.ToDecimal(btn.Parent.Controls.OfType<Label>().Last().Text.Replace("₱", string.Empty));

            // Check if the product is already in the cart
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity++;  // Increase quantity if already in cart
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = productName,
                    Price = price,
                    Quantity = 1
                });
            }

            RefreshCart(); // Refresh cart display after adding
        }
        void RefreshCart()
        {
            dataGridViewCart.Rows.Clear();

            decimal totalAmount = 0;

            foreach (var item in cart)
            {
                totalAmount += item.Price * item.Quantity;

                // Add each item to DataGridView
                dataGridViewCart.Rows.Add(item.ProductName, item.Quantity, item.Price, item.Price * item.Quantity);
            }

            // Display the total amount
            lblTotal.Text = "Total: ₱" + totalAmount.ToString("0.00");
        }
        void LoadProducts()
        {
            flowLayoutPanelProducts.Controls.Clear();

            ConnectionDB db = new ConnectionDB();

            db.Open();
            string query = "SELECT * FROM products";
            MySqlCommand cmd = new MySqlCommand(query, db.Connection);



            MySqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                // CREATE PRODUCT CARD
                Panel card = new Panel();
                card.Width = 150;
                card.Height = 180; // ⬅️ dagdag height for image
                card.BorderStyle = BorderStyle.FixedSingle;

                // 🖼️ IMAGE
                PictureBox pic = new PictureBox();
                pic.Width = 130;
                pic.Height = 80;
                pic.Top = 5;
                pic.Left = 10;
                pic.SizeMode = PictureBoxSizeMode.StretchImage;

                // 👉 Load image from DB
                string imageFileName = dr["image_path"].ToString();

                string folderPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "SavedImages"
                );

                string fullPath = Path.Combine(folderPath, imageFileName);

                if (File.Exists(fullPath))
                {
                    pic.Image = Image.FromFile(fullPath);
                }
                else
                {
                    // fallback image kung wala
                    pic.BackColor = Color.Gray;
                }

                // NAME LABEL
                Label lblName = new Label();
                lblName.Text = dr["name"].ToString();
                lblName.Top = 90;
                lblName.Left = 10;
                lblName.Width = 130;

                // PRICE LABEL
                Label lblPrice = new Label();
                lblPrice.Text = "₱" + dr["price"].ToString();
                lblPrice.Top = 110;
                lblPrice.Left = 10;

                // BUTTON (ADD)
                Button btn = new Button();
                btn.Text = "Add";
                btn.Top = 135;
                btn.Left = 10;
                btn.Width = 120;

                btn.Tag = dr["id"];
                btn.Click += Product_Click;

                // ADD CONTROLS TO CARD
                card.Controls.Add(pic);     // ⬅️ IMAGE FIRST
                card.Controls.Add(lblName);
                card.Controls.Add(lblPrice);
                card.Controls.Add(btn);

                // ADD CARD TO FLOWLAYOUT
                flowLayoutPanelProducts.Controls.Add(card);
            }
        }
    }
}
