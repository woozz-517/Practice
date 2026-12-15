using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Automation.Peers;
using System.Threading;
using System.IO;

using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Net;
using OpenCvSharp.XImgProc;

namespace opencv_0918
{
    public partial class _128_Video_Chat : Form
    {
        private UdpClient udpServer;
        private UdpClient udpClient;
        private Thread receiveThread;
        private bool isRunning = true;

        private VideoCapture capture;
        private CancellationTokenSource cts;

        public _128_Video_Chat()
        {
            InitializeComponent();
        }

        private async void btn_Toggle_Click(object sender, EventArgs e)
        {
            string targetIp = "127.0.0.1";        // 연결하고싶은 상대방 IP
            int targetPort = 9000;

            capture = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
            capture.FrameWidth = 320;
            capture.FrameHeight = 240;

            cts = new CancellationTokenSource();

            using (Mat frame = new Mat())
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    capture.Read(frame);
                    if (frame.Empty())
                        continue;

                    pictureBox1.Image = BitmapConverter.ToBitmap(frame);

                    byte[] buffer = frame.ToBytes(".jpg");

                    if (buffer.Length < 65000)
                    {
                        await udpClient.SendAsync(buffer, buffer.Length, targetIp, targetPort);
                    }
                    await Task.Delay(30);
                }
            }
        }

        private void _128_Video_Chat_Load(object sender, EventArgs e)
        {
            udpServer = new UdpClient(9000);
            udpClient = new UdpClient();
            receiveThread = new Thread(ReceiveVideo);
            receiveThread.IsBackground = true;
            receiveThread.Start();
        }

        private void ReceiveVideo()
        {
            IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);
            while (isRunning)
            {
                try
                {
                    byte[] data = udpServer.Receive(ref remoteEp);

                    using (MemoryStream ms = new MemoryStream(data))
                    {
                        Image img = Image.FromStream(ms);
                        pictureBox2.Invoke(new Action(() =>
                        {
                            pictureBox2.Image?.Dispose();
                            pictureBox2.Image = img;
                        }));
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void _128_Video_Chat_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
            cts?.Cancel();
            udpServer?.Close();
            udpClient?.Close();
            capture?.Release();
            base.OnFormClosing(e);
        }
    }

}
