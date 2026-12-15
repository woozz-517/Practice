//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _004_byte
//    {
//        static void Main(string[] args)
//        {
//            byte a = 255;
//            sbyte b = (sbyte)a;             // 2의 보수법에 의해 -1로 출력이됨,
//                                            //  (sbyte)로 명시적 형변환
//            Console.WriteLine($"a={a}");
//            Console.WriteLine($"b={b}");
//        }
//    }
//}

////  '$'표시는 문자열 표현식으로 보관된 값을 출력함 ($”{식}”) 형식으로사용
////  $ : 변수를 바로 중괄호 안에 쓸 때는 앞에 무조건 '$'표시

////  자료형
////  string, object -> C#에서 새로 생긴 자료형

////  정수형 추가된것
////  byte, sbyte -> (1byte)
////  char -> 2byte (C에서는 1byte)
////  long -> 8byte   / long long 은 사라짐

////  오버플로우 : 최대값보다 더 큰 값이 들어오면 최소값으로
////  언더플로우 : 최소값보다 더 작은 값이 들어오면 최대값으로
////  쓰고자 하는 자료형의 크기가 벗어날지 헷갈리면 더 큰 자료형을 써라
