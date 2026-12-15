//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class Parent
//    {
//        public int var = 2783;
//        public virtual void Method()
//        {
//            Console.WriteLine("부모");
//        }
//    }
//    class Child : Parent
//    {
//        public string var = "hiding";

//        // overrid 대신 new 키워드 사용
//        // new 키워드 사용으로 하이딩 됨
//        public new void Method()
//        {
//            Console.WriteLine("자식");
//        }

//        //public override void Method()
//        //{
//        //    Console.WriteLine("자식");
//        //}
//    }
//    internal class _096_hiding
//    {
//        static void Main(string[] args)
//        {
//            Parent child = new Child();
//            Console.WriteLine(child.var);
//            child.Method();
//        }
//    }
//}
