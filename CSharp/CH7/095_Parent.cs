//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Parent
//    {
//        //protected string name = "부모";
//        protected string name;

//        // 매개변수가 없는 생성자
//        public Parent() { Console.WriteLine("부모생성자"); }
//        // 매개변수가 1개 있는 생성자
//        public Parent(int param) { Console.WriteLine("Parent(int param)"); }
//        //public Parent(string param) { Console.WriteLine("Parent(string param)"); }

//        protected Parent(string name)
//        {
//            this.name = name;
//            Console.WriteLine("Parent : " +this.name);
//        }
//    }

//    class Child : Parent    // 파생 클래스 선언
//    {
//        public string name = "자식";      // 파생클래스의 생성자 호출(기반클래스의 생성자 호출)
//        public Child() : base(10)
//        {
//            //Console.WriteLine("자식생성자");

//            // base랑 this가 어떻게 나오는지 확인
//            //Console.WriteLine("base.name={0}", base.name);
//            //Console.WriteLine("this.name={0}", this.name);

//            Console.WriteLine("Child() : base(10)");
//        }
//        //public Child(string input) : base(input)
//        //{
//        //    Console.WriteLine("Child(string input) : base(input)");
//        //}

//        public Child(string name) : base(name)
//        {
//            Console.WriteLine("Child : " + name);
//        }
//    }
//    internal class _095_Parent
//    {
//        static void Main(string[] args)
//        {
//            //Child childObj = new Child();   // 파생클래스의 객체 생성(파생클래스의 생성자호출)

//            //Child childC = new Child();
//            //Child childD = new Child("string");

//            Child childObj = new Child("Dicaprio");
//        }
//    }
//}
