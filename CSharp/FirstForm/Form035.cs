using Microsoft.VisualBasic;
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
    public partial class Form035 : Form
    {
        public Form035()
        {
            InitializeComponent();
        }

        // 알림창의 출력 시작점인 x, y
        private int x;
        private int y;

        //알림창이 Rising할 때 높이 값 h
        private int h = 0;
        private Form035_1 form;

        private void button1_Click(object sender, EventArgs e)
        {
            x = Screen.PrimaryScreen.Bounds.Width -330;
            y = Screen.PrimaryScreen.Bounds.Height +47;
            form = new Form035_1();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (h > 300)
            {
                // y축이 300만큼 올라가면 2초 정지 후 대화상자를 종료
                h = 0;
                timer1.Stop();
                Thread.Sleep(2000);
                form.Close();
            }
            else
            {
                // 타이머의 반복주기(100)에 맞춰 y축이 올라간다
                // 윈도우창의 좌측 상단의 좌표값 (0, 0)
                form.Location = new Point(x, y - h);
                form.Show();
                h += 10;
            }
        }
    }
}
