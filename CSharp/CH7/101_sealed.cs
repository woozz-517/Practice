//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    // 클래스 앞에 sealed를 붙였으므로 절대 상속하지 말라는 의미
//    sealed class Parent
//    {
//        public void Test() { }
//    }
//    class Child : Parent
//    {
//        public void Test() { }
//    }
//    internal class _101_sealed
//    {
//        static void Main(string[] args)
//        {
//            Parent parent = new Parent();
//            Child child = new Child();
//            parent.Test();
//            child.Test();
//        }
//    }
//}
