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
    public partial class Form006 : Form
    {
        public Form006()
        {
            InitializeComponent();
        }

        // 구구단
        private void bt_For_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";     // 초기화, 공백
            string str = "";
            // 변경할 수 있는 문자열 클래스
            // StringBuilder sb = new StringBuilder();

            for (int i =2; i< 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    str += string.Format("{0} x {1} = {2} \n", i, j, i * j);
                }
            }
            richTextBox1.Text = str;
        }

        private void bt_Foreach_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            StringBuilder sb = new StringBuilder();
            string[] strArr = { "김OO", "이OO", "박OO", "최OO", "노OO", "유OO", "홍OO" };
            int i = 0;

            foreach (var value in strArr)
            {
                i++;
                sb.AppendLine(string.Format("{0} 학생은 {1}반 입니다.", value, i));
            }
            richTextBox1.Text = sb.ToString();
        }

        private void bt_While_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            StringBuilder sb = new StringBuilder();
            int i = 10;

            while (i > 0)
            {
                sb.Append(string.Format("i : {0} \n", i--));
            }
            richTextBox1.Text = sb.ToString();
        }

        private void bt_DoWhile_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            StringBuilder sb = new StringBuilder();
            int i = 20;

            do
            {
                sb.Append(string.Format("i : {0} \n", i--));
            }
            while (i > 0);

            richTextBox1.Text = sb.ToString();
        }
    }
}
