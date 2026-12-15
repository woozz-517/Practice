//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _086_00
//    {
//        class Test
//        {
//            public int value;
//        }

//        static void Change(Test input)  // 매개변수가 클래스타입이다
//        {
//            input.value = 20;
//        }

//        static void Main(string[] args)
//        {
//            // 클래스는 참조방식
//            // 클래스로 만들어진 인스턴스 객체는 메모리의 참조(주소값)이 들어감
//            Test test = new Test();
//            test.value = 10;
//            Console.WriteLine("클래스로 만들어진 인스턴스의 객체의 메서드 호출전 변화 " + test.value);
//            Change(test);

//            // 따라서 C에서 함수의 인수로 '&'을 사용해 주소값을 보내줬듯이,
//            // 메서드의 인수로 인스턴스를 보내게 되면 원본이 변경된다

//            Console.WriteLine("클래스로 만들어진 인스턴스의 객체의 메서드 호출후 변화 " + test.value);
//        }
//    }
//}
