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

namespace Point_Of_Sale
{
    public partial class CategoryManagement : Form
    {
        public CategoryManagement()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductManagement productManagement = new ProductManagement();
            productManagement.Show();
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

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            using (AddCategory addCategory = new AddCategory()) addCategory.ShowDialog();
            LoadCategories();
        }

        public void LoadCategories()
        {
            dgvCategories.Rows.Clear();

            string search = txtSearch.Text.Trim();

            ConnectionDB db = new ConnectionDB();
            try
            {
                db.Open();

                string query = @"SELECT * FROM categories WHERE name LIKE @search OR id LIKE @search";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvCategories.Rows.Add(
                        reader["id"],
                        reader["name"]
                    );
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

        private void CategoryManagement_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void dgvCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            if (dgvCategories.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                string categoryId = dgvCategories.Rows[e.RowIndex].Cells["id"].Value?.ToString();
                string categoryName = dgvCategories.Rows[e.RowIndex].Cells["name"].Value.ToString();
                using (EditCategory editCategory = new EditCategory(categoryId, categoryName)) editCategory.ShowDialog();
                LoadCategories();
            }

            if (dgvCategories.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                var idCell = dgvCategories.Rows[e.RowIndex].Cells["id"].Value;

                var id = idCell.ToString();

                ConnectionDB db = new ConnectionDB();

                try
                {
                    db.Open();

                    DialogResult dialogResult = MessageBox.Show("Are you sure do you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    { 

                        string query = "DELETE FROM categories WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        cmd.Dispose();
                        LoadCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error Deleting user: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    db.Close();
                }
            }
        }
    }
}
