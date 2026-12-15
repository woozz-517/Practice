//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _100_IComparable
//    {
//        // IComparable 입력후 ctrl + . 입력  -> 구현
//        // 인터페이스 클래스라 상속받은 자식 클래스에서 "재정의"
//        class Product : IComparable
//        {
//            public string Name { get; set; }
//            public int Price { get; set; }

//            // (throw)구현부가 없는 CompareTo() 메서드 자동으로 생성 
//            public int CompareTo(object obj)
//            {
//                return this.Name.CompareTo((obj as Product).Name);
//                //                          obj를 Product 타입으로 형변환해라
//            }

//            public override string ToString()
//            {
//                return Name + " : " + Price + "원";
//            }
//        }
//        static void Main(string[] args)
//        {
//            List<Product> list = new List<Product>()
//            {
//                new Product() {Name = "마우스패드", Price = 1500},
//                new Product() {Name = "마우스", Price = 14000},
//                new Product() {Name = "키보드", Price = 40000},
//                new Product() {Name = "웹캠", Price = 35000}
//            };
//            // list의 정렬( Sort()메서드 ), 무엇을 기준으로 정렬할 것인가?
//            list.Sort();

//            foreach (var item in list)
//            {
//                Console.WriteLine(item);
//            }
//        }
//    }
//}
