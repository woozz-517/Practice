//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Fibonacci
//    {
//        public long Get(int n)            // 수가 기하급수적으로 커져서 long 사용
//        {
//            if (n < 0) { return 0; }             // 종료조건
//            if (n == 1) { return 1; }             // 종료조건
//            return Get(n - 1) + Get(n - 2);
//        }
//    }
//    internal class _089_Fibonacci
//    {
//        static void Main(string[] args)
//        {
//            Fibonacci fibo = new Fibonacci();
//            Console.WriteLine(fibo.Get(5));
//            Console.WriteLine(fibo.Get(6));
//            Console.WriteLine(fibo.Get(8));
//            Console.WriteLine(fibo.Get(9));
//            // 수가 기하급수적으로 커진다
//            Console.WriteLine(fibo.Get(30));
//        }
//    }
//}
