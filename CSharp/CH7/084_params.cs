//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _084_params
//    {
//        static int Sum(params int[] args)
//        {
//            Console.Write("Summing...");
//            int sum = 0;

//            for (int i = 0; i < args.Length; i++)
//            {
//                if (i > 0)
//                    Console.Write(", ");
//                Console.Write(args[i]);
//                sum += args[i];
//            }
//            Console.WriteLine();
//            return sum;
//        }
//        static void Main(string[] args)
//        {
//            // Sum() 메서드를 호출하면서 8개의 매개변수를 전달함
//            int sum = Sum(3, 4, 5, 6, 7, 8, 9, 10, 1, 2);
//            Console.WriteLine($"Sum : {sum}");
//        }
//    }
//}

//// 매개변수값을 배열로 받겠다
//// params가 없었으면 매개변수 params int[] args 가 받을 수 있는건,
//// 배열의 이름 밖에 없다(전달인자로 배열의 이름밖에 보내지 못한다)
//// params를 사용함으로 인해 함수호출시 전달인자의 개수를 가변적으로 조절할 수 있다
