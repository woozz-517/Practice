//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    partial class MyClass                   // 분할 1
//    {
//        public void Method1()
//        {
//            Console.WriteLine("Method1");
//        }
//        public void Method2()
//        {
//            Console.WriteLine("Method2");
//        }
//    }
//    partial class MyClass                   // 분할2
//    {
//        public void Method3()
//        {
//            Console.WriteLine("Method3");
//        }
//        public void Method4()
//        {
//            Console.WriteLine("Method4");
//        }
//    }

//    internal class _091_partial
//    {
//        static void Main()
//        {
//            MyClass myclass = new MyClass();
//            myclass.Method1();
//            myclass.Method2();
//            myclass.Method3();
//            myclass.Method4();
//        }
//    }
//}

////  partial을 사용하지 않았으면 같은 클래스명으로 인한 오류 발생
