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
    public partial class Check_outControl : UserControl
    {
        public Check_outControl()
        {
            InitializeComponent();

            LoadGuests();
            LoadRooms();

            this.Dock = DockStyle.Fill;
        }

        private void LoadGuests()
        {
            using (SqlConnection con = new SqlConnection(Database.connectionstring))
            {
                try
                {
                    con.Open();

                    string query = @"SELECT GuestID, FullName
                             FROM Guests
                             WHERE Status = 'Checked In'";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbGuestName.DataSource = dt;
                    cmbGuestName.DisplayMember = "FullName";
                    cmbGuestName.ValueMember = "GuestID";
                    cmbGuestName.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading guests: " + ex.Message);
                }
            }
        }

        private void LoadRooms()
        {
            using (SqlConnection con = new SqlConnection(Database.connectionstring))
            {
                try
                {
                    con.Open();

                    string query = @"SELECT RoomID, RoomNumber
                             FROM Rooms
                             WHERE Status = 'Occupied'";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbRoomNum.DataSource = dt;
                    cmbRoomNum.DisplayMember = "RoomNumber";
                    cmbRoomNum.ValueMember = "RoomID";
                    cmbRoomNum.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading rooms: " + ex.Message);
                }
            }
        }

        private void btnConfirmCheckOut_Click(object sender, EventArgs e)
        {
            // Validate selections
            if (cmbGuestName.SelectedIndex == -1 ||
                cmbRoomNum.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a guest and room number.");
                return;
            }

            // Get database IDs
            int guestID = Convert.ToInt32(cmbGuestName.SelectedValue);
            int roomID = Convert.ToInt32(cmbRoomNum.SelectedValue);

            using (SqlConnection con = new SqlConnection(Database.connectionstring))
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // 1. Update booking status
                    string bookingQuery = @"
                UPDATE Bookings
                SET Status = 'Checked Out'
                WHERE GuestID = @GuestID
                AND RoomID = @RoomID
                AND Status = 'Checked In'";

                    SqlCommand bookingCmd = new SqlCommand(
                        bookingQuery, con, transaction);

                    bookingCmd.Parameters.AddWithValue("@GuestID", guestID);
                    bookingCmd.Parameters.AddWithValue("@RoomID", roomID);

                    int bookingResult = bookingCmd.ExecuteNonQuery();

                    if (bookingResult == 0)
                    {
                        throw new Exception("No active booking found for this guest and room.");
                    }

                    // 2. Update room status
                    string roomQuery = @"
                UPDATE Rooms
                SET Status = 'Available'
                WHERE RoomID = @RoomID";

                    SqlCommand roomCmd = new SqlCommand(
                        roomQuery, con, transaction);

                    roomCmd.Parameters.AddWithValue("@RoomID", roomID);

                    roomCmd.ExecuteNonQuery();

                    // 3. Update guest status
                    string guestQuery = @"
                UPDATE Guests
                SET Status = 'Checked Out'
                WHERE GuestID = @GuestID";

                    SqlCommand guestCmd = new SqlCommand(
                        guestQuery, con, transaction);

                    guestCmd.Parameters.AddWithValue("@GuestID", guestID);

                    guestCmd.ExecuteNonQuery();

                    // Commit all changes
                    transaction.Commit();

                    MessageBox.Show(
                        "Guest checked out successfully!",
                        "Check-Out Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh ComboBoxes
                    LoadGuests();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Check-out failed: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}
