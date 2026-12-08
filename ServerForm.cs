using System.Net;
using System.Net.Sockets;

namespace Hotel_Management_System
{

    public partial class ServerForm : Form
    {
        TcpListener? listener;
        CancellationTokenSource? cts;
        readonly List<TcpClient> clients = new List<TcpClient>();
        readonly object gate = new object();   

        public ServerForm()
        {
            InitializeComponent();
            btnStop.Enabled = false;
            lblStatus.Text = "STOPPED";
        }

        void Log(string t) 
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(new Action(() => Log(t)));
            else txtLog.AppendText(t + "\r\n");
        }

        int Count() { lock (gate) return clients.Count; }

        async void btnStart_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            { MessageBox.Show("Port must be 1-65535"); return; }

            try { listener = new TcpListener(IPAddress.Any, port); listener.Start(); }
            catch (SocketException ex) { MessageBox.Show(ex.Message); return; }

            cts = new CancellationTokenSource();
            CancellationToken ct = cts.Token;
            btnStart.Enabled = false; btnStop.Enabled = true;
            lblStatus.Text = "RUNNING on port " + port;
            Log("Server started");

            try
            {
                while (true)
                {
                    TcpClient c = await listener.AcceptTcpClientAsync(ct);
                    lock (gate) clients.Add(c);
                    Log("Client connected. Total: " + Count());
                    _ = Handle(c, ct);  
                }
            }
            catch (OperationCanceledException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }

        async Task Handle(TcpClient c, CancellationToken ct)
        {
            string who = c.Client.RemoteEndPoint?.ToString() ?? "client";
            try
            {
                NetworkStream ns = c.GetStream();
                string? msg;
                while ((msg = await Net.ReceiveAsync(ns, ct)) != null)
                {
                    Log("RX " + who + ": " + msg);
                    await Broadcast(who + ": " + msg);   
                }
            }
            catch (OperationCanceledException) { }
            catch (IOException) { }
            catch (InvalidDataException) { Log("Bad data from " + who); }
            catch (ObjectDisposedException) { }
            finally
            {
                lock (gate) clients.Remove(c);
                c.Close();
                Log("Client disconnected: " + who + ". Total: " + Count());
            }
        }

        async Task Broadcast(string text)
        {
            List<TcpClient> copy;
            lock (gate) copy = new List<TcpClient>(clients);
            foreach (var c in copy)
            {
                try { await Net.SendAsync(c.GetStream(), text); }
                catch (Exception) { }  
            }
        }

        async void btnStop_Click(object? sender, EventArgs e)
        {
            btnStop.Enabled = false;
            await Broadcast("SERVER_SHUTDOWN");   
            cts?.Cancel();
            listener?.Stop();
            lock (gate) foreach (var c in clients) c.Close();
            btnStart.Enabled = true;               
            lblStatus.Text = "STOPPED";
            Log("Server stopped");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            cts?.Cancel();
            listener?.Stop();
            lock (gate) foreach (var c in clients) c.Close();
            base.OnFormClosed(e);
        }
    }
}