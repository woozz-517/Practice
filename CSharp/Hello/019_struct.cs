//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    public struct MyStruct
//    {
//        public int val;     // 구조체 안에 멤버가 숫자형이면 자동 0으로 초기화한다
//                            // 필드가 완전히 할당되어야 한다

//        public MyStruct()               // 재정의 할 수 없음
//        {
//            // 생성자의 역할 : 필드를 초기화 할 때 사용
//            this.val = 10;
//        }
//    }


//    internal class _019_struct
//    {
//        static void Main(string[] args)
//        {
//            MyStruct s = new MyStruct();
//            Console.WriteLine(s.val);

//        }

//    }
//}

////  매개변수가 없는 생성자를 사용하려면 반드시 초기화값이 있어야한다
