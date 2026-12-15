//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _060_ArrClone
//    {
//        static void Main(string[] args)
//        {
//            int[] arr1 = { 1, 2, 3, 4 };
//            int[] cloneArr = (int[])arr1.Clone();

//            // Clone()의 반환타입은 object형 -> int로 형변환 언박싱

//            cloneArr[2] = 30;

//            foreach (int m in arr1)
//                Console.Write("{0} ", m);
//            Console.WriteLine();

//            foreach (int m in cloneArr)
//                Console.Write("{0} ", m);
//            Console.WriteLine();
//        }
//    }
//}
