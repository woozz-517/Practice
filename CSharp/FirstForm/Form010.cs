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
    public partial class Form010 : Form
    {
        public Form010()
        {
            InitializeComponent();
        }

        private void Form010_MouseDown(object sender, MouseEventArgs e)
        {
            label1.Text = e.Location.ToString();
        }

        private void Form010_MouseUp(object sender, MouseEventArgs e)
        {
            label2.Text = "(버튼 놓음) 좌표 : " + e.Location;
        }

        private void Form010_MouseClick(object sender, MouseEventArgs e)
        {
            label3.Text = "(버튼 클릭) 좌표 : " + e.Location;
        }

        private void Form010_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            label4.Text = "(버튼 더블클릭) 좌표 : " + e.Location;
        }

        private void Form010_MouseMove(object sender, MouseEventArgs e)
        {
            label5.Text = e.Location.ToString();
        }
    }
}
