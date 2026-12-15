//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Fibonacci
//    {
//        // long 자료형에서 ulong으로 바꿔 오버플로우가 발생되지 않게 한다
//        private static Dictionary<int, ulong> memo = new Dictionary<int, ulong>();
//        public static ulong Get(int i)
//        {
//            // 기본 값
//            if (i < 0) { return 0; }
//            if (i == 1) { return 1; }

//            // 이미 계산했던 값인지 확인
//            if (memo.ContainsKey(i))
//            {
//                return memo[i];
//            }
//            else
//            {
//                // 계산하지 않았다면 계산
//                ulong value = Get(i - 2) + Get(i - 1);
//                memo[i] = value;
//                return value;
//            }
//        }
//        internal class _090_Dictionary
//        {
//            static void Main(string[] args)
//            {
//                Console.WriteLine(Fibonacci.Get(40));
//                Console.WriteLine(Fibonacci.Get(100));
//                // 93부터 오버플로우 발생(long 자료형일때)
//            }
//        }
//    }
//}
//// 미리m    : 10의 마이너스 3승
//// 마이크로 : 10의 마이너스 6승
//// 나노     : 10의 마이너스 9승

//// 키로       : 10의 3승
//// 메가       : 10의 6승
//// 기가       : 10의 9승
//// 테라       : 10의 12승

//// 3씩 증가
