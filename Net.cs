using System.Net.Sockets;
using System.Text;

namespace Hotel_Management_System
{
    public static class Net
    {
        static readonly SemaphoreSlim sendLock = new SemaphoreSlim(1);

        public static async Task SendAsync(NetworkStream s, string text)
        {
            byte[] body = Encoding.UTF8.GetBytes(text);
            byte[] frame = new byte[4 + body.Length];
            BitConverter.GetBytes(body.Length).CopyTo(frame, 0);   
            body.CopyTo(frame, 4);
            await sendLock.WaitAsync();
            try { await s.WriteAsync(frame, 0, frame.Length); }
            finally { sendLock.Release(); }
        }

        public static async Task<string?> ReceiveAsync(NetworkStream s, CancellationToken ct)
        {
            byte[] head = new byte[4];
            if (!await ReadExact(s, head, ct)) return null;
            int len = BitConverter.ToInt32(head, 0);
            if (len < 0 || len > 4096) throw new InvalidDataException("bad length");
            byte[] body = new byte[len];
            if (!await ReadExact(s, body, ct)) return null;
            return Encoding.UTF8.GetString(body);
        }

        static async Task<bool> ReadExact(NetworkStream s, byte[] buf, CancellationToken ct)
        {
            int got = 0;
            while (got < buf.Length)
            {
                int n = await s.ReadAsync(buf, got, buf.Length - got, ct);
                if (n == 0) return false;
                got += n;
            }
            return true;
        }
    }
}