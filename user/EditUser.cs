using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Point_Of_Sale
{
    public partial class EditUser : Form
    {
        private string userId;
        private string userUsername;
        private string userPassword;
        private string userRole;
        private string userStatus;

        public EditUser(string id, string username, string password, string role, string status)
        {
            InitializeComponent();
            userId = id;
            userUsername = username;
            userPassword = password;
            userRole = role;
            userStatus = status;
        }

        private void EditUser_Load(object sender, EventArgs e)
        {
            txtID.Text = userId;
            txtUsername.Text = userUsername;
            txtPassword.Text = userPassword;
            cmbRole.SelectedItem = userRole;
            cmbStatus.SelectedItem = userStatus;
        }


        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID.Text);
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString();
            string status = cmbStatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please enter all required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //MessageBox.Show($"User updated successfully! {id},{username}, {role}, {status}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ConnectionDB db = new ConnectionDB();

            try
            {
                db.Open();

                string query = "UPDATE users SET username = @username, password = @password, role = @role, status = @status WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@status", status);
                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    MessageBox.Show("No user found with the specified ID.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    // You might want to call a method to refresh the user list in the main form here
                    // For example: mainForm.LoadUsers();
                }
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
