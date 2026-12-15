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
    public partial class Form007 : Form
    {
        // 값 출력을 위한 필드
        private decimal FirstValue;
        private decimal SecondValue;
        private string Operation;       // 사칙연산 저장
        private int flag = 0;
        // falg를 통해서 백스페이스 제한 및 결과
        // 나온 후에 숫자 나오면 새로운 계산 시작

        public Form007()
        {
            InitializeComponent();
            //this.btn_C_Clik (this.btn_C, null);
        }

        private void btn_0_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            if (this.flag == 1)
                this.txt_Box.Text = string.Empty;
            Button button;
            // 텍스트박스를 통해 입력된 값이 출력되도록 함
            button = (Button)sender;
            this.txt_Box.Text += button.Text;
            this.flag = 0;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            this.Operation = "+";
            this.FirstValue = decimal.Parse(this.txt_Box.Text);
            this.txt_Box.Text = string.Empty;
        }

        private void btn_min_Click(object sender, EventArgs e)
        {
            this.Operation = "-";
            this.FirstValue = decimal.Parse(this.txt_Box.Text);
            this.txt_Box.Text = string.Empty;
        }

        private void btn_mul_Click(object sender, EventArgs e)
        {
            this.Operation = "*";
            this.FirstValue = decimal.Parse(this.txt_Box.Text);
            this.txt_Box.Text = string.Empty;
        }

        private void btn_mmm_Click(object sender, EventArgs e)
        {
            this.Operation = "/";
            this.FirstValue = decimal.Parse(this.txt_Box.Text);
            this.txt_Box.Text = string.Empty;
        }

        private void btn_C_Click(object sender, EventArgs e)
        {
            this.FirstValue = decimal.MinValue;
            this.flag = 0;
            this.Operation = string.Empty;
            this.txt_Box.Text = string.Empty;
        }

        private void btn_BS_Click(object sender, EventArgs e)
        {
            if (flag == 1)   // fkag == 0일때만 작동
                return;
            if (this.txt_Box.Text == string.Empty)
                return;
            this.txt_Box.Text = this.txt_Box.Text.Substring(0, this.txt_Box.Text.Length - 1);
        }

        private void btn_Equ_Click(object sender, EventArgs e)
        {
            if (this.Operation == string.Empty)
                return;
            if (this.txt_Box.Text == string.Empty)
                return;
            if (this.FirstValue == decimal.MinValue)
                return;
            flag = 1;   // 결과값을 출력할수있으면flag= 1로변경하여백스페이스사용불가
            this.SecondValue = decimal.Parse(this.txt_Box.Text);
            this.txt_Box.Text = string.Empty;

            switch (this.Operation)
            {
                case "+":
                    this.txt_Box.Text = (this.FirstValue + this.SecondValue).ToString();
                    break;
                case "-":
                    this.txt_Box.Text = (this.FirstValue - this.SecondValue).ToString();
                    break;
                case "*":
                    this.txt_Box.Text = (this.FirstValue * this.SecondValue).ToString();
                    break;
                case "/":
                    if (this.SecondValue == 0)
                        return;
                    this.txt_Box.Text = (this.FirstValue / this.SecondValue).ToString();
                    break;
            }
        }


        private void btn_minus_Click(object sender, EventArgs e)
        {

        }

        private void btn_dot_Click(object sender, EventArgs e)
        {

        }
    }
}
