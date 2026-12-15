//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _105_throw
//    {
//        static int Divide(int divisor, int dividend)
//        {
//            try
//            {
//                Console.WriteLine("Divide() 시작");
//                return divisor / dividend;
//            }
//            catch (DivideByZeroException e)
//            {
//                Console.WriteLine("Divide() 예외 발생");
//                // 예외 처리 후 호출한 쪽으로 던지기
//                throw e;
//            }
//            finally // 되던지기, return 전 필수적으로 수행
//            {
//                Console.WriteLine("Divide() 끝");
//            }
//        }
//        static void Main(string[] args)
//        {
//            try
//            {
//                Console.Write("제수를 입력하세요 : ");
//                int divisor = Convert.ToInt32(Console.ReadLine());

//                Console.Write("피제수를 입력하세요 : ");
//                int dividend = Convert.ToInt32(Console.ReadLine());

//                Console.WriteLine("{0} / {1} = {2}", divisor, dividend, Divide(divisor, dividend));
//            }
//            catch (FormatException e)
//            {
//                Console.WriteLine("에러 : " + e.Message);
//            }
//            catch (DivideByZeroException e)
//            {
//                Console.WriteLine("에러 : " + e.Message);
//            }
//            finally
//            {
//                Console.WriteLine("프로그램을 종료합니다.");
//            }
//        }
//    }
//}
