using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstForm
{
    public partial class Form027 : Form
    {
        public Form027()
        {
            InitializeComponent();
        }

        private void Form027_Load(object sender, EventArgs e)
        {
            PlayBackgroundMusic(Path.Combine(Application.StartupPath, "티아라_CryCry.mp3"));

            // 객체지향이지만 코드 순서를 Maximum, Minimum 부터 
            // 초기값 설정하고 value를 선언해야 오류가 안남
            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            // 처음 시작값(시작 음량)
            trackBar1.Value = 50;
        }

        private void PlayBackgroundMusic(string filePath)
        {
            // URL에 오디오 파일 경로 설정
            axWindowsMediaPlayer1.URL = filePath;

            // 자동 재생 설정 (기본값은 true지만 명시적으로 설정)
            axWindowsMediaPlayer1.settings.autoStart = true;

            // 반복 재생 설정
            axWindowsMediaPlayer1.settings.setMode("loop", true);

            // UI 숨기기 (필요시), 코드에 영향은 없음
            axWindowsMediaPlayer1.uiMode = "none";

            // 0~100 사이의 값으로 음량 조절
            //axWindowsMediaPlayer1.settings.volume = 75;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.settings.volume = trackBar1.Value;
        }
    }
}
