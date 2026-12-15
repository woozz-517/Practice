//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography.X509Certificates;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _114_Delegate
//    {
//        // 델리게이트 선언, 함수포인터 같은 역할
//        delegate int TypeF(int a, int b);

//        // 델리게이트가 참조할 수 있도록 같은 형태의 메서드 구현
//        static int Plus(int x, int y) { return x + y; }
//        static int Minus(int x, int y) { return x - y; }

//        static void Main(string[] args)
//        {
//            // 델리게이트의 인스턴스를 만들때도 new연산자 필요(메서드 전달)
//            TypeF delegateValue = new TypeF(Plus);
//            int result = delegateValue(20, 10);     // 델리게이트를 통해 메서드 호출
//            Console.WriteLine(result);

//            // 델리게이트에 메서드 전달, (1)메서드 이름을 사용한 초기화방법
//            TypeF delegateValue2 = Minus;
//            int result2 = delegateValue2(20, 10);   // 델리게이트를 통해
//            Console.WriteLine(result2);             // 메서드 호출
//        }
//    }
//}
////  델리게이트의 선언은 가리키고 싶은 메서드의 타입과 일치해야한다
////  delegate를 함수선언 앞에 붙이면 클래스처럼 사용할 수 있다
////  델리게이트로 인스턴스를 만들때는 클래스처럼 생성자로 호출할 수 있는데,
////  이때 생성자의 전달인자는 메서드이름을 적어준다
