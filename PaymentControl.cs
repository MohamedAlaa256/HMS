using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Hotel_Management_System
{
    public partial class PaymentControl : UserControl
    {
        public PaymentControl()
        {
            InitializeComponent();
            TestConnection();
            LoadGuests();
            this.Dock = DockStyle.Fill;
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (cmbGuestName.SelectedIndex == -1)
            {
                MessageBox.Show("Select a guest name", "Validation");
                cmbGuestName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Amount is required", "Validation");
                txtAmount.Focus();
                return;
            }

            double amount;
            if (!double.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Amount is not valid", "Validation");
                txtAmount.Focus();
                return;
            }

            if (cmbPaymentMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Select a method", "Validation");
                cmbPaymentMethod.Focus();
                return;
            }

            if (cmbPaymentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Select a Payment Status", "Validation");
                cmbPaymentStatus.Focus();
                return;
            }
            int bookingID;

            string connectionString =
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HMSDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                SELECT b.BookingID
                FROM Bookings b
                INNER JOIN Guests g ON b.GuestID = g.GuestID
                WHERE g.FullName = @GuestName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GuestName", cmbGuestName.SelectedItem.ToString());

                    object result = command.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("No booking found for this guest.");
                        return;
                    }

                    bookingID = Convert.ToInt32(result);
                }
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                INSERT INTO Payments
                (BookingID, Amount, PaymentMethod, PaymentStatus)
                VALUES
                (@BookingID, @Amount, @PaymentMethod, @PaymentStatus)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BookingID", bookingID);
                    command.Parameters.AddWithValue("@Amount", amount);
                    command.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@PaymentStatus", cmbPaymentStatus.SelectedItem.ToString());

                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Payment processed successfully", "Success");
        }
        private void TestConnection()
        {
            string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HMSDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
            }
        }
        private void LoadGuests()
        {
            string connectionString =
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HMSDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT GuestID, FullName FROM Guests";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    cmbGuestName.Items.Clear();

                    while (reader.Read())
                    {
                        cmbGuestName.Items.Add(reader["FullName"].ToString());
                    }
                }
            }
        }
    }
}   
