using Microsoft.Data.SqlClient;

namespace Hotel_Management_System
{
    public partial class ReportsControl : UserControl
    {
        CancellationTokenSource? cts;
        public ReportsControl() { InitializeComponent(); btnCancel.Enabled = false; }

        async void btnGenerate_Click(object? sender, EventArgs e)
        {
            cts = new CancellationTokenSource();
            CancellationToken ct = cts.Token;
            btnGenerate.Enabled = false; btnCancel.Enabled = true;
            bar.Value = 0; lblStatus.Text = "Loading...";

            IProgress<int> progress = new Progress<int>(p => { bar.Value = p; lblStatus.Text = p + "%"; });

            var prices = new List<decimal>();
            try
            {
                using var con = new SqlConnection(Database.connectionstring);
                await con.OpenAsync(ct);
                using var r = await new SqlCommand("SELECT Price FROM Rooms", con).ExecuteReaderAsync(ct);
                while (await r.ReadAsync(ct)) prices.Add(r.GetDecimal(0));
            }
            catch (OperationCanceledException) { Finish("Cancelled"); return; }
            catch (SqlException ex) { Finish("DB error: " + ex.Message); return; }

            if (prices.Count == 0) { Finish("No rooms found"); return; }

            decimal total = 0;
            object gate = new object();
            Thread worker = new Thread(() =>
            {
                string result;
                try
                {
                    for (int i = 0; i < prices.Count; i++)
                    {
                        ct.ThrowIfCancellationRequested();   
                        Thread.Sleep(300);                   
                        lock (gate) total += prices[i];      
                        progress.Report((i + 1) * 100 / prices.Count);
                    }
                    lock (gate) result = "Done. Total: " + total;
                }
                catch (OperationCanceledException) { result = "Cancelled"; }
                Finish(result);   
            });
            worker.IsBackground = true;
            worker.Start();
        }

        void Finish(string text)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(new Action(() => Finish(text))); return; }
            lblStatus.Text = text;
            btnGenerate.Enabled = true;
            btnCancel.Enabled = false;
        }

        void btnCancel_Click(object? sender, EventArgs e) { cts?.Cancel(); }
    }
}