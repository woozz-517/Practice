//using System;
//using System.Collections.Generic;
//using System.Diagnostics.CodeAnalysis;
//using System.Linq;
//using System.Runtime.InteropServices;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    public struct Score
//    {
//        public int kor;
//        public int eng;
//        public int math;
//        public int sum;
//        public int average;

//    }

//    internal class _025_ch03_Test1
//    {
//        static void Main(string[] args)
//        {
//            string input;
//            Score score;
//            Console.Write("국어 점수를 입력하시오: ");
//            input = Console.ReadLine();
//            score.kor = int.Parse(input);

//            Console.Write("영어 점수를 입력하시오: ");
//            input = Console.ReadLine();
//            score.eng = int.Parse(input);

//            Console.Write("수학 점수를 입력하시오: ");
//            input = Console.ReadLine();
//            score.math = int.Parse(input);

//            // ★ 입력받을때 Parse 안에 ReadLine을 넣어 사용하면 2줄로 작성 가능
//            // 변수 input을 만들 필요도 없다
//            //Console.Write("국어 점수를 입력하시오: ");
//            //score.kor = int.Parse(Console.ReadLine());

//            Console.WriteLine("국어: {0}, 영어: {1}, 수학: {2}", score.kor, score.eng, score.math);

//            score.sum= score.kor + score.eng + score.math;
//            score.average = score.sum / 3;
            
//            Console.WriteLine("합계= {0}, 평균= {1}", score.sum, score.average);
//        }
//    }
//}

////  컴파일러는 접근제한자를 싸용하지 않으면 private로 인식한다.
////      -> 따라서 구조체, 클래스 안에서만 사용할 수 있게 되므로 접근제한자 꼭 사용