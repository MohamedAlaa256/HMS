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

    public partial class RoomsControl : UserControl
    {
        private readonly string connectionString =
      @"Server=(localdb)\MSSQLLocalDB;Database=HMSDB;Integrated Security=True;TrustServerCertificate=True;";


        private List<Room> rooms = new List<Room>();
        public event Action<Room> RoomUpdated;
        public RoomsControl()


        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }


        private void RoomsControl_Load(object sender, EventArgs e)
        {
            cmbRoomType.Items.Clear();
            cmbRoomType.Items.AddRange(new object[]
            {
                "Single",
                "Double",
                "Suite",
             
            });
            cmbRoomType.SelectedIndex = -1;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[]
            {
                "Available",
                "Reserved",
                "Maintenance"
            });
            cmbStatus.SelectedIndex = -1;
            dgvRooms.Columns.Clear();
            dgvRooms.Rows.Clear();

            dgvRooms.Columns.Add("RoomNumber", "Room Number");
            dgvRooms.Columns.Add("RoomType", "Room Type");
            dgvRooms.Columns.Add("Price", "Price");
            dgvRooms.Columns.Add("Availability", "Availability");
            LoadRooms();

            dgvRooms.AllowUserToAddRows = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RoomNum.Text) ||
                string.IsNullOrWhiteSpace(cmbRoomType.Text) || 
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please enter all required data.");
                return;
            }

            int roomNum;
            double price;

            if (!int.TryParse(RoomNum.Text, out roomNum) || roomNum <= 0)
            {
                MessageBox.Show("Room Number must be a valid positive number.");
                return;
            }

            if (!double.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Price must be a valid positive number.");
                return;
            }

            foreach (DataGridViewRow row in dgvRooms.Rows)
            {
                string existingNumber =
                    row.Cells["RoomNumber"].Value?.ToString() ?? string.Empty;

                if (existingNumber == roomNum.ToString())
                {
                    MessageBox.Show(" room with this number already exists.");
                    return;
                }
            }

            string insertQuery = @"INSERT INTO dbo.Rooms (RoomNumber, RoomType, Price, Status)
                       VALUES (@RoomNumber, @RoomType, @Price, 'Available')";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomNumber", roomNum);
                    cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadRooms();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Room added successfully.");

            RoomNum.Clear();
            cmbRoomType.SelectedIndex = -1;
            txtPrice.Clear();

            RoomNum.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room to edit.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RoomNum.Text) ||
                string.IsNullOrWhiteSpace(cmbRoomType.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please enter all required data.");
                return;
            }

            double price;

            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a valid number.");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than 0.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to save the changes?",
                "Confirm Edit",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.No)
                return;
            int roomNumberValue;
            if (!int.TryParse(RoomNum.Text.Trim(), out roomNumberValue) || roomNumberValue <= 0)
            {
                MessageBox.Show("Room Number must be a valid positive number.");
                return;
            }

            string statusValue = string.IsNullOrWhiteSpace(cmbStatus.Text)
                ? "Available"
                : cmbStatus.Text.Trim();

            string updateQuery = @"UPDATE dbo.Rooms
                                   SET RoomType = @RoomType,
                                       Price = @Price,
                                       Status = @Status
                                   WHERE RoomNumber = @RoomNumber";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomNumber", roomNumberValue);
                    cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Status", statusValue);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("No room found with this number in the database.");
                        return;
                    }
                }

                LoadRooms();
                MessageBox.Show("Room updated successfully.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow == null || dgvRooms.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a room to delete");
                return;
            }

            string roomNumText = dgvRooms.CurrentRow.Cells["RoomNumber"].Value?.ToString() ?? string.Empty;
            if (!int.TryParse(roomNumText, out int roomNumberValue))
            {
                MessageBox.Show("Invalid room number.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this room?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                string deleteQuery = "DELETE FROM dbo.Rooms WHERE RoomNumber = @RoomNumber";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomNumber", roomNumberValue);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LoadRooms();
                    MessageBox.Show("Room deleted successfully");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
            
        private void LoadRooms()
        {
            dgvRooms.Rows.Clear();

            string query = "SELECT RoomNumber, RoomType, Price, Status FROM dbo.Rooms";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgvRooms.Rows.Add(
                            reader["RoomNumber"].ToString(),
                            reader["RoomType"].ToString(),
                            reader["Price"].ToString(),
                            reader["Status"].ToString()
                        );
                    }
                }
            }
        }
    }
    }

