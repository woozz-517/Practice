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
    public partial class Modal1 : Form
    {
        public Modal1()
        {
            InitializeComponent();
        }

        private void btn_modal_Click(object sender, EventArgs e)
        {
            Modal2 modal2 = new Modal2(this);
            modal2.ShowDialog();
        }

        public void sumResult(double num)
        {
            this.text_result.Text = "연산결과는" + num + "입니다";
        }
    }
}
