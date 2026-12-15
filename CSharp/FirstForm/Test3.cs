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
    public partial class Test3 : Form
    {
        public Test3()
        {
            InitializeComponent();
        }

        int cnt = 0;
        private void btn_show_Click(object sender, EventArgs e)
        {
            if (cnt == 0)
            {
                TreeNode tn1 = new TreeNode("프로그래밍");

                TreeNode tn2 = new TreeNode("C언어");
                tn2.Nodes.Add("C++");
                tn2.Nodes.Add("C#");

                TreeNode tn3 = new TreeNode("임베디드");
                tn3.Nodes.Add("아두이노");
                tn3.Nodes.Add("라지베리파이");

                tn1.Nodes.Add(tn2);
                tn1.Nodes.Add(tn3);

                treeView1.Nodes.Add(tn1);

                cnt = 1;
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (text_box.Text == "")
            {
                MessageBox.Show("노드를 입력하세요");
                return;
            }
            if (treeView1.SelectedNode != null)
            {
                treeView1.SelectedNode.Nodes.Add(text_box.Text);
                text_box.Text = "";
            }
            else
            {
                treeView1.Nodes.Add(text_box.Text);
                text_box.Text = "";
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                treeView1.SelectedNode.Remove();
            }
        }

        private void btn_expand_Click(object sender, EventArgs e)
        {
            treeView1.ExpandAll();
        }

        private void btn_collapse_Click(object sender, EventArgs e)
        {
            treeView1.CollapseAll();
        }
    }
}
