//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _088_ref
//    {
//        class Product
//        {
//            private int price;

//            // 생성자를 통한 초기화
//            public Product()
//            {
//                this.price = 100;
//            }
//            // 접근한정자가 private일 때 속성외에 접근해서 값 변경하는 방법 참조방식


//            public ref int GetPrice()
//            {
//                return ref price;
//            }
//            public void Print()
//            {
//                Console.WriteLine($"Price: {price}");
//            }
//        }

//        static void Main(string[] args)
//        {
//            Product product = new Product();
//            // ref_price는 참조지역변수, 함수 호출뒤 반환되는 
//            // 주소값이 가리키는곳의 정수값이 반환됨
//            ref int ref_price = ref product.GetPrice();

//            // 값형식으로 스택에 저장된 데이터 출력(price = 100)
//            int nomal_price = product.GetPrice();
//            product.Print();
//            Console.WriteLine($"ref_price={ref_price}");
//            Console.WriteLine($"nomal_price={nomal_price}");
//            Console.WriteLine();
//            ref_price = 200;
//            Console.WriteLine("ref_price 값 변경후");
//            product.Print();
//            Console.WriteLine($"ref_price={ref_price}");
//            // 값형식으로 스택에 저장된 데이터 출력(price = 100)
//            Console.WriteLine($"nomal_price={nomal_price}");
//        }
//    }
//}
