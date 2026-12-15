//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


//namespace CH7
//{
//    internal class _073_List
//    {
//        static void Main(string[] args)
//        {
//            // 변수 선언
//            // 선언과 동시에 초기화
//            List<int> list = new List<int>() { 52, 273, 32, 64 };

//            // 리스트에 요소 추가
//            //list.Add(52);
//            //list.Add(273);
//            //list.Add(32);
//            //list.Add(64);
//            //list.Add(2);

//            // 요소 제거
//            list.Remove(1);
//            // 없는 값을 삭제시도하면 아무일도 하지 않음

//            // 반복을 통해 출력
//            foreach (int item in list)
//            {
//                Console.WriteLine("Count" + list.Count + "\t item : " + item);
//            }
//        }
//    }
//}

//// 배열 리스트 차이
//// list.Count   -> 리스트의 갯수를 세어준다
//// arr.Length   -> 배열의 크기를 세어준다