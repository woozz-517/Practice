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
    public partial class Form034 : Form
    {
        public Form034()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 1000;
            // interval = 1000 은 1000ms, 1초
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // DateTime 구조체는 시간 정보를 얻어올 수 있는 라이브러리
            // Now속성으로 현재 시간을 string(문자열)로 가져온다.
            // Timer1_Tick() 설정 주기로 매초마다 갱신되는 효과를 얻을 수 있다.
            lblClock.Text = DateTime.Now.ToLongTimeString();
        }
    }
}
