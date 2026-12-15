//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Linq;

//namespace CH7
//{
//    internal class _117_Lambda
//    {
//        static void Main(string[] args)
//        {
//            // 정수형 리스트(List<int>)를 생성하고 초기화
//            // 이 리스트는 1부터 6까지의 정수로 구성
//            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, };

//            // LINQ의 Where 메서드를 사용하여 짝수만 필터링
//            // n => n % 2 == 0 은 람다식으로, n을 매개변수로 각 요소 n이 2로 나누어 떨어지는지 확인
//            var evenNumbers = numbers.Where(n  => n % 2 == 0);

//            Console.WriteLine("짝수 목록:");

//            foreach (var n in evenNumbers)
//            {
//                Console.WriteLine(n);
//            }
//        }
//    }
//}
