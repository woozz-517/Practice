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
    public partial class Modal2 : Form
    {
        public Modal2()
        {
            InitializeComponent();
        }

       public Modal2(Modal1 modal)
        {
            InitializeComponent();
        }
        
        Modal1 modal = new Modal1();

        private void btn_sum_Click(object sender, EventArgs e)
        {
            
            double sum = 0;
            sum = double.Parse(textBox1.Text) + double.Parse(textBox2.Text);
            modal.sumResult(sum);
            Close();
        }

        private void btn_sub_Click(object sender, EventArgs e)
        {
            double sub = 0;
            sub = double.Parse(textBox1.Text) - double.Parse(textBox2.Text);
            modal.sumResult(sub);
            Close();
        }
    }
}
