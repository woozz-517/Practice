//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    public abstract class Animal
//    {
//        public abstract void Sound();       // 공통사항
//    }
//    public class Dog : Animal
//    {
//        public override void Sound()
//        {
//            Console.WriteLine("왈왈");
//        }
//    }
//    public class Cat : Animal
//    {
//        public override void Sound()
//        {
//            Console.WriteLine("야옹");
//        }
//    }
//    internal class _097_abstract
//    {
//        static void Main(string[] args)
//        {
//            Animal dog = new Dog();
//            //Animal dog1 = new Animal();       // 인스턴스 생성 불가
//            dog.Sound();
//            Animal cat = new Cat();
//            cat.Sound();
//        }
//    }
//}
