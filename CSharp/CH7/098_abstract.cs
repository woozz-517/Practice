//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    public abstract class Template
//    {
//        public void Excyte()
//        {
//            // 알고리즘의 일부 단계
//            // 패턴은 알고리즘의 구조를 메서드에 정의하고,
//            // 일부 단계는 서브 클래스에서 구현하도록 함.
//            Step1();
//            Step2();
//        }
//        // 추상메서드 -> 서브클래스에서 구현해야 할 단계
//        protected abstract void Step1();
//        protected abstract void Step2();
//    }
//    public class Algorithm:Template
//    {
//        protected override void Step1()
//        {
//            Console.WriteLine("Step1 구현");
//        }
//        protected override void Step2()
//        {
//            Console.WriteLine("Step2 구현");
//        }
//    }
//    internal class _098_abstract
//    {
//        static void Main(string[] args)
//        {
//            Template template = new Algorithm();
//            template.Excyte();
//        }
//    }
//}
