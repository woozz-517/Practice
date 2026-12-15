//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _118_Lambda
//    {
//        static void Main(string[] args)
//        {
//            //문자열 리스트 생성
//            List<string> words = new List<string>() { "apple", "banana", "kiwi",
//            "grape", "watermelon"};

//            string result = words.Find(word => word.Length > 5);

//            Console.WriteLine("길이가 5보다 큰 첫 단어: " + result);

//            foreach(var w in words)
//            {
//                if (w.Length > 5)
//                Console.WriteLine("길이가 5보다 큰 단어: " + w);
//            }
//        }
//    }
//}
