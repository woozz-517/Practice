//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _070_Global
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine($"Global.Count : {Global.Count}");

//            new ClassA();
//            new ClassA();
//            new ClassB();
//            new ClassB();

//            Console.WriteLine($"Global.Count : {Global.Count}");
//        }
//    }
//        class Global
//    {
//        public static int Count = 0;
//    }

//    class ClassA
//    {
//        public ClassA()
//        {
//            Global.Count++;
//        }
//    }
//    class ClassB
//    {
//        public ClassB()
//        {
//            Global.Count++;
//        }
//    }
//}
