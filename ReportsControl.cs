using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Hotel_Management_System
{
    public partial class ReportsControl : UserControl
    {
        CancellationTokenSource? cts;

        public ReportsControl()
        {
            InitializeComponent();

            cmbReport.Items.Clear();

            cmbReport.Items.Add("Guests");
            cmbReport.Items.Add("Rooms");
            cmbReport.Items.Add("Bookings");
            cmbReport.Items.Add("Payments");

            cmbReport.SelectedIndex = -1;

            btnCancel.Enabled = false;
            btnImport.Enabled = false;
        }

        // The query for each report in the dropdown
        static string GetQuery(string report)
        {
            switch (report)
            {
                case "Guests":
                    return "SELECT GuestID, FullName, Phone, Email, Status FROM Guests";
                case "Rooms":
                    return "SELECT RoomID, RoomNumber, RoomType, Price, Status FROM Rooms";
                case "Bookings":
                    return @"SELECT b.BookingID, g.FullName, r.RoomNumber, b.CheckInDate, b.CheckOutDate, b.Status
                             FROM Bookings b
                             INNER JOIN Guests g ON b.GuestID = g.GuestID
                             INNER JOIN Rooms r ON b.RoomID = r.RoomID";
                default:
                    return @"SELECT p.PaymentID, p.BookingID, g.FullName, p.Amount, p.PaymentMethod, p.PaymentStatus
                             FROM Payments p
                             INNER JOIN Bookings b ON p.BookingID = b.BookingID
                             INNER JOIN Guests g ON b.GuestID = g.GuestID";
            }
        }

        // Import is only allowed for Guests and Rooms
        void cmbReport_SelectedIndexChanged(object? sender, EventArgs e)
        {
            btnImport.Enabled = cmbReport.Text == "Guests" || cmbReport.Text == "Rooms";
        }

        // ---------------- GENERATE CSV ----------------

        async void btnGenerate_Click(object? sender, EventArgs e)
        {
            if (cmbReport.SelectedIndex == -1)
            {
                MessageBox.Show("Choose a report first.");
                return;
            }

            string report = cmbReport.Text;

            using var dlg = new SaveFileDialog();
            dlg.Filter = "CSV files (.csv)|.csv";
            dlg.FileName = report + ".csv";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            cts = new CancellationTokenSource();
            btnGenerate.Enabled = false;
            btnCancel.Enabled = true;
            bar.Value = 0;
            lblStatus.Text = "Generating...";

            try
            {
                var sb = new StringBuilder();

                using var con = new SqlConnection(Database.connectionstring);
                await con.OpenAsync(cts.Token);
                using var cmd = new SqlCommand(GetQuery(report), con);
                using var r = await cmd.ExecuteReaderAsync(cts.Token);

                // first line = column names
                var names = new List<string>();
                for (int i = 0; i < r.FieldCount; i++) names.Add(r.GetName(i));
                sb.AppendLine(string.Join(",", names));

                // one line per row
                int count = 0;
                while (await r.ReadAsync(cts.Token))
                {
                    var cells = new List<string>();
                    for (int i = 0; i < r.FieldCount; i++) cells.Add(Clean(r.GetValue(i)));
                    sb.AppendLine(string.Join(",", cells));
                    count++;
                }

                // UTF8 with BOM so Excel shows Arabic names correctly
                await File.WriteAllTextAsync(dlg.FileName, sb.ToString(), new UTF8Encoding(true), cts.Token);

                bar.Value = 100;
                lblStatus.Text = "Done. " + count + " row(s) saved to " + dlg.FileName;
            }
            catch (OperationCanceledException) { lblStatus.Text = "Cancelled"; }
            catch (Exception ex) { lblStatus.Text = "Error: " + ex.Message; }
            finally
            {
                btnGenerate.Enabled = true;
                btnCancel.Enabled = false;
            }
        }

        void btnCancel_Click(object? sender, EventArgs e) { cts?.Cancel(); }

        // Turns a value into safe CSV text
        static string Clean(object v)
        {
            if (v is DBNull) return "";

            string s;
            if (v is decimal d) s = d.ToString("0.00", CultureInfo.InvariantCulture);
            else if (v is DateTime dt) s = dt.ToString("yyyy-MM-dd");
            else s = Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";

            s = s.Replace("\r", " ").Replace("\n", " ");

            if (s.Contains(',') || s.Contains('"'))
                s = "\"" + s.Replace("\"", "\"\"") + "\"";

            return s;
        }

        // ---------------- IMPORT CSV ----------------

        async void btnImport_Click(object? sender, EventArgs e)
        {
            string report = cmbReport.Text;

            using var dlg = new OpenFileDialog();
            dlg.Filter = "CSV files (.csv)|.csv";
            if (dlg.ShowDialog() != DialogResult.OK) return;

            int added = 0, skipped = 0;

            try
            {
                string[] lines = await File.ReadAllLinesAsync(dlg.FileName);

                using var con = new SqlConnection(Database.connectionstring);
                await con.OpenAsync();

                for (int i = 1; i < lines.Length; i++)   // line 0 is the header
                {
                    if (lines[i].Trim() == "") continue;

                    string[] f = SplitLine(lines[i]);

                    try
                    {
                        // same column order as the exported file
                        if (f.Length < 4 || f[1] == "") throw new Exception("bad row");

                        using var cmd = new SqlCommand();
                        cmd.Connection = con;

                        if (report == "Guests")
                        {
                            cmd.CommandText = "INSERT INTO Guests (FullName, Phone, Email) VALUES (@a, @b, @c)";
                            cmd.Parameters.AddWithValue("@a", f[1]);
                            cmd.Parameters.AddWithValue("@b", f[2]);
                            cmd.Parameters.AddWithValue("@c", f[3]);
                        }
                        else
                        {
                            cmd.CommandText = "INSERT INTO Rooms (RoomNumber, RoomType, Price) VALUES (@a, @b, @c)";
                            cmd.Parameters.AddWithValue("@a", int.Parse(f[1]));
                            cmd.Parameters.AddWithValue("@b", f[2]);
                            cmd.Parameters.AddWithValue("@c", decimal.Parse(f[3], CultureInfo.InvariantCulture));
                        }

                        await cmd.ExecuteNonQueryAsync();
                        added++;
                    }
                    catch (Exception)
                    {
                        skipped++;   // bad row, or room number already exists
                    }
                }

                bar.Value = 100;
                lblStatus.Text = "Imported " + added + " row(s). Skipped " + skipped + ".";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Import failed: " + ex.Message;
            }
        }

        // Splits one CSV line into fields (handles "quoted, text")
        static string[] SplitLine(string line)
        {
            var fields = new List<string>();
            var sb = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else quoted = !quoted;
                }
                else if (c == ',' && !quoted)
                {
                    fields.Add(sb.ToString());
                    sb.Clear();
                }
                else sb.Append(c);
            }

            fields.Add(sb.ToString());
            return fields.Select(x => x.Trim()).ToArray();
        }
    }
}