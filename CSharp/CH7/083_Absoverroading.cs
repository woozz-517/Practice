//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _083_Absoverroading
//    {
//        class MyMath
//        {
//            public int Abs(int input)
//            {
//                if (input < 0)
//                    return -input;
//                else
//                    return input;
//            }
//            public double Abs(double input)
//            {
//                if (input < 0)
//                    return -input;
//                else
//                    return input;
//            }
//            public decimal Abs(decimal input)
//            {
//                if (input < 0)
//                    return -input;
//                else
//                    return input;
//            }

//            static void Main(string[] args)
//            {
//                MyMath myMath = new MyMath();
//                for (int i = 0; i < 3; i++)
//                {
//                    Console.WriteLine("정수 입력");
//                    int x = int.Parse(Console.ReadLine());
//                    // static이 없을 경우 인스턴스를 통해 접근
//                    Console.WriteLine($"정수형 Abs()호출 : {Math.Abs(x)}");

//                    Console.WriteLine("실수 입력");
//                    double y = double.Parse(Console.ReadLine());
//                    Console.WriteLine($"실수형 Abs()호출 : {Math.Abs(y)}");

//                    Console.WriteLine("실수(decimal) 입력");
//                    decimal z = decimal.Parse(Console.ReadLine());
//                    Console.WriteLine($"실수형 Abs()호출 : {Math.Abs(z)}");
//                }
//            }
//        }
//    }
//}
