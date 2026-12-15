//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _092_ch08_Test1
//    {
//        class Over
//        {
//            public static int Plus(int x, int y)
//            {
//                Console.WriteLine("Calling int Plus(int,int)");
//                return x + y;
//            }
//            public static int Plus(int x, int y, int z)
//            {
//                Console.WriteLine("Calling int Plus(int, int, int)");
//                return x + y;
//            }
//            public static double Plus(double x, double y)
//            {
//                Console.WriteLine("Calling int Plus(double, double)");
//                return x + y;
//            }
//            public static double Plus(int x, double y)
//            {
//                Console.WriteLine("Calling int Plus(int, double)");
//                return x + y;
//            }
//        }

//        static void Main(string[] args)
//        {
//            Console.WriteLine(Over.Plus(1, 2));
//            Console.WriteLine(Over.Plus(1, 2, 3));

//            Console.WriteLine(Over.Plus(1.0, 2.4));
//            Console.WriteLine(Over.Plus(1, 2.4));
//        }
//    }
//}
