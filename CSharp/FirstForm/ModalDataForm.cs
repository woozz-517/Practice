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
    public partial class ModalDataForm : Form
    {
        public ModalDataForm()
        {
            InitializeComponent();
        }

        public int sum;

        private void btn_cal_Click(object sender, EventArgs e)
        {
            sum = int.Parse(textBox1.Text) + Convert.ToInt32(textBox2.Text);
            Close();
        }
    }
}
