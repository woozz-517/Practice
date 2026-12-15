//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _081_maxminsum
//    {
//        class Test
//        {
//            public int Sum(int min, int max)
//            {
//                int sum = 0;
//                for (int i = min; i <= max; i++)
//                {
//                    sum += i;
//                }
//                return sum;
//            }
//        }

//        static void Main(string[] args)
//        {
//            Test test = new Test();
//            Console.WriteLine("min값 입력");
//            int min = int.Parse(Console.ReadLine());
//            Console.WriteLine("max값 입력");
//            int max = int.Parse(Console.ReadLine());
//            Console.WriteLine($"{min}부터 {max}까지의 합 : " + test.Sum(min, max));
//        }
//    }
//}
