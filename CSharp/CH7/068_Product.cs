//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _068_Product
//    {
//        class Product
//        {
//            // static이 붙지 않은 필드를 초기화 할 수 없다
//            // static이 붙어서 Product.conter로 바로 접근 가능
//            public static int counter = 0;
//            public int id;
//            public string name;
//            public int price;

//            public Product(string name, int price)
//            {
//                // 클래스 변수 counter를 만들고 생성자에서 이를 증감시킴
//                Product.counter = counter + 1;
//                // 각 개체의 id속성에는 자신이 생성된 순서가 들어감, 
//                // 현재까지 생성한 객체의 개수가 들어감
//                this.id = counter;
//                this.name = name;
//                this.price = price;

//                // static이 붙은 변수는 정적메모리에 할당되어 누적되어서 사용 가능
//                // 따라서 counter가 1개씩 늘어난다
//            }
//            ~Product()
//            {
//                Console.WriteLine(this.name + "의 소멸자 호출");
//            }
//        }

//        static void Main(string[] args)
//        {
//            Product productA = new Product("감자", 2000);
//            Product productB = new Product("고구마", 3000);

//            Console.WriteLine(productA.name + " " + productA.price);
//            Console.WriteLine(productB.name + " " + productB.price);
//            Console.WriteLine(Product.counter + "개 생성되었습니다. ");

//            // 소멸자 출력
//            while (true)
//            {
//                Product product = new Product("과자", 1000);
//                Console.WriteLine(product.name + "의 가격 " + product.price);
//            }
//        }
//    }
//}
