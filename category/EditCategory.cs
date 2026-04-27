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
    public partial class EditCategory : Form
    {
        private string categoryId;
        private string categoryName;
        public EditCategory(string id, string name)
        {
            InitializeComponent();
            categoryId = id;
            categoryName = name;
        }

        private void EditCategory_Load(object sender, EventArgs e)
        {
            txtID.Text = categoryId;
            txtCategoryName.Text = categoryName;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveCategory_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            string name = txtCategoryName.Text;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a category name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ConnectionDB db = new ConnectionDB();
            
            try
            {
                db.Open();
                string query = "UPDATE categories SET name = @name WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
