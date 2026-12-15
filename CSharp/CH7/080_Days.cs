//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _080_Days
//    {
//        static void TransArray(string[] arr)
//        {
//            string[] hanDays = { "월 ", "화 ", "수 ", "목 ", "금 ", "토 " };
//            for (int i = 0; i < arr.Length; i++)
//            {
//                // 배열 매개변수에 주소를 받음으로써
//                // engDays 의 값이 변경됨
//                arr[i] = hanDays[i];
//            }
//        }

//        static void Main(string[] args)
//        {
//            string[] engDays = { "Mon ", "Tue ", "Wed ", "The ", "Fri ", "Sat " };
//            // 배열의 이름은 참조형으로 값이 아닌 주소를 전달
//            TransArray(engDays);
//            foreach (string s in engDays)
//                Console.Write(s);
//        }
//    }
//}
