//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _040_switch
//    {
//        static void Main(string[] args)
//        {
//            object obj = null;
//            Console.WriteLine("숫자형태로 입력하시오");
//            string s = Console.ReadLine();

//            // TryParse() -> 형변환을 시다고하고 가능하면 True 반환
//            if (int.TryParse(s, out int out_i))
//                obj = out_i;
//            else if (float.TryParse(s, out float out_f))
//                obj = out_f;
//            else
//                obj = s;

//            switch (obj)
//            {
//                case int i:
//                    Console.WriteLine("{0}는 int형식입니다.", i);
//                    break;
//                    // when절 사용
//                case float f when f >= 0:
//                    Console.WriteLine("{0}는 양의 float형식입니다.", f);
//                    break;
//                case float f:
//                    Console.WriteLine("{0}는 음의 float형식입니다.", f);
//                    break;
//                default:
//                    Console.WriteLine("{0}는 모르는 형식입니다.", obj);
//                    break;
//            }
//        }
//    }
//}
//// when절 : case에 조건을 하나 더 붙이는 키워드
////          case가 일치하고, when의 조건도 참일때만 실행한다.
