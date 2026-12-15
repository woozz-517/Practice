//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _016_nullable
//    {
//        static void Main(string[] args)
//        {
//            int? num1 = null;

//            Console.WriteLine(num1.HasValue);   // num1에 값이 없어서 false 출력

//            if (num1 != null)
//                // num1에 값이 없어서 조건에 거짓이 되어 출력이 없다
//                Console.WriteLine(num1.Value); 

//            num1 = 150;
//            Console.WriteLine(num1.HasValue);   // num1에 값이 150으로 초기화되어 True 출력
//            Console.WriteLine(num1.Value);      // 150 출력
//        }
//    }
//}

////  nullable형 : 0이 아닌 비어있는 변수, null 값이 필요할 때 사용
