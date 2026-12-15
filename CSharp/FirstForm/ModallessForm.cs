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
    public partial class ModallessForm : Form
    {
        public ModallessForm()
        {
            InitializeComponent();
        }

        ModallessForm_ex modalless = null;

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (modalless == null)
            {
                modalless = new ModallessForm_ex();
                modalless.Show();
            }
        }
    }
}
