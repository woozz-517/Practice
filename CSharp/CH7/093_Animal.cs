//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Animal
//    {
//        // 속성은 개터 또는 세터 둘 중 하나라도 있어야 속성이 된다
//        public int Age { get; set; }
//        public string Color { get; set; }
//        public Animal()
//        {
//            this.Age = 0;
//        }

//        public void Eat() { Console.WriteLine("냠냠 먹습니다."); }
//        public void Sleep() { Console.WriteLine("쿨쿨 잠을 잡니다."); }

//        // 가상메서드 : 무조건 오버라이딩 해라
//        // 가상메서드와 오버라이드 메서드의 "반환형", "메서드명", "매개변수"가 같아야 된다
//        // 다르면 오류 발생
//        //public virtual void Bark() { }
//        //public virtual void Meow() { }

//        public void Nurse()
//        {
//            Console.WriteLine("Nurse()");
//        }
//    }
//    class Dog : Animal
//    {
//        public string Color { get; set; }

//        public void Bark()
//        {
//            base.Color = "노란색";
//            //Console.WriteLine("왈왈 짖습니다.");

//            Console.WriteLine("Bark()");
//        }

//        // 오버라이드, 가상메서드와 문법 구조가 같아야 한다
//        //public override void Bark()
//        //{
//        //   Console.WriteLine("Dog클래스 호출");
//        //   Console.WriteLine("왈왈 짖습니다");
//        //}
//    }
//    class Cat : Animal
//    {
//        public void Meow()
//        {
//            base.Color = "하얀색";
//            //Console.WriteLine("냥냥 웁니다.");

//            Console.WriteLine("Meow()");
//        }

//        // 오버라이드
//        //public override void Meow()
//        //{
//        //    Console.WriteLine("Cat클래스 호출");
//        //    Console.WriteLine("냥냥 웁니다");
//        //}
//    }

//    internal class _093_Animal
//    {
//        static void Main(string[] args)
//        {
//            List<Animal> animals = new List<Animal>()
//            { new Dog(), new Cat(), new Dog(), new Cat(),
//            new Dog(), new Cat(), new Dog(), new Cat()};

//            //foreach (var item in animals)
//            //{
//            //    item.Eat();     // 부모로 위장한 자식은 부모의 멤버만 사용 가능
//            //    item.Sleep();
//            //    //item.Bark();
//            //    //item.Meow();  // 자식 Cat에 있는 멤버(Meow)는 사용 불가능
//            //    // 따라서 오버라이딩을 사용하여 자식클래스도 사용가능하게 만든다

//            //    // is 키워드 사용
//            //    if (item is Dog)
//            //    {
//            //        ((Dog)item).Bark();
//            //    }
//            //    if (item is Cat)
//            //    {
//            //        ((Cat)item).Meow();
//            //    }
//            //}

//            //List<Dog> Dogs = new List<Dog>() { new Dog(), new Dog(), new Dog() };
//            //List<Cat> Cats = new List<Cat>() { new Cat(), new Cat(), new Cat() };
//            //int count = 0;

//            //Dog dog = new Dog();
//            //dog.Bark();
//            //dog.Eat();
//            //dog.Sleep();
//            //dog.Age++;
//            //Console.WriteLine("강아지의 나이는 " + dog.Age + "살");
//            //Console.WriteLine("강아지의 색깔은 " + dog.Color);

//            //Cat cat = new Cat();
//            //cat.Meow();
//            //cat.Eat();
//            //cat.Sleep();
//            //cat.Age++;
//            //Console.WriteLine("고양이의 나이는 " + cat.Age + "살");
//            //Console.WriteLine("고양이의 색깔은 " + cat.Color);

//            Animal mammal = new Dog();
//            Animal mammal2 = new Cat();

//            Dog dog;
//            if (mammal is  Dog)
//            {
//                dog = (Dog)mammal;
//                dog.Bark();
//            }

//            Cat cat = mammal2 as Cat;
//            if (cat != null)
//                cat.Meow();

//            Cat cat2 = mammal as Cat;
//            if (cat2 != null)
//                cat2.Meow();
//            else
//                Console.WriteLine("cat2 is null");


            
//        }
//    }
//}
