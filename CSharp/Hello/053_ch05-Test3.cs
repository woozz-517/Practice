//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _053_ch05_Test3
//    {
//        static void Main(string[] args)
//        {
//            int i, j;
//            int n, m;

//            Console.WriteLine("다이아몬드의 높이를 입력하시오");
//            n = int.Parse(Console.ReadLine());

//            m = n / 2 + 1;
//            for (i = 1; i <= m; i++)
//            {
//                for (j = 1; j <= m - i; j++)
//                {
//                    Console.Write(" ");
//                }
//                for (j = 1; j <= 2 * i - 1; j++)
//                    Console.Write("*");

//                Console.WriteLine();
//            }

//            m = n / 2;
//            for (i = 1; i <= m; i++)
//            {
//                for (j = 1; j <= i; j++)
//                {
//                    Console.Write(" ");
//                }
//                for (j = 1; j <= 2 * (m - i) + 1; j++) 
//                    Console.Write("*");

//                Console.WriteLine();
//            }
//        }
//    }
//}
