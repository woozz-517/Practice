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
    public partial class Form016 : Form
    {
        public Form016()
        {
            InitializeComponent();
        }

        // 폼 창이 두개가 생기는걸 막기위한 방법1.3 2.2 첫번째 폼 인스턴스 생성
        Form015 f1 = new Form015();
        // 폼 창이 두개가 생기는걸 막기위한 방법1.4 2.3 두번째 폼 생성자 추가
        // this에서 받아온
        public Form016(Form015 f1)
        {
            InitializeComponent();
            this.f1 = f1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 폼 창이 두개가 생기는걸 막기위한 방법1.5 메서드 호출
            //f1.UpdateData(comboBox1.Text + " " + comboBox2.Text + " " + textBox1.Text);
            //Close();

            // 폼 창이 두개가 생기는걸 막기 위한 방법2.4
            string text = comboBox1.Text + " " + comboBox2.Text + " " + textBox1.Text;
            f1.TextBox1 = text;
            Close();

            // 창 2개 생기는 연관 코드
            //Form015 form015 = new Form015(comboBox1.Text + " " + comboBox2.Text + " " + textBox1.Text);
            //form015.Show();
            //Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();

            // 0번째 인덱스 : 서울특별시
            if (comboBox1.SelectedIndex == 0)
            {
                comboBox2.Items.Add("강남구");
                comboBox2.Items.Add("강동구");
                comboBox2.Items.Add("강북구");
                comboBox2.Items.Add("강서구");
                comboBox2.Items.Add("관악구");
                comboBox2.Items.Add("광진구");
            }
            // 1번째 인덱스 : 경기도
            if(comboBox1.SelectedIndex == 1)
            {
                comboBox2.Items.Add("성남시");
                comboBox2.Items.Add("수원시");
                comboBox2.Items.Add("광주시");
                comboBox2.Items.Add("안양시");
                comboBox2.Items.Add("안산시");
                comboBox2.Items.Add("광명시");
            }
            // 2번째 인덱스 : 충청남도
            if (comboBox1.SelectedIndex == 2)
            {
                comboBox2.Items.Add("천안시");
            }
        }
    }
}
