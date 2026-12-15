//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using static System.Console;

//namespace Hello
//{
//    internal class _11_string
//    {
//        static void Main(string[] args)
//        {
//            string greeting = "Good Morning";

//            WriteLine(greeting);
//            WriteLine();

//            //  IndexOf() : 찾고자 하는 지정된 문자 또는 문자열의 위치를 찾는다
//            WriteLine("Index0f \"Good\":{0}", greeting.IndexOf("Good"));
//            WriteLine("Index0f \'o':{0}", greeting.IndexOf("o"));

//            //  LastIndexOf() : 찾고자 하는 지정된 문자 또는 문자열의 위치를 뒤에서부터 찾는다
//            WriteLine("LastIndexOff \"Good\":{0}", greeting.LastIndexOf("Good"));
//            WriteLine("LastIndexOf \'o':{0}", greeting.LastIndexOf("o"));

//            //  StartsWith() : 현재 문자열이 지정된 문자열로 시작하는지 확인
//            WriteLine("StartsWith \"Good\":{0}", greeting.StartsWith("Good"));
//            WriteLine("StartsWith \"Morning\":{0}", greeting.StartsWith("Morning"));

//            //  EndsWith() : 현재 문자열이 지정된 문자열로 끝나는지 확인
//            WriteLine("EndsWith \"Good\":{0}", greeting.EndsWith("Good"));
//            WriteLine("EndsWith \"Morning\":{0}", greeting.EndsWith("Morning"));

//            //  Contains() : 현재 문자열이 지정된 문자열을 포함하는지 확인
//            WriteLine("Contains \"Evening\":{0}", greeting.Contains("Evening"));
//            WriteLine("Contains \"Morning\":{0}", greeting.Contains("Morning"));

//            //  Replace() : 지정된 문자열이 다른 지정된 문자열로 모두 바뀐 새 문자열을 반환
//            WriteLine("Replaced \"Morning\" with \"Evening\":{0}", greeting.Replace("Morning", "Evening"));
//        }
//    }
//}

////  string의 함수 -> 정육면체
////  StartsWith() : 현재 문자열이 지정된 문자열로 시작하는지 "확인"
////  EndsWith()   : 현재 문자열이 지정된 문자열로 끝나는지 "확인"
////  Contains()   : 현재 문자열이 지정된 문자열을 포함하는지 "확인"
////  위의 함수들은 결과값이 true 또는 false ( 1 또는 0 아님)

////  구조체 멤버의 변수에 접근하는것과 같이 사용한다