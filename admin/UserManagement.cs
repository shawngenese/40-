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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Point_Of_Sale
{
    public partial class UserManagement : Form
    {
        public UserManagement()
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

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (AddUser addUser = new AddUser())
            {
                if (addUser.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        public void LoadUsers()
        {
            dgvUsers.Rows.Clear();

            string search = txtSearch.Text.Trim();
            string role = cmbRoleFilter.SelectedItem?.ToString();
            string status = cmbStatusFilter.SelectedItem?.ToString();
            ConnectionDB db = new ConnectionDB();

            try
            {
                db.Open();

                string query = "SELECT * FROM users WHERE 1=1";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = db.Connection;

                // 🔍 SEARCH
                if (!string.IsNullOrEmpty(search))
                {
                    query += @" AND (
                        id LIKE @search OR 
                        username LIKE @search OR 
                        role LIKE @search OR 
                        status LIKE @search)";
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                }

                // 🎭 ROLE FILTER
                if (!string.IsNullOrEmpty(role) && role != "All")
                {
                    query += " AND role = @role";
                    cmd.Parameters.AddWithValue("@role", role);
                }

                // 📊 STATUS FILTER
                if (!string.IsNullOrEmpty(status) && status != "All")
                {
                    query += " AND status = @status";
                    cmd.Parameters.AddWithValue("@status", status);
                }

                cmd.CommandText = query;

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvUsers.Rows.Add(
                        reader["id"],
                        reader["username"],
                        reader["password"],
                        reader["role"],
                        reader["status"]
                    );
                }

                //dgvUsers.Rows.Add();
                //int rowIndex = dgvUsers.Rows.Count - 1;

                //dgvUsers.Rows[rowIndex].Cells["idCell"].Value = reader["id"];
                //dgvUsers.Rows[rowIndex].Cells[""].Value = reader["username"];
                //dgvUsers.Rows[rowIndex].Cells["cellUsername"].Value = reader["password"];
                //dgvUsers.Rows[rowIndex].Cells["cellRole"].Value = reader["role"];
                //dgvUsers.Rows[rowIndex].Cells["cellStatus"].Value = reader["status"];

                //db.Open();

                //string query = "SELECT * FROM users WHERE id LIKE @search OR username LIKE @search OR role LIKE @search OR status LIKE @search";
                //MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                //DataTable dt = new DataTable();
                //adapter.Fill(dt);
                //dgvUsers.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
        private void UserManagement_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            if (dgvUsers.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                var id = dgvUsers.Rows[e.RowIndex].Cells["id"].Value?.ToString();
                var username = dgvUsers.Rows[e.RowIndex].Cells["username"].Value?.ToString();
                var password = dgvUsers.Rows[e.RowIndex].Cells["password"].Value?.ToString();
                var role = dgvUsers.Rows[e.RowIndex].Cells["role"].Value?.ToString();
                var status = dgvUsers.Rows[e.RowIndex].Cells["status"].Value?.ToString();

                //if (id == null || username == null || password == null || role == null || status == null) return;

                EditUser editUser = new EditUser(id, username, password, role, status);

                if (editUser.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }

            // delete button sa datagridview
            if (dgvUsers.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                var idCell = dgvUsers.Rows[e.RowIndex].Cells["id"].Value;
               
                //if (idCell == null) return;

                var id = idCell.ToString();

                //MessageBox.Show($"Delete user with ID: {id}", "Confirm Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ConnectionDB db = new ConnectionDB();
                try
                {
                    db.Open();

                    DialogResult dialogResult = MessageBox.Show("Are you sure do you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        DialogResult dialogResult2 = MessageBox.Show("Are you really realy sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (dialogResult2 == DialogResult.Yes)
                        {
                            DialogResult dialogResult3 = MessageBox.Show("Are you really really really sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (dialogResult3 == DialogResult.Yes)
                            {
                                LoadUsers();

                                string query = "DELETE FROM users WHERE id = @id";
                                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                                cmd.Parameters.AddWithValue("@id", id);
                                int result = cmd.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    //MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    //LoadUsers();
                                }
                                else
                                {
                                    MessageBox.Show("No user found with the specified ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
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
