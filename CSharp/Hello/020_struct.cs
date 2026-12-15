//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    public struct MyStruct
//    {
//        //public const float PI = 3.141592f;
//        //public static int age = 27;

//        //public int val;

//        //public MyStruct(int val)
//        //{
//        //    this.val = val;
//        //}

//        // 문자열 멤버는 선언과 동시에 초기화 해야 오류가 발생하지 않는다
//        //public string testA =null;
//        //public string testB =null;

//        //public int age;
//        //public float num;
//        //public bool isReady;

//        //public MyStruct(int inAge, float innum, bool inisReady)
//        //{
//        //    this.age = inAge;
//        //    this.num = innum;
//        //    this.isReady = inisReady;
//        //}

//        // 생성자가 없이 null로 초기화 하면 오류가 발생한다
//        public int age;
//        public string name;

//    }

//    class MyClass       // 클래스 선언
//    {
//        public int age;
//    }


//    internal class _020_struct
//    {
//        static void Main(string[] args)
//        {
//            // MyStruct s = new MyStruct();
//            //Console.WriteLine(s.val);

//            // 구조체 이름으로 바로 접근해서 사용
//            //Console.WriteLine("{0}, {1}", MyStruct.PI, MyStruct.age);

//            //MyStruct s;        // 생성자 없이 구조체 변수 선언
//            // s.val = 12;         // 구조체 변수를 통해 val을 초기화 후 사용
//            //Console.WriteLine($"구조체 변수를 통한 구조체 멤버 접근{s.val}");

//            // 매개변수가 있는 생성자를 통해 매개변수 15 전달
//            //MyStruct s3 = new MyStruct(15);
//            //Console.WriteLine($"매개변수가 있는 생성자를 통한 구조체 멤버 접근 : {s3.val}");

//            // 생성자 호출로 매개변수값 전달해서 구조체 멤버 초기화
//            //MyStruct test3 = new MyStruct(13, 40, true);
//            //Console.WriteLine("생성자를 통해 매개변수 값 전달 : {0} {1} {2}", test3.age, test3.num, test3.isReady);

//            MyStruct testStruct1, testStruct2;
//            testStruct2.age = 27;
//            testStruct2.name = "struct";

//            Console.WriteLine("복사할 구조체 : age={0}, name={1}", testStruct2.age, testStruct2.name);
//            testStruct1 = testStruct2;      // 구조체 복사를 통한 초기화
//            Console.WriteLine("복사 된 구조체 : age={0}, name={1}", testStruct1.age, testStruct1.name);

//            MyStruct test1 = new MyStruct();  // 구조체 생성자 선언
//            test1.age = 12;
//            MyStruct test2 = test1;     // 값형식, 깊은 복사 -> 구조체
//            test2.age = 24;

//            Console.WriteLine("{0}, {1}", test1.age, test2.age);

//            MyClass test3 = new MyClass();
//            test3.age = 12;
//            MyClass test4 = test3;      // 참조형식, 얕은 복사 -> 클래스
//            test4.age = 24;             // 포인터처럼 값의 원본이 바뀌게 됨

//            // 클래스 인스턴스의 대입연산을 통한 복사를 할 때는 이전에 생성자로 선언된
//            // 인스턴스를 그대로 사용하여 "생성자 생략"이 가능
//            Console.WriteLine("{0}, {1}", test3.age, test4.age);
            
//        }

//    }
//}

////  멤버변수를 const 또는 static으로 선언했을때 구조체 인스턴스(변수) 없이도 접근할 수 있다

////  구조체 멤버변수(필드)에 const 또는 static이 붙지 않은 것은 초기화 할 수 없다.
////      -> 생성자를 통해서만 초기화 가능

////  구조체와 클래스 생성자의 차이점
////  구조체의 생성자는 구조체 인스턴스를 통해 구조체 멤버에 접근해서 초기화 후 사용 가능
////  구조체는 생성자 없이 구조체 인스턴스 선언이 가능

////  클래스는 생성자가 있어야 인스턴스 선언 가능

////  매개변수가 있는 생성자를 만들 때는 매

////  C#에는 포인터가 존재하지 않지만 참조형식이 포인터의 개념을 가지고 있다
