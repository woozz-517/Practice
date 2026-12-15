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
    public partial class Form022 : Form
    {
        public Form022()
        {
            InitializeComponent();
        }

        int cnt = 0;

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cnt == 0)
            {
                TreeNode tn = new TreeNode("SLT");

                TreeNode tn2 = new TreeNode("관리본부");
                tn2.Nodes.Add("인사팀");
                tn2.Nodes.Add("총무팀");
                tn2.Nodes.Add("회계팀");

                TreeNode tn3 = new TreeNode("IT사업부");
                tn3.Nodes.Add("AI팀");
                tn3.Nodes.Add("Iot팀");

                TreeNode tn4 = new TreeNode("연구소");
                tn4.Nodes.Add("소프트웨어팀");
                tn4.Nodes.Add("하드웨어팀");

                // 추가
                // 새로운 생성자를 만들고 그 인스턴스에 Add
                // 추가하고 싶은 곳의 인스턴스에 Add
                TreeNode tn5 = new TreeNode("모듈개발");
                tn5.Nodes.Add("통신");
                tn5.Nodes.Add("양자");
                tn4.Nodes.Add(tn5);

                TreeNode treeNode = new TreeNode("관리본부");
                treeNode.Nodes.Add("인사팀");
                treeNode.Nodes.Add("총무팀");
                tn2.Nodes.Add(treeNode);

                tn.Nodes.Add(tn2);
                tn.Nodes.Add(tn3);
                tn.Nodes.Add(tn4);

                treeView1.Nodes.Add(tn);
            }
            cnt++;
            if(cnt == 1) {
                cnt = 1;

                //if (tbNode.Text == "")
                //{
                //    MessageBox.Show("텍스트 박스에 입력하세요.");
                //    return;
                //}
                //if (treeView1.SelectedNode != null)
                //{
                //    treeView1.SelectedNode.Nodes.Add(tbNode.Text);
                //    tbNode.Text = "";
                //}
                //else
                //{
                //    treeView1.Nodes.Add(tbNode.Text);
                //    tbNode.Text = "";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
                treeView1.SelectedNode.Remove();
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
