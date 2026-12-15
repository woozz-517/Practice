//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    class MyClass
//    {
//        private string name = "김철수";
//        private int age;

//        public String MyName
//        {
//            get { return name; }
//            set { name = value; }
//        }
//        // 자동구현
//        public int Age { get; set; }

//        internal class _106_Property
//        {
//            static void Main(string[] args)
//            {
//                MyClass student = new MyClass();
//                // 세터가 없으면 외부에서 값 입력 불가
//                // 읽기 전용
//                student.MyName = "홍길동";
//                student.Age = 13;
//                Console.WriteLine(student.MyName);

//                Console.WriteLine($"저의 이름은 {student.MyName}이고, 나이는 {student.Age}살 입니다");
//            }
//        }
//    }
//}