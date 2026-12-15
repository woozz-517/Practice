//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _017_Parse
//    {
//        static void Main(string[] args)
//        {
//            int value1 = 127;
//            string str1 = value1.ToString();
//            // 문자열 "127" 에 정수에서 문자열로 바뀐 "1"이 뒤에 붙은 문자열이 된다
//            // 문자열의 합인 1271 출력
//            Console.WriteLine("value1의 값이 문자열로 바꼈는지 확인={0}",str1+1);

//            int value2 = Convert.ToInt32(str1);
//            Console.WriteLine("str1의 값이 정수로 바꼈는지 확인={0}", value2 + 1);

//            string str2 = "3.14";
//            float value3 = float.Parse(str2);
//            // 문자열 -> 실수형 형변환으로 정밀도 손상
//            Console.WriteLine("str2의 값이 실수로 바꼈는지 확인={0}", value3 + 1);
//            // 아래로 필요한 값만 출력
//            Console.WriteLine("str2의 값이 실수로 바꼈는지 확인={0:f}", value3 + 1);
//        }
//    }
//}

//// C#에서 문자열과 정수의 합산  == 정수가 문자열로 형이 바껴서 뒤에 붙게 된다
////  (C에서 실수 정수 연산처럼)