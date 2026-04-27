using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Quic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Point_Of_Sale.products
{
    public partial class AddProduct : Form
    {
        string categoryID;
        string imagePath;
        public AddProduct()
        {
            InitializeComponent();
        }

        private void AddProducts_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        public void LoadCategories()
        {
            ConnectionDB db = new ConnectionDB();
            try
            {
                db.Open();
                string query = "SELECT id, name FROM categories";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbCategory.Items.Add(reader["name"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            //SaveFormAsImage();

        }

        // source: google hahahahahahah
        // DO NOT DELETE THIS SHIT
        // BASTA BITMAP, PANEL, RECTANGLE, SAVEFILEDIALOG, SYSTEMDRAWINGIMAGING
        private void SaveFormAsImage()
        {
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            panel1.DrawToBitmap(bmp, new Rectangle(0, 0, panel1.Width, panel1.Height));

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image|*.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show("Saved!");
            }
        } 

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cmbCategory.SelectedItem.ToString();

            ConnectionDB db = new ConnectionDB();
            try
            {
                db.Open();
                string query = "SELECT id FROM categories WHERE name = @name";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@name", category);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // convert niya yung index ng category sa cmb para match sa value ng id sa database
                    categoryID = reader["id"].ToString();
                }
                cmd.Dispose();
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void pictureBoxProductImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                    pictureBoxProductImage.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }
        private void lblUploadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = openFileDialog.FileName;
                    pictureBoxProductImage.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }

        private void btnViewQR_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            string priceText = txtPrice.Text.Trim();
            string stockText = txtStock.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(priceText) || string.IsNullOrEmpty(stockText) || string.IsNullOrEmpty(category) || pictureBoxProductImage.Image == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (!int.TryParse(stockText, out int stock) || stock < 0)
            {
                MessageBox.Show("Please enter a valid stock quantity.");
                return;
            }
            // para sa capital letter ng product name
            if (!string.IsNullOrEmpty(productName)) productName = char.ToUpper(productName[0]) + productName.Substring(1);

            // para maging random siya
            //imagePath = Guid.NewGuid().ToString() + Path.GetExtension(imagePath

            try
            {
                // folder path (documents)
                string folderName = "SavedImages";
                string folderPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    folderName
                );

                Directory.CreateDirectory(folderPath);

                if (pictureBoxProductImage.Image == null)
                {
                    MessageBox.Show("No image to save.");
                    return;
                }

                // ✅ IMPORTANT: assign to CLASS variable (NOT local)
                // generate random file name with .jpg extension
                imagePath = Guid.NewGuid().ToString() + ".jpg";

                // full path
                string filePath = Path.Combine(folderPath, imagePath);

                // save image to folder
                pictureBoxProductImage.Image.Save(filePath, ImageFormat.Jpeg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }

            ConnectionDB db = new ConnectionDB();
            try
            {
                db.Open();

                string query = "INSERT INTO products (name, price, stock, category_id, image_path) VALUES (@name, @price, @stock, @category_id, @imagePath)";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@name", productName);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@category_id", categoryID);
                cmd.Parameters.AddWithValue("@imagePath", imagePath);
                cmd.ExecuteNonQuery();

                using (ShowQR showQRForm = new ShowQR(productName, categoryID, imagePath))
                {
                    showQRForm.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
