using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Hotel_Management_System
{
    public partial class GuestsControl : UserControl
    {
         
        public GuestsControl()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
           
        }

        private void LoadGuests(string search = "")
        {
            SqlConnection con = new SqlConnection(Database.connectionstring);
            
                try
                {
                    con.Open();

                    string query = @"
                SELECT GuestID, FullName, Phone, Email,Status
                FROM Guests
                WHERE FullName LIKE @Search
                   OR Phone LIKE @Search
                   OR Email LIKE @Search
                   OR Status LIKE @Search";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                        .Value = "%" + search + "%";

                    SqlDataReader reader = cmd.ExecuteReader();

                    dgvGuests.Rows.Clear();

                    while (reader.Read())
                    {
                        dgvGuests.Rows.Add(
                            reader["GuestID"],
                            reader["FullName"],
                            reader["Phone"],
                            reader["Email"],
                            reader["Status"]
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
        }
        

        private void GuestUserControl_Load(object sender, EventArgs e)
        {
            // Clear any default structures
            dgvGuests.Columns.Clear();
            dgvGuests.Rows.Clear();

            // Setup columns manually
            dgvGuests.Columns.Add("GuestID", "Guest ID");
            dgvGuests.Columns.Add("FullName", "Full Name");
            dgvGuests.Columns.Add("Phone", "Phone Number");
            dgvGuests.Columns.Add("Email", "Email Address");
            dgvGuests.Columns.Add("Status", "Guest Status");
            LoadGuests();
            // Allow manual row insertions directly to the UI collection
            dgvGuests.AllowUserToAddRows = false;
        }

        private void AddGuest()
        {
            SqlConnection con = new SqlConnection(Database.connectionstring);

            try
            {
                con.Open();

                string query = @"INSERT INTO Guests (FullName, Phone, Email)
                         VALUES (@FullName, @Phone, @Email)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                cmd.ExecuteNonQuery();

                cmd.Dispose();
                con.Close();

                MessageBox.Show("Guest added successfully.");

                LoadGuests();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding guest: " + ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            //validate that the guest name is not empty or whitespace
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter a valid Guest Name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFullName.Focus();
                return;
            }
            //validate that the guest phone number is not empty or whitespace
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter a valid Phone Number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
                return;
            }
            //validate that the guest email is not empty or whitespace
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid Email.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }
            AddGuest();
            ClearInputs();
        }
        private void EditGuest()
        {
            int guestID = Convert.ToInt32(
                dgvGuests.CurrentRow.Cells["GuestID"].Value
            );

            SqlConnection con = new SqlConnection(Database.connectionstring);
            SqlCommand cmd = null;

            try
            {
                con.Open();

                string query = @"UPDATE Guests
                         SET FullName = @FullName,
                             Phone = @Phone,
                             Email = @Email
                         WHERE GuestID = @GuestID";

                cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@GuestID", guestID);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Guest updated successfully.");
                    LoadGuests();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Guest not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error editing guest: " + ex.Message);
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();

                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Dispose();
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in all guest information.");
                return;
            }

            if (dgvGuests.CurrentRow == null)
            {
                MessageBox.Show("Please select a guest to edit.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            EditGuest();
        }

        private void DeleteGuest()
        {
            if (dgvGuests.CurrentRow == null)
            {
                MessageBox.Show("Please select a guest to delete.");
                return;
            }

            int guestID = Convert.ToInt32(
                dgvGuests.CurrentRow.Cells["GuestID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this guest?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            SqlConnection con = new SqlConnection(Database.connectionstring);

            try
            {
                con.Open();
                string checkQuery = @"SELECT COUNT(*)
                              FROM Bookings
                              WHERE GuestID = @GuestID";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue("@GuestID", guestID);

                int bookingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                checkCmd.Dispose();

                // mmno3 ya rgola
                if (bookingCount > 0)
                {
                    MessageBox.Show(
                        "Cannot delete this guest because they have booking records.",
                        "Delete Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // ems7 lw mfish bookings
                string query = "DELETE FROM Guests WHERE GuestID = @GuestID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@GuestID", guestID);

                int rowsAffected = cmd.ExecuteNonQuery();

                cmd.Dispose();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Guest deleted successfully.");

                    LoadGuests();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Guest not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting guest: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Dispose();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow == null)
            {
                MessageBox.Show("Please select a guest to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
         
            DeleteGuest();
        }
        private void ClearInputs()
        {
            txtGuestID.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        private void txtSearchGuest_TextChanged(object sender, EventArgs e)
        {
            LoadGuests(txtSearchGuest.Text.Trim());
        }

        private void dgvGuests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvGuests.Rows[e.RowIndex];

            txtGuestID.Text = row.Cells["GuestID"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
        }
    }
}
