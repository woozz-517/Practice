//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _078_MyMath
//    {
//        class MyMath
//        {
//            public static int ABS(int input)
//            {
//                if (input < 0)
//                    return -input;
//                else
//                    return input;

//            }
//        }
//        static void Main(string[] args)
//        {
//            while (true)
//            {
//                Console.Write("정수 입력: ");
//                int x = int.Parse(Console.ReadLine());
//                if (x == 0)
//                {
//                    Console.WriteLine("종료");
//                    break;
//                }
//                else
//                    Console.WriteLine(MyMath.ABS(x));
//            }
//        }
//    }
//}
