//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Dog   // Dog 클래스
//    {
//        public int Age { get; set; }
//        public string Color { get; set; }

//        public Dog() { this.Age = 0; }

//        public void Eat() { Console.WriteLine("냠냠 먹습니다."); }
//        public void Sleep() { Console.WriteLine("쿨쿨 잠을 잡니다."); }
//        public void Bark() { Console.WriteLine("왈왈 짓습니다."); }
//    }
//    class Cat   // Cat 클래스
//    {
//        public int Age { get; set; }

//        public Cat() { this.Age = 0; }

//        public void Eat() { Console.WriteLine("냠냠 먹습니다."); }
//        public void Sleep() { Console.WriteLine("쿨쿨 잠을 잡니다."); }
//        public void Meow() { Console.WriteLine("냥냥 웁니다."); }
//    }
//    internal class _093_catdog
//    {
//        // Dog 클래스와 Cat 클래스의 인스턴스를 만들고 메서드 실행
//        static void Main(string[] args)
//        {
//            List<Dog> Dogs = new List<Dog>() { new Dog(), new Dog(), new Dog() };
//            List<Cat> Cats = new List<Cat>() { new Cat(), new Cat(), new Cat() };
//            int count = 0;
//            foreach (var item in Dogs)
//            {
//                count++;
//                item.Eat();
//                item.Sleep();
//                item.Bark();
//            }
//            Console.WriteLine("Dogs 호출 반복횟수 : " + count);

//            count = 0;
//            foreach (var item in Cats)
//            {
//                count++;
//                item.Eat();
//                item.Sleep();
//                item.Meow();
//            }
//            Console.WriteLine("Cats 호출 반복횟수 : " + count);
//        }
//    }
//}
