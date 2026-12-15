//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _023_Reference
//    {
//        static void Main(string[] args)
//        {
//            int[] arr1 = {1, 2, 3 };
//            int[] reArr;                    // 참조형 배열 변수

//            // arr1의 객체를 사용, 객체의 복사 가능
//            reArr = arr1;                   // C언어와 달리 객체의 메모리 주소가 복사됨
//            reArr[1] = 20;                  // reArr의 인덱스 1번에 값을 20으로 변경

//            // 배열 arr1의 값이 변경됨
//            Console.Write("arr1[0] = {0}, arr1[1]={1}, arr1[2]={2}", arr1[0], arr1[1], arr1[2]);
//        }
//    }
//}
