//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class A
//    {
//        public int this[int i]
//        {
//            get { return i * i; }
//            set
//            {
//                Console.WriteLine(i + "의 제곱");
//            }
//        }
        
//    }
//    internal class _108_Indexer
//    {
//        static void Main(string[] args)
//        {
//            A square = new A();
//            Console.WriteLine($"인덱서를 배열처럼 : {square[10]}");

//            int count = 0;
//            for (int i = 10; i <= 100; i = i + 10)
//            {
//                Console.WriteLine($"클래스 호출 반환값 출력 {count} : {square[i]}");

//                Console.WriteLine(square[i] = square[i]);

//                count++;
//            }

//            // 인덱서를 클래스에 선언하였기 때문에 배열처럼 인덱스로 접근 가능
//        }
//    }
//}
