namespace FirstForm
{
    public partial class Form001 : Form
    {
        DateTime startDateTime;     // 구조체로 변수 선언

        public Form001()
        {
            InitializeComponent();  // 요소에 대한 초기화를 할게
            // DateTime.Now로 구조체변수 초기화
            startDateTime = DateTime.Now;   
        }
        public DateTime GetStartDateTime()
        {
            return startDateTime;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            MessageBox.Show(GetStartDateTime().ToString());
        }
    }
}
