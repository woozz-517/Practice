//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _028_beat
//    {
//        static void Main(string[] args)
//        {
//            int a = 9;
//            int b = 10;
//            int c = 255;

//            // 비트곱(&)
//            Console.WriteLine($"{a} & {b} : {a & b}");
//            // 비트합(|)
//            Console.WriteLine($"{a} | {b} : {a | b}");
//            // 배타적 논리합(^)       // 익스클루시브 오어
//            Console.WriteLine($"{a} ^ {b} : {a ^ b}");

//                //Console.WriteLine(Conbert.ToString(a, 2));
//                //Console.WriteLine(Conbert.ToString(b, 2));

//            Console.WriteLine("{0}(0x{0:X8} : ~ {1}(0x{1:X8})", c, ~c);

//            //  X8 : 8자리의 16진수 형식으로 출력하고 나머지는 0으로 채우라는 의미
//            //  C언어에서는 %08d 같은 식으로 표현했었음
//        }
//    }
//}

////  D5 : 5자리의 10진수 형식으로 출력하고 나머지는 0으로 채우라는 의미
////  X8 : 8자리의 16진수 형식으로 출력하고 나머지는 0으로 채우라는 의미

////  비트곱 : 둘 다 True일때만
////  비트합 : 둘 중 하나가 True일때만
////  배타적 논리합 : 서로 다를 때만