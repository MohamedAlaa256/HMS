using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class MainForm : Form
    {
        private readonly string currentRole;

        public MainForm(string role)
        {
            InitializeComponent();
            currentRole = role;
        }

        private void LoadPage(UserControl page)
        {
            centerPanel.Controls.Clear();

            page.Dock = DockStyle.Fill;

            centerPanel.Controls.Add(page);
            page.BringToFront();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            LoadPage(new RoomsControl());
        }

        private void btnGuests_Click(object sender, EventArgs e)
        {
            LoadPage(new GuestsControl());
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            LoadPage(new Check_inControl());
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            LoadPage(new Check_outControl());
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            LoadPage(new PaymentControl());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!string.Equals(currentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You are not authorized to open the Users page.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadPage(new UsersControl());
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();

                this.Hide();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadPage(new ReportsControl());
        }

        private void btnServer_Click(object sender, EventArgs e)
        {
            new ServerForm().Show();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            new ClientForm().Show();
        }
    }
}