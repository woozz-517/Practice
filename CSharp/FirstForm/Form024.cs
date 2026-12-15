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
    public partial class Form024 : Form
    {
        public Form024()
        {
            InitializeComponent();
        }

        private void Form024_Paint(object sender, PaintEventArgs e)
        {
            // x축, y축 , 인덱스 0번째 이미지
            imageList1.Draw(e.Graphics, 5, 128, 0);
            imageList1.Draw(e.Graphics, 262, 128, 1);
            imageList1.Draw(e.Graphics, 518, 128, 2);
        }
    }
}
