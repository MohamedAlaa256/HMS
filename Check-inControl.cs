using Microsoft.Data.SqlClient;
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
    public partial class Check_inControl : UserControl
    {
        public Check_inControl()
        {
            InitializeComponent();
            LoadGuests();
            LoadRooms();

            this.Dock = DockStyle.Fill;
        }
        private void LoadGuests()
        {
            SqlConnection con = new SqlConnection(Database.connectionstring);

            try
            {
                con.Open();

                string query = @"SELECT GuestID, FullName
                                 FROM Guests
                                 WHERE Status = 'Registered' OR Status = 'Checked Out'";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cmbGuestName.DataSource = dt;
                cmbGuestName.DisplayMember = "FullName";
                cmbGuestName.ValueMember = "GuestID";
                cmbGuestName.SelectedIndex = -1;

                reader.Close();
                cmd.Dispose();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // Load available rooms into ComboBox
        private void LoadRooms()
        {
            SqlConnection con = new SqlConnection(Database.connectionstring);

            try
            {
                con.Open();

                string query = @"SELECT RoomID, RoomNumber
                                 FROM Rooms
                                 WHERE Status = 'Available'";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cmbRoomNum.DataSource = dt;
                cmbRoomNum.DisplayMember = "RoomNumber";
                cmbRoomNum.ValueMember = "RoomID";
                cmbRoomNum.SelectedIndex = -1;

                reader.Close();
                cmd.Dispose();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }


        private void btnConfirmCheckIn_Click(object sender, EventArgs e)
        {
            // Validate selections
            if (cmbGuestName.SelectedIndex == -1 ||
                cmbRoomNum.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a guest and a room number.");
                return;
            }

            // Retrieve actual database IDs
            int guestID = Convert.ToInt32(cmbGuestName.SelectedValue);
            int roomID = Convert.ToInt32(cmbRoomNum.SelectedValue);

            // Validate dates
            DateTime checkInDate = dateTimePicker1.Value.Date;
            DateTime checkOutDate = dateTimePicker2.Value.Date;

            if (checkOutDate <= checkInDate)
            {
                MessageBox.Show("Check-out date must be after check-in date.",
                    "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlConnection con = new SqlConnection(Database.connectionstring);

            try
            {
                con.Open();

               
                string roomQuery = @"SELECT Status
                             FROM Rooms
                             WHERE RoomID = @RoomID";

                SqlCommand roomCmd = new SqlCommand(roomQuery, con);
                roomCmd.Parameters.AddWithValue("@RoomID", roomID);

                object roomStatus = roomCmd.ExecuteScalar();

                roomCmd.Dispose();

                if (roomStatus == null || roomStatus.ToString() != "Available")
                {
                    MessageBox.Show("This room is not available.");
                    return;
                }

                // Check overlapping bookings
                string checkQuery = @"SELECT COUNT(*)
                              FROM Bookings
                              WHERE RoomID = @RoomID
                              AND Status IN ('Reserved', 'Checked In')
                              AND CheckInDate < @CheckOutDate
                              AND CheckOutDate > @CheckInDate";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                checkCmd.Parameters.AddWithValue("@RoomID", roomID);
                checkCmd.Parameters.AddWithValue("@CheckInDate", checkInDate);
                checkCmd.Parameters.AddWithValue("@CheckOutDate", checkOutDate);

                int existingBookings = Convert.ToInt32(checkCmd.ExecuteScalar());

                checkCmd.Dispose();

                if (existingBookings > 0)
                {
                    MessageBox.Show("This room is already booked during these dates.");
                    return;
                }

                // Insert booking
                string insertQuery = @"INSERT INTO Bookings
                               (GuestID, RoomID, CheckInDate, CheckOutDate, Status)
                               VALUES
                               (@GuestID, @RoomID, @CheckInDate, @CheckOutDate, 'Checked In')";

                SqlCommand insertCmd = new SqlCommand(insertQuery, con);

                insertCmd.Parameters.AddWithValue("@GuestID", guestID);
                insertCmd.Parameters.AddWithValue("@RoomID", roomID);
                insertCmd.Parameters.AddWithValue("@CheckInDate", checkInDate);
                insertCmd.Parameters.AddWithValue("@CheckOutDate", checkOutDate);

                insertCmd.ExecuteNonQuery();

                insertCmd.Dispose();

                // Update room status
                string updateQuery = @"UPDATE Rooms
                               SET Status = 'Occupied'
                               WHERE RoomID = @RoomID";

                SqlCommand updateCmd = new SqlCommand(updateQuery, con);

                updateCmd.Parameters.AddWithValue("@RoomID", roomID);

                updateCmd.ExecuteNonQuery();

                updateCmd.Dispose();
                string updateQuery2 = @"UPDATE Guests
                               SET Status = 'Checked In'
                               WHERE GuestID = @GuestID";

                SqlCommand updateCmd2 = new SqlCommand(updateQuery2, con);

                updateCmd2.Parameters.AddWithValue("@GuestID", guestID);

                updateCmd2.ExecuteNonQuery();

                updateCmd2.Dispose();

                MessageBox.Show("Guest checked in successfully!",
                    "Check-In Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh available rooms and guests
                LoadRooms();
                LoadGuests();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Check-in failed: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Dispose();
            }
        }

    }
}
