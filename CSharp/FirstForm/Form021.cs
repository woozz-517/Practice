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
    public partial class Form021 : Form
    {
        public Form021()
        {
            InitializeComponent();
            listView1.View = View.Details;
        }

        private String[] listview_Column = { "이름", "휴대폰", "소속" };

        private void Form021_Load(object sender, EventArgs e)
        {
            start_ListView();
            add_items();
        }

        private void start_ListView()
        {
            int listview_width = listView1.ClientSize.Width;
            // 전체 리스트뷰의 폭을 으로 나눠준 값 == columns 폭
            int col_width = listview_width / 3;

            listView1.Columns.Add(listview_Column[0], col_width, HorizontalAlignment.Center);

            listView1.Columns.Add(listview_Column[1], col_width, HorizontalAlignment.Center);

            listView1.Columns.Add(listview_Column[2], col_width, HorizontalAlignment.Center);

            // 컬럼너비를 자동맞춤으로 하고싶을때는 정렬자리에 -2 대신 입력
        }

        private void add_items()
        {
            ListViewItem newitem1 = new ListViewItem(new String[] { "홍길동", "010-0000-0001", "활빈당" });
            listView1.Items.Add(newitem1);
            ListViewItem newitem2 = new ListViewItem(new String[] { "배트맨", "012-2567-8945", "고담시" });
            listView1.Items.Add(newitem2);
            ListViewItem newitem3 = new ListViewItem(new String[] { "슈퍼맨", "010-0000-0007", "뉴욕타임즈" });
            listView1.Items.Add(newitem3);
            ListViewItem newitem4 = new ListViewItem(new String[] { "신사임당", "017-0000-0008", "속초" });
            listView1.Items.Add(newitem4);
        }
    }
}
