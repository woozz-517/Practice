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
    public partial class Form004 : Form
    {
        public Form004()
        {
            InitializeComponent();
        }

        private double All_Op (char op)
        {
            double num1 = double.Parse(text_Num1.Text);
            double num2 = double.Parse(text_Num2.Text);
            double result = 0;
            switch (op)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    {
                        if (num2 == 0)
                            return 0;
                    }
                        result = num1 / num2;
                        break;
            }
            return result;
        }

        private void bt_Plus_Click(object sender, EventArgs e)
        {
            // 메서드 하나로 코드 작성
            //double num1 = double.Parse(text_Num1.Text);
            //double num2 = double.Parse(text_Num2.Text);
            //double result = num1 + num2;
            
            text_Result.Text = Convert.ToString(All_Op('+'));
        }

        private void bt_Minus_Click(object sender, EventArgs e)
        {
            // 메서드 하나로 코드 작성
            //double num1 = double.Parse(text_Num1.Text);
            //double num2 = double.Parse(text_Num2.Text);
            //double result = num1 - num2;

            text_Result.Text = Convert.ToString(All_Op('-'));
        }

        private void bt_Multi_Click(object sender, EventArgs e)
        {
            // 메서드 하나로 코드 작성
            //double num1 = double.Parse(text_Num1.Text);
            //double num2 = double.Parse(text_Num2.Text);
            //double result = num1 * num2;

            text_Result.Text = Convert.ToString(All_Op('*'));
        }

        private void bt_Division_Click(object sender, EventArgs e)
        {
            // 메서드 하나로 코드 작성
            //double num1 = double.Parse(text_Num1.Text);
            //double num2 = double.Parse(text_Num2.Text);
            //double result = num1 / num2;

            text_Result.Text = Convert.ToString(All_Op('/'));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            text_Num1.Text = "";
            text_Num2.Text = "";
            text_Result.Text = "";
        }
    }
}

