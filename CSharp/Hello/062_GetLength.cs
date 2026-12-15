//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _062_GetLength
//    {
//        static void Main(string[] args)
//        {
//            int num1, num2, sum = 0;

//            Console.Write("행의 개수: ");
//            num1 = int.Parse(Console.ReadLine());
//            Console.Write("열의 개수: ");
//            num2 = int.Parse(Console.ReadLine());

//            int[,] arr = new int[num1, num2];

//            for (int i = 0; i < arr.GetLength(0); i++)
//            {
//                for (int j = 0; j < arr.GetLength(1); j++)
//                {
//                    Console.Write($"{i}행 {j}열 입력: ");
//                    arr[i, j] = int.Parse(Console.ReadLine());
//                    sum += arr[i, j];
//                }
//            }

//            Console.WriteLine();

//            for (int i = 0; i < arr.GetLength(0); i++)
//            {
//                for (int j = 0; j < arr.GetLength(1); j++)
//                {
//                    Console.Write($"{i}행 {j}열: {arr[i, j],2}, ");
//                }
//                Console.WriteLine();
//            }
//            Console.WriteLine($"합: {sum}");
//        }
//    }
//}
