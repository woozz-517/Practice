//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class A
//    {
//        private char a = 'A';
//        protected char b = 'B';
//        public char c = 'C';

//        private void printA()
//        {
//            Console.WriteLine("private");
//        }
//        protected void printB()
//        {
//            Console.WriteLine("protected");
//        }
//        public void printC()
//        {
//            Console.WriteLine("public");
//        }
//    }
//    // 속성 b, c ; 메서드 printB(), printC()를 상속 받음
//    class B : A
//    {
//        public void print()
//        {
//            Console.WriteLine($"a : private는 호출안됨, b : {b}, c : {c}");
            
//            // private으로 선언되어 있어 자식클래스에서도 접근 불가능
//            //printA();     

//            printB();
//            printC();
//        }
//    }

//    internal class _094_protected
//    {
//        static void Main(string[] args)
//        {
//            B test = new B();

//            // protect로 선언되어 있는 필드는 자식 클래스에서 접근이 가능하지만
//            // 인스턴스를 사용하더라도 다른 클래스(Main)에서 접근이 불가능하다
//            //test.b = 'b';

//            // public이라 Main에서도 접근 가능하다
//            test.c = 'c';

//            // protected는 자식클래스까지만 불러올 수 있음
//            // 따라서 자식 클래스가 아닌 Main에서는 불러올 수 없다
//            //test.printB();

//            test.printC();

//            // 자식클래스의 메서드를 호출하게 되면 자식클래스 안에서 
//            // 다시 부모 클래스의 메서드를 호출할 수 있다
//            test.print();
//            // Main에서 자식클래스의 메서드를 호출하여 접근하고
//            // 다시 자식클래스에서 부모 클래스의 메서드를 호출해서 접근한다
//            // 이 방법을 사용하면 private만 아니면 Main에서도 접근이 가능하다
//        }
//    }
//}
