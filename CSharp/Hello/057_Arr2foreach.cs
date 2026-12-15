//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _057_Arr2foreach
//    {
//        static void Main(string[] args)
//        {
//            int[,] nArray1 = new int[2, 2];
//            nArray1[0, 0] = 1;
//            nArray1[0, 1] = 2;
//            nArray1[1, 0] = 3;
//            nArray1[1, 1] = 4;

//            for (int i = 0; i < 2; i++)
//            {
//                for (int j = 0; j < 2; j++)
//                    Console.Write(nArray1[i, j] + " ");
//                Console.WriteLine();
//            }
//            Console.WriteLine();

//            // 2차원 배열도 foreach로 사용할 수 있다
//            foreach (var i in nArray1)
//            {
//                Console.Write(i + " ");
//                Console.WriteLine();
//            }
//        }
//    }
//}
