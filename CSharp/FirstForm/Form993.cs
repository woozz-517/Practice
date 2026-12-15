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
    public partial class Form993 : Form
    {
        public Form993()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tbName.Text == "" || tbPhone.Text == "" || tbOrg.Text == "")
            {
                MessageBox.Show("항목을 모두 입력하세요.");
                return;
            }
            else
            {
                listView1.Items.Add(new ListViewItem(new string[] { tbName.Text, tbPhone.Text, tbOrg.Text }));

                tbName.Text = "";
                tbPhone.Text = "";
                tbOrg.Text = "";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.SelectedItems[0].Remove();
            }
            else
            {
                MessageBox.Show("삭제할 항목을 선택해주세요");
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (tbName.Text == "" || tbPhone.Text == "" || tbOrg.Text == "")
            {
                MessageBox.Show("항목을 모두 입력하세요.");
                return;
            }
            else
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    listView1.SelectedItems[0].SubItems[0].Text = tbName.Text;
                    listView1.SelectedItems[0].SubItems[1].Text = tbPhone.Text;
                    listView1.SelectedItems[0].SubItems[2].Text = tbOrg.Text;
                }
                else
                {
                    MessageBox.Show("수정할 항목을 선택하세요.");
                }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (tbName.Text == "" || tbPhone.Text == "" || tbOrg.Text == "")
            {
                MessageBox.Show("항목을 모두 입력하세요.");
                return;
            }
            else
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    int Index = listView1.SelectedItems[0].Index;
                    listView1.Items.Insert(Index, new ListViewItem(new string[] { tbName.Text, tbPhone.Text, tbOrg.Text }));
                }
                else
                {
                    MessageBox.Show("삽입할 위치 선택하세요.");
                }
            }
        }
    }
}
