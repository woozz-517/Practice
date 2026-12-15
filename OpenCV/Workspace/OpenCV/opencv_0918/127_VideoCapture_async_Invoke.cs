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
    public partial class _127_VideoCapture_async_Invoke : Form
    {
        VideoCapture video;

        private CancellationTokenSource cts;

        private bool isCameraRunning = false;

        public _127_VideoCapture_async_Invoke()
        {
            InitializeComponent();
        }

        private void _127_VideoCapture_async_Invoke_Load(object sender, EventArgs e)
        {
            btn_Toggle.Text = "Start Camera";
        }

        private void _127_VideoCapture_async_Invoke_FormClosing(object sender, FormClosingEventArgs e)
        {
            cts?.Cancel();
            video?.Release();
        }

        private async void btn_Toggle_Click(object sender, EventArgs e)
        {
            if (!isCameraRunning)
            {
                video = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
                video.FrameWidth = 640;
                video.FrameHeight = 480;

                if (video.IsOpened())
                {
                    isCameraRunning = true;
                    btn_Toggle.Text = "Stop Camera";

                    // 비동기 루프 제어를 위한 취소 토큰 생성
                    cts = new CancellationTokenSource();

                    try
                    {
                        // 별도 스레드에서 캡처 루프 실행
                        await Task.Run(() => CaptureLoop(cts.Token), cts.Token);
                    }
                    catch(OperationCanceledException)
                    {
                        // 사용자 또는 종료 이벤트에 의해 취소될 경우 예외 무시
                    }
                }
                else
                {
                    MessageBox.Show("카메라를 열 수 없음");
                }
            }
            else
            {
                cts?.Cancel();                      // 캡처 루프 중단 요청
                isCameraRunning = false;            // 상태 변수 false로 설정
                btn_Toggle.Text = "Start Camera";   // 버튼 텍스트 되돌리기
                video?.Release();                   // 카메라 장치 해제
                pictureBox1.Image = null;           // 화면에 남은 이미지 제거
            }
        }

        private void CaptureLoop(CancellationToken token)
        {
            using var frame = new Mat();            // 캡처한 프레임을 저장할 OpenCV 이미지
                
            while (!token.IsCancellationRequested)  // 취소 요청 전까지 반복
            {
                video.Read(frame);                  // 프레임 읽기

                if (!frame.Empty())
                {
                    // WinForm UI는 UI 스레드에서만 접근 가능하므로 Invoke 사용, 람다식 정의
                    Invoke(new Action(() =>
                        {
                            pictureBox1.Image?.Dispose();       // 이전 이미지 해제
                            pictureBox1.Image = BitmapConverter.ToBitmap(frame);    // 새 프레임 표시
                        }));
                }
                Thread.Sleep(33);       // 약 30fps 유지를 위한 대기 시간 (~33ms)
            }
        }
    }
}
