//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _042_ReadKey
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("콘솔키를 입력하시오");
//            ConsoleKeyInfo info = Console.ReadKey();

//            switch (info.Key)
//            {
//                case ConsoleKey.UpArrow:
//                    Console.WriteLine("위로 이동");
//                    break;
//                case ConsoleKey.RightArrow:
//                    Console.WriteLine("오른쪽로 이동");
//                    break;
//                case ConsoleKey.DownArrow:
//                    Console.WriteLine("아래로 이동");
//                    break;
//                case ConsoleKey.LeftArrow:
//                    Console.WriteLine("왼쪽로 이동");
//                    break;
//            }
//        }
//    }
//}

////  ReadKey() 메서드가 입력한 키를 알아내는 방법
////  ReadKey() 메서드는 ConsoleKeyInfo 객체를 받게됨
////  라이브러리 클래스 Console 에서 제공하는 함수 ConsoleKeyInfo