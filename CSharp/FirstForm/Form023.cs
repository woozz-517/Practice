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
    public partial class Form023 : Form
    {
        public Form023()
        {
            InitializeComponent();
            this.MouseWheel += new MouseEventHandler(Form023_MouseWheel);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private float zoomfactor = 1.0f;
        private float zoomStep = 0.1f;

        private void Form023_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
                zoomfactor += zoomStep;
            else if (e.Delta < 0)
                zoomfactor = Math.Max(zoomfactor - zoomStep, 0.1f);
            pictureBox1.Width = (int)(pictureBox1.Image.Width * zoomfactor);
            pictureBox1.Height = (int)(pictureBox1.Image.Height * zoomfactor);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = null;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = pictureBox1.Image;
        }
    }
}
