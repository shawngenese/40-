using MySql.Data.MySqlClient;
using Point_Of_Sale.products;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Point_Of_Sale
{
    public partial class ProductManagement : Form
    {
        public ProductManagement()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoryManagement categoryManagement = new CategoryManagement();
            categoryManagement.Show();
            this.Close();
        }

        private void btnSalesReports_Click(object sender, EventArgs e)
        {
            SalesReport salesReport = new SalesReport();
            salesReport.Show();
            this.Close();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserManagement userManagement = new UserManagement();
            userManagement.Show();
            this.Close();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (AddProduct addProduct = new AddProduct())
            {
                addProduct.ShowDialog();
                LoadProducts();
            }
        }

        public void DisplayCategories()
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
                    cmbCategoryFilter.Items.Add(reader["name"]);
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

        public void LoadProducts()
        {
            // Code to load products from the database and display in the DataGridView
            dgvProducts.Rows.Clear();

            string search = txtSearch.Text.Trim();
            string selectedCategory = cmbCategoryFilter.SelectedItem?.ToString();
            if (selectedCategory == "All") selectedCategory = null;

            ConnectionDB db = new ConnectionDB();
            try
            {
                db.Open();

                string query = @"SELECT * FROM products WHERE (name LIKE @search OR id LIKE @search OR price LIKE @search OR stock LIKE @search)";

                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    query += " AND category_id = (SELECT id FROM categories WHERE name = @category)";
                }

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                if (!string.IsNullOrEmpty(selectedCategory))
                {
                    cmd.Parameters.AddWithValue("@category", selectedCategory);
                }

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvProducts.Rows.Add(
                        reader["id"],
                        reader["name"],
                        reader["price"],
                        reader["stock"],
                        reader["category_id"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void ProductManagement_Load(object sender, EventArgs e)
        {
            LoadProducts();
            DisplayCategories();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            if (dgvProducts.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                var id = dgvProducts.Rows[e.RowIndex].Cells["id"].Value?.ToString();
                var name = dgvProducts.Rows[e.RowIndex].Cells["name"].Value?.ToString();
                var price = dgvProducts.Rows[e.RowIndex].Cells["price"].Value?.ToString();
                var stock = dgvProducts.Rows[e.RowIndex].Cells["stock"].Value?.ToString();
                var category = dgvProducts.Rows[e.RowIndex].Cells["category"].Value?.ToString();

                //if (id == null || name == null || price == null || stock == null || category == null) return;

                EditProduct editProduct = new EditProduct(id, name, price, stock, category);

                if (editProduct.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }

            // delete button sa datagridview
            if (dgvProducts.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                var idCell = dgvProducts.Rows[e.RowIndex].Cells["id"].Value;

                //if (idCell == null) return;

                var id = idCell.ToString();

                //MessageBox.Show($"Delete user with ID: {id}", "Confirm Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ConnectionDB db = new ConnectionDB();
                try
                {
                    db.Open();

                    DialogResult dialogResult = MessageBox.Show("Are you sure do you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        LoadProducts();

                        string query = "DELETE FROM products WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                        cmd.Parameters.AddWithValue("@id", id);
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            //MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("No product found with the specified ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                            
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error Deleting product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    db.Close();
                }
            }
        }
    }
}
