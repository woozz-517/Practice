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
    public partial class Test1 : Form
    {
        public Test1()
        {
            InitializeComponent();
        }

        private void btn_contains_Click(object sender, EventArgs e)
        {
            string str = TextBox.Text;

            lb_Contains.Text = str.Contains("Hello").ToString();
            lb_Equals.Text = str.Equals("Good").ToString();
            lb_Length.Text = str.Length.ToString();
            lb_Tolower.Text = str.ToLower();
            lb_Toupper.Text = str.ToUpper();
            
        }

        private void btn_init_Click(object sender, EventArgs e)
        {
            lb_Contains.Text = "-";
            lb_Equals.Text = "-";
            lb_Length.Text = "-";
            lb_Tolower.Text = "-";
            lb_Toupper.Text = "-";
        }
    }
}
