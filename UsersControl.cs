using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Hotel_Management_System
{
    public partial class UsersControl : UserControl
    {
        public UsersControl()
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            label2.Text = "Users Management";

            txtUsername.Multiline = false;
            txtFullName.Multiline = false;
            txtPassword.Multiline = false;
            txtPassword.UseSystemPasswordChar = true;

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Admin", "Receptionist" });

            dgvUsers.Columns.Add("UserID", "User ID");
            dgvUsers.Columns.Add("Username", "Username");
            dgvUsers.Columns.Add("FullName", "Full Name");
            dgvUsers.Columns.Add("Role", "Role");
            dgvUsers.Columns["UserID"].Visible = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvUsers.CellClick += dgvUsers_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            Load += UsersControl_Load;
        }

        private void UsersControl_Load(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using SqlConnection con = new SqlConnection(Database.connectionstring);
                con.Open();

                string query = "SELECT UserID, Username, FullName, Role FROM Users ORDER BY UserID";
                using SqlCommand cmd = new SqlCommand(query, con);
                using SqlDataReader reader = cmd.ExecuteReader();

                dgvUsers.Rows.Clear();

                while (reader.Read())
                {
                    dgvUsers.Rows.Add(
                        reader["UserID"].ToString(),
                        reader["Username"].ToString(),
                        reader["FullName"].ToString(),
                        reader["Role"].ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString();
            txtPassword.Clear();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!IsValid(true, null)) return;

            try
            {
                using SqlConnection con = new SqlConnection(Database.connectionstring);
                con.Open();

                string query = @"INSERT INTO Users (Username, PasswordHash, FullName, Role)
                                 VALUES (@Username, @PasswordHash, @FullName, @Role)";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", txtPassword.Text);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Role", cmbRole.Text);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username is already taken.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("User added successfully.", "Users");
            LoadUsers();
            ClearForm();
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            DataGridViewRow? row = SelectedRow();
            if (row == null)
            {
                Fail("Click a user in the list first.", dgvUsers);
                return;
            }
            if (!IsValid(false, row)) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            bool changePassword = txtPassword.Text.Length > 0;

            try
            {
                using SqlConnection con = new SqlConnection(Database.connectionstring);
                con.Open();

                string query = changePassword
                    ? @"UPDATE Users
                        SET Username = @Username, FullName = @FullName, Role = @Role, PasswordHash = @PasswordHash
                        WHERE UserID = @UserID"
                    : @"UPDATE Users
                        SET Username = @Username, FullName = @FullName, Role = @Role
                        WHERE UserID = @UserID";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Role", cmbRole.Text);
                if (changePassword)
                {
                    cmd.Parameters.AddWithValue("@PasswordHash", txtPassword.Text);
                }

                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    MessageBox.Show("User not found.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadUsers();
                    return;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username is already taken.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error editing user: " + ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("User updated successfully.", "Users");
            LoadUsers();
            ClearForm();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            DataGridViewRow? row = SelectedRow();
            if (row == null)
            {
                Fail("Click a user in the list first.", dgvUsers);
                return;
            }

            DialogResult answer = MessageBox.Show($"Delete user '{row.Cells["Username"].Value}'?", "Users",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);

            try
            {
                using SqlConnection con = new SqlConnection(Database.connectionstring);
                con.Open();

                string query = "DELETE FROM Users WHERE UserID = @UserID";
                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserID", userId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    MessageBox.Show("User not found.", "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadUsers();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user: " + ex.Message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("User deleted successfully.", "Users");
            LoadUsers();
            ClearForm();
        }

        private bool IsValid(bool passwordRequired, DataGridViewRow? editing)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (!Regex.IsMatch(username, @"^[A-Za-z][A-Za-z0-9._]{2,19}$"))
                return Fail("Username must be 3 to 20 characters, start with a letter, and use only letters, numbers, dots, and underscores.", txtUsername);

            bool taken = dgvUsers.Rows.Cast<DataGridViewRow>().Any(r =>
                r != editing && string.Equals(r.Cells["Username"].Value?.ToString(), username, StringComparison.OrdinalIgnoreCase));
            if (taken)
                return Fail("That username is already taken.", txtUsername);

            if (!Regex.IsMatch(txtFullName.Text.Trim(), @"^[\p{L} .'-]{2,50}$"))
                return Fail("Full name must be 2 to 50 characters, using only letters, spaces, dots, hyphens, and apostrophes.", txtFullName);

            if (cmbRole.SelectedIndex == -1)
                return Fail("Choose a role.", cmbRole);

            bool checkPassword = passwordRequired || password.Length > 0;
            if (checkPassword && !Regex.IsMatch(password, @"^(?=.*\p{L})(?=.*\d)\S{8,}$"))
                return Fail("Password must be at least 8 characters with a letter and a number, and no spaces.", txtPassword);

            return true;
        }

        private DataGridViewRow? SelectedRow()
        {
            return dgvUsers.SelectedRows.Count > 0 ? dgvUsers.SelectedRows[0] : null;
        }

        private bool Fail(string message, Control field)
        {
            MessageBox.Show(message, "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
            (field as TextBox)?.SelectAll();
            return false;
        }

        private void ClearForm()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            dgvUsers.ClearSelection();
        }
    }
}