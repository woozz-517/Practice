//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace FirstForm
//{
//    internal class Class1 : Form
//    {
//        MenuStrip menuStrip = new MenuStrip();

//        public Class1()
//        {
//            this.Text = "MenuStrip = 파일 생성 예제";

//            this.Width = 630;
//            this.Height = 600;

//            // File 메뉴 항목 생성
//            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
//            // File 메뉴 안에 들어갈 New 항목 생성
//            ToolStripMenuItem newItem = new ToolStripMenuItem("New");

//            // "New" 메뉴 항목 클릭 시 실행될 이벤트 핸들러(처리기) 람다식
//            newItem.Click += (s, e) =>
//            {
//                string folderPath = @"C:\Temp";
//                try
//                {
//                    if (!Directory.Exists(folderPath))
//                        Directory.CreateDirectory(folderPath);

//                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
//                    string fileName = $"NewFile_{timestamp}.txt";
//                    string filePath = Path.Combine(folderPath, fileName);

//                    File.Create(filePath).Close();
//                    MessageBox.Show($"파일이 생성되었습니다:\n{filePath}", "성공");
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("오류 발생: " + ex.Message, "에러");
//                }
//            };
//            // File 메뉴에 New 항목 추가
//            fileMenu.DropDownItems.Add(newItem);
//            // 메뉴 스트립에 FIle 메뉴 추가
//            menuStrip.Items.Add(fileMenu);
//            // 폼의 메인 메뉴로 menuStrip 설정
//            this.MainMenuStrip = menuStrip;
//            // 폼의 Controls 컬렉션에 menuStrip 추가 (폼 위에 표시됨)
//            this.Controls.Add(menuStrip);
//        }
//        [STAThread] // 단일 스레드 아파트 설정(윈폼에 필수)
//        static void Main(string[] args)
//        {
//            // 애플리케이션의 시각적 스타일 사용 설정
//            Application.EnableVisualStyles();
//            // 텍스트 렌더링 호환성 설정
//            Application.SetCompatibleTextRenderingDefault(false);
//            // Class1 인스턴스를 생성하고 애플리케이션 실행
//            Application.Run(new Class1());
//        }
//    }
//}
