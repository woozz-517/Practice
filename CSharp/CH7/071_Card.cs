//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _071_Card
//    {
//        class Card
//        {
//            public string kind;                 // 무늬
//            public int number;                  // 숫자

//            public static int width = 100;      // 폭
//            public static int height = 250;     // 높이

//            Random random = new Random();

//            public void call(string name)
//            {
//                number = random.Next(1, 11);    // 1에서 10까지의 임의의 정수 생성
//                Console.WriteLine($"{name}의 카드 번호는 {number}입니다.");
//            }

//            public static void totalNumber()
//            {
//                Console.WriteLine("카드의 총 수는 52장 입니다.");
//            }
//        }

//        static void Main(string[] args)
//        {
//            Console.WriteLine($"카드의 크기는 가로 {Card.width}, 세로 {Card.height}입니다.");
//            Card.totalNumber();
//            Console.WriteLine();

//            Card game1 = new Card();
//            game1.call("game1");
//            game1.call("game1");
//            Console.WriteLine();

//            Console.WriteLine("새로운 게임을 합니다.");
//            Card.width = 150;
//            Card.height = 350;
//            Console.WriteLine($"카드의 크기는 가로 {Card.width}, 세로 {Card.height}입니다.");
//            Console.WriteLine();
//        }
//    }
//}
