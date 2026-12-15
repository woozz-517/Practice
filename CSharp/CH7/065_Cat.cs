//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Globalization;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    // Cat클래스는 객체(object)를 만들기 위한 설계도
//    class Cat
//    {
//        // 이름 -> 데이터(속성)
//        public string name;
//        // 색깔 -> 데이터(속성)
//        public string color;

//        // nabi 전용 필드
//        public string Name;
//        public string Color;

//        public Cat()
//        {
//            Name = "";
//            color = "";

//        }

//        public Cat(string _Name, string _Color)
//        {
//            Name = _Name;
//            Color = _Color;
//        }
//        // 메서드(기능)
//        public void meow()
//        {
//            Console.WriteLine("{0} : 야옹", name);
//        }
//    }

//    internal class _065_class
//    {
//        static void Main(string[] args)
//        {
//            // Cat의 첫번째 인스턴스 생성
//            // Cat의 객체를 생성
//            // kitty는 Cat의 실체가 생성되어 인스턴스

//            // 매개변수가 없는 생성자 호출
//            Cat kitty = new Cat();

//            kitty.name = "키티";
//            kitty.color = "하얀색";
//            kitty.meow();
//            Console.WriteLine($"{kitty.name} : {kitty.color}");

//            // Cat의 두번째 인스턴스 생성
//            // nero는 참조변수, new 연산자를 통해 생성된 인스턴스(객체)의 주소를 저장

//            Cat nero = new Cat();

//            nero.name = "네로";
//            nero.color = "검은색";
//            nero.meow();
//            Console.WriteLine($"{nero.name} : {nero.color}");

//            // 매개변수가 있는 생성자 호출
//            Cat nabi = new Cat("나비", "갈색");
//            Console.WriteLine($"{nabi.Name} : {nabi.Color}");
//        }
//    }

//}
