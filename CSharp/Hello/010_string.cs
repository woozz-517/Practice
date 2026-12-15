//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _010_string
//    {
//        static void Main(string[] args)
//        {
//            string str1 = "안녕하세요.";
//            string str2 = "모블 교육센터입니다.";

//            Console.Write("{0} \n", str1);
//            Console.Write("{0} \n", str2);
//            Console.WriteLine("{0}", str2[1]);

//            string str3 = "c:\\temp\\test.text";    // or @"c:\temp\test.txt";
//            Console.WriteLine("{0}", str3);
//            //Console.WriteLine(str3);       // 출력값이 하나라 변수만 입력 가능

//            string str4 = "c:\temp\test.text";
//            Console.WriteLine("{0}", str4);
//        }
//    }
//}
////  문자열 앞에 '@'를 붙이면 뒤에 있는 문자열의 '\'를 그대로 받아들여라

////  string 문자열형(클래스)    -> 참조형식
////  참조형식은 데이터가 힙공간에 저장되기 때문에 자료형 크기를 구할 수 없음
////  sizeof로 메모리 크기를 알 수 없다
////  배열처럼 문자들이 각각 인덱스에 들어간다.
////  하지만, NULL 문자 필요X 메모리 크기를 가늠이 불가능하기 때문