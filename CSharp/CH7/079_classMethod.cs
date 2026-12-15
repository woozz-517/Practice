//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _079_classMethod
//    {
//        public static int instanceVariable = 10;
//        public int in_var;

//        public void call()
//        {
//            Console.WriteLine(in_var);
//        }

//        static void Main(string[] args)
//        {
//            // static이 붙지 않은 변수를 바로 불러올 수 없다.
//            // static이 아닌 필드, 메서드 또는 속성 '_079_classMethod.instanceVariable'에 개체 참조가 필요합니다.
//            Console.WriteLine(instanceVariable);

//        }
//    }
//}
////  static이 붙은 클래스 메서드는 같은 클래스 안이라도
////  static이 붙은 클래스 변수만 바로 사용할 수 있다.
////  일반 인스턴스 변수는 바로 사용할 수 없다

////  같은 클래스 안에서 클래스 변수는 인스턴스 메서드에 바로 사용할 수 있다

////  같은 클래스 안에서 인스턴스 변수는 인스턴스 메서드에 바로 사용할 수 있다