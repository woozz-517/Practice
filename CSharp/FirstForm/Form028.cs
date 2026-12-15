using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;  // NAudio 라이브러리를 사용하여 오디오 재생 처리

namespace FirstForm
{
    public partial class Form028 : Form
    {
        private IWavePlayer outputDevice; // 오디오 출력 장치를 위한 인터페이스
        private AudioFileReader audioFile; // 오디오 파일을 읽기 위한 객체

        public Form028()
        {
            InitializeComponent();
        }

        private void Form028_Load(object sender, EventArgs e)
        {
            PlayBackgroundMusic("티아라_CryCry.mp3");
        }

        private void PlayBackgroundMusic(string path)
        {
            outputDevice = new WaveOutEvent();
            audioFile = new AudioFileReader(path);

            outputDevice.PlaybackStopped += (s, e) =>
            {
                audioFile.Position = 0;
                outputDevice.Play();
            };

            outputDevice.Init(audioFile);
            outputDevice.Play();
        }
    }
}
