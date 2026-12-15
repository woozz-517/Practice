using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using OpenCvSharp.Extensions;
using OpenCvSharp;

namespace opencv_0918
{
    public partial class _127_Double_VideoCapture_timer : Form
    {
        private VideoCapture video0;
        private VideoCapture video1;

        private Mat mImage0 = new Mat();
        private Mat mImage1 = new Mat();

        public _127_Double_VideoCapture_timer()
        {
            InitializeComponent();
        }

        private void _127_Double_VideoCapture_timer_Load(object sender, EventArgs e)
        {
            try
            {
                video0 = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                video1 = new VideoCapture(1, VideoCaptureAPIs.DSHOW);

                if (!video0.IsOpened() || !video1.IsOpened())
                {
                    MessageBox.Show("카메라를 열 수 없음");
                    timer1.Enabled = false;
                    return;
                }

                video0.FrameWidth = 640;
                video0.FrameHeight = 480;

                video1.FrameWidth = 640;
                video1.FrameHeight = 480;
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"카메라 초기화 중 에러 발생 : {ex.Message}");
                timer1.Enabled = false;
            }
        }

        private void _127_Double_VideoCapture_timer_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Enabled = false;

            pictureBox1.Image?.Dispose();
            pictureBox2.Image?.Dispose();

            mImage0?.Dispose();
            mImage1?.Dispose();

            video0?.Dispose();
            video1?.Dispose(); 
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (video0.Read(mImage0) && !mImage0.Empty())
            {
                pictureBox1.Image?.Dispose();
                pictureBox1.Image = BitmapConverter.ToBitmap(mImage0);
            }
            if (video1.Read(mImage1) && !mImage1.Empty())
            {
                pictureBox2.Image?.Dispose();
                pictureBox2.Image = BitmapConverter.ToBitmap(mImage1);
            }
        }
    }
}
