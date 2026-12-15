using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace FirstForm
{
    public partial class Form038 : Form
    {
        public Form038()
        {
            InitializeComponent();
        }
        ProcessStartInfo startInfo = new ProcessStartInfo(
            @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe");

        private void button1_Click(object sender, EventArgs e)
        {
            startInfo.Arguments = "http://www.google.com/";
            Process.Start(startInfo);
        }
    }
}
