//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _059_ArrClear
//    {
//        static void Main(string[] args)
//        {
//            int[] arr1 = { 1, 2, 3, 4, 5 };

//            // arr1의 index 2번부터 3개의 길이만큼 0으로 초기화
//            Array.Clear(arr1, 2, 3);

//            foreach (int m in arr1)
//                Console.Write(m);
//            Console.WriteLine();

//            // arr1의 index 0번부터 총 길이만큼 0으로 초기화
//            Array.Clear(arr1, 0, arr1.Length);

//            foreach (int m in arr1)
//                Console.Write(m);
//            Console.WriteLine();
//        }
//    }
//}
