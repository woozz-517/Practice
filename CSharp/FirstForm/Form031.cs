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
    public partial class Form031 : Form
    {
        public Form031()
        {
            InitializeComponent();
        }
        
        int cnt = 0;
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cnt == 0)
            {
                TreeNode tn1 = new TreeNode("SLT");

                TreeNode tn2 = new TreeNode("관리본부");
                tn2.Nodes.Add("인사팀");
                tn2.Nodes.Add("총무팀");
                tn2.Nodes.Add("회계팀");

                TreeNode tn3 = new TreeNode("IT 사업부");
                tn3.Nodes.Add("AI팀");
                tn3.Nodes.Add("IoT팀");

                TreeNode tn4 = new TreeNode("연구소");
                tn4.Nodes.Add("소프트웨어팀");
                tn4.Nodes.Add("하드웨어팀");

                TreeNode TN1 = new TreeNode("관리본부");
                TN1.Nodes.Add("인사팀");
                TN1.Nodes.Add("총무팀");
                tn2.Nodes.Add(TN1);

                TreeNode TN2 = new TreeNode("모듈개발");
                TN2.Nodes.Add("통신");
                TN2.Nodes.Add("양자");
                tn4.Nodes.Add(TN2);

                tn1.Nodes.Add(tn2);
                tn1.Nodes.Add(tn3);
                tn1.Nodes.Add(tn4);

                treeView1.Nodes.Add(tn1);

                cnt = 1;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                treeView1.SelectedNode.Remove();
            }
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
        }

        private void btnCollapseAll_Click(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
        }
    }
}
