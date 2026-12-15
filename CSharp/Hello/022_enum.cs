//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    enum DialogResult1 { YES, NO, CANCEL }              // 0, 1, 2
//    //enum DialogResult2 { YES=10, NO, CANCEL }           // 10, 11, 12
//    enum DialogResult3 { YES = 10, NO, CANCEL, CONFIRM=20, OK }
//                                                        // 10, 11, 12, 20, 21
//    internal class _022_enum
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine((int)DialogResult1.YES);
//            DialogResult1 result = DialogResult1.YES;
//            // 관계연산자의 결과는 True 또는 False
//            Console.WriteLine(result == DialogResult1.YES);

//            Console.WriteLine();

//            Console.WriteLine((int)DialogResult3.YES);
//            Console.WriteLine((int)DialogResult3.NO);
//            Console.WriteLine((int)DialogResult3.CANCEL);
//            Console.WriteLine((int)DialogResult3.CONFIRM);
//            Console.WriteLine((int)DialogResult3.OK);
//        }
//    }
//}

//// 열거형이 C언어와 똑같지만 C#에서 열거형 선언시 "세미콜론을 쓰지 않는다"