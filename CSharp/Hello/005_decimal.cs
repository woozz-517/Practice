//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _005_decimal
//    {
//        static void Main(string[] args)
//        {
//            float a = 3.1415_9265_3589_7932_3846_2643_3832_79f;
//            double b = 3.1415_9265_3589_7932_3846_2643_3832_79;
//            decimal c = 3.1415_9265_3589_7932_3846_2643_3832_79m;

//            Console.WriteLine(a + b);     // 변수 두 개를 사용했지만 값은 하나라 제대로 출력됨
//            Console.WriteLine(b);
//            Console.WriteLine(c);

//            Console.WriteLine($"{a}, {b}, {c}");
//        }
//    }
//}

////  변수 하나만 출력할 때 == 출력값이 하나일 때는 '$', {  } 를 사용하지 않아도 된다.

////  숫자 구분자 : 10진수, 2진수, 16진수 등 숫자 사이에 쓰는 언더바
////                계산에 영향을 주지 않고 숫자를 쉽게 읽기 위해

////  실수형
////  float   (초기화 값 뒤에 f) : 소수점 7자리까지
////  double  (초기화 값 뒤에 아무것도 적지 않으면) : 소수점 15자리까지 
////  decimal (초기화 값 뒤에 m) : 소수점 28자리까지


