namespace Hotel_Management_System;
using Microsoft.Data.SqlClient;

public partial class Form1 : Form
{
    SqlConnection con;

    public Form1()
    {
        InitializeComponent();
        con = new SqlConnection(Database.connectionstring);
    }

    private void button1_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        // Username validation
        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Enter your username.", txtUsername);
            return;
        }

        if (username.Length < 3)
        {
            ShowError("Username must be at least 3 characters.", txtUsername);
            return;
        }

        // Password validation
        if (string.IsNullOrWhiteSpace(password))
        {
            ShowError("Enter your password.", txtPassword);
            return;
        }

        if (password.Length < 8)
        {
            ShowError("Password must be at least 8 characters.", txtPassword);
            return;
        }

        try
        {
            con.Open();

            string query = @"SELECT UserID, Username, PasswordHash, Role
                             FROM Users
                             WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Username", username);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string storedPassword = reader["PasswordHash"].ToString();

                if (password == storedPassword)
                {
                    MessageBox.Show("Login successful!");

                    string role = reader["Role"].ToString() ?? "";

                    MainForm frm = new MainForm(role);
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect password.");
                }
            }
            else
            {
                MessageBox.Show("Username does not exist.");
            }

            reader.Close();
            cmd.Dispose();
            con.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error: " + ex.Message);

            if (con.State == System.Data.ConnectionState.Open)
                con.Close();
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        label2.Text = "Username";

        AcceptButton = button1;
    }

    // Display validation errors
    private void ShowError(string message, TextBox field)
    {
        MessageBox.Show(message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        field.Focus();
        field.SelectAll();
    }

    private void txtPassword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            button1.PerformClick();   
        }
    }
}