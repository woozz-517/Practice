//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _115_MultiDelegate
//    {
//        delegate void TypeF(int a, int b);

//        // 델리게이트가 참조할 수 있도록 함수의 타입과 같아야 한다
//        // 함수의 타입 == 반환형, 매개변수
//        static void Plus(int x, int y) { Console.WriteLine(x + y); }
//        static void Minus(int x, int y) { Console.WriteLine(x - y); }
//        static void Multiple(int x, int y) { Console.WriteLine(x * y); }

//        static void Main(string[] args)
//        {
//            TypeF delegateValue = Plus;
//            delegateValue += Minus;
//            delegateValue += Multiple;

//            delegateValue(20, 10);
//        }
//    }
//}

//// 각각 개체를 만들어서 += 할수도 있다
//// delegateValue1 += delegateValue2
//// delegateValue1 += delegateValue3..
