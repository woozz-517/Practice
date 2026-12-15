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
    public partial class Form036 : Form
    {
        private int scrollSpeed = 4;

        public Form036()
        {
            InitializeComponent();
        }

        private void Form036_Load(object sender, EventArgs e)
        {
            PlayBackgroundMusic(@"티아라_CryCry.mp3                  ");
            timer1.Start();
        }

        private void PlayBackgroundMusic(string path)
        {
            axWindowsMediaPlayer1.URL = path;
            axWindowsMediaPlayer1.settings.autoStart = true;
            axWindowsMediaPlayer1.settings.setMode("loop", true);
            axWindowsMediaPlayer1.settings.volume = 0;

            label1.Text = path;
            label1.Left = splitContainer1.Panel1.Width;

            label2.Text = path;
            label2.Left = label1.Right + 50;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Left -= scrollSpeed;
            label2.Left -= scrollSpeed;

            if (label1.Right < 0)
            {
                label1.Left = label2.Right + 50;
            }
            if (label2.Right < 0)
            {
                label2.Left = label1.Right + 50;
            }

        }
    }
}
