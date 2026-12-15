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
    public partial class Form015 : Form
    {
        // 매개변수가 없는 생성자
        public Form015()
        {
            InitializeComponent();
        }

        // 매개변수가 있는 생성자
        public Form015(string data)
        {
            InitializeComponent();

            textBox1.Text = data;
        }

        // 폼 창이 두개가 생기는걸 막기 위한 방법2.1
        //속성을 추가해서 Form2에서 입력된 문자열 받기
        public string TextBox1
        {
            set { textBox1.Text = value; }
        }

        //// 폼 창이 두개가 생기는걸 막기위한 방법1.1 메서드 추가
        //public void UpdateData(string data)
        //{
        //    textBox1.Text = data;
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            // 폼과 폼을 연결하기 위해 인스턴스를 선언하면 연결이 가능해짐
            // 폼 창이 두개가 생기는걸 막기위한 방법1.2 메서드 this 추가
            Form016 form016 = new Form016(this);
            form016.Show();

            // 첫번째 폼에서 버튼을 클릭하면 두번째 폼을 보여줌 Show()
        }
    }
}
