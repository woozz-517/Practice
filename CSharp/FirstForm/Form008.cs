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
    public partial class Form008 : Form
    {
        public Form008()
        {
            InitializeComponent();
        }

        private void Form8_KeyDown(object sender, KeyEventArgs e)
        {
            // MessageBox("문자열");
            //MessageBox.Show("KeyDown 모든키");
            //if (e.KeyData == (Keys.A | Keys.Shift | Keys.Control))
            //{
            //    MessageBox.Show(" A + Shift + Ctrl ");
            //}
            if ((e.KeyCode == Keys.A) && (e.Modifiers == (Keys.Shift | Keys.Control)))
            {
                MessageBox.Show(" A + Shift + Ctrl ");
            }
        }

        private void Form8_KeyPress(object sender, KeyPressEventArgs e)
        {
            //MessageBox.Show("KeyPress 문자키");
        }
    }
}
