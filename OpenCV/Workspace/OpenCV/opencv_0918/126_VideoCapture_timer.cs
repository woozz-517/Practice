using OpenCvSharp.Extensions;
using OpenCvSharp;

namespace opencv_0918
{
    public partial class Form1 : Form
    {
        OpenCvSharp.VideoCapture video;
        Mat mImage = new Mat();

        // 카메라 실행 여부를 판단하기 위한 상태 플래그
        private bool isCameraRunning = false;       // 카메라 상태 저장 변수

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //video.Read(mImage);
            //pictureBox1.Image = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(mImage);

            if (video != null && video.IsOpened())
            {
                video.Read(mImage);
                if (!mImage.Empty())
                {
                    pictureBox1.Image = BitmapConverter.ToBitmap(mImage);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btn_Toggle.Text = "Start Camera";

            //try
            //{
            //    // 기본 카메라(0번 장치)를 열기
            //    video = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
            //    // 프레임 해상도 설정
            //    video.FrameWidth = 640;
            //    video.FrameHeight = 480;
            //}
            //catch
            //{
            //    // 카메라 열기에 실패한 경우 타이머 정지 (영상 캡처 중단)
            //    MessageBox.Show("Error");
            //    timer1.Enabled = false;
            //}
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            mImage.Dispose();
            video?.Dispose();
        }

        private void btn_Toggle_Click(object sender, EventArgs e)
        {
            // 카메라가 꺼져있다면 카메라를 켜줌
            if (!isCameraRunning)
            {
                // 0번 카메라 시작
                video = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                video.FrameWidth = 640;
                video.FrameHeight = 480;

                if (video.IsOpened())
                {
                    isCameraRunning = true;
                    timer1.Start();
                    btn_Toggle.Text = "Stop Camera";
                }
                else
                {
                    MessageBox.Show("카메라를 열 수 없음");
                }
            }
            else
            {
                timer1.Stop();
                video.Release();
                pictureBox1.Image = null;
                isCameraRunning = false;
                btn_Toggle.Text = "Start Camera";
            }
        }
    }
}
