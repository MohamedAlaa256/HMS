using System.Net.Sockets;

namespace Hotel_Management_System
{
    public partial class ClientForm : Form
    {
        TcpClient? tcp;
        NetworkStream? ns;
        CancellationTokenSource? cts;

        public ClientForm()
        {
            InitializeComponent();
            btnDisconnect.Enabled = false;
            lblStatus.Text = "DISCONNECTED";
        }

        void Log(string t) { txtLog.AppendText(t + "\r\n"); }   

        async void btnConnect_Click(object? sender, EventArgs e)
        {
            if (txtHost.Text.Trim() == "" || !int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            { MessageBox.Show("Enter a host and a port (1-65535)"); return; }

            btnConnect.Enabled = false;
            lblStatus.Text = "CONNECTING...";
            tcp = new TcpClient();
            cts = new CancellationTokenSource();
            try
            {
                await tcp.ConnectAsync(txtHost.Text.Trim(), port, cts.Token);
                ns = tcp.GetStream();
                btnDisconnect.Enabled = true;
                lblStatus.Text = "CONNECTED";
                Log("Connected");

                string? msg;
                while ((msg = await Net.ReceiveAsync(ns, cts.Token)) != null)
                {
                    Log("<< " + msg);
                    if (msg == "SERVER_SHUTDOWN") break;
                }
                Log("Server closed the connection");
            }
            catch (SocketException ex) { Log("Cannot connect: " + ex.Message); }
            catch (OperationCanceledException) { Log("Disconnected"); }
            catch (IOException ex) { Log("Connection lost: " + ex.Message); }
            catch (InvalidDataException) { Log("Bad data from server"); }
            catch (ObjectDisposedException) { Log("Disconnected"); }
            finally
            {
                tcp.Close();
                ns = null;
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                lblStatus.Text = "DISCONNECTED";
            }
        }

        async void btnSend_Click(object? sender, EventArgs e)
        {
            string t = txtMessage.Text.Trim();
            if (ns == null) { MessageBox.Show("Not connected"); return; }
            if (t.Length == 0 || t.Length > 500) return;
            try { await Net.SendAsync(ns, t); txtMessage.Clear(); }
            catch (IOException) { Log("Send failed"); }
            catch (ObjectDisposedException) { Log("Not connected"); }
        }

        void btnDisconnect_Click(object? sender, EventArgs e)
        {
            cts?.Cancel();
            tcp?.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            cts?.Cancel();
            tcp?.Close();
            base.OnFormClosed(e);
        }
    }
}