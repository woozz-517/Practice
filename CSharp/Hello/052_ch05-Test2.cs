//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _052_ch05_Test2
//    {
//        static void Main(string[] args)
//        {
//            int i, j, m;
//            int n = 9;

//            m = n / 2 + 1;
//            for (i = 1; i <= m; i++)
//            {
//                for (j = 1; j <= i; j++)
//                    Console.Write("*");
//                for (j = 1; j <= (m - i) * 2; j++) 
//                    Console.Write(" ");
//                for (j = 1; j <= i; j++)
//                    Console.Write("*");

//                Console.WriteLine();
//            }

//            m= n / 2;
//            for (i = 1; i <= m; i++)
//            {
//                for (j = 1; j <= (m - i) + 1; j++)
//                    Console.Write("*");
//                for (j = 1; j <= 2 * i; j++) 
//                    Console.Write(" ");
//                for (j = 1; j <= (m - i)+ 1; j++)
//                    Console.Write("*");

//                Console.WriteLine();
//            }
//        }
//    }
//}
